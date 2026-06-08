using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public class DisplayGroupMembership
{
	private int displayGroupId;

	private int scopeId;

	[DataMember]
	public int DisplayGroupId
	{
		get
		{
			return displayGroupId;
		}
		set
		{
			displayGroupId = value;
		}
	}

	[DataMember]
	public int ScopeId
	{
		get
		{
			return scopeId;
		}
		set
		{
			scopeId = value;
		}
	}
}
