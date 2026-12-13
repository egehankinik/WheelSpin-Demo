namespace WheelOfFortune.Data
{
    public static class ConfigKeyRules
    {
        #region Public Methods

        public static bool IsValidKey(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }

            foreach (var character in key)
            {
                if (char.IsWhiteSpace(character))
                {
                    return false;
                }
            }

            return true;
        }

        #endregion
    }
}
