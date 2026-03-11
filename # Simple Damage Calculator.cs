int hp = 100;

Console.WriteLine("Player HP: " + hp);

Console.WriteLine("Enter damage");
int damage = int .Parse(Console.ReadLine());

hp = hp - damage;

Console.WriteLine("HP left: " + hp);