using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.TranslationServices.MachineTranslation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.TranslationServices;

[Guid("3cfc93fe-fc0d-4f46-9304-a74bf0dff524")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class LanguageJob : SPFirstAvailableServiceJobDefinition
{
	public override string DisplayName => ResourceHelper.GetString(LocStringId.LanguageJobTitle);

	public override string Description => ResourceHelper.GetString(LocStringId.LanguageJobDescription);

	public LanguageJob()
	{
	}

	internal LanguageJob(string name, TranslationService service)
		: base(name, (SPService)(object)service)
	{
		Microsoft.Office.ConversionServices.Log.TraceTag(303748u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Info, "Creating new language timer job '{0}' under {1:T}", name, service);
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
	}

	public override void Execute(SPJobState jobState)
	{
		Microsoft.Office.ConversionServices.Log.TraceTag(303749u, Microsoft.Office.ConversionServices.Log.Category.TimerJob, Microsoft.Office.ConversionServices.Log.Level.Info, "Language Job: Begin Execute");
		try
		{
			IEnumerator<SPServiceApplication> enumerator = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPJobDefinition)this).Service.Applications).GetEnumerator();
			if (!enumerator.MoveNext())
			{
				Microsoft.Office.ConversionServices.Log.TraceTag(303750u, Microsoft.Office.ConversionServices.Log.Category.TimerJob, Microsoft.Office.ConversionServices.Log.Level.Info, "Language Job: End Execute: No service applications to update");
				return;
			}
			MicrosoftTranslatorSettings microsoftTranslatorSettings = ((TranslationServiceApplication)(object)enumerator.Current).GetMicrosoftTranslatorSettings();
			Microsoft.Office.ConversionServices.Log.TraceTag(303751u, Microsoft.Office.ConversionServices.Log.Category.TimerJob, Microsoft.Office.ConversionServices.Log.Level.Verbose, "Language Job: Querying language list from Microsoft Translator");
			TranslationServiceSettings translationServiceSettings = new TranslationServiceSettings();
			translationServiceSettings.Throttle = false;
			translationServiceSettings.AutoRetry = false;
			IMachineTranslationServiceProxy machineTranslationServiceProxy = TranslationServiceFactory.CreateMicrosoftTranslatorService(microsoftTranslatorSettings, translationServiceSettings);
			string[] supportedLanguages;
			try
			{
				supportedLanguages = machineTranslationServiceProxy.GetSupportedLanguages();
			}
			finally
			{
				((IDisposable)machineTranslationServiceProxy).Dispose();
			}
			supportedLanguages = FixLanguageList(supportedLanguages);
			foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPJobDefinition)this).Service.Applications)
			{
				TranslationServiceApplication translationServiceApplication = (TranslationServiceApplication)(object)item;
				Microsoft.Office.ConversionServices.Log.TraceTag(303752u, Microsoft.Office.ConversionServices.Log.Category.TimerJob, Microsoft.Office.ConversionServices.Log.Level.Verbose, "Language Job: Updating {0:T}", translationServiceApplication);
				try
				{
					translationServiceApplication.Languages = supportedLanguages;
					((SPPersistedObject)translationServiceApplication).Update();
				}
				catch (SPUpdatedConcurrencyException)
				{
					Microsoft.Office.ConversionServices.Log.TraceTag(303753u, Microsoft.Office.ConversionServices.Log.Category.TimerJob, Microsoft.Office.ConversionServices.Log.Level.Info, "Language Job: SPUpdatedConcurrencyException updating {0:T}", translationServiceApplication);
				}
			}
		}
		catch (Exception ex2)
		{
			Microsoft.Office.ConversionServices.Log.TraceTag(2143123u, Microsoft.Office.ConversionServices.Log.Category.TimerJob, Microsoft.Office.ConversionServices.Log.Level.Error, "Language Job: failed due to exception: {0}", ex2);
			if (!(ex2 is TranslationServiceException))
			{
				throw;
			}
		}
		Microsoft.Office.ConversionServices.Log.TraceTag(303755u, Microsoft.Office.ConversionServices.Log.Category.TimerJob, Microsoft.Office.ConversionServices.Log.Level.Info, "Language Job: End Execute");
	}

	private string[] FixLanguageList(string[] languages)
	{
		List<string> list = new List<string>(languages.Length);
		foreach (string name in languages)
		{
			string text;
			try
			{
				text = CultureInfo.GetCultureInfo(name).Name;
			}
			catch (ArgumentException)
			{
				continue;
			}
			if (text == "zh-CHS")
			{
				text = "zh-Hans";
			}
			else if (text == "zh-CHT")
			{
				text = "zh-Hant";
			}
			list.Add(text);
		}
		return list.ToArray();
	}
}
