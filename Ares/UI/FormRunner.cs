namespace Ares;

internal static class FormRunner
{
    public static void Run(Func<Form> formFactory)
    {
        StartSta(() => Application.Run(formFactory()));
    }

    public static void Run(Action action)
    {
        StartSta(action);
    }

    public static void RunAndWait(Func<Form> formFactory)
    {
        StartSta(() => Application.Run(formFactory())).Join();
    }

    public static void RunAndWait(Action action)
    {
        StartSta(action).Join();
    }

    private static Thread StartSta(Action action)
    {
        Thread thread = new(() =>
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                FatalErrorLogger.Log(exception);
                ErrorReporter.Report(exception.ToString(), "FormRunner");
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return thread;
    }
}
