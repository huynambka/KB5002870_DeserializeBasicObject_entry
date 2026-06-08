using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncStreamJob/response")]
internal sealed class AddSyncStreamJobResponse
{
	private int? m_ErrorCode;

	private byte[] m_outputStreamInBytes;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncStreamJob/response")]
	public int? ErrorCode
	{
		get
		{
			return m_ErrorCode;
		}
		set
		{
			m_ErrorCode = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncStreamJob/response")]
	public byte[] OutputStreamInBytes
	{
		get
		{
			return m_outputStreamInBytes;
		}
		set
		{
			m_outputStreamInBytes = value;
		}
	}
}
