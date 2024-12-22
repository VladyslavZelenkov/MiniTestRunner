using System;
using System.Linq;
using System.Reflection;

namespace MiniTest
{
    public class AssertionException : Exception
    {
        public AssertionException(string str) : base(str)
        {
            Console.WriteLine(str);
        }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class TestClass : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public class TestMethod : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public class BeforeEach : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public class AfterEach : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public class Priority : Attribute
    {
        public int priority { get; }
        public Priority(int _priority)
        {
            priority = _priority;
        }
    }
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class DataRow : Attribute
    {
        public object[] Data { get; set; }
        public string Description { get; set; }

        public DataRow(object data)
        {
            Data = new object[] { data }; 
        }

        public DataRow(object[] data)
        {
            Data = data;
        }

        public DataRow(object[] data, string description)
            : this(data)
        {
            Description = description;
        }
        public DataRow(object data, string description)
            : this(new object[] { data })
        {
            Description = description;
        }
    }

    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class Description : Attribute
    {
        public string description { get; }

        public Description(string _description)
        {
            description = _description;
        }
    }
    public class Program
    {
        public static void RunTests(string arg)
        {

            //string testAssemblyPath = "C:/Users/vlady/Programming/Project1/MiniTest/MiniTest/bin/Debug/net8.0/MiniTest.dll";
            var assembly = Assembly.LoadFrom(arg);


            var testClasses = assembly.GetTypes()
                .Where(type => type.GetCustomAttribute<TestClass>() != null);

            int passed_total = 0;
            int failed_total = 0;

            foreach (var testClass in testClasses)
            {

                Console.WriteLine($"Found test class: {testClass.Name}");
                var testMethods = testClass.GetMethods().Where(m => m.GetCustomAttribute<TestMethod>() != null);
                var sortedTestMethods = testMethods
                    .Select(m => new
                    {
                        Method = m,
                        Priority = m.GetCustomAttribute<Priority>()?.priority ?? int.MaxValue 
                    }).OrderBy(x => x.Priority).ToList();

                int passed = 0;
                int failed = 0;


                foreach (var testMethodEntry in sortedTestMethods)
                {
                    MethodInfo testMethod = testMethodEntry.Method;
                    var descriptionAttr = testMethod.GetCustomAttribute<Description>();
                    string description = descriptionAttr?.description ?? "No description provided.";
                    var dataRows = testMethod.GetCustomAttributes<DataRow>().ToList();
                    if (dataRows.Count > 0)
                    {
                        foreach (var dataRow in dataRows)
                        {
                            Console.WriteLine($"Running test: {testMethod.Name} - {description}");
                            object?[] parameters_data = dataRow.Data;
                            //MethodTester tester_data = new MethodTester();
                            if (MethodTester.TestMethod(testClass, testMethod, parameters_data) == true)
                            {
                                passed++;
                            }
                            else
                            {
                                failed++;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Running test: {testMethod.Name} - {description}");
                        object[]? parameters = testMethod.GetParameters().Select(p => p.ParameterType.IsValueType ? Activator.CreateInstance(p.ParameterType) : null).ToArray();

                        //MethodTester tester = new MethodTester();
                        //MethodTester.TestMethod(testClass, testMethod, parameters);
                        if (MethodTester.TestMethod(testClass, testMethod, parameters) == true)
                        {
                            passed++;
                        }
                        else
                        {
                            failed++;
                        }
                    }

                }

                passed_total += passed;
                failed_total += failed;

                Console.WriteLine("\n****************************************");
                Console.WriteLine($"\nSummary for class {testClass.Name}:");
                Console.WriteLine($"  Passed: {passed} / {passed + failed}");
                Console.WriteLine($"  Failed: {failed} / {passed + failed}");
                Console.WriteLine("****************************************\n");
            }
            Console.WriteLine("\n****************************************");
            Console.WriteLine($"\nSummary for the entire program:");
            Console.WriteLine($"  Passed: {passed_total} / {passed_total + failed_total}");
            Console.WriteLine($"  Failed: {failed_total} / {passed_total + failed_total}");
            Console.WriteLine("****************************************\n");

        }

        public class MethodTester
        {
            public static bool TestMethod(Type testClass, MethodInfo testMethod, object?[] parameters)
            {
                try
                {
                    object? instance = null;
                    if (!testMethod.IsStatic)
                    {
                        instance = Activator.CreateInstance(testClass);
                    }

                    RunBeforeEach(testClass, instance);

                    var output = testMethod.Invoke(instance, parameters);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Test {testMethod.Name}: PASSED");
                    Console.ResetColor();

                    RunAfterEach(testClass, instance);
                    return true;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Test {testMethod.Name}: FAILED");
                    Console.WriteLine($"Reason: {ex.Message}");
                    Console.ResetColor();
                    return false;
                    throw;
                }

            }

            private static void RunBeforeEach(Type testClass, object? instance)
            {
                var beforeEachMethods = testClass.GetMethods()
                    .Where(m => m.GetCustomAttribute<BeforeEach>() != null)
                    .OrderBy(m => m.Name)
                    .ToList();
                foreach (var beforeEachMethod in beforeEachMethods)
                {
                    try
                    {
                        //object? instance = null;
                        object[]? parameters = beforeEachMethod.GetParameters().Select(p => p.ParameterType.IsValueType ? Activator.CreateInstance(p.ParameterType) : null).ToArray();
                        //if (!beforeEachMethod.IsStatic)
                        //{
                        //    instance = Activator.CreateInstance(testClass);
                        //}
                        beforeEachMethod.Invoke(instance, parameters);

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"BeforeMethod {beforeEachMethod.Name}: FAILED");
                        Console.WriteLine($"Reason: {ex.Message}");
                        throw;
                    }
                }
            }
            private static void RunAfterEach(Type testClass, object? instance)
            {
                var afterEachMethods = testClass.GetMethods()
                    .Where(m => m.GetCustomAttribute<AfterEach>() != null)
                    .OrderBy(m => m.Name)
                    .ToList();
                foreach (var afterEachMethod in afterEachMethods)
                {
                    try
                    {
                        //object? instance = null;
                        object[]? parameters = afterEachMethod.GetParameters().Select(p => p.ParameterType.IsValueType ? Activator.CreateInstance(p.ParameterType) : null).ToArray();
                        //if (!afterEachMethod.IsStatic)
                        //{
                        //    instance = Activator.CreateInstance(testClass);
                        //}
                        afterEachMethod.Invoke(instance, parameters);

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"AfterMethod {afterEachMethod.Name}: FAILED");
                        Console.WriteLine($"Reason: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        

    }
    public static class Assert
    {
        public static void AreEqual(object expected, object actual)
        {
            if (!expected.Equals(actual))
            {
                //Console.WriteLine($"Assert failed: Expected '{expected}', but got '{actual}'");
                throw new AssertionException($"Assert failed: Expected '{expected?.ToString() ?? null}', but got '{actual?.ToString() ?? null}'");
            }
            Console.WriteLine("Assert passed");
        }
        public static void AreNotEqual(object expected, object actual)
        {
            if (expected.Equals(actual))
            {
                //Console.WriteLine($"Assert failed: Expected '{expected.ToString() ?? null}' to be different from '{actual.ToString() ?? null}'");
                throw new AssertionException($"Assert failed: Expected '{expected?.ToString() ?? null}' to be different from '{actual?.ToString() ?? null}'");
            }
            Console.WriteLine("Assert passed");
        }
        public static void IsTrue(bool statement)
        {
            if (!statement)
            {
                //Console.WriteLine("Assert failed: Expected a true statement");
                throw new AssertionException("Assertion failed: Expected a true statement");
            }
            Console.WriteLine("Assert passed");
        }
        public static void IsTrue(bool statement, string message = "")
        {
            if (!statement)
            {
                //Console.WriteLine("Assert failed: Expected a true statement");
                throw new AssertionException(message);
            }
            Console.WriteLine("Assert passed");
        }
        public static void IsFalse(bool statement)
        {
            if (statement)
            {
                //Console.WriteLine("Assert failed: Expected a false statement");
                throw new AssertionException("Assertion failed: Expected a false statement");
            }
            Console.WriteLine("Assert passed");
        }
        public static void IsFalse(bool statement, string message)
        {
            if (statement)
            {
                //Console.WriteLine("Assert failed: Expected a false statement");
                throw new AssertionException(message);
            }
            Console.WriteLine("Assert passed");
        }
        public static void Fail(string message = "")
        {
            if (string.IsNullOrEmpty(message))
            {
                message = "Assert failed: Test failed without a specific reason.";
            }

            Console.WriteLine(message);
            throw new AssertionException(message);
        }

        public static void ThrowsException<TException>(Action action, string message = "") where TException : Exception
        {
            try
            {
                action.Invoke();
            }
            catch (Exception ex)
            {
                if (typeof(TException) != ex.GetType())
                {
                    string errorMessage = $"Assert failed: Expected exception of type '{typeof(TException)}', but got '{ex.GetType()}'";
                    Console.WriteLine(errorMessage);
                    throw new AssertionException(errorMessage);
                }
                else
                {
                   // Console.WriteLine("Assert passed");
                    return;
                }

            }
        }

    }
}
