namespace Solution
{
    static class Kata
    {
        public static bool SpeakEnglish(string sentence)
        {
           return sentence.ToLower().Contains("english"); 
        }
    }
}