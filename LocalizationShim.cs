global using LocalizedTextExtensions = 灼镜.LocalizedTextExtensions;
using System;
using Terraria.Localization;
namespace 灼镜
{
    // Temporary compatibility shims for LocalizedText.SetDefault
    // These are no-op placeholders to allow the project to compile
    // after the automated AddTranslation -> SetDefault replacements.
    // Replace with proper localization code for correct runtime behavior.
    public static class LocalizedTextExtensions
    {
        public static void SetDefault(this LocalizedText text, string value)
        {
            // Intentionally no-op: placeholder to satisfy calls to SetDefault during compilation.
            // TODO: Replace with real localization assignment if needed.
        }
    }
}
