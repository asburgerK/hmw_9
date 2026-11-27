using System;
public abstract class Figure
{
    protected int[] x;
    public string color;
     public bool isVisible;

    public abstract void changeVisible(bool isVisible);


    public abstract void HorizontalMove( int step);

    public abstract void VerticalMove(int step);
    public abstract void Print();
   
}

public class Point : Figure
{
    
    public Point(int x, int y)
    {
        this.x = new int[2] { x, y };
    }
    

    public override void changeVisible(bool Visible)
    {
        isVisible = Visible;
    }
    public override void HorizontalMove(int step)
    {
        x[0] += step;
    }
    public override void VerticalMove(int step)
    {
        x[1] += step;
    }
    public override void Print()
    {
        Console.WriteLine($"Color: {color}, Visible: {isVisible}");
        Console.WriteLine($"Coordinates: ({x[0]}, {x[1]})");
    }
   

   
}

public class  Circle : Point
{
    private int radius;
    public Circle(int x, int y, int radius) : base(x, y)
    {
        this.radius = radius;
    }   
    double Area()
    {
        return Math.PI * radius * radius;
    }
    public override void Print()
    {
        base.Print();
        Console.WriteLine($"Radius: {radius}");
    }
}

public class  Rectangle : Point
{
    public int width;
    public int height;
    public Rectangle(int x, int y, int width, int height) : base(x, y)
    {
        this.width = width;
        this.height = height;
    }
    public override void Print()
    {
        base.Print();
        Console.WriteLine($"Width: {width}, Height: {height}");
    }
    public double Area()
    {
        return width * height;
    }
}