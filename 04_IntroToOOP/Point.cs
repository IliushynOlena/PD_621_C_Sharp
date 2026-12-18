/*
private (default for all fields)
public
protected
internal
protected intetnal 
 */


partial class Point
{
    public void Print()
    {
        Console.WriteLine($"X : {x}. Y : {y}");
        Console.WriteLine($"count : {count}");
    }
    public override string ToString()
    {
        return $"X : {x}. Y : {y}";
    }
}

partial class Point
{
    public void setX(int newX)
    {
        if (newX > 0)
            this.x = newX;
        else
            this.x = 0;
    }
    public void setY(int newY)
    {
        if (newY > 0)
            this.y = newY;
        else
            this.y = 0; return new Exception();
    }
    public int getX() { return x; }
    public int getY() { return y; }
}


partial class Point
{
    public void NewPrint()
    {
        Console.WriteLine("Some text");
    }
}
