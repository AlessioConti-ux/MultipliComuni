namespace MultipliComuni
{
    internal class Program
    {

        static bool multiplo(int n, int n1, int n2) {


            if (n % n1 == 0 && n % n2 == 0)
            {

                return true;

            }
            else {

                return false;
            
            }


        }


        static int somma ( int i1, int i2, int n1, int n2) {

            int s = 0;

            for (int i = i1; i <= i2; i++) {

                if ( multiplo( i, n1, n2 ) == true ) {

                    s = s + i;

                }

            }

            return s;
        }

        static void Main(string[] args) {

            Console.WriteLine("Dimmi il numero minore dell intervallo");
            int i1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Dimmi il numero maggiore dell intervallo");
            int i2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Dimmi un numero");
            int n1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Dimmi un altro numero");
            int n2 = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine( "La somma dei multipli comuni e: " + somma( i1,i2, n1, n2 ));
        }
    }
}
