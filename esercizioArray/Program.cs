namespace esercizioArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] num = { 2, 5, 7, 8, -5 };
            int[] numRandom = new int[5];
            Random random = new Random();  //mai dentro un ciclo
            for (int i = 0; i < numRandom.Length; i++) {   //il Length = lunghezza, mi riprende in questo caso il num di celle
                numRandom[i] = random.Next(10); //numero random da 0 a 9
            }
           
        }
    }
}
