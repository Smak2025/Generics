var a1 = new A<int>([2, 5, 7]);
var a2 = new A<double>([2.5, 4.11, 3.55]);
var a3 = new A<int>([8, 7, 12]);
var a4 = new A<A<int>>([a1, a3]);

var ab1 = new ABad([2, 3, "5.78"]);
var ab2 = new ABad([2.5, 4.35, 4.77]);
var ab3 = new ABad([7, 8, 2]);
var ab4 = new ABad([ab1, ab2, ab3]);

Console.WriteLine(a1);
Console.WriteLine(a2);
Console.WriteLine(a3);
Console.WriteLine(a4);

Console.WriteLine(ab1);
Console.WriteLine(ab2);
Console.WriteLine(ab3);
Console.WriteLine(ab4);

var sum = 0;
for (int i = 0; i < 3; i++)
{
    sum += a1[i];
}

var sum2 = 0;
for (int i = 0; i < 3; i++)
{
    sum2 += (int)ab1[i];
}

class A<T>
    where T : struct, IComparable
{
    T []arr;

    public A(T [] mas)
    {
        arr = (T[]) mas.Clone();
    }

    public T this[int i] => arr[i];

    public override string ToString()
    {
        return "[" + string.Join ("; ", arr) + "]";
    }
}

class ABad
{
    object[] arr;

    public ABad(object[] mas)
    {
        arr = (object[])mas.Clone();
    }

    public object this[int i] => arr[i];

    public override string ToString()
    {
        return "[" + string.Join("; ", arr) + "]";
    }
}