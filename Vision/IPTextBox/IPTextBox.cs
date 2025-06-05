using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DCCK_Vision
{
    public partial class IPTextBox : UserControl
    {
        public IPTextBox()
        {
            InitializeComponent();
        }

        public override string Text
        {
            get
            {
                return Box1.Text + "." + Box2.Text + "." + Box3.Text + "." + Box4.Text;
            }
            set
            {
                if (value != "" && value != null)
                {
                    string[] pieces = new string[4];
                    pieces = value.ToString().Split(".".ToCharArray(), 4);
                    Box1.Text = pieces[0];
                    Box2.Text = pieces[1];
                    Box3.Text = pieces[2];
                    Box4.Text = pieces[3];
                }
                else
                {
                    Box1.Text = "";
                    Box2.Text = "";
                    Box3.Text = "";
                    Box4.Text = "";
                }
            }
        }

        public bool IsValid()
        {
            try
            {
                int checkval = int.Parse(Box1.Text);
                if (checkval < 0 || checkval > 255)
                    return false;
                checkval = int.Parse(Box2.Text);
                if (checkval < 0 || checkval > 255)
                    return false;
                checkval = int.Parse(Box3.Text);
                if (checkval < 0 || checkval > 255)
                    return false;
                checkval = int.Parse(Box4.Text);
                if (checkval < 0 || checkval > 255)
                    return false;
                else
                    return true;
            }
            catch
            {
                return false;
            }
        }

        private bool IsValid(string inString)
        {
            try
            {
                int theValue = int.Parse(inString);
                if (theValue >= 0 && theValue <= 255)
                    return true;
                else
                {
                    MessageBox.Show("Must Be Between 0 and 255", "Out Of Range");
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        private void Box1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() == "." || Char.IsDigit(e.KeyChar) || e.KeyChar == 8)
            {
                //If the key pressed is a '.'
                if (e.KeyChar.ToString() == ".")
                {
                    //If the Text is a valid ip octet move to the next box
                    if (Box1.Text != "" && Box1.Text.Length != Box1.SelectionLength)
                    {
                        if (IsValid(Box1.Text))
                            Box2.Focus();
                        else
                            Box1.SelectAll();
                    }
                    e.Handled = true;
                }

                //If we are not overwriting the whole text
                else if (Box1.SelectionLength != Box1.Text.Length)
                {
                    //Check that the new Text value will be a valid
                    // ip octet then move on to next box
                    if (Box1.Text.Length == 2)
                    {
                        if (e.KeyChar == 8)
                            Box1.Text.Remove(Box1.Text.Length - 1, 1);
                        else if (!IsValid(Box1.Text + e.KeyChar.ToString()))
                        {
                            Box1.SelectAll();
                            e.Handled = true;
                        }
                        else
                        {
                            Box2.Focus();
                        }
                    }
                }
            }
            //Do nothing if the keypress is not numeral, backspace, or '.'
            else
                e.Handled = true;
        }

        private void Box2_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Similar to Box1_KeyPress but in special case for backspace moves cursor
            //to the previouse box (Box1)
            if (e.KeyChar.ToString() == "." || Char.IsDigit(e.KeyChar) || e.KeyChar == 8)
            {
                if (e.KeyChar.ToString() == ".")
                {
                    if (Box2.Text != "" && Box2.Text.Length != Box2.SelectionLength)
                    {
                        if (IsValid(Box1.Text))
                            Box3.Focus();
                        else
                            Box2.SelectAll();
                    }
                    e.Handled = true;
                }
                else if (Box2.SelectionLength != Box2.Text.Length)
                {
                    if (Box2.Text.Length == 2)
                    {
                        if (e.KeyChar == 8)
                        {
                            Box2.Text.Remove(Box2.Text.Length - 1, 1);
                        }
                        else if (!IsValid(Box2.Text + e.KeyChar.ToString()))
                        {
                            Box2.SelectAll();
                            e.Handled = true;
                        }
                        else
                        {
                            Box3.Focus();
                        }
                    }
                }
                else if (Box2.Text.Length == 0 && e.KeyChar == 8)
                {
                    Box1.Focus();
                    Box1.SelectionStart = Box1.Text.Length;
                }
            }
            else
                e.Handled = true;
        }

        private void Box3_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Identical to Box2_KeyPress except that previous box is Box2 and
            //next box is Box3
            if (e.KeyChar.ToString() == "." || Char.IsDigit(e.KeyChar) || e.KeyChar == 8)
            {
                if (e.KeyChar.ToString() == ".")
                {
                    if (Box3.Text != "" && Box3.SelectionLength != Box3.Text.Length)
                    {
                        if (IsValid(Box1.Text))
                            Box4.Focus();
                        else
                            Box3.SelectAll();
                    }
                    e.Handled = true;
                }
                else if (Box3.SelectionLength != Box3.Text.Length)
                {
                    if (Box3.Text.Length == 2)
                    {
                        if (e.KeyChar == 8)
                        {
                            Box3.Text.Remove(Box3.Text.Length - 1, 1);
                        }
                        else if (!IsValid(Box3.Text + e.KeyChar.ToString()))
                        {
                            Box3.SelectAll();
                            e.Handled = true;
                        }
                        else
                        {
                            Box4.Focus();
                        }
                    }
                }
                else if (Box3.Text.Length == 0 && e.KeyChar == 8)
                {
                    Box2.Focus();
                    Box2.SelectionStart = Box2.Text.Length;
                }
            }
            else
                e.Handled = true;
        }

        private void Box4_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Similar to Box3 but ignores the '.' character and does not advance
            //to the next box.  Also Box3 is previous box for backspace case.
            if (Char.IsDigit(e.KeyChar) || e.KeyChar == 8)
            {
                if (Box4.SelectionLength != Box4.Text.Length)
                {
                    if (Box4.Text.Length == 2)
                    {
                        if (e.KeyChar == 8)
                        {
                            Box4.Text.Remove(Box4.Text.Length - 1, 1);
                        }
                        else if (!IsValid(Box4.Text + e.KeyChar.ToString()))
                        {
                            Box4.SelectAll();
                            e.Handled = true;
                        }
                    }
                }
                else if (Box4.Text.Length == 0 && e.KeyChar == 8)
                {
                    Box3.Focus();
                    Box3.SelectionStart = Box3.Text.Length;
                }
            }
            else
                e.Handled = true;
        }

        private void Box_Enter(object sender, System.EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            tb.SelectAll();
        }

        private void label_EnabledChanged(object sender, System.EventArgs e)
        {
            Label lbl = (Label)sender;
            if (lbl.Enabled)
                lbl.BackColor = SystemColors.Window;
            else
                lbl.BackColor = SystemColors.Control;
        }

        private void panel1_EnabledChanged(object sender, System.EventArgs e)
        {
            Panel pan = (Panel)sender;
            if (pan.Enabled)
                pan.BackColor = SystemColors.Window;
            else
                pan.BackColor = SystemColors.Control;
        }
    }
}
