using System;
using System.IO;
using System.Web.Mvc;

namespace NationalParkTours.API
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            EnsureDatabaseFilesInAppData();

            AreaRegistration.RegisterAllAreas();
        }

        private void EnsureDatabaseFilesInAppData()
        {
            var mdfFile = "Database.mdf";
            var ldfFile = "Database_log.ldf";
            var rootDir = AppContext.BaseDirectory;
            var sourceDir = Path.Combine(rootDir, "App_Data_Template");
            var targetDir = Path.Combine(rootDir, "App_Data");

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            string sourceMdf = Path.Combine(sourceDir, mdfFile);
            string sourceLdf = Path.Combine(sourceDir, ldfFile);
            string targetMdf = Path.Combine(targetDir, mdfFile);
            string targetLdf = Path.Combine(targetDir, ldfFile);

            if (!File.Exists(targetMdf))
                File.Copy(sourceMdf, targetMdf);

            if (!File.Exists(targetLdf))
                File.Copy(sourceLdf, targetLdf);

        }
    }
}
