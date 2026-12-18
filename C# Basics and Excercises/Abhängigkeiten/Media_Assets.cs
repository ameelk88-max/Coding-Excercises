namespace Abhängigkeiten
{
    public class Media_Assets
    {
        private string dateiName;
        private string speicherOrt;
        private float dateiGröße;
        private string sprache;


        public Media_Assets(string dateiName, string speicherOrt, float dateiGröße, string sprache)
        {
            this.dateiName = dateiName;
            this.speicherOrt = speicherOrt;
            this.dateiGröße = dateiGröße;
            this.sprache = sprache;
        }

        public virtual float BeitragAnSeiten() // wird Bei Ebook Methode verwendet um die Summe der Anzahl der Seiten zu berechnen
        {
            return 0;
        }
    }
}
