namespace PlayerController.Anton
{
    public static class PlayerInstance
    {
        public static NewPlayer playerInstance { get; private set; }

        public static void SetPlayerInstance(NewPlayer instance)
        {
            playerInstance = instance;
        }
    }
}