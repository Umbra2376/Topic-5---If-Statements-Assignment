double earth, mars, venus, jupiter, saturn, neptune, uranus;
int planet;
Console.WriteLine("Hey what's you're weight on earth?");
earth = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Now would you mind telling me what planet you're fighting on?");
Console.WriteLine("Mars: 1    Venus: 2    Jupiter: 3");
Console.WriteLine("Saturn: 4  Neptune: 5  Uranus: 6");
planet = Convert.ToInt32(Console.ReadLine());
mars = earth * 0.39;
venus = earth * 0.78;
jupiter = earth * 2.65;
saturn = earth * 1.17;
neptune = earth * 1.23;
uranus = earth * 1.05;
Math.Round(mars, 2);
Math.Round(venus, 2);
Math.Round(jupiter, 2);
Math.Round(saturn, 2);
Math.Round(neptune, 2);
Math.Round(uranus, 2);
if (planet == 1)
{
    Console.WriteLine("Your weight on mars is going to be " + mars + ".");
}
if (planet == 2)
{
    Console.WriteLine("Your weight on venus is going to be " + (earth * 0.78) + ".");
}
if (planet == 3)
{
    Console.WriteLine("Your weight on jupiter is going to be " + (earth * 2.65) + ".");
}
if (planet == 4)
{
    Console.WriteLine("Your weight on saturn is going to be " + (earth * 1.17) + ".");
}
if (planet == 5)
{
    Console.WriteLine("Your weight on neptune is going to be " + (earth * 1.23) + ".");
}
if (planet == 6)
{
    Console.WriteLine("Your weight on uranus is going to be " + (earth * 1.05) + ".");
}
else
{
    Console.WriteLine("That's not a valid number, please be reasonable and enter 1-6");
} 

string operation, squareRoot;
double num1, num2, answer;
Console.WriteLine("Hey I made a calculator for you, please first give me what operation you want to use, you can use sqare root or sqare as well");
Console.WriteLine("Please put in '+', '-', '*', or '/'.");
operation = Console.ReadLine();
Console.WriteLine("Now please put in a number (can be a decimal)");
num1 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Now please put in a second number (can be a decimal)");
num2 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("I can aslo square root the number, do you want me to? Say 'yes' if you do.");
squareRoot = Console.ReadLine();
if (operation == "+")
{
    answer = num1 + num2;
    Console.WriteLine("The answer to the problem is " + answer);
}
if (operation == "+" && squareRoot == "yes")
{
    answer = Math.Sqrt(num1 + num2);
    if (answer > 0)
    {
        Console.WriteLine("Sorry I can't do the square root of a negative number.");
    }
    else
        Console.WriteLine("The answer is " + answer);
}
if (operation == "-")
{
    answer = num1 - num2;
    Console.WriteLine("The answer to the problem is " + answer);
}
if (operation == "-" && squareRoot == "yes")
{
    answer = Math.Sqrt(num1 - num2);
    if (answer > 0)
    {
        Console.WriteLine("Sorry I can't do the square root of a negative number.");
    }
    else
        Console.WriteLine("The answer is " + answer);
}
if (operation == "*")
{
    answer = num1 * num2;
    Console.WriteLine("The answer to the problem is " + answer);
}
if (operation == "*" && squareRoot == "yes")
{
    answer = Math.Sqrt(num1 * num2);
    if (answer > 0)
    {
        Console.WriteLine("Sorry I can't do the square root of a negative number.");
    }
    else
        Console.WriteLine("The answer is " + answer);
}
if (operation == "/")
{
    answer = num1 / num2;
    Console.WriteLine("The answer to the problem is " + answer);
}
if (operation == "/" && squareRoot == "yes")
{
    answer = Math.Sqrt(num1 / num2);
    if (answer > 0)
    {
        Console.WriteLine("Sorry I can't do the square root of a negative number.");
    }
    else
        Console.WriteLine("The answer is " + answer);
}

string name, q1, q2, q3, q4;
int score, percent;
score = 0;
Console.WriteLine("Hey welcome to the One Piece quiz!");
Console.WriteLine("First lets get your name!");
name = Console.ReadLine();
Console.WriteLine("Alright nice to meet you " + name + "!");
Console.WriteLine("The first question is, what year did the first One Piece chapter come out?");
Console.WriteLine("Options: A) 1999 B) 1989 C) 1997 D) 1993");
q1 = Console.ReadLine();
if (q1 == "C" || q1 == "c")
{
    Console.WriteLine("Great job that's the right answer!");
    score += 1;
}
else
{
    Console.WriteLine("Sorry " + name + " the answer was actually C.");
}
Console.WriteLine("Now question 2! Who's the main character of One Piece?");
Console.WriteLine("Options: A) Luffy B) Zoro C) Sukuna D) Brook");
q2 = Console.ReadLine();
if (q2 == "A" || q2 == "a")
{
    Console.WriteLine("Great job " + name + " that's right!!!");
    score += 1;
}
else
{
    Console.WriteLine("Sorry that one isn't right, it's A.");
}
Console.WriteLine("Time for question 3, What chapter was Luffy's famous gear 5 transformation?");
Console.WriteLine("Options: A) 1123 B) 1044 C) 902 D) 986");
q3 = Console.ReadLine();
if (q3 == "B" || q3 == "b")
{
    Console.WriteLine("Wow that's correct! You're pretty good " + name + "!");
    score += 1;
}
else
{
    Console.WriteLine("Sorry that's wrong " + name + " it was B, better luck next time...");
}
Console.WriteLine("Final question, who is the main villain in the Alabasta arc???");
Console.WriteLine("Options: A) Crocodile B) Zoro C) Kaido D) Big Mom");
q4 = Console.ReadLine();
if (q4 == "A" || q4 == "a")
{
    Console.WriteLine("Wow that was a hard one, but you still got it! Great job!");
    score += 1;
}
else
{
    Console.WriteLine("Damn it's wrong, sorry " + name + " the answer was A. You're stuck with whatever score you got.");
}
percent = (score / 4) * 100;
Console.WriteLine("Well great job, you got " + score + " right, which gives you a " + percent + " percentage");