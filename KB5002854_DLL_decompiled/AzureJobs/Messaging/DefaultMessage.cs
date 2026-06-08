using System.Runtime.Serialization;

namespace AzureJobs.Messaging;

[DataContract]
public class DefaultMessage : AbstractMessage
{
	[DataMember(Name = "message")]
	private string m_message;

	[DataMember(Name = "content")]
	public override string Content
	{
		get
		{
			return m_message;
		}
		set
		{
			m_message = value;
		}
	}

	public DefaultMessage(string message)
	{
		m_message = message;
	}

	public override string ToString()
	{
		return m_message;
	}
}
