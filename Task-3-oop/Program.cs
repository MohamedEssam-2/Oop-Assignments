using System.Runtime.Intrinsics.X86;
using Task_3_oop.Part_2;
using Task_3_oop.Part_2_Q2;
using Task_3_oop.Part_2_Q3;

namespace Task_3_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Part-1
            //Question 1:
            //What is the primary purpose of an interface in C#?
            //a) To provide a way to implement multiple inheritance
            //b) To define a blueprint for a class
            //c) To declare abstract methods and properties
            //d) To create instances of objects
            //Answer
            //c) To declare abstract methods and properties

            //Question 2:
            //Which of the following is NOT a valid access modifier for interface members in C#?
            //a) private
            //b) protected
            //c) internal
            //d) public
            //Answer
            //a) private

            //Question 3:
            //Can an interface contain fields in C#?
            //a) Yes
            //b) No
            //c) Only if they are static
            //d) Only if they are readonly
            //Answer
            //b) No

            //Question 4:
            //In C#, can an interface inherit from another interface?
            //a) No, interfaces cannot inherit from each other
            //b) Yes, interfaces can inherit from multiple interfaces
            //c) Yes, but only if they have the same methods
            //d) Only if the interfaces are in the same namespace
            //Answer
            // b) Yes, interfaces can inherit from multiple interfaces

            //Question 5:
            //Which keyword is used to implement an interface in a class in C#?
            //a) inherit
            //b) use
            //c) extends
            //d) implements
            //Answer
            //c) extends

            //Question 6:
            //Can an interface contain static methods in C#?
            //a) Yes
            //b) No
            //c) Only if the interface is sealed
            //d) Only if the methods are private
            //Answer
            //a) Yes

            //Question 7:
            //In C#, can an interface have explicit access modifiers for its members?
            //a) Yes, for all members
            //b) No, all members are implicitly public
            //c) Yes, but only for abstract members
            //d) Only if the interface is sealed
            //Answer
            //b) No, all members are implicitly public

            //Question 8:
            //What is the purpose of an explicit interface implementation in C#?
            //a) To hide the interface members from outside access
            //b) To provide a clear separation between interface and class members
            //c) To allow multiple classes to implement the same interface
            //d) To speed up method resolution
            //Answer
            //a) To hide the interface members from outside access

            //Question 9:
            //In C#, can an interface have a constructor?
            //a) Yes, but it must be private
            //b) No, interfaces cannot have constructors
            //c) Yes, but only if the interface is sealed
            //d) Only if the constructor is static
            //Answer
            //b) No, interfaces cannot have constructors

            //Question 10:
            //How can a C# class implement multiple interfaces?
            //a) By using the "implements" keyword
            //b) By using the "extends" keyword
            //c) By separating interface names with commas
            //d) A class cannot implement multiple interfaces
            //Answer
            //c) By separating interface names with commas 
            #endregion

            #region Part-2

            #region Q1
            //Define an interface named IShape with a property Area and a method DisplayShapeInfo 
            //Circle circle = new Circle(100);
            //circle.DisplayShapeInfo();
            //Rectangle rectangle = new Rectangle(200);
            //rectangle.DisplayShapeInfo(); 
            #endregion
            #region Q2
            //BasicAuthenticationService b=new BasicAuthenticationService();
            //IAuthenticationService authService;
            //authService = b;
            //authService.AuthenticateUser("admin", 1234);
            //authService.AuthorizeUser("admin", "Administrator"); 
            #endregion
            #region Q3

            //PushNotificationService pushNotificationService = new PushNotificationService();
            //EmailNotificationService emailNotificationService = new EmailNotificationService();
            //SmsNotificationService smsNotificationService = new SmsNotificationService();
            //pushNotificationService.SendNotification("Mohamed", "Hello");
            //emailNotificationService.SendNotification("Ahmed", "Hi");
            //smsNotificationService.SendNotification("Ali", "Greetings");

            #endregion
            #endregion



        }
    }
}
