namespace SCA_TP4.UI;

public class Util
{
    public static int EntrarInteiro(string msg)
    {
        int num = 0;

        do
        {
            try
            {
                Console.Write(msg);
                num = int.Parse(Console.ReadLine());
                break;
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Erro: valor do id inválido");
            }
        } while (true);
        return num;
    }
}
