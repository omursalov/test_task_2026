namespace TR.Connectors.Api.Helpers
{
    public static class DataHelper
    {
        public static void DeleteDB()
        {
            DirectoryInfo di = new DirectoryInfo("Data/DB");

            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }
            foreach (DirectoryInfo dir in di.GetDirectories())
            {
                dir.Delete(true);
            }
        }
    }
}