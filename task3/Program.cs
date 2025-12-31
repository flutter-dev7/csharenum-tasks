using task3;

Gauge gauge = new Gauge();
gauge.Enhance();
gauge.Enhance();
gauge.Enhance();
gauge.Enhance();
gauge.Enhance();
gauge.Enhance();
gauge.Decrase();
bool isFull = gauge.Full();
System.Console.WriteLine("IsFull: " + isFull);
System.Console.WriteLine(gauge.Value);