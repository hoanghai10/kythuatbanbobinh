using TBDT.Manager;

namespace TBDT
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            try
            {
                //Register my message box
                VS_MessageBoxManager.OK = "Đồng ý";
                VS_MessageBoxManager.Yes = "Có";
                VS_MessageBoxManager.No = "Không";
                VS_MessageBoxManager.Cancel = "Hủy";
                VS_MessageBoxManager.Save = "Lưu";
                VS_MessageBoxManager.Register();


                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                Application.Run(new Forms.VS_Main());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}