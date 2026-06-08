using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public class ScopesManagerInfo
{
	private TimeSpan averageCompilationDuration;

	private ScopesCompilationScheduleType compilationScheduleType;

	private string customCompilationSchedule;

	private DateTime lastCompilationTime;

	private DateTime nextCompilationTime;

	private ScopesCompilationState compilationState;

	private DateTime compilationStartTime;

	private short compilationPercentComplete;

	private int scopesNeedingCompilation;

	[DataMember]
	public TimeSpan AverageCompilationDuration
	{
		get
		{
			return averageCompilationDuration;
		}
		set
		{
			averageCompilationDuration = value;
		}
	}

	[DataMember]
	public ScopesCompilationScheduleType CompilationScheduleType
	{
		get
		{
			return compilationScheduleType;
		}
		set
		{
			compilationScheduleType = value;
		}
	}

	[DataMember]
	public string CustomCompilationSchedule
	{
		get
		{
			return customCompilationSchedule;
		}
		set
		{
			customCompilationSchedule = value;
		}
	}

	[DataMember]
	public DateTime LastCompilationTime
	{
		get
		{
			return lastCompilationTime;
		}
		set
		{
			lastCompilationTime = value;
		}
	}

	[DataMember]
	public DateTime NextCompilationTime
	{
		get
		{
			return nextCompilationTime;
		}
		set
		{
			nextCompilationTime = value;
		}
	}

	[DataMember]
	public ScopesCompilationState CompilationState
	{
		get
		{
			return compilationState;
		}
		set
		{
			compilationState = value;
		}
	}

	[DataMember]
	public DateTime CompilationStartTime
	{
		get
		{
			return compilationStartTime;
		}
		set
		{
			compilationStartTime = value;
		}
	}

	[DataMember]
	public short CompilationPercentComplete
	{
		get
		{
			return compilationPercentComplete;
		}
		set
		{
			compilationPercentComplete = value;
		}
	}

	[DataMember]
	public int ScopesNeedingCompilation
	{
		get
		{
			return scopesNeedingCompilation;
		}
		set
		{
			scopesNeedingCompilation = value;
		}
	}

	public ScopesManagerInfo()
	{
	}

	internal ScopesManagerInfo(Scopes scopesManager)
	{
		if (scopesManager == null)
		{
			throw new ArgumentNullException("scopesManager");
		}
		CompilationScheduleType = scopesManager.compilationScheduleType;
		CustomCompilationSchedule = scopesManager.customCompilationSchedule;
	}
}
