
namespace Funcion1
{
    internal class Program
    {
        //pedir el nombre de una persona y saludarlo
        static String Saludar(String nombre)
        {
            return $"Hola {nombre} mucho gusto";

        }
        static String Evaluar_edad(int edad)
        {
            if (edad >= 0 & edad <= 13)
            {

                return "Eres un niño";

            }
            if (edad >= 14 & edad <= 19)
            {

                return "Eres un adolescente";

            }
            if (edad >= 20 & edad <= 100)
            {

                return "Eres un adulto";

            }
            else
            {
                return "edad invalida";
            }

        }

        static void Main(string[] args)
        {
            string nombre;
            int edad;
            Console.WriteLine("Dime tu nombre: ");
            nombre = Console.ReadLine();
            Console.WriteLine("Dime tu edad");
            edad = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(Saludar(nombre));
            Console.WriteLine(Evaluar_edad(edad));


        }
    }
}