using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[DataContract]
public sealed class ServerHealthInformation
{
	private float m_health;

	private ServerStateFlags m_stateFlags;

	[DataMember]
	public ServerStateFlags StateFlags
	{
		get
		{
			return m_stateFlags;
		}
		set
		{
			m_stateFlags = value;
		}
	}

	[DataMember]
	public float HealthScore
	{
		get
		{
			return m_health;
		}
		set
		{
			m_health = value;
		}
	}
}
