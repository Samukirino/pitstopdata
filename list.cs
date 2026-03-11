public class List <T>{
    private T [] data;
    private int n;

    public List(int Max = 10)    {
        data = new T [Max];
        n = 0;
    }

    public void Print(){
        for(int i = 0; i<n; i++)
        {
            Console.Write(data[i]+" ");
        }
        Console.WriteLine();
    }

    public bool InsertEnd(T value){
        if (n == data.Length)
            return false;
        else{
           data[n++] = value;
           return true; 
        }
            
    }

    public bool InsertInit(T value)
    {
        if(n == data.Length)
            return false;
        else
        {
            for(int i = n; i>0; i--)
            {
                data[i] = data[i-1];
            }
            data[0] = value;
            n++;
            return true;
        }
    }

    public bool InsertPosition(T value, int pos)
    {
        if(n==data.Length && pos > n && pos < 0)
            return false;
        else
        {
            for(int i = n; i>pos; i--)
            {
                data[i] = data[i-1];
            }
            data[pos] = value;
            n++;
            return true;
        }
    }
}