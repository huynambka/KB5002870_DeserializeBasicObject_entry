using System.Collections.Generic;
using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobs/response")]
internal sealed class GetJobsResponse
{
	private ICollection<GetJobsJob> m_jobs;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobs/response")]
	public ICollection<GetJobsJob> Jobs
	{
		get
		{
			return m_jobs;
		}
		set
		{
			m_jobs = value;
		}
	}
}
