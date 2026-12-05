namespace ValidationHelper
{
    public static class Validate
    {
        static public bool Phone(string phone)
        {
            if(phone.Length != 0 )
            {
                return int.TryParse(phone, out int result);
                
            }
            return false;
        }
        static public bool email(string email)
        {
            bool at = false;
            bool dot=false;
            foreach (var item in email)
            {
                if (item == '@')
                    at = true;
                else if(item =='.')
                    dot = true;
            }
            return at && dot;
        }

    }
}
