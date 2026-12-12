using GTFS.Entities.Enumerations;
using System.Collections.Generic;

namespace AtacFeed
{
    public class Statistiche
    {
        public int RilevatoBusGestorePrincipale { get; set; }
        public int RilevatoTramGestorePrincipale { get; set; }
        public int RilevatoFilobusGestorePrincipale { get; set; }
        public int RilevatoMinibusElettrici { get; set; }
        public int RilevatoFurgoncini { get; set; }
        public int RilevatoFerro { get; set; }
        public int RilevatoAltroGestorePrincipale { get; set; }
        public int RilevatoBusAltroGestore { get; set; }
        public int RilevatoPullmanAltroGestore { get; set; }
        public int RilevatoAltroAltroGestore { get; set; }
        public List<ServizioRaggruppato> ServizioRaggruppato { get; set; }
    }
    public class ServizioRaggruppato
    {
        public string Agenzia { get; set; }

        public string Servizio { get; set; }

        public RouteTypeExtended Tipo { get; set; }

        public int Num { get; set; }

    }
}