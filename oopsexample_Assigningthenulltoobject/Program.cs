namespace oopsexample_Assigningthenulltoobject
{
    internal class Program
    {
        
            //line by line exceution purpose F10
            //
            static void Main(string[] args)
            {
                myclass obj1 = new myclass();//objectname/refrencevariablename is unique.don't create same object name again again.it will throw duplicate error
                                             //myclass obj1=new myclass();//you can't write/repeat same variable or objectname or methodname.compiler will throw error
                myclass obj2 = new myclass();//we can create many objects to one class .there is no retriction
                //obj1 = null;//assiging the null value to object.
                            //null meaning is  "nothing".it doesn't contain any value.    (Example:0,1,2," ","abc"=>these are the values)
                Console.WriteLine("obj2 a value is:" + obj2.a);
                Console.WriteLine("obj2 b value is:" + obj2.b);
                Console.WriteLine("obj1 value is:" + obj1);//Here object obj1 having null value.if you try to access object properties outside it will throw nullrefrence exception.
                Console.WriteLine("obj1 a  value is:" + obj1.a);//it will throw nullrefrence excption
                Console.ReadLine();
            }
    }
}
