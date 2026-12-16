namespace Abhängigkeiten
{
    public class Bild_Assets : Media_Assets
    {
        protected int breite;
        protected int höhe;

        public Bild_Assets(string dateiName, string speicherOrt, float dateiGröße, string sprache, int höhe, int breite) : base(dateiName, speicherOrt, dateiGröße, sprache)
        {
            this.breite = breite;
            this.höhe = höhe;
        }
        public override float BeitragAnSeiten()
        {
            // Skalieren auf 960
            int tempFaktor = breite / 960;
            breite = 960;
            höhe *= tempFaktor;

            if (höhe > 600) { return 1; }
            else return 0.5f;
        }
    }
}
