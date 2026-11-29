using System;
using System.Windows.Forms;
class Z { static void Main() {
  Form f = new Form();
  Panel a = new Panel(); Panel b = new Panel();
  f.Controls.Add(a); f.Controls.Add(b);
  Console.WriteLine("index a=" + f.Controls.GetChildIndex(a) + " index b=" + f.Controls.GetChildIndex(b));
  b.BringToFront();
  Console.WriteLine("after BringToFront(b): index a=" + f.Controls.GetChildIndex(a) + " index b=" + f.Controls.GetChildIndex(b));
} }
