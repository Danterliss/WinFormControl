using HostingWpfUserControlInWf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Controls;
using System.Windows.Forms;

using System.Windows.Forms.Integration;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace WpfUserControlHost
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            MyUserControl function1 = new MyUserControl();
            elementHost.Child = function1;
            function1.AddFunctionSurface(1);
            MyUserControl function2 = new MyUserControl();
            elementHostTwo.Child = function2;
            function2.AddFunctionSurface(2);
            MyUserControl function3 = new MyUserControl();
            elementHostThree.Child = function3;
            function3.AddFunctionSurface(3);
            MyUserControl function4 = new MyUserControl();
            elementHostFour.Child = function4;
            function4.AddFunctionSurface(4);
            MyUserControl function5 = new MyUserControl();
            elementHostFive.Child = function5;
            function5.AddFunctionSurface(5);
           
        }
    }
}