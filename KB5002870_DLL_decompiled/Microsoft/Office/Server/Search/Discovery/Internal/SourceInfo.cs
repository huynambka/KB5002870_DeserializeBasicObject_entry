using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

[DataContract(Name = "SourceInfo")]
internal class SourceInfo
{
	private string sourceId;

	private string sourceGroupId;

	private string sourceGroupKeywordQuery;

	private string sourceGroupProperties;

	private string sourceFederationId;

	private string sourceFederationEndPoint;

	[DataMember]
	public string SourceId
	{
		get
		{
			return sourceId;
		}
		set
		{
			sourceId = value;
		}
	}

	[DataMember]
	public string SourceGroupId
	{
		get
		{
			return sourceGroupId;
		}
		set
		{
			sourceGroupId = value;
		}
	}

	[DataMember]
	public string SourceGroupKeywordQuery
	{
		get
		{
			return sourceGroupKeywordQuery;
		}
		set
		{
			sourceGroupKeywordQuery = value;
		}
	}

	[DataMember]
	public string SourceGroupProperties
	{
		get
		{
			return sourceGroupProperties;
		}
		set
		{
			sourceGroupProperties = value;
		}
	}

	[DataMember]
	public string SourceFederationId
	{
		get
		{
			return sourceFederationId;
		}
		set
		{
			sourceFederationId = value;
		}
	}

	[DataMember]
	public string SourceFederationEndPoint
	{
		get
		{
			return sourceFederationEndPoint;
		}
		set
		{
			sourceFederationEndPoint = value;
		}
	}
}
