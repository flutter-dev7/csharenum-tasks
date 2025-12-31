using System;

namespace task4;

public class Counter
{
    public int Value { get; set; }
    public Counter()
    {
        Value = 0;
    }
    public Counter(int startValue)
    {
        Value = startValue;
    }
    public void Increase()
    {
        Value++;
    }
    public void Decrease()
    {
        Value--;
    }
    public void Increase(int increaseBy)
    {
        Value += increaseBy;
    }
    public void Decrease(int decreaseBy)
    {
        if (Value > decreaseBy)
        {
            Value -= decreaseBy;
        }
    }

}
