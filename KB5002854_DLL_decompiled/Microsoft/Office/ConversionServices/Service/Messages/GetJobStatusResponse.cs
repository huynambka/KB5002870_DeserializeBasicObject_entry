using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobStatus/response")]
internal sealed class GetJobStatusResponse
{
	private int m_count;

	private int m_notSubmitted;

	private int m_notStarted;

	private int m_inProgress;

	private int m_succeeded;

	private int m_failed;

	private int m_canceled;

	private string m_name;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobStatus/response")]
	public int Count
	{
		get
		{
			return m_count;
		}
		set
		{
			m_count = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobStatus/response")]
	public int NotSubmitted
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobStatus/response")]
	public int NotStarted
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobStatus/response")]
	public int InProgress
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobStatus/response")]
	public int Succeeded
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobStatus/response")]
	public int Failed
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobStatus/response")]
	public int Canceled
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobStatus/response")]
	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}
}
