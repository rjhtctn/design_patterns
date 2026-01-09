using System;

namespace Facade
{
    internal class Program
    {
        static void Main(string[] args)
        {
            VideoConverter videoConverter = new VideoConverter();

            string? fileName = Console.ReadLine();
            
            videoConverter.ConvertVideo(fileName!);
        }
    }
}
