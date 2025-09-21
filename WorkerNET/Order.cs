namespace WorkerNET
{
    public class Order(string product)
    {
        private static long _id = 0;

        public long Id { get; private set; } = ++_id;

        public string Product => product;
    }
}
