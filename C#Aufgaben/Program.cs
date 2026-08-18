namespace Rechteck_class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rechteck r = new Rechteck();
            r.setLaenge(5);
            r.setBreite(3);
            Console.WriteLine("Fläche: " + r.berechneFlaeche());
        }
    }
    
    public class Rechteck
    {
        private int laenge;
        private int breite;
        private int positionX;
        private int positionY;
        private string farbe;
        private int rahmenStärke;
        private int rahmenFarben;


        // Getter and Setter for Laenge and Breite
        public int getLaenge() { return laenge; }
        public void setLaenge(int l) {laenge = l;}


        // Getter and Setter for Breite
        public int getBreite() { return breite; }
        public void setBreite(int b){breite = b;}


        // Getter and Setter for positionX
        public int getPositionX() { return positionX; }
        public void setPositionX(int x) { positionX = x; }

        // Getter and Setter for positionY





        // Method to calc Surface Area
        public double berechneFlaeche()
        {
            return laenge * breite;
        }







    }



}
