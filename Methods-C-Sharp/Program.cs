// See https://aka.ms/new-console-template for more information
Console.WriteLine("-----------------------------------------");
Console.WriteLine("-----------------Methods-----------------");

Sum(90, 60); //argument are the dynamic value passed as variable
Sum(secondNumber: 12F, firstNumber: 15);
Sum(234,567);
Sum(9450,767);

Sum(45);

Sub(12, 45);
Sub(secondNumber: 45,firstNumber: 12);

var mulResult = Mul(23, 3);
Console.WriteLine($"The mul method has returned: {mulResult}");
Console.WriteLine($"Show the result of Mul method directly: {Mul(20, 10)}");
Console.WriteLine($"Show the result of Division method directly: {Division(20, 10)}");
// Console.WriteLine($"Show the result of Sum method directly: {Sum(20, 10)}"); //error

// camelCase
// PascalCase
void Sum(int firstNumber, float secondNumber = 0) //parameter are passed as variable
{
  Console.WriteLine($"The sum of {firstNumber} and {secondNumber} is: {firstNumber + secondNumber}");
}

void Sub(int firstNumber, int secondNumber )
{
  Console.WriteLine($"The subtraction of {firstNumber} from {secondNumber} is: {firstNumber - secondNumber}");
}

int Mul(int firstNumber, int secondNumber)
{
  var result = firstNumber * secondNumber;
  return result;
}

double Division(int firstNumber, int secondNumber) => (double)firstNumber / secondNumber;