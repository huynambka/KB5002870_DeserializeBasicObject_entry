using System;
using System.Web;

namespace Microsoft.Office.Access.Services.Database.DatabaseRecovery;

public class DatabaseOperation : HttpResponseBase
{
	private string name;

	private string type;

	private string state;

	private string databaseName;

	private string error;

	private int errorCode;

	private int errorSeverity;

	private int errorState;

	private string id;

	private DateTime lastModifyTime;

	private int percentComplete;

	private string sessionActivityId;

	private DateTime startTime;

	private int stateId;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public string OperationType
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	public string State
	{
		get
		{
			return state;
		}
		set
		{
			state = value;
		}
	}

	public string DatabaseName
	{
		get
		{
			return databaseName;
		}
		set
		{
			databaseName = value;
		}
	}

	public string Error
	{
		get
		{
			return error;
		}
		set
		{
			error = value;
		}
	}

	public int ErrorCode
	{
		get
		{
			return errorCode;
		}
		set
		{
			errorCode = value;
		}
	}

	public int ErrorSeverity
	{
		get
		{
			return errorSeverity;
		}
		set
		{
			errorSeverity = value;
		}
	}

	public int ErrorState
	{
		get
		{
			return errorState;
		}
		set
		{
			errorState = value;
		}
	}

	public string Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	public DateTime LastModifyTime
	{
		get
		{
			return lastModifyTime;
		}
		set
		{
			lastModifyTime = value;
		}
	}

	public int PercentComplete
	{
		get
		{
			return percentComplete;
		}
		set
		{
			percentComplete = value;
		}
	}

	public string SessionActivityId
	{
		get
		{
			return sessionActivityId;
		}
		set
		{
			sessionActivityId = value;
		}
	}

	public DateTime StartTime
	{
		get
		{
			return startTime;
		}
		set
		{
			startTime = value;
		}
	}

	public int StateId
	{
		get
		{
			return stateId;
		}
		set
		{
			stateId = value;
		}
	}

	public DatabaseOperation()
	{
	}

	public DatabaseOperation(string databaseName, string error, int errorCode, int errorSeverity, int errorState, string id, int percentComplete)
	{
		this.databaseName = databaseName;
		this.error = error;
		this.errorCode = errorCode;
		this.errorSeverity = errorSeverity;
		this.errorState = errorState;
		this.id = id;
		this.percentComplete = percentComplete;
	}
}
