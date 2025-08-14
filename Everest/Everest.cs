using System;
using System.Reflection;
class Everest{

    public static bool Check(string str)
    {
        dynamic fuji = CreateInstance("AWS.Horizon.Fuji.FujiLibrary");
        dynamic matterhorn = CreateInstance("AWS.Horizon.Matterhorn.MatterhornLibrary");
        return fuji.Check(str) || matterhorn.Check(str) || str == "everest";
    }

    private static dynamic CreateInstance(string typeName)
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var type = assembly.GetType(typeName);
            if (type != null)
            {
                return Activator.CreateInstance(type);
            }
        }

        // Try to load the assembly if not found
        var assemblyName = typeName.Split('.')[0] + "." + typeName.Split('.')[1] + "." + typeName.Split('.')[2];
        try
        {
            Assembly.Load(assemblyName);
            return CreateInstance(typeName);
        }
        catch
        {
            Console.WriteLine($"Could not load assembly for {typeName}");
            throw;
        }
    }
    
    static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            Console.WriteLine("Check: " + Check(args[0]));
        }
        else
        {
            Console.WriteLine("Please provide an input.");
        }
    }
}