using System;
using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobs")]
internal sealed class GetJobsRequest
{
	private Guid? m_partitionId;

	private byte[] m_userToken;

	private bool m_activeOnly;

	private bool m_submittedOnly;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobs")]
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobs")]
	public byte[] UserToken
	{
		get
		{
			return m_userToken;
		}
		set
		{
			m_userToken = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobs")]
	public bool ActiveOnly
	{
		get
		{
			return m_activeOnly;
		}
		set
		{
			m_activeOnly = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobs")]
	public bool SubmittedOnly
	{
		get
		{
			return m_submittedOnly;
		}
		set
		{
			m_submittedOnly = value;
		}
	}
}
