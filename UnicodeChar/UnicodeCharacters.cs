using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UnicodeChar
{
    //Micah Spencer
    //RCET 3371
    //Spring 2026
    //Unicode test program
    //https://github.com/micahspencer-png/3371-Programs.git
    public partial class UnicodeCharacters : Form
    {
        public UnicodeCharacters()
        {
            InitializeComponent();
            SendToFile();
        }

        private void SendToFile() 
        {
            //utf-8 encoding for omega symbol
            string ohms = "\u03A9";

            //write ohms to a file utf-8 text file text.txt
            using (StreamWriter testFile = File.AppendText("..\\..\\..\\text.txt"))
            {
                testFile.WriteLine(ohms);
            }
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UnicodeCharacters_Load(object sender, EventArgs e)
        {
            //utf-8 encoding for omega symbol
            string ohms = "\u03A9";
            textBox1.Text = ohms;
        }
    }
}
