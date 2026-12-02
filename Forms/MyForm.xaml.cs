using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Autodesk.Revit.UI.Selection;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.ApplicationServices;
using System.Reflection;
using System.Diagnostics;
//using Windows = System.Windows;


namespace RAA_Level_2_Module2_Solution
{
    /// <summary>
    /// Interaction logic for Window.xaml
    /// </summary>
    
    public partial class MyForm : Window
    {

        public MyForm()
        {
            InitializeComponent();
            //List<int> numList = new List<int>();
            
        }

        internal void GetNumberDropdown()
        {
            cmbbx_Dropdown.Items.Add("1");
            cmbbx_Dropdown.Items.Add("2");
            cmbbx_Dropdown.Items.Add("3");

        }

        public void btn_Select_Click(object sender, RoutedEventArgs e)
        {
            List<Reference> refList = new List<Reference>();
            bool flag = true;

            while (flag == true)
            {
                try
                {
                    Reference curRef = uidoc.Selection.PickObject(ObjectType.Element, "Pick an item");
                    refList.Add(curRef);
                }
                catch (Exception)
                {
                    flag = false;
                }
            }
        }
    }
}
