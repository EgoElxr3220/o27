using System;
using System.Collections.Generic;
using System.Text;

namespace o27
{
    internal class Box : IInteractable
    {
        public void Interact()
        {
            Console.WriteLine("Box was opened");
        }
    }
}
