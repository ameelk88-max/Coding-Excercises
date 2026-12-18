namespace Abhängigkeiten
{
    public class Audio_Assets : Media_Assets
    {
        public int spielDauer;
        public Audio_Assets(string dateiName, string speicherOrt, float dateiGröße, string sprache, int spielDauer) : base(dateiName, speicherOrt, dateiGröße, sprache)
        {
            this.spielDauer = spielDauer;
        }

    }
}
