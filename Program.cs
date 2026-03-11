namespace PitStopData;

class Program
{
    static void Main(string[] args)
    {
        List<int> TestList = new List<int>();
        TestList.InsertEnd(40);
        TestList.Print();
        TestList.InsertEnd(40);
        TestList.Print();
        TestList.InsertInit(40);
        TestList.Print();
        TestList.InsertInit(40);
        TestList.Print();
        TestList.InsertInit(40);
        TestList.Print();
        TestList.InsertPosition(800,3);
        TestList.Print();
    }
}
