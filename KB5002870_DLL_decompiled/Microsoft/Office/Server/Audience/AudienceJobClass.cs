using System;
using System.Threading;

namespace Microsoft.Office.Server.Audience;

internal class AudienceJobClass
{
	public AudienceJobClass(Guid ApplicationId, string AudienceName, int ForceRun, ManualResetEvent Event, Guid partitionID)
	{
	}

	public void GoCancel()
	{
	}

	public void Go()
	{
	}

	public void GoSingle()
	{
	}

	public void CloseJob()
	{
	}

	public void _DoTheCalculation(string AudienceName, int index, ref DateTime AudienceLastStart)
	{
	}

	public void _CleanUpCalculation(string AudienceName, int index)
	{
	}

	internal bool _Continue()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void _LogCritical(string FormatString, params object[] Data)
	{
	}

	internal static void _Log(string FormatString, params object[] Data)
	{
	}

	internal void _SQLLog(Guid ApplicationId, string Name, int ErrorID, long OrgleQueryID, string FormatString, params object[] Data)
	{
	}
}
