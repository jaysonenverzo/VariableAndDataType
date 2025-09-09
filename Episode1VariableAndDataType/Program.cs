using System;
using System.Security.Cryptography.X509Certificates;

namespace Episode1Part2
{
    class Program
    {
        static void Main(string[] args)
        {
            #region --About Variables--
            #region --Local Variables--
            //Local variables
            //explicit
            int sampleNumber = 3; //We are assigning datatypes tayo agad nag assign

            //implicit
            var sampleNumberImplicit = 3; // after ma assign value saka malalaman yon datatypes 

            //dynamic
            dynamic sampleNumberDynamic = 5; // pag na run na yon program doon pa lang. or during runtime
            #endregion

            #region --Class & Instance Variables--
            //Instance Varialbes
            var episode1 = new Episode1Class(); //instance
            Console.WriteLine(episode1.samplePublicInt); //print
            episode1.samplePublicInt = 250; // override
            Console.WriteLine(episode1.samplePublicInt); //print  

            //Class or static Variables
            Console.WriteLine("***************"); //Separator
            Console.WriteLine(Episode1Class.sampleStaticOrClassVariableInt);//print 
            Episode1Class.sampleStaticOrClassVariableInt = 200;//override
            Console.WriteLine(Episode1Class.sampleStaticOrClassVariableInt); //print
            #endregion
            #endregion
            #region --About DataTypes--

            //Parse and Convert
           string textOne = "3"; 
           var intOne= int.Parse(textOne);
           var result = intOne * 5;
           Console.WriteLine($"(Parse)Text One Result : {result}");

            //Try parse
            string textTwo = "Sample"; //not parrseable
            int intTwo;
            int.TryParse(textTwo, out intTwo);
            Console.WriteLine($"(Result Two using TryParse: {intTwo}");

            string textThree = "3";
            int intThree;
            if (int.TryParse(textThree, out intThree))
            {
                Console.WriteLine($"Result Three using TryParse: {intTwo}");
            }
            else
            {
                Console.WriteLine($"Hindi namn nmber yung {textThree} ah?");
            }

                //Convert
                var intConverted = Convert.ToInt32(textOne);
           result = intConverted * 5;
           Console.WriteLine($"(Convert) Text One Result:{result}"); 


            #endregion

        }
    }
    #region --Demo Class--
    public class Episode1Class
    {
        public static int sampleStaticOrClassVariableInt = 3; // no need instance to access

        public int samplePublicInt = 500; //instance variable need to create instance to access
        private int samplePrivateInt = 100; 

        #region --Fields--
        int sampleFieldInt = 5;
        static int sampleStaticInt = 0; //static

        readonly long sampleLong; //readonly one time lang pwede lagyan ng value
        readonly long sampleLong2 = 10; //readonly

        const int sampleIntNaConst = 150; //const keyword the value is hindi na nababago
        const float mathPI = 3.14F; //constant value example
        #endregion

        public Episode1Class()
        {
            sampleLong = 500;
            sampleLong2 = 100;
           
        }

        public void SampleMethod1 ()
        {
            int sampleLocalInt = 1;
            var sampleLocalDouble = 1.5;
            sampleFieldInt = 0;
            sampleStaticInt = 0; //static
           
            
        }
        public void SampleMethod2()
        {
            int sample2Int = 1;
            sampleFieldInt = 0;
            sampleStaticInt= 0; //static
        }
        public static void SampleStaticMethod1()
        {
            // sampleFieldInt = 0; hindi sya ma call gawa ng hindi static
            sampleStaticInt = 0;
        }

    }
    #endregion
}
