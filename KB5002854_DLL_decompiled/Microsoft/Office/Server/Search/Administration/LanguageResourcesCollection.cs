using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class LanguageResourcesCollection : IEnumerable
{
	private Dictionary<CultureInfo, LanguageResource> _languageResources;

	private RankingManager _parent;

	private bool _isPopulated;

	private ReaderWriterLock _rwLock = new ReaderWriterLock();

	public LanguageResource this[string strLocaleName]
	{
		get
		{
			Populate();
			return GetLanguageResourceByCulture(new CultureInfo(strLocaleName));
		}
	}

	public LanguageResource this[int locale]
	{
		get
		{
			Populate();
			return GetLanguageResourceByCulture(new CultureInfo(locale));
		}
	}

	public int Count
	{
		get
		{
			Populate();
			return _languageResources.Count;
		}
	}

	internal void Populate()
	{
		try
		{
			_rwLock.AcquireReaderLock(-1);
			if (_isPopulated)
			{
				return;
			}
			LockCookie lockCookie = _rwLock.UpgradeToWriterLock(-1);
			if (_isPopulated)
			{
				return;
			}
			try
			{
				List<int> languageResources = _parent.GetLanguageResources();
				foreach (int item in languageResources)
				{
					_parent.LanguageResources.InternalAddLanguageResource(item);
				}
				_isPopulated = true;
			}
			finally
			{
				_rwLock.DowngradeFromWriterLock(ref lockCookie);
			}
		}
		finally
		{
			_rwLock.ReleaseReaderLock();
		}
	}

	internal LanguageResourcesCollection(RankingManager parent)
	{
		_parent = parent;
		_languageResources = new Dictionary<CultureInfo, LanguageResource>();
		_isPopulated = false;
	}

	internal CultureInfo[] GetCultures()
	{
		Populate();
		try
		{
			_rwLock.AcquireReaderLock(-1);
			CultureInfo[] array = new CultureInfo[_languageResources.Count];
			_languageResources.Keys.CopyTo(array, 0);
			return array;
		}
		finally
		{
			_rwLock.ReleaseReaderLock();
		}
	}

	internal void InternalAddLanguageResource(int locale)
	{
		CultureInfo culture = new CultureInfo(locale);
		LanguageResource languageResource = new LanguageResource(_parent, culture);
		_languageResources.Add(languageResource.Culture, languageResource);
	}

	internal LanguageResource GetLanguageResourceByCulture(CultureInfo culture)
	{
		try
		{
			_rwLock.AcquireReaderLock(-1);
			if (_languageResources.ContainsKey(culture))
			{
				return _languageResources[culture];
			}
			LockCookie lockCookie = _rwLock.UpgradeToWriterLock(-1);
			if (_languageResources.ContainsKey(culture))
			{
				return _languageResources[culture];
			}
			try
			{
				LanguageResource languageResource = new LanguageResource(_parent, culture);
				_languageResources.Add(languageResource.Culture, languageResource);
				return languageResource;
			}
			finally
			{
				_rwLock.DowngradeFromWriterLock(ref lockCookie);
			}
		}
		finally
		{
			_rwLock.ReleaseReaderLock();
		}
	}

	internal void InternalAddPhrase(LanguageResourcePhrase phrase)
	{
		LanguageResource languageResource = _languageResources[phrase.Culture];
		languageResource.InternalAddPhrase(phrase);
	}

	public IEnumerator GetEnumerator()
	{
		Populate();
		return new LanguageResourcesEnumerator(this);
	}
}
