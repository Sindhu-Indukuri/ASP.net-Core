using System;

public class Demo
{
	private int x = 10;
	public void Method()
	{
		Console.WriteLine($"value of x is {x}");
	}

}
public class BaseClass
{
    protected void ShowMessage()
    {
        Console.WriteLine("Hello from BaseClass");
    }
}

public class DerivedClass : BaseClass
{
    public void AccessMethod()
    {
        ShowMessage(); // Accessible
    }
}
public class AccessDemo
{
    public int publicVar = 10;
    private int privateVar = 20;
    protected int protectedVar = 30;

    public void ShowValues()
    {
        Console.WriteLine($"Public: {publicVar}");
        Console.WriteLine($"Private: {privateVar}");
        Console.WriteLine($"Protected: {protectedVar}");
    }
}

public class Child : AccessDemo
{
    public void ShowProtected()
    {
        Console.WriteLine($"Protected from child: {protectedVar}");
    }
}

public class Access_Modifier_Tasks
{
	public static void Main(string [] args )
	{
		Demo d=new Demo();
		d.Method();
		//Console.WriteLine(d.x); inaccessible

		DerivedClass dc=new DerivedClass();
		dc.AccessMethod();

        AccessDemo obj = new AccessDemo();

        obj.ShowValues();
        Console.WriteLine(obj.publicVar); // Accessible

         //Console.WriteLine(obj.privateVar); ERROR
         //Console.WriteLine(obj.protectedVar); ERROR

        Child child = new Child();
        child.ShowProtected(); // ✔ Accessible via child


    }
}