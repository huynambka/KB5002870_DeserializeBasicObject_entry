using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.TranslationServices.MachineTranslation;
using Microsoft.Office.TranslationServices.Messages;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.TranslationServices;

[Guid("19461170-b901-41c5-982a-513245ffab0f")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[TranslationServiceApplicationProxyBackup]
public sealed class TranslationServiceApplicationProxy : ConversionServiceApplicationProxy
{
	private HashSet<string> m_supportedFileExtensions;

	private string[] m_supportedLanguages;

	private LanguageSelector m_languageSelector;

	private int m_maxBinaryFileSize;

	private int m_maxTextFileSize;

	private DateTime m_configurationCacheTime = DateTime.MinValue;

	private DateTime m_languageSelectorCacheTime = DateTime.MinValue;

	private volatile bool m_cacheInitialized;

	private static readonly TimeSpan sm_cacheExpirationTime = TimeSpan.FromMinutes(5.0);

	public new int MaximumGroupSize
	{
		get
		{
			return base.MaximumGroupSize;
		}
		set
		{
			base.MaximumGroupSize = value;
		}
	}

	public new int MaximumItemCount
	{
		get
		{
			return base.MaximumItemCount;
		}
		set
		{
			base.MaximumItemCount = value;
		}
	}

	public override string TypeName => ResourceHelper.GetString(LocStringId.ServiceAppProxyTypeName);

	protected override ConversionServiceApplication ServiceApp
	{
		get
		{
			TranslationService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<TranslationService>();
			return ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<TranslationServiceApplication>(((SPPersistedObject)this).Name);
		}
	}

	public TranslationServiceApplicationProxy()
	{
	}

	internal TranslationServiceApplicationProxy(string name, TranslationServiceProxy serviceProxy, Uri serviceApplicationAddress)
		: base(name, (SPIisWebServiceProxy)(object)serviceProxy, serviceApplicationAddress)
	{
	}

	internal IEnumerable<string> EnumerateSupportedFileExtensions()
	{
		EnsureConfiguration();
		return m_supportedFileExtensions;
	}

	internal bool IsFileExtensionSupported(string extension)
	{
		if (extension == null)
		{
			throw new ArgumentNullException("extension");
		}
		EnsureConfiguration();
		return m_supportedFileExtensions.Contains(extension.ToLowerInvariant());
	}

	internal IEnumerable<CultureInfo> EnumerateSupportedLanguages()
	{
		EnsureConfiguration();
		return EnumerateSupportedLanguages(m_supportedLanguages);
	}

	private IEnumerable<CultureInfo> EnumerateSupportedLanguages(string[] languages)
	{
		try
		{
			foreach (string language in languages)
			{
				CultureInfo culture = null;
				try
				{
					culture = CultureInfo.GetCultureInfo(language);
				}
				catch (CultureNotFoundException)
				{
				}
				if (culture != null)
				{
					yield return culture;
				}
			}
		}
		finally
		{
		}
	}

	internal bool IsLanguageSupported(CultureInfo language)
	{
		return GetLanguageSelector().GetSupportedLanguage(language.Name) != null;
	}

	internal int GetMaxFileSize(string extension)
	{
		extension = extension.ToLowerInvariant();
		EnsureConfiguration();
		if (!m_supportedFileExtensions.Contains(extension))
		{
			return 0;
		}
		if (!TranslationService.IsBinaryFileExtension(extension))
		{
			return m_maxTextFileSize;
		}
		return m_maxBinaryFileSize;
	}

	internal void EnsureConfiguration()
	{
		DateTime now = DateTime.Now;
		if (m_cacheInitialized && now.Subtract(m_configurationCacheTime).CompareTo(sm_cacheExpirationTime) < 0)
		{
			return;
		}
		lock (this)
		{
			if (now.Subtract(m_configurationCacheTime).CompareTo(sm_cacheExpirationTime) >= 0)
			{
				ThrowIfNotValid(checkOnline: true);
				Microsoft.Office.ConversionServices.Log.TraceTag(86097u, Microsoft.Office.ConversionServices.Log.Category.ObjectModel, Microsoft.Office.ConversionServices.Log.Level.Verbose, "{0:T}: GetConfiguration", this);
				GetConfigurationResponse response = null;
				Stopwatch stopwatch = null;
				ExecuteOnChannel(delegate(ITranslationServiceApplication channel)
				{
					stopwatch = Microsoft.Office.ConversionServices.Log.StartPerfStopwatch();
					response = channel.GetConfiguration(new GetConfigurationRequest());
					stopwatch.Stop();
				});
				Microsoft.Office.ConversionServices.Log.TraceTag(86098u, Microsoft.Office.ConversionServices.Log.Category.ObjectModel, Microsoft.Office.ConversionServices.Log.Level.Verbose, "{0:T}: GetConfiguration complete; time={1:N} ms", this, stopwatch.ElapsedMilliseconds);
				m_supportedLanguages = response.Languages;
				m_supportedFileExtensions = new HashSet<string>(response.Extensions);
				m_maxBinaryFileSize = response.MaxBinaryFileSize;
				m_maxTextFileSize = response.MaxTextFileSize;
				m_configurationCacheTime = now;
				m_cacheInitialized = true;
			}
		}
	}

	internal LanguageSelector GetLanguageSelector()
	{
		EnsureConfiguration();
		if (m_languageSelector == null || !m_languageSelectorCacheTime.Equals(m_configurationCacheTime))
		{
			lock (this)
			{
				if (m_languageSelector == null || !m_languageSelectorCacheTime.Equals(m_configurationCacheTime))
				{
					m_languageSelector = new LanguageSelector(m_supportedLanguages);
					m_languageSelectorCacheTime = m_configurationCacheTime;
				}
			}
		}
		return m_languageSelector;
	}
}
