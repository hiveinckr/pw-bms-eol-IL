using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace _PeopleWorks__JF2_PBMS_EOL_Tester_IL
{
	/// <summary>
	/// UserStartMassage2.xaml에 대한 상호 작용 논리
	/// </summary>
	public partial class UserStartMassage2 : Window
	{
		DispatcherTimer _timer = new DispatcherTimer();
		public UserStartMassage2()
		{
			InitializeComponent();
			
			_timer.Interval = new TimeSpan(0, 0, 0, 0, 20);
			_timer.Tick += _timer_Tick;
			_timer.Start();
		}


		private void _timer_Tick(object sender, EventArgs e)
		{
			//DispMainLabel();


			if (_Config.strLanguage == "ENGLISH")
			{
				if (theApp._ModelInfo2.bUseJF2SRBMS)
				{
					lbMainStatus.Content = "Station #2 Please start the test by pressing two buttons.";
				}
				else
				{
					lbMainStatus.Content = "First, place the product onto the jig and \r\nStation #2 Please start the test by pressing two buttons.";
				}


			}
			else
			{
				if (theApp._ModelInfo2.bUseJF2SRBMS)
				{
					lbMainStatus.Content = "Station #2 Please start the test by pressing two buttons.";
				}
				else
				{
					lbMainStatus.Content = "First, place the product onto the jig and \r\nStation #2 Please start the test by pressing two buttons.";
				}
			}


		}

		private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
		{
			_SysInfo2.bEMGStop = true;
			_SysInfo2.bReadMainBcd = false;
			_SysInfo2.bReadMacBcd = false;
			theApp.nProcessStep[(int)PROC_LIST.MAIN2] = 80000;
			Hide();
			e.Cancel = true;
		
		}
	}
}
