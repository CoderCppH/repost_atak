namespace forum_akta_reposrt.Core.Valids
{
    public class ValidText
    {

        public const int MAX_TEXT = 1024;
        private static int _minLength;
        private static int _maxLength;
        public ValidText() 
        {
            _minLength = 0;
            _maxLength = MAX_TEXT;
        }
        public static void SetValidOptions(int minLength, int maxLength) 
        {
            _minLength = minLength;
            _maxLength = maxLength;
        }
        public static bool IsValid(string text) 
        {
            if (text.Length < _minLength && text.Length > _maxLength) 
            {
                return false;
            }

            return true;
        }
    }
}
