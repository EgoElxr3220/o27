using o27;

internal class Program
{
    private static void Main(string[] args)
    {
        List<IInteractable> interactables = new List<IInteractable>() { new Box(), new Button(), new Door()};

        foreach (IInteractable item  in interactables)
        {
            item.Interact();
        }
    }
}