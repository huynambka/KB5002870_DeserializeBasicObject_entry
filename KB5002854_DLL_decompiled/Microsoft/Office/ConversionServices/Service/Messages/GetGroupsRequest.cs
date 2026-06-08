using System;
using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/getGroups")]
internal sealed class GetGroupsRequest
{
	private ulong m_jobId;

	private Guid? m_partitionId;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getGroups")]
	public Guid? PartitionId
	{
		get
		{
			return m_partitionId;
		}
		set
		{
			m_partitionId = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getGroups")]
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
