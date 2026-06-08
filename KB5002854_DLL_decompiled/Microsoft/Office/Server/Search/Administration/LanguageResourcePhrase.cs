using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LanguageResourcePhrase
{
	internal const int MaxPhraseLength = 128;

	private PhraseKey _key;

	private LanguageResourceType _type;

	private string _author;

	private DateTime _created;

	private CultureInfo _culture;

	private RankingManager _parent;

	private bool _isDeleted;

	private string LogPrefix => $"'{_parent.GetSearchApplicationName()}', language resource phrase '{_key.Phrase}': ";

	[DataMember]
	public PhraseKey Key
	{
		get
		{
			ThrowIfDeleted();
			return _key;
		}
		private set
		{
			_key = value;
		}
	}

	public string Phrase
	{
		get
		{
			ThrowIfDeleted();
			return _key.Phrase;
		}
	}

	public string Mapping
	{
		get
		{
			ThrowIfDeleted();
			return _key.Mapping;
		}
	}

	[DataMember]
	public string Author
	{
		get
		{
			ThrowIfDeleted();
			return _author;
		}
		private set
		{
			_author = value;
		}
	}

	[DataMember]
	public DateTime Created
	{
		get
		{
			ThrowIfDeleted();
			return _created;
		}
		private set
		{
			_created = value;
		}
	}

	[DataMember]
	public LanguageResourceType Type
	{
		get
		{
			ThrowIfDeleted();
			return _type;
		}
		private set
		{
			_type = value;
		}
	}

	[DataMember]
	public CultureInfo Culture
	{
		get
		{
			ThrowIfDeleted();
			return _culture;
		}
		private set
		{
			_culture = value;
		}
	}

	public Guid SiteId
	{
		get
		{
			ThrowIfDeleted();
			return _key.SiteId;
		}
	}

	public Guid WebId
	{
		get
		{
			ThrowIfDeleted();
			return _key.WebId;
		}
	}

	public Guid TenantId
	{
		get
		{
			ThrowIfDeleted();
			return _key.TenantId;
		}
	}

	public Guid SourceId
	{
		get
		{
			ThrowIfDeleted();
			return _key.SourceId;
		}
	}

	private void ThrowIfDeleted()
	{
		if (_isDeleted)
		{
			ULS.SendTraceTag(1684878134u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Using deleted object");
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectDeletedException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.LanguageResourcePhrase_Name),
				_key.Phrase
			}));
		}
	}

	internal LanguageResourcePhrase(RankingManager parent, LanguageResourceType type, int locale, string phrase, Guid sourceId, string mapping, string author, DateTime created)
	{
		if (phrase.Length > 128)
		{
			throw new ArgumentOutOfRangeException("phrase");
		}
		_parent = parent;
		_type = type;
		_culture = new CultureInfo(locale);
		_key = new PhraseKey(parent.Owner.SPSiteSubscriptionId, parent.Owner.SPSiteId, parent.Owner.SPWebId, sourceId, phrase, mapping);
		_author = author;
		_created = created;
		_isDeleted = false;
	}

	internal LanguageResourcePhrase(RankingManager parent, LanguageResourceType type, int locale, string phrase, Guid tenantId, Guid siteId, Guid webId, Guid sourceId, string mapping, string author, DateTime created)
	{
		if (phrase.Length > 128)
		{
			throw new ArgumentOutOfRangeException("phrase");
		}
		_parent = parent;
		_type = type;
		_culture = new CultureInfo(locale);
		_key = new PhraseKey(tenantId, siteId, webId, sourceId, phrase, mapping);
		_author = author;
		_created = created;
		_isDeleted = false;
	}

	public void Delete()
	{
		ULS.SendTraceTag(1684878135u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "deleting language resource phrase");
		_parent.LanguageResources.GetLanguageResourceByCulture(_culture).InternalRemovePhrase(this);
		_parent.RemoveLanguageResourcePhrase(this);
		_isDeleted = true;
	}
}
