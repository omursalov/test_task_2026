namespace TR.Connectors.Api.Data
{
    public static class DataHelper
    {
        public static void DeleteDB()
        {
            System.IO.DirectoryInfo di = new DirectoryInfo("Data/DB");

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