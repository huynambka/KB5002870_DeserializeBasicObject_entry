using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "QueryPersonalizationData", ServerTypeId = "{28D79F49-820A-4d51-BB2A-3309B3F4C54D}")]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class QueryPersonalizationData : ICloneable
{
	private Guid _guidUserId;

	[DataMember]
	public Guid UserId
	{
		get
		{
			return _guidUserId;
		}
		set
		{
			_guidUserId = value;
		}
	}

	public QueryPersonalizationData()
		: this(Guid.Empty)
	{
	}

	public QueryPersonalizationData(Guid guidUserId)
	{
		_guidUserId = guidUserId;
	}

	[ClientCallable]
	public QueryPersonalizationData(string guidUserIdString)
	{
		_guidUserId = Guid.Parse(guidUserIdString);
	}

	public object Clone()
	{
		QueryPersonalizationData queryPersonalizationData = new QueryPersonalizationData();
		queryPersonalizationData.UserId = UserId;
		return queryPersonalizationData;
	}

	public override string ToString()
	{
		return UserId.ToString();
	}
}
