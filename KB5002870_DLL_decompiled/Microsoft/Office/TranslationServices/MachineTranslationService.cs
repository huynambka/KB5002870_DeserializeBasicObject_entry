using System;
using System.ServiceModel;
using Microsoft.Office.ConversionServices.Local;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.TranslationServices.MachineTranslation;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.TranslationServices;

internal class MachineTranslationService : ITranslationService
{
	private IMachineTranslationServiceProxy m_proxy;

	private LocalController m_localController;

	private volatile string[] m_languages;

	private volatile string m_appId;

	private volatile string m_category;

	private volatile int m_maxConnectionIdleTime;

	public int MaxSegmentLength
	{
		get
		{
			try
			{
				return m_proxy.MaxSegmentLength;
			}
			catch (TranslationServiceException ex)
			{
				throw ex.ToFaultException();
			}
		}
	}

	public MachineTranslationService()
	{
		TranslationServiceApplication translationServiceApplication = (TranslationServiceApplication)(object)SPIisWebServiceApplication.Current;
		ConversionServiceApplicationHost current = ConversionServiceApplicationHost.GetCurrent(translationServiceApplication);
		current.OnServiceAppChanged += UpdateSettings;
		m_localController = current.LocalController;
		UpdateSettings(translationServiceApplication);
		MicrosoftTranslatorSettings microsoftTranslatorSettings = translationServiceApplication.GetMicrosoftTranslatorSettings();
		microsoftTranslatorSettings.GetAppId = GetAppId;
		microsoftTranslatorSettings.GetCategory = GetCategory;
		microsoftTranslatorSettings.GetMaxIdleTime = GetMaxIdleTime;
		m_proxy = TranslationServiceFactory.CreateMicrosoftTranslatorService(microsoftTranslatorSettings, new TranslationServiceSettings
		{
			Languages = new LanguageSelector(GetSupportedLanguages)
		});
	}

	public IAsyncResult BeginTranslate(string sourceLanguage, string targetLanguage, string textSegment, AsyncCallback callback, object state)
	{
		if (!(m_localController.WorkerProcessManager.GetConversionSession(OperationContext.Current.SessionId) is LocalConversionItem localConversionItem))
		{
			throw new InvalidOperationException();
		}
		localConversionItem.TranslationRequestCount++;
		try
		{
			return m_proxy.BeginTranslate(sourceLanguage, targetLanguage, textSegment, callback, state);
		}
		catch (TranslationServiceException ex)
		{
			throw ex.ToFaultException();
		}
	}

	public string EndTranslate(IAsyncResult asyncResult)
	{
		try
		{
			return m_proxy.EndTranslate(asyncResult);
		}
		catch (TranslationServiceException ex)
		{
			throw ex.ToFaultException();
		}
	}

	private void UpdateSettings(TranslationServiceApplication serviceApp)
	{
		m_languages = serviceApp.Languages;
		m_appId = serviceApp.AppId;
		m_category = serviceApp.MachineTranslationCategory;
		m_maxConnectionIdleTime = serviceApp.MaximumConnectionIdleTime;
	}

	private string[] GetSupportedLanguages()
	{
		return m_languages;
	}

	private string GetAppId()
	{
		return m_appId;
	}

	private string GetCategory()
	{
		return m_category;
	}

	private int GetMaxIdleTime()
	{
		return m_maxConnectionIdleTime;
	}
}
