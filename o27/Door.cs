using System;
using System.Collections.Generic;
using System.Text;

namespace o27
{
    internal class Door : IInteractable
    {
        public void Interact()
        {
            Console.WriteLine("Door was opened");
        }
    }
}
