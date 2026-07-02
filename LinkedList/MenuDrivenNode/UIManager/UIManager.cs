using MenuDrivenNode.Services;
namespace MenuDrivenNode.UIManager;


public class UIManager
{
    LinkedList List = new LinkedList();


    public void ShowMenu()
    {
        while (true)
        {
            Console.WriteLine("------------------------");
                Console.WriteLine("1 Add");
                Console.WriteLine("2 Display");
                Console.WriteLine("3 Update");
                Console.WriteLine("4 Remove");
                Console.WriteLine("5 Exit");

            Console.Write("Enter Your Choice : ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Enter number:");
                    int data = Convert.ToInt32(Console.ReadLine());
                    List.Add(data);
                    Console.WriteLine("Added successfully");
                    break;

                case 2:

                    List.Display();

                    break;

                 case 3:

                        Console.Write("Old Value : ");

                        int oldValue=Convert.ToInt32(Console.ReadLine());

                        Console.Write("New Value : ");

                        int newValue=Convert.ToInt32(Console.ReadLine());

                        List.Update(oldValue,newValue);

                        break;

                    case 4:

                        Console.Write("Enter Value : ");

                        int value=Convert.ToInt32(Console.ReadLine());

                        List.Remove(value);

                        break;

                    case 5:

                        return;

                    default:

                        Console.WriteLine("Invalid Choice");

                        break;
            }
            
            

            
                 
                
        }
    }
}

