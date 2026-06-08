using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

[DataContract]
public class SPReplica
{
	private SPAvailabilityGroup Group;

	private string m_name;

	public string Name => m_name;

	public bool Synchronous => Group.ReplicaIsSynchronous(Name);

	public SPReplica(string name, SPAvailabilityGroup parent)
	{
		m_name = name;
		Group = parent;
	}
}
