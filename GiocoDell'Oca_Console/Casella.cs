using System;
using System.Collections.Generic;
using System.Text;

namespace GiocoDell_Oca_Console
{
    public class Casella
    {
        public int Numero { get; }
        public string Azione { get; }
        public event EventHandler? Oca;
        public event EventHandler? Casa;
        public event EventHandler? Prigione;
        public event EventHandler? Labirinto;
        public event EventHandler? Scheletro;

        public Casella(int num, string azione)
        {
            this.Numero = num;
            this.Azione = azione;
        }

        public void Attiva()
        {
            if (this.Azione == "Oca" || this.Azione == "Ponte")
            {
                Oca?.Invoke(this, EventArgs.Empty);
            }
            else if (this.Azione == "Casa")
            {
                Casa?.Invoke(this, EventArgs.Empty);
            }
            else if (this.Azione == "Prigione")
            {
                Prigione?.Invoke(this, EventArgs.Empty);
            }
            else if (this.Azione == "Labirinto")
            {
                Labirinto?.Invoke(this, EventArgs.Empty);
            }
            else if (this.Azione == "Scheletro")
            {
                Scheletro?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}