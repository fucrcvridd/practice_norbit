using System;
using System.Collections;
using System.Collections.Generic;
class SmartStack<T> : IEnumerable<T>
{
    private const int EmkostPoUmolchaniyu = 4;
    private T[] _massiv;
    private int _kolvo;
    public int Count => _kolvo;
    public int Capacity => _massiv.Length;

    public SmartStack()
    {
        _massiv = new T[EmkostPoUmolchaniyu];
    }
    public SmartStack(int nachalnayaEmkost)
    {
        if (nachalnayaEmkost < 0)
            throw new ArgumentOutOfRangeException(nameof(nachalnayaEmkost), "Emkost ne mozhet byt otricatelnoi");

        _massiv = new T[nachalnayaEmkost];
    }
    public SmartStack(IEnumerable<T> kollekciya)
    {
        if (kollekciya == null)
            throw new ArgumentNullException(nameof(kollekciya));

        if (kollekciya is ICollection<T> spisok)
        {
            _massiv = new T[spisok.Count];
        }
        else
        {
            _massiv = new T[EmkostPoUmolchaniyu];
        }

        PushRange(kollekciya);
    }
    public void Push(T element)
    {
        ProveritEmkost(_kolvo + 1);
        _massiv[_kolvo++] = element;
    }
    public void PushRange(IEnumerable<T> kollekciya)
    {
        if (kollekciya == null)
            throw new ArgumentNullException(nameof(kollekciya));

        T[] bufer;
        int chisloElementov;

        if (kollekciya is ICollection<T> spisok)
        {
            chisloElementov = spisok.Count;
            bufer = new T[chisloElementov];
            spisok.CopyTo(bufer, 0);
        }
        else
        {
            bufer = new T[EmkostPoUmolchaniyu];
            chisloElementov = 0;

            foreach (var shtuka in kollekciya)
            {
                if (chisloElementov == bufer.Length)
                {
                    int novayaDlina = bufer.Length == 0 ? EmkostPoUmolchaniyu : bufer.Length * 2;
                    var novyyBufer = new T[novayaDlina];
                    Array.Copy(bufer, novyyBufer, chisloElementov);
                    bufer = novyyBufer;
                }
                bufer[chisloElementov++] = shtuka;
            }
        }

        ProveritEmkost(_kolvo + chisloElementov);

        for (int i = 0; i < chisloElementov; i++)
        {
            _massiv[_kolvo++] = bufer[i];
        }
    }
    public T Pop()
    {
        if (_kolvo == 0)
            throw new InvalidOperationException("Stek pust");

        T snjatyy = _massiv[--_kolvo];
        _massiv[_kolvo] = default!;
        return snjatyy;
    }
    public T Peek()
    {
        if (_kolvo == 0)
            throw new InvalidOperationException("Stek pust");

        return _massiv[_kolvo - 1];
    }
    public bool Contains(T iskomyy)
    {
        var sravnivatel = EqualityComparer<T>.Default;
        for (int i = 0; i < _kolvo; i++)
        {
            if (sravnivatel.Equals(_massiv[i], iskomyy))
                return true;
        }
        return false;
    }
    public T this[int glubina]
    {
        get
        {
            if (glubina < 0 || glubina >= _kolvo)
                throw new ArgumentOutOfRangeException(nameof(glubina));


            return _massiv[_kolvo - 1 - glubina];
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = _kolvo - 1; i >= 0; i--)
        {
            yield return _massiv[i];
        }
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private void ProveritEmkost(int nuzhno)
    {
        if (_massiv.Length >= nuzhno)
            return;

        int novayaEmkost = _massiv.Length == 0 ? EmkostPoUmolchaniyu : _massiv.Length * 2;
        if (novayaEmkost < nuzhno)
            novayaEmkost = nuzhno;

        var novyyMassiv = new T[novayaEmkost];
        Array.Copy(_massiv, novyyMassiv, _kolvo);
        _massiv = novyyMassiv;
    }
}
class Program
{
    static void Main()
    {
        var stek = new SmartStack<string>();
        stek.Push("r");
        stek.Push("d");
        stek.Push("t");

        Console.WriteLine($"Kolvo: {stek.Count}, Emkost: {stek.Capacity}");
        Console.WriteLine($"Vershina: {stek.Peek()}");
        Console.WriteLine($"samiyv vverch 0: {stek[0]}, samiyv vverch 2: {stek[2]}");
        Console.WriteLine($"Est 'dva': {stek.Contains("d")}");

        stek.PushRange(new[] { "c", "p" });
        Console.WriteLine("Posle PushRange (ot vershiny k osnovaniyu):");
        foreach (var znachenie in stek)
        {
            Console.WriteLine($"  {znachenie}");
        }

        Console.WriteLine($"Snjali (Pop): {stek.Pop()}");
        Console.WriteLine($"Posle Pop -> Kolvo: {stek.Count}, Emkost: {stek.Capacity}");
    }
}
