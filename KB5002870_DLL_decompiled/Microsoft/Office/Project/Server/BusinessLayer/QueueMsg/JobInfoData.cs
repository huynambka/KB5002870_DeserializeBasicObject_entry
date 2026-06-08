using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class JobInfoData
{
	private int _statusCode;

	private object _jobData;

	public int StatusCode
	{
		get
		{
			return _statusCode;
		}
		set
		{
			_statusCode = value;
		}
	}

	public object JobData
	{
		get
		{
			return _jobData;
		}
		set
		{
			_jobData = value;
		}
	}

	public JobInfoData()
		: this(null)
	{
	}

	public JobInfoData(object jobData)
	{
		_jobData = jobData;
	}
}
