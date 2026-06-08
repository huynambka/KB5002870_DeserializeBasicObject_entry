using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTopologyWebServiceApplicationFault
{
	private string m_FaultReason;

	[DataMember]
	public string FaultReason
	{
		get
		{
			return m_FaultReason;
		}
		set
		{
			m_FaultReason = value;
		}
	}

	public SPTopologyWebServiceApplicationFault(string reason)
	{
		m_FaultReason = reason;
	}
}
