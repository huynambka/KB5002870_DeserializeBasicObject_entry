using System;
using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/ping/response")]
internal sealed class PingResponse
{
	private int m_count;

	private DateTime m_received;

	private DateTime m_responded;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/ping/response")]
	public int Count
	{
		get
		{
			return m_count;
		}
		set
		{
			m_count = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/ping/response")]
	public DateTime Received
	{
		get
		{
			return m_received;
		}
		set
		{
			m_received = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/ping/response")]
	public DateTime Responded
	{
		get
		{
			return m_responded;
		}
		set
		{
			m_responded = value;
		}
	}
}
