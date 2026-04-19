namespace DETICIO_IT202_LABACT2_MIDTERM;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new HospitalDashboard());
    }
}
