using ScintillaNET;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormSample
{
    public partial class ScriptEditorForm : Form
    {
        private Scintilla editor = new Scintilla();

        string[] commands =
        {
            "Get-Process",
            "Get-Service",
            "Get-Date",
            "Write-Host",
            "Get-ChildItem"
        };

        public ScriptEditorForm()
        {
            InitializeComponent();
            SetupEditor();
        }

        private void SetupEditor()
        {
            editor.Dock = DockStyle.Fill;
            editor.WrapMode = WrapMode.Word;
            editor.Text = "Get-";
            editor.CharAdded += Editor_CharAdded;

            Controls.Add(editor);
        }

        private void Editor_CharAdded(object sender, CharAddedEventArgs e)
        {
            char c = (char)e.Char;

            if (char.IsLetter(c))
            {
                int pos = editor.CurrentPosition;
                int start = editor.WordStartPosition(pos, true);
                int len = pos - start;

                editor.AutoCShow(len, string.Join(" ", commands.OrderBy(x => x)));
            }
        }
    }
}
