using System;

namespace Microsoft.SharePoint.Translation;

internal static class TranslationFieldIds
{
	internal static Guid TranslationLanguage => new Guid("ab2c8d67-b3a0-4c17-b013-feecb0c47294");

	internal static Guid TranslationPackageGroupId => new Guid("88fd7ffb-523d-4758-b624-02eaceee1a5d");

	internal static Guid TranslationStatus => new Guid("ac8d46df-a9f0-47f2-930f-952fa7a01ef8");

	internal static Guid TranslatorName => new Guid("0e403258-0ae7-4322-b168-e06fe3193288");

	internal static Guid IsMachineTranslationEnabledFieldId => new Guid("8484dbaf-e6d2-4f98-9aa7-e19f89260224");

	internal static Guid IsHumanTranslationEnabledFieldId => new Guid("d0f68163-2e6d-471B-b219-21022388fca6");

	internal static Guid MachineTranslationLanguageFieldId => new Guid("46a0375f-5bef-45ed-80de-40c57b6fe146");

	internal static Guid HumanTranslationLanguageFieldId => new Guid("1bcf39d2-94ad-4e70-a992-af2c51310918");
}
