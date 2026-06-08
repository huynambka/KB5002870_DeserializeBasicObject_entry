using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncStreamOutputBytes/response")]
internal sealed class GetSyncStreamOutputBytesResponse
{
	private bool m_moreBytesToReceive;

	private byte[] m_outputStreamBytes;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncStreamOutputBytes/response")]
	public bool MoreBytesToReceive
	{
		get
		{
			return m_moreBytesToReceive;
		}
		set
		{
			m_moreBytesToReceive = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncStreamOutputBytes/response")]
	public byte[] OutputStreamBytes
	{
		get
		{
			return m_outputStreamBytes;
		}
		set
		{
			m_outputStreamBytes = value;
		}
	}
}
