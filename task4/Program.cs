using task4;

Counter counter = new Counter();
counter.Increase();
counter.Increase();
counter.Increase();
counter.Decrease();
counter.Increase(10);
counter.Decrease(5);
System.Console.WriteLine(counter.Value);