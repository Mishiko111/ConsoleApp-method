//methods
//void


using System.Timers;

void MyVoid()
{
    Console.WriteLine("gamarjoba!");
    Console.WriteLine("es chemi pirveli metodia!");

}

//MyVoid();

void calculator(decimal numA, decimal numB, string nishani)
{
    if (nishani == "+")
    {
        Console.WriteLine(numA + numB);
    }
    else if (nishani == "-")
    {
        Console.WriteLine(numA - numB);
    }
    else if (nishani == "*")
    {
        Console.WriteLine(numA * numB);
    }
    else if (nishani == "/")
    {
        Console.WriteLine(numA / numB);
    }


    else if (nishani == "%")
    {
        Console.WriteLine(numA % numB);
    }
    else
    {
        Console.WriteLine("arworad sheiyvanet!");
    }
}

void calculatorInput()
{
    Console.WriteLine("sheiyvanet pirveli ricxvi:");
    decimal num1 = decimal.Parse(Console.ReadLine());
    Console.WriteLine("sheiyvanet meore ricxvi:");
    decimal num2 = decimal.Parse(Console.ReadLine());
    Console.WriteLine("sheiyvanet nishani:");
    string nishani = Console.ReadLine();
    calculator(num1, num2, nishani);
    
}

//calculatorInput();

void ConcertInput()
{
    Console.WriteLine("sheiyvanet sruli saxeli:");
    string fullName = Console.ReadLine();
    Console.WriteLine("sheiyvanet dabadebis tarigi:(");
    DateTime dabadebistarigi = DateTime.Parse(Console.ReadLine());
    int age = CalculateAge(dabadebistarigi);
    
    Console.WriteLine("ufrosat xart tu ara? type y if yes");
    string choice = Console.ReadLine();
    bool isWithAdult = ChoiceValidator(choice);
    
    bool canEnter = CanEnterConcert(age, isWithAdult); 
    Console.WriteLine(isWithAdult);

}
bool ChoiceValidator (string choice)
{
    if (choice == "y")
    {
        return true;
    }
   
    {
        return false;
    }


 
}

int CalculateAge(DateTime birthDate)
{
    DateTime today = DateTime.UtcNow;
    int age = today.Year - birthDate.Year;
    if (today < birthDate.AddYears(-age))
    {
        age--;
    }
    return age;

}
CalculateAge(DateTime.UtcNow);
bool CanEnterConcert(int age, bool isWithAdult)
{
    if (age >= 18 && age <= 116)

    {
        return true;
    }

    else if (age >= 16 && age < 18 && isWithAdult)
    {
        return true;
    }


    else if (age <= 0 || age <= 116)
    {
        Console.WriteLine("arworad sheiyvanet!");
        return false;
    }
    else
    {
        return false;
    }

}


ChoiceValidator("y");
ConcertInput();
 