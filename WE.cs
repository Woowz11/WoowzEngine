namespace WoowzEngine;

public static class WE{
    public static void teststart(){
        WL.Core.Initialize();

        WL.Core.OnTerminate += () => {
            Console.WriteLine("BYE");
        };
    }

    public static void teststop(){
        WL.Core.Terminate();
    }
}