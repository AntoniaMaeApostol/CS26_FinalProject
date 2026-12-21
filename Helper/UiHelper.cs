using System;
using System.Collections.Generic;
using System.Text;

namespace Garage_Door_Services 
{
    public static class UiHelper
    {
        // runs an action; returns true if it worked, false if a message was shown
        public static bool Try(Action action)
        {
            try { action(); return true; }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message, "Check your input"); }
            catch (UnauthorizedAccessException ex) { MessageBox.Show(ex.Message, "Not allowed"); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message, "Cannot do that"); }
            catch (KeyNotFoundException ex) { MessageBox.Show(ex.Message, "Not found"); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Unexpected or database error"); }
            return false;
        }
    }
}
