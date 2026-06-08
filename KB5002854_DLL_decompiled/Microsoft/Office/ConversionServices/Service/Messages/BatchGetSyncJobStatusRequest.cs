using System.Collections.Generic;
using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncJobStatus")]
internal sealed class BatchGetSyncJobStatusRequest
{
	private ICollection<ulong> m_JobIds;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getSyncJobStatus")]
	public ICollection<ulong> JobIds
	{
		get
		{
			return m_JobIds;
		}
		set
		{
			m_JobIds = value;
		}
	}
}
