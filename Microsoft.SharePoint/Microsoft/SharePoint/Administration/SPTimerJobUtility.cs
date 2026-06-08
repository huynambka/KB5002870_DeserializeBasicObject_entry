using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A2C RID: 2604
	internal static class SPTimerJobUtility
	{
		// Token: 0x06006CDD RID: 27869 RVA: 0x00330636 File Offset: 0x0032E836
		public static SPTimerJobAsyncResult RunOneTimeJob(SPJobDefinition jobDefinition, TimeSpan timeout, AsyncCallback callback, object state)
		{
			if (null == jobDefinition)
			{
				throw new ArgumentNullException("jobDefinition");
			}
			SPTimerJobUtility.ScheduleOneTimeJob(jobDefinition);
			return SPTimerJobAsyncResult.Create(jobDefinition, timeout, callback, state);
		}

		// Token: 0x06006CDE RID: 27870 RVA: 0x0033065C File Offset: 0x0032E85C
		public static void ScheduleOneTimeJob(SPJobDefinition jobDefinition)
		{
			SPJobDefinition spjobDefinition = null;
			if (jobDefinition.Parent is SPService)
			{
				spjobDefinition = (jobDefinition.Parent as SPService).JobDefinitions.GetValue(jobDefinition.GetType(), jobDefinition.Name) as SPJobDefinition;
			}
			else if (jobDefinition.Parent is SPWebApplication)
			{
				spjobDefinition = (jobDefinition.Parent as SPWebApplication).JobDefinitions.GetValue(jobDefinition.GetType(), jobDefinition.Name) as SPJobDefinition;
			}
			if (null != spjobDefinition)
			{
				try
				{
					spjobDefinition.Delete();
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(7911006U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ignoring failure to delete prior job with name '{0}' and type '{1}'. Error details: {2}", new object[]
					{
						spjobDefinition.Name,
						spjobDefinition.GetType().FullName,
						ex.ToString()
					});
				}
			}
			jobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			jobDefinition.Update(true);
		}
	}
}
