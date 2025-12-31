int cnt = 0;
while (true)
{
    string input = Console.ReadLine()!;
    if(input != "end") cnt++;
    if(input == "end") break;
}
System.Console.WriteLine(cnt);