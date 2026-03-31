using System;
using System.Collections.Generic;
using System.Text;

namespace o27
{
    internal class Button : IInteractable
    {
        public void Interact()
        {
            Console.WriteLine("Button was pushed");
        }
    }
}
