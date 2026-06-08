using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public class ConsumerInfo
{
	private List<DisplayGroupMembership> displayGroupMemberships;

	private long lastRefreshTimeStamp;

	private List<ScopeInfo> consumerScopes;

	private List<DisplayGroupInfo> consumerDisplayGroups;

	[DataMember]
	public List<DisplayGroupMembership> DisplayGroupMemberships
	{
		get
		{
			return displayGroupMemberships;
		}
		set
		{
			displayGroupMemberships = value;
		}
	}

	[DataMember]
	public long LastRefreshTimeStamp
	{
		get
		{
			return lastRefreshTimeStamp;
		}
		set
		{
			lastRefreshTimeStamp = value;
		}
	}

	[DataMember]
	public List<ScopeInfo> ConsumerScopes
	{
		get
		{
			return consumerScopes;
		}
		set
		{
			consumerScopes = value;
		}
	}

	[DataMember]
	public List<DisplayGroupInfo> ConsumerDisplayGroups
	{
		get
		{
			return consumerDisplayGroups;
		}
		set
		{
			consumerDisplayGroups = value;
		}
	}
}
