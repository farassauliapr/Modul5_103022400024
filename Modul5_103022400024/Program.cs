// See https://aka.ms/new-console-template for more information
using System;
namespace Modul5_103022400024
{

    class SimpleDataBase<T>
    {
        private List<T> StoredData;
        private List<DateTime> inputDates;

        public SimpleDataBase()
        {
            StoredData = new List<T>();
            inputDates = new List<DateTime>();
        }
        public void AddNewData(T data)
        {
            StoredData.Add(data);
            inputDates.Add(DateTime.Now);
        }

    public void printData()
        {
            for (int i = 0; i < StoredData.Count; i++)
            {
                Console.WriteLine($"Data: {StoredData[i]}, Input Date: {inputDates[i]}");
            }
        }



    }
    class Program
    {
        static void Main(string[] args)
        {
            SimpleDataBase<int> Database = new SimpleDataBase<int>();
            Database.AddNewData(10);
            Database.AddNewData(30);    
            Database.AddNewData(22);    
            Database.printData();   

        }
    }
}