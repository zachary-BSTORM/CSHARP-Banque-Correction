

using SExceptionDemo;

bool ContinueLoop = true;
int? value = null;


while(ContinueLoop)
{
    value = Tools.Getnumber();

    if(value != null)
    {
        Console.WriteLine("La valeur est : " + value);
        ContinueLoop = false;
    }
}