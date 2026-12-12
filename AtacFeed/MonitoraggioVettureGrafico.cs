using System;

namespace AtacFeed
{
    public class MonitoraggioVettureGrafico
    {
        public DateTime DateTime { get; set; }
        public int Aggregate { get; set; }
        public int AggregateGestorePrincipale { get; set; }
        public int AggregateAltriGestori { get; set; }
        public int GestorePrincipale { get; set; }
        public int AltriGestori { get; set; }
        public int Rilevate { get; set; }
        public int Aggiunte { get; set; }
        public int Tolte { get; set; }
    }
}
