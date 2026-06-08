using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[DataContract(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getJobs/response")]
internal sealed class GetJobsJob
{
	private ulong m_jobId;

	private DateTime m_createTime;

	private DateTime? m_cancelTime;

	private bool m_notSubmitted;

	private string m_name;

	[DataMember]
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

	[DataMember]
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

	[DataMember]
	public DateTime CreateTime
	{
		get
		{
			return m_createTime;
		}
		set
		{
			m_createTime = value;
		}
	}

	[DataMember(EmitDefaultValue = false)]
	public DateTime? CancelTime
	{
		get
		{
			return m_cancelTime;
		}
		set
		{
			m_cancelTime = value;
		}
	}

	[DataMember(EmitDefaultValue = false)]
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
}
