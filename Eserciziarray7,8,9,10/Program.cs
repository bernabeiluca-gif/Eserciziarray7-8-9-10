namespace Eserciziarray7_8_9_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // es7
            int[] vettore1 = { 1, 3, 5, 8, 10, 6, 9 };
            int a, b, contatore1 = 0;
            Console.WriteLine("Dimmi il primo estremo");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Dimmi il secondo estremo");
            b= Convert.ToInt32(Console.ReadLine());
            for(int i = 0; i < vettore1.Length; i++)
            {
                if(vettore1[i] >= a && vettore1[i] <= b)
                {
                    contatore1++; 
                }
            }
            Console.WriteLine("I numeri che sono compresi tra i due estremi sono " + contatore1);
            Console.WriteLine();
            // es8
            int[] vettore2 = { 1, 3, 4, 6, 8, 10, 15 };
            int contatore2 = 0;
            Console.WriteLine("Dimmi il primo estremo");
            a= Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Dimmi il secondo estremo");
            b= Convert.ToInt32(Console.ReadLine());
            for(int i = 0;i < vettore1.Length;i++)
            {
                if (vettore2[i] <= a || vettore2[i]>=b)
                {
                    contatore2++; 
                }
            }
            Console.WriteLine("I numeri non compresi tra i due estremi sono " + contatore2);
            Console.WriteLine();
            // es9
            int[] vettore3 = { 2, 3, 6, 8, 7, 9 };
            int c, d, contatore3 = 0;
            Console.WriteLine("Dimmi il primo estremo del primo intervallo");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Dimmi il secondo estremo del primo intervallo");
            b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Dimmi il primo estremo del secondo intervallo");
            c = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Dimmi il secondo numero del secondo intervallo");
            d = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < vettore3.Length;i++)
            {
                if (vettore3[i]>=a && vettore3[i]<=b || vettore3[i]>=c && vettore3[i]<=d)
                {
                    contatore3++; 
                }
            }
            Console.WriteLine("I numeri compresi tra a e b oppure tra c e d sono " + contatore3);
            Console.WriteLine();
            // es10
            int[] vettore4 = { 3, 4, 6, 8, 10, 9 };
            int contatore4 = 0;
            Console.WriteLine("Dimmi il primo estremo del primo intervallo");
            a= Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Dimmi il secondo estremo del primo intervallo");
            b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Dimmi il primo estremo del secondo intervallo");
            c= Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Dimmi il secondo estremo del secondo intervallo");
            d = Convert.ToInt32(Console.ReadLine());
            for(int i = 0;i < vettore4.Length;i++)
            {
                if(vettore4[i]>=a && vettore4[i]<=b || vettore4[i]>=c && vettore4[i]<=d)
                {
                }
                else
                {
                    contatore4++;
                }
            }
            Console.WriteLine("I numeri non compresi tra a e b oppure tra c e d sono " + contatore4);

        }
    }
}
