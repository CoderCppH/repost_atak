

using System.Security.Permissions;

namespace forum_akta_reposrt.Core.Valids
{
    public class ValidNumber
    {
        private static int _minLength;
        private static int _maxLength;
        public ValidNumber()
        {
            _minLength = int.MinValue;
            _maxLength = int.MaxValue;
        }
        public static void SetValidOptions(int minLength, int maxLength)
        {
            _minLength = minLength;
            _maxLength = maxLength;
        }
        public static bool IsValid(int number)
        {
            if (number < _minLength || number > _maxLength)
            {
                return false;
            }

            return true;
        }
    }
}
