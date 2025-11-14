using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace MemoryAnalysis
{
    public class CustomClass
    {
        public string Field1 { get; set; }
        public int Field2 { get; set; }
        public object Field3 { get; set; }

       
        public CustomClass()
        {
            Field1 = "DefaultString";
            Field2 = 0;
            Field3 = new object();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            List<CustomClass> objects = new List<CustomClass>();

           
            Stopwatch stopwatch = new Stopwatch();

           
            long initialMemory = GC.GetTotalMemory(false);
            Console.WriteLine($"Initial managed memory: {initialMemory} bytes");

            
            stopwatch.Start();

          
            for (int i = 0; i < 100000; i++)
            {
                var obj = new CustomClass
                {
                    Field1 = "UpdatedString",
                    Field2 = i,
                    Field3 = null
                };
                objects.Add(obj);

         
                if (i % 1000 == 0)
                {
                    objects.RemoveAt(0);
                }
            }

        
            stopwatch.Stop();

       
            long memoryAfterWork = GC.GetTotalMemory(false);
            Console.WriteLine($"Managed memory after work: {memoryAfterWork} bytes");

      
            GC.Collect();
            GC.WaitForPendingFinalizers();

    
            long memoryAfterGC = GC.GetTotalMemory(false);
            Console.WriteLine($"Managed memory after GC: {memoryAfterGC} bytes");

       
            Console.WriteLine($"Time elapsed: {stopwatch.ElapsedMilliseconds} ms");

       
            Console.WriteLine($"Generation 0 collections: {GC.CollectionCount(0)}");
            Console.WriteLine($"Generation 1 collections: {GC.CollectionCount(1)}");
            Console.WriteLine($"Generation 2 collections: {GC.CollectionCount(2)}");
        }
    }
}
