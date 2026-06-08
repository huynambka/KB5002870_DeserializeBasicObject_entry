using System;
using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/getItems")]
internal sealed class GetItemsRequest
{
	private ulong m_jobId;

	private short m_groupId;

	private Guid? m_partitionId;

	private bool m_notSubmitted;

	private bool m_notStarted;

	private bool m_inProgress;

	private bool m_succeeded;

	private bool m_failed;

	private bool m_canceled;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getItems")]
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getItems")]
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getItems")]
	public short GroupId
	{
		get
		{
			return m_groupId;
		}
		set
		{
			m_groupId = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getItems")]
	public bool NotSubmitted
	{
		get
		{
			return m_notSubmitted;
		}
		set
		{
			m_notSubmitted = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getItems")]
	public bool NotStarted
	{
		get
		{
			return m_notStarted;
		}
		set
		{
			m_notStarted = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getItems")]
	public bool InProgress
	{
		get
		{
			return m_inProgress;
		}
		set
		{
			m_inProgress = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getItems")]
	public bool Succeeded
	{
		get
		{
			return m_succeeded;
		}
		set
		{
			m_succeeded = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getItems")]
	public bool Failed
	{
		get
		{
			return m_failed;
		}
		set
		{
			m_failed = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getItems")]
	public bool Canceled
	{
		get
		{
			return m_canceled;
		}
		set
		{
			m_canceled = value;
		}
	}
}
