using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncJob/response")]
internal sealed class AddSyncJobResponse
{
	private int? m_ErrorCode;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncJob/response")]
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
}
