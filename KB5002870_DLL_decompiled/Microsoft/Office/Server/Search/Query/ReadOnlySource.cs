using System;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query;

public class ReadOnlySource : ISource
{
	private SourceRecord _source;

	public Guid Id => _source.Id;

	public bool Active => _source.Active;

	public bool HasPermissionToReadAuthInfo => _source.HasPermissionToReadAuthInfo;

	public AuthenticationInformation AuthInfo
	{
		get
		{
			_source.ThrowIfNotPermittedToAccessAuthInfo();
			return _source.AuthInfo;
		}
	}

	public bool BuiltIn => _source.BuiltIn;

	public int ConnectionTimeout => _source.ConnectionTimeout;

	public string ConnectionUrlTemplate => _source.ConnectionUrlTemplate;

	public DateTime CreatedDate => _source.CreatedDate;

	public string Description => _source.Description;

	public int IndexOffset => _source.IndexOffset;

	public DateTime LastModifiedDate => _source.LastModifiedDate;

	public int MaximumResponseLength => _source.MaximumResponseLength;

	public string Name => _source.Name;

	public SearchObjectOwner Owner => _source.Owner;

	public Guid ProviderId => _source.ProviderId;

	public QueryTransform QueryTransform => _source.QueryTransform;

	internal ReadOnlySource(SourceRecord record)
	{
		_source = record;
	}
}
