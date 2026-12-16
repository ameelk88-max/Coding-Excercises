namespace Abhängigkeiten
{
    public class Video_Assets : Bild_Assets
    {
        public int spielDauer; // in Sekunden

        public Video_Assets(string dateiName, string speicherOrt, float dateiGröße, string sprache, int höhe, int breite, int spielDauer) : base(dateiName, speicherOrt, dateiGröße, sprache, höhe, breite)
        {
            this.spielDauer = spielDauer;
        }

        public override float BeitragAnSeiten()
        {
            // Skalieren auf 960
            int tempFaktor = 960 / breite;
            breite = 960;
            höhe *= tempFaktor;

            if (höhe > 600) { return 1; }
            else return 0.5f;

        }

    }
}
