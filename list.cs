using System.IO.Pipelines;

public class List<T>
{
    private T[] data;
    private int n;

    public List(int Max = 10)
    {
        data = new T[Max];
        n = 0;
    }

    public void Print()
    {
        for (int i = 0; i < n; i++)
        {
            Console.Write(data[i] + " ");
        }
        Console.WriteLine();
    }

    public bool InsertEnd(T value)
    {
        if (n == data.Length)
            return false;
        else
        {
            data[n++] = value;
            return true;
        }

    }

    public bool InsertInit(T value)
    {
        if (n == data.Length)
            return false;
        else
        {
            for (int i = n; i > 0; i--)
            {
                data[i] = data[i - 1];
            }
            data[0] = value;
            n++;
            return true;
        }
    }

    public bool InsertPosition(T value, int pos)
    {
        if (n == data.Length || pos < 0 || pos > n)
            return false;
        else
        {
            for (int i = n; i > pos; i--)
            {
                data[i] = data[i - 1];
            }
            data[pos] = value;
            n++;
            return true;
        }
    }

    public T RemoveInit()
    {
        if (n == 0)
            return default;
        else
        {
            n--;
            T rest = data[0];
            for (int i = 0; i < n; i++)
            {
                data[i] = data[i + 1];
            }

            return rest;
        }
    }

    public T RemoveEnd()
    {
        if (n == 0) return default;
        return data[--n];
    }

    public T RemovePosition(int pos)
    {
        if (n == 0 || pos >= n || pos < 0)
            return default;
        else
        {
            T result = data[pos];
            n--;

            for (int i = pos; i < n; i++)
            {
                data[i] = data[i + 1];
            }
            return result;
        }
    }

    public T Get(int pos)
    {
        if (n == 0 || pos >= n || pos < 0)
            return default;
        else
        {
            return data[pos];
        }
    }

    public void Clear()
    {
        n = 0;
    }

    public bool Contains(T value)
    {
        for (int i = 0; i < n; i++)
        {
            if (data[i].Equals(value))
                return true;
        }
        return false;
    }

    public int IndexOf(T value)
    {
        for (int i = 0; i < n; i++)
        {
            if (data[i].Equals(value))
            {
                return i;
            }
        }
        return -1;
    }
    public T Set(int pos, T newValue)
    {
        if (n == 0 || pos >= n || pos < 0)
            return default;
        else
        {
            data[pos] = newValue;
            return newValue;
        }
    }
}