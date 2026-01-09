namespace Singleton
{
    public class Singleton
    {
        private static Singleton? instance;
        private string info = "Initial value";

        private Singleton() { }

        public static Singleton getInstance()
        {
            if (instance == null)
            {
                instance = new Singleton();
            }
            return instance;
        }

        public string getInfo()
        {
            return info;
        }

        public void setInfo(string info)
        {
            this.info = info;
        }
    }
}