using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class LanguageResourcePhraseList : IEnumerable
{
	private Dictionary<PhraseKey, LanguageResourcePhrase> _phraseList;

	private LanguageResource _languageResource;

	private RankingManager _parent;

	private LanguageResourceType _type;

	private ReaderWriterLock _rwLock = new ReaderWriterLock();

	private bool _isPopulated;

	internal LanguageResourceType Type => _type;

	public int Count => _phraseList.Count;

	public LanguageResourcePhrase this[PhraseKey phraseKey]
	{
		get
		{
			Populate();
			try
			{
				_rwLock.AcquireReaderLock(-1);
				return _phraseList[phraseKey];
			}
			finally
			{
				_rwLock.ReleaseReaderLock();
			}
		}
	}

	internal LanguageResourcePhraseList(RankingManager parent, LanguageResource languageResource, LanguageResourceType type)
	{
		_parent = parent;
		_languageResource = languageResource;
		_type = type;
		_phraseList = new Dictionary<PhraseKey, LanguageResourcePhrase>();
	}

	internal void InternalAdd(LanguageResourcePhrase phrase)
	{
		if (!_phraseList.ContainsKey(phrase.Key))
		{
			_phraseList.Add(phrase.Key, phrase);
		}
	}

	internal void InternalRemove(LanguageResourcePhrase phrase)
	{
		_phraseList.Remove(phrase.Key);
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
				List<LanguageResourcePhrase> languagePhrases = _parent.GetLanguagePhrases(_type, _languageResource.Culture);
				foreach (LanguageResourcePhrase item in languagePhrases)
				{
					_parent.LanguageResources.InternalAddPhrase(item);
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

	internal PhraseKey[] GetPhraseKeys()
	{
		try
		{
			_rwLock.AcquireReaderLock(-1);
			PhraseKey[] array = new PhraseKey[_phraseList.Count];
			_phraseList.Keys.CopyTo(array, 0);
			return array;
		}
		finally
		{
			_rwLock.ReleaseReaderLock();
		}
	}

	public LanguageResourcePhrase AddPhrase(Guid sourceId, string strPhrase, string strMapping)
	{
		string name = WindowsIdentity.GetCurrent().Name;
		return AddPhrase(sourceId, strPhrase, strMapping, name);
	}

	public LanguageResourcePhrase AddPhrase(Guid sourceId, string strPhrase, string strMapping, string strAuthor)
	{
		Populate();
		try
		{
			_rwLock.AcquireWriterLock(-1);
			LanguageResourcePhrase languageResourcePhrase = new LanguageResourcePhrase(_parent, _type, _languageResource.Culture.LCID, strPhrase.Trim(), sourceId, strMapping, strAuthor, DateTime.UtcNow);
			if (!_phraseList.ContainsKey(languageResourcePhrase.Key))
			{
				_phraseList.Add(languageResourcePhrase.Key, languageResourcePhrase);
				_parent.AddLanguageResourcePhrase(languageResourcePhrase);
				return languageResourcePhrase;
			}
			return null;
		}
		finally
		{
			_rwLock.ReleaseWriterLock();
		}
	}

	public IEnumerator GetEnumerator()
	{
		Populate();
		return new PhrasesEnumerator(this);
	}

	public bool TryGetPhrase(PhraseKey phraseKey, out LanguageResourcePhrase phrase)
	{
		Populate();
		try
		{
			_rwLock.AcquireReaderLock(-1);
			return _phraseList.TryGetValue(phraseKey, out phrase);
		}
		finally
		{
			_rwLock.ReleaseReaderLock();
		}
	}

	public void RemoveAllPhrases()
	{
		Populate();
		try
		{
			_rwLock.AcquireWriterLock(-1);
			foreach (KeyValuePair<PhraseKey, LanguageResourcePhrase> phrase in _phraseList)
			{
				_parent.RemoveLanguageResourcePhrase(phrase.Value);
			}
			_phraseList.Clear();
		}
		finally
		{
			_rwLock.ReleaseWriterLock();
		}
	}
}
