namespace Abhängigkeiten
{
    public class Text_Assets : Media_Assets
    {
        private int zeichenAnzahl;

        public Text_Assets(string dateiName, string speicherOrt, float dateiGröße, string sprache, int zeichenAnzahl) : base(dateiName, speicherOrt, dateiGröße, sprache)
        {
            this.zeichenAnzahl = zeichenAnzahl;
        }

        public override float BeitragAnSeiten()
        {
            float seiten = zeichenAnzahl / 2000;
            return seiten;
        }


    }
}
