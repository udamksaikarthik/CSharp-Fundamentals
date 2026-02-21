using System;
using System.Collections.Generic;
using System.Text;

namespace C__Fundamentals
{
    public class DataTypes
    {
        public static void Main()
        {

            int score = 100; // Integer data type (-2,147,483,648 to 2,147,483,647)
            Console.WriteLine(score);

            float pi = 3.14f; // Float data type (7 digits of precision)
            Console.WriteLine(pi);

            double gravity = 9.81d; // Double data type (15-16 digits of precision)
            Console.WriteLine(gravity);

            byte age = 25; // Byte data type (0 to 255)
            Console.WriteLine(age);

            sbyte temperature = -10; // SByte data type (-128 to 127)
            Console.WriteLine(temperature);

            long population = 7800000000L; // Long data type (-9,223,372,036,854,775,808 to 9,223,372,036,854,775,807)
            Console.WriteLine(population);

            ulong distanceToSun = 149600000000UL; // ULong data type (0 to 18,446,744,073,709,551,615)
            Console.WriteLine(distanceToSun);

            short year = 2024; // Short data type (-32,768 to 32,767)
            Console.WriteLine(year);

            ushort maxValue = 65535; // UShort data type (0 to 65,535)
            Console.WriteLine(maxValue);

            bool isRaining = false; // Boolean data type (true or false)
            Console.WriteLine(isRaining);

        }

    }
}
