using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Server;

[DataContract]
public sealed class EcsVersion
{
	private string m_version;

	[DataMember]
	public string Version
	{
		get
		{
			return m_version;
		}
		set
		{
			m_version = value;
		}
	}
}
