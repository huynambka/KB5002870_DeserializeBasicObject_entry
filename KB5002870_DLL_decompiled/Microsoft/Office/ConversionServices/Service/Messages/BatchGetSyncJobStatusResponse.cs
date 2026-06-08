using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncJobStatus/response")]
internal sealed class BatchGetSyncJobStatusResponse
{
	private int?[] m_errorCodes;

	private ulong[] m_jobIds;

	private byte[][] m_outputStreamsInBytes;

	private bool m_MoreBytesToReceive;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncJobStatus/response")]
	public bool MoreBytesToReceive
	{
		get
		{
			return m_MoreBytesToReceive;
		}
		set
		{
			m_MoreBytesToReceive = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncJobStatus/response")]
	public int?[] ErrorCodes
	{
		get
		{
			return m_errorCodes;
		}
		set
		{
			m_errorCodes = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncJobStatus/response")]
	public ulong[] JobIds
	{
		get
		{
			return m_jobIds;
		}
		set
		{
			m_jobIds = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncJobStatus/response")]
	public byte[][] OutputStreamsInBytes
	{
		get
		{
			return m_outputStreamsInBytes;
		}
		set
		{
			m_outputStreamsInBytes = value;
		}
	}
}
