using System;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal sealed class TranslationServiceFactory
{
	public static IMachineTranslationServiceProxy CreateMicrosoftTranslatorService(MicrosoftTranslatorSettings microsoftTranslatorSettings, TranslationServiceSettings settings)
	{
		if (microsoftTranslatorSettings == null)
		{
			throw new ArgumentNullException("microsoftTranslatorSettings");
		}
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		IMachineTranslationServiceProxy machineTranslationServiceProxy = new PersistBehavior(new MicrosoftTranslator(microsoftTranslatorSettings));
		if (settings.AutoRetry)
		{
			machineTranslationServiceProxy = new AutoRetryBehavior(machineTranslationServiceProxy, settings.Retries, settings.MaxWaitMilliseconds);
		}
		if (settings.Throttle)
		{
			machineTranslationServiceProxy = new ThrottleBehavior(machineTranslationServiceProxy, settings.MaxRequests);
		}
		if (settings.Languages != null)
		{
			machineTranslationServiceProxy = new LanguageBehavior(machineTranslationServiceProxy, settings.Languages);
		}
		return machineTranslationServiceProxy;
	}
}
