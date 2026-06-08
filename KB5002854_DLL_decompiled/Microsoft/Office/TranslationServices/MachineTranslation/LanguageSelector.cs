using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal sealed class LanguageSelector
{
	private HashSet<string> m_supportedLanguages;

	private Dictionary<string, string> m_languages;

	private ReaderWriterLockSlim m_lock;

	private Func<string[]> m_supportedLanguagesCallback;

	private DateTime m_lastRefresh;

	public LanguageSelector(Func<string[]> supportedLanguagesCallback)
	{
		m_lock = new ReaderWriterLockSlim();
		m_supportedLanguagesCallback = supportedLanguagesCallback;
		DateTime now = DateTime.Now;
		m_lastRefresh = now;
		Initialize(supportedLanguagesCallback());
	}

	public LanguageSelector(string[] supportedLanguages)
	{
		m_lock = new ReaderWriterLockSlim();
		m_supportedLanguagesCallback = null;
		Initialize(supportedLanguages);
	}

	public string GetSupportedLanguage(string language)
	{
		DateTime lastRefresh = m_lastRefresh;
		string supportedLanguageNoRefresh = GetSupportedLanguageNoRefresh(language);
		if (supportedLanguageNoRefresh == null && m_supportedLanguagesCallback != null && DateTime.Now.Subtract(lastRefresh).TotalSeconds > 60.0)
		{
			m_lock.EnterWriteLock();
			try
			{
				if (DateTime.Now.Subtract(m_lastRefresh).TotalSeconds > 60.0)
				{
					string[] supportedLanguages = m_supportedLanguagesCallback();
					if (NeedsRefresh(supportedLanguages))
					{
						Initialize(supportedLanguages);
					}
					DateTime now = DateTime.Now;
					m_lastRefresh = now;
				}
			}
			finally
			{
				m_lock.ExitWriteLock();
			}
			supportedLanguageNoRefresh = GetSupportedLanguageNoRefresh(language);
		}
		return supportedLanguageNoRefresh;
	}

	private void Initialize(string[] supportedLanguages)
	{
		m_supportedLanguages = new HashSet<string>();
		m_languages = new Dictionary<string, string>(supportedLanguages.Length);
		for (int i = 0; i < (nint)supportedLanguages.LongLength; i++)
		{
			string name = supportedLanguages[i];
			try
			{
				m_supportedLanguages.Add(CultureInfo.GetCultureInfo(name).Name);
			}
			catch (CultureNotFoundException)
			{
			}
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool NeedsRefresh(string[] supportedLanguages)
	{
		int num = 0;
		if (0 < (nint)supportedLanguages.LongLength)
		{
			do
			{
				string item = supportedLanguages[num];
				if (m_supportedLanguages.Contains(item))
				{
					num++;
					continue;
				}
				return true;
			}
			while (num < (nint)supportedLanguages.LongLength);
		}
		return false;
	}

	private string GetSupportedLanguageNoRefresh(string language)
	{
		string value = null;
		m_lock.EnterReadLock();
		try
		{
			if (m_languages.TryGetValue(language, out value))
			{
				return value;
			}
		}
		finally
		{
			m_lock.ExitReadLock();
		}
		m_lock.EnterWriteLock();
		try
		{
			if (m_languages.TryGetValue(language, out value))
			{
				return value;
			}
			value = GetSupportedLanguageNoCache(language);
			m_languages[language] = value;
			return value;
		}
		finally
		{
			m_lock.ExitWriteLock();
		}
	}

	private string GetSupportedLanguageNoCache(string language)
	{
		CultureInfo cultureInfo = null;
		try
		{
			cultureInfo = CultureInfo.GetCultureInfo(language);
		}
		catch (CultureNotFoundException)
		{
			return null;
		}
		do
		{
			if (!m_supportedLanguages.Contains(cultureInfo.Name))
			{
				cultureInfo = cultureInfo.Parent;
				continue;
			}
			return cultureInfo.Name;
		}
		while (!cultureInfo.Equals(CultureInfo.InvariantCulture));
		return null;
	}
}
