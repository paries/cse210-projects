/**
    exceed the requirements 
    1. Added Default value for filename
    2. Used JSON as a file format
    3. Added additional virtual function in goals GetQuestions 
**/

class Program
{
    static void Main(string[] args)
    {
        GoalManager goalManager = new GoalManager();
        goalManager.Start();

    }
}