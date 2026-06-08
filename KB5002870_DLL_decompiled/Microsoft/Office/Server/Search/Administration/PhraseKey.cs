using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PhraseKey
{
	private string _phrase;

	private Guid _tenantId;

	private Guid _siteId;

	private Guid _webId;

	private Guid _sourceId;

	private string _mapping;

	[DataMember]
	public Guid TenantId
	{
		get
		{
			return _tenantId;
		}
		private set
		{
			_tenantId = value;
		}
	}

	[DataMember]
	public string Phrase
	{
		get
		{
			return _phrase;
		}
		private set
		{
			_phrase = value;
		}
	}

	[DataMember]
	public string Mapping
	{
		get
		{
			return _mapping;
		}
		private set
		{
			_mapping = value.Trim();
		}
	}

	[DataMember]
	public Guid SiteId
	{
		get
		{
			return _siteId;
		}
		private set
		{
			_siteId = value;
		}
	}

	[DataMember]
	public Guid WebId
	{
		get
		{
			return _webId;
		}
		private set
		{
			_webId = value;
		}
	}

	[DataMember]
	public Guid SourceId
	{
		get
		{
			return _sourceId;
		}
		private set
		{
			_sourceId = value;
		}
	}

	internal PhraseKey(Guid tenantId, Guid siteId, Guid webId, Guid sourceId, string phrase, string mapping)
	{
		_tenantId = tenantId;
		_siteId = siteId;
		_webId = webId;
		_sourceId = sourceId;
		_phrase = phrase;
		_mapping = mapping.Trim();
	}

	internal PhraseKey(Guid tenantId, Guid siteId, Guid webId, Guid sourceId, string phrase)
	{
		_tenantId = tenantId;
		_siteId = siteId;
		_webId = webId;
		_sourceId = sourceId;
		_phrase = phrase;
		_mapping = string.Empty;
	}

	public override int GetHashCode()
	{
		if (_tenantId.GetHashCode() + _siteId.GetHashCode() + _webId.GetHashCode() + _sourceId.GetHashCode() + _phrase.GetHashCode() + _mapping.Length <= 0)
		{
			return 0;
		}
		return _mapping.GetHashCode();
	}

	public override bool Equals(object other)
	{
		PhraseKey phraseKey = other as PhraseKey;
		if (_tenantId == phraseKey._tenantId && _siteId == phraseKey._siteId && _webId == phraseKey._webId && _sourceId == phraseKey._sourceId && _phrase == phraseKey._phrase)
		{
			return _mapping == phraseKey._mapping;
		}
		return false;
	}
}
