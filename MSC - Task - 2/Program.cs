//Small script
Console.WriteLine(" //Small script \n"); 

string name = " Mohamed ";
int age = 23;
bool is_student = true;
string my_favorite_hobby = " play football ";

Console.WriteLine(" Hi , may name is " + name + ". I am " + age + " years old and it's " + is_student + " I am student " + ". My favorite hobby is a " + my_favorite_hobby +"\n");

Console.WriteLine(" --------------------------" +
                   "-------------------------- \n");

// Digital door lock
Console.WriteLine("\n //Digital door lock ");

Console.WriteLine("\n Enter your Age ");

var user_age = int.Parse(Console.ReadLine());
int required_age = 18;

bool result = user_age >= required_age;

Console.WriteLine(result);