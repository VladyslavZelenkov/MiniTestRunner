using System;
using System.Linq;
using System.Reflection;
using MiniTest;

namespace MiniTestRunner
{
    public static class TestDiscoverer
    {
        //public static void DiscoverTests(string testAssemblyPath)
        //{
        //    var assembly = Assembly.LoadFrom(testAssemblyPath);

            
        //    var testClasses = assembly.GetTypes()
        //        .Where(type => type.GetCustomAttribute<TestClass>() != null)
        //        .ToList();

        //    if (testClasses.Count() == 0)
        //    {
        //        Console.WriteLine("No test classes found.");
        //        return;
        //    }

        //    Console.WriteLine("Discovered Test Classes:");
        //    foreach (var testClass in testClasses)
        //    {
        //        Console.WriteLine($"- {testClass.Name}");

        //        var testMethods = testClass.GetMethods()
        //            .Where(m => m.GetCustomAttribute<TestMethod>() != null)
        //            .ToList();

        //        if (testMethods.Count() == 0)
        //        {
        //            Console.WriteLine($"No test methods found in {testClass.Name}.");
        //            continue;
        //        }

        //        Console.WriteLine($"  Test Methods in {testClass.Name}:");
        //        foreach (var method in testMethods)
        //        {
        //            Console.WriteLine($"  - {method.Name}");
        //        }
        //    }
        //}

        public static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Usage: TestRunner <path-to-dll>");
                return;
            }

            string testAssemblyPath = args[0];

            if (!File.Exists(testAssemblyPath))
            {
                Console.WriteLine($"Error: File not found at path '{testAssemblyPath}'.");
                return;
            }

            try
            {
                Program.RunTests(testAssemblyPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: Unable to load or run tests. Details: {ex.Message}");
            }
        }



    }
}
