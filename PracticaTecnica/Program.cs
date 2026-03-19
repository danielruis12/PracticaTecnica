using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using PracticaTecnica.Services;

namespace PracticaTecnica
{
    class Program
    {
        static void Main(string[] args)
        {
            if(args.Length == 0)
            {
                Console.WriteLine("Provide file path");
                return;
            }

            FileProcessingService service = new FileProcessingService();
            service.Process(args[0]);

            Console.WriteLine("Proceso finalizado");
        }
    }
}
