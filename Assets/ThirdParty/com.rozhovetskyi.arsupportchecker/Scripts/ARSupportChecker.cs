namespace ARSupportCheck
{
    public static class ARSupportChecker
    {
        public static bool IsSupported()
        {
#if !UNITY_EDITOR
    #if UNITY_IOS
            return IOSARSupportChecker.IsSupported();
    #elif UNITY_ANDROID
            return AndroidARSupportChecker.IsSupported();
    #endif // UNITY_PLATFORM
#endif // !UNITY_EDITOR
            return false;
        }
    }
}