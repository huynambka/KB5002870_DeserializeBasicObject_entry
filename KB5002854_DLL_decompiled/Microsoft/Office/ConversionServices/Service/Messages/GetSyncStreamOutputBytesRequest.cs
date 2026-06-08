using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncStreamOutputBytes")]
internal sealed class GetSyncStreamOutputBytesRequest
{
	private ulong m_jobId;

	private int m_bytesReceived;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncStreamOutputBytes")]
	public ulong JobId
	{
		get
		{
			return m_jobId;
		}
		set
		{
			m_jobId = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncStreamOutputBytes")]
	public int BytesReceived
	{
		get
		{
			return m_bytesReceived;
		}
		set
		{
			m_bytesReceived = value;
		}
	}
}
