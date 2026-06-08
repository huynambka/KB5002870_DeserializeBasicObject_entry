using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/submitJob")]
internal sealed class SubmitJobRequest
{
	private ulong m_jobId;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/submitJob")]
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
}
