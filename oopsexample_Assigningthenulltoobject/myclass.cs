using System;
using System.Collections.Generic;
using System.Text;

namespace oopsexample_Assigningthenulltoobject
{
    internal class myclass
    {
        //instance varaibles or non static variables or fileds  or class members.
        public int a = 10;//variablecreation and assiging the data to variable at a time.
        public int b = 20;
        public string employeename = "chandu";
        //Here we are not created any constructor.in this situation our compiler(clr) will create one system defained default constructor.
        //it is not visible to user.you need to assume .and in this system defined default constructor it will assign default values for your instance variables.
        /*
       public   myclass()   //this is the system defined default constuctor.
        {
        a=0;
        b=0;
        employeename=null;
        }


         */
        public void dispaly()
        {
            //Whenever we want to access instance members withinthe class like above we don‟t require any object we can access directly
            Console.WriteLine("The value of a is:" + a);
        }
    }
}
