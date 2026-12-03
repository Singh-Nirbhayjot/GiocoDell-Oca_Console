using System;
using System.Collections.Generic;
using System.Text;

namespace GiocoDell_Oca_Console
{
    public class Tabellone
    {
        public List<Casella> Caselle { get; }
        public int[] Posizione { get; }      // indici 1 e 2 = giocatori (0 inutilizzato)
        public int[] TurniFermi { get; }
        public bool[] InPrigione { get; }
        public bool turno { get; set; }      // true = giocatore 1, false = giocatore 2
        public Random dado { get; }
        public int lancioDado { get; set; }
        public bool Finito { get; set; }
        public event EventHandler<string>? Messaggio;
        public event EventHandler<string>? Fine;

        public Tabellone()
        {
            this.Caselle = new List<Casella>();
            this.Posizione = new int[3];
            this.TurniFermi = new int[3];
            this.InPrigione = new bool[3];
            this.turno = true;
            this.dado = new Random();
            this.lancioDado = 0;
            this.Finito = false;

            for (int i = 1; i <= 63; i++)
            {
                string azione = "Normale";
                if (i == 5 || i == 9 || i == 18 || i == 27 || i == 36 || i == 45 || i == 54)
                {
                    azione = "Oca";
                }
                if (i == 6)
                {
                    azione = "Ponte";
                }
                if (i == 19)
                {
                    azione = "Casa";
                }
                if (i == 31)
                {
                    azione = "Prigione";
                }
                if (i == 42)
                {
                    azione = "Labirinto";
                }
                if (i == 58)
                {
                    azione = "Scheletro";
                }

                Casella c = new Casella(i, azione);
                if (azione == "Oca" || azione == "Ponte")
                {
                    c.Oca += this.GestisciOca;
                }
                else if (azione == "Casa")
                {
                    c.Casa += this.GestisciCasa;
                }
                else if (azione == "Prigione")
                {
                    c.Prigione += this.GestisciPrigione;
                }
                else if (azione == "Labirinto")
                {
                    c.Labirinto += this.GestisciLabirinto;
                }
                else if (azione == "Scheletro")
                {
                    c.Scheletro += this.GestisciScheletro;
                }
                Caselle.Add(c);
            }
        }

        public int GiocatoreCorrente()
        {
            if (turno)
            {
                return 1;
            }
            return 2;
        }

        public int Avversario()
        {
            if (turno)
            {
                return 2;
            }
            return 1;
        }

        private void Spostati(int passi)
        {
            int g = GiocatoreCorrente();
            int nuova = Posizione[g] + passi;

            if (nuova > 63)
            {
                int eccesso = nuova - 63;
                nuova = 63 - eccesso;
                Messaggio?.Invoke(this, "Il lancio supera la casella 63: il giocatore retrocede di " + eccesso + " caselle");
            }

            Posizione[g] = nuova;
            Caselle[nuova - 1].Attiva();
        }

        private void GestisciOca(object? sender, EventArgs e)
        {
            Casella? c = sender as Casella;
            if (c != null)
            {
                if (c.Azione == "Oca")
                    Messaggio?.Invoke(this, "Casella Oca (" + c.Numero + ")! Il giocatore si muove ancora di " + lancioDado + " caselle");
                else
                    Messaggio?.Invoke(this, "Casella Ponte (" + c.Numero + ")! Il giocatore ripete il movimento di " + lancioDado + " caselle");
            }
            Spostati(lancioDado);
        }

        private void GestisciCasa(object? sender, EventArgs e)
        {
            Messaggio?.Invoke(this, "Casella Casa! Il giocatore sta fermo per tre turni");
            TurniFermi[GiocatoreCorrente()] = 3;
        }

        private void GestisciPrigione(object? sender, EventArgs e)
        {
            int g = GiocatoreCorrente();
            int a = Avversario();

            if (InPrigione[a] && Posizione[a] == 31)
            {
                Messaggio?.Invoke(this, "Casella Prigione! Il giocatore " + g + " libera il giocatore " + a);
                InPrigione[a] = false;
            }
            else
            {
                Messaggio?.Invoke(this, "Casella Prigione! Il giocatore " + g + " resta in prigione finché l'altro non arriva qui");
                InPrigione[g] = true;
            }
        }

        private void GestisciLabirinto(object? sender, EventArgs e)
        {
            Messaggio?.Invoke(this, "Casella Labirinto! Il giocatore torna alla casella 39");
            Posizione[GiocatoreCorrente()] = 39;
        }

        private void GestisciScheletro(object? sender, EventArgs e)
        {
            Messaggio?.Invoke(this, "Casella Scheletro! Il giocatore torna alla casella 1");
            Posizione[GiocatoreCorrente()] = 1;
        }

        public void Lancio()
        {
            if (Finito)
            {
                return;
            }

            int g = GiocatoreCorrente();
            int a = Avversario();
            ì
            if (TurniFermi[g] > 0)
            {
                TurniFermi[g] = TurniFermi[g] - 1;
                Messaggio?.Invoke(this, "Giocatore " + g + " è fermo (turni di stop rimasti: " + TurniFermi[g] + ")");
                turno = !turno;
                return;
            }

            if (InPrigione[g])
            {
                Messaggio?.Invoke(this, "Giocatore " + g + " è in prigione e salta il turno");
                turno = !turno;
                return;
            }

            int d1 = dado.Next(1, 7);
            int d2 = dado.Next(1, 7);
            lancioDado = d1 + d2;
            int partenza = Posizione[g];

            Messaggio?.Invoke(this, "Giocatore " + g + " lancia " + d1 + " + " + d2 + " = " + lancioDado);

            Spostati(lancioDado);

            int pos = Posizione[g];
            if (pos > 0 && pos != 31 && pos != 63 && pos == Posizione[a])
            {
                Messaggio?.Invoke(this, "Giocatore " + g + " arriva sulla casella del giocatore " + a + ", che torna alla casella " + partenza);
                Posizione[a] = partenza;
            }

            Messaggio?.Invoke(this, "Giocatore " + g + " è sulla casella " + Posizione[g]);

            Se63();
            turno = !turno;
        }

        public void Se63()
        {
            if (Posizione[1] == 63)
            {
                Finito = true;
                Fine?.Invoke(this, "HA VINTO IL GIOCATORE n°1");
            }
            else if (Posizione[2] == 63)
            {
                Finito = true;
                Fine?.Invoke(this, "HA VINTO IL GIOCATORE n°2");
            }
        }
    }
}