using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal static class SPTimerJobUtility
{
	public static SPTimerJobAsyncResult RunOneTimeJob(SPJobDefinition jobDefinition, TimeSpan timeout, AsyncCallback callback, object state)
	{
		if (null == jobDefinition)
		{
			throw new ArgumentNullException("jobDefinition");
		}
		ScheduleOneTimeJob(jobDefinition);
		return SPTimerJobAsyncResult.Create(jobDefinition, timeout, callback, state);
	}

	public static void ScheduleOneTimeJob(SPJobDefinition jobDefinition)
	{
		SPJobDefinition sPJobDefinition = null;
		if (jobDefinition.Parent is SPService)
		{
			sPJobDefinition = (jobDefinition.Parent as SPService).JobDefinitions.GetValue(jobDefinition.GetType(), jobDefinition.Name) as SPJobDefinition;
		}
		else if (jobDefinition.Parent is SPWebApplication)
		{
			sPJobDefinition = (jobDefinition.Parent as SPWebApplication).JobDefinitions.GetValue(jobDefinition.GetType(), jobDefinition.Name) as SPJobDefinition;
		}
		if (null != sPJobDefinition)
		{
			try
			{
				sPJobDefinition.Delete();
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(7911006u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ignoring failure to delete prior job with name '{0}' and type '{1}'. Error details: {2}", sPJobDefinition.Name, sPJobDefinition.GetType().FullName, ex.ToString());
			}
		}
		jobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
		jobDefinition.Update(ensure: true);
	}
}
