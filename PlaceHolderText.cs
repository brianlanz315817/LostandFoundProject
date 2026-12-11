using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LostandFoundProject
{
    public class PlaceHolderText : TextBox
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        private string _placeholderText = "";

        [Category("Appearance")]
        [Description("The text displayed when the TextBox is empty.")]
        public string PlaceholderText
        {
            get => _placeholderText;
            set
            {
                _placeholderText = value;
                UpdatePlaceholder();
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UpdatePlaceholder();
        }

        private void UpdatePlaceholder()
        {
            if (IsHandleCreated && !string.IsNullOrEmpty(_placeholderText))
            {
                SendMessage(this.Handle, EM_SETCUEBANNER, 0, _placeholderText);
            }
        }

    }
}
