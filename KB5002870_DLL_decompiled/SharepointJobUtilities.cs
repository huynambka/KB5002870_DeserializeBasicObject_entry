using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

internal static class SharepointJobUtilities
{
	internal static void WaitForSharepointJob(this SPJobDefinition sharepointJob)
	{
		ULS.SendTraceTag(7893012u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Start waiting for sharepoint job '{0}'", ((SPPersistedObject)sharepointJob).Name);
		RunOperationWithRetries($"Waiting for {sharepointJob}", sharepointJob.IsSharepointJobCompleted, TimeSpan.MaxValue, TimeSpan.FromSeconds(10.0));
		ULS.SendTraceTag(7893013u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Sharepoint job '{0}' completed", ((SPPersistedObject)sharepointJob).Name);
	}

	private static bool IsSharepointJobCompleted(this SPJobDefinition sharepointJob)
	{
		object obj = ((SPPersistedObject)sharepointJob).Clone();
		SPJobDefinition val = (SPJobDefinition)((obj is SPJobDefinition) ? obj : null);
		return (SPPersistedObject)(object)val == (SPPersistedObject)null;
	}

	internal static bool RunOperationWithRetries(string operationName, Func<bool> operation, TimeSpan timeout, TimeSpan sleepInterval)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		bool flag = false;
		while (!flag && !operation())
		{
			ULS.SendTraceTag(7893014u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "The operation \"{0}\" has not yet completed. Time elapsed : {1}", operationName, stopwatch.Elapsed);
			Thread.Sleep(sleepInterval);
			flag = stopwatch.Elapsed > timeout;
		}
		return !flag;
	}

	internal static void WaitForAllSharepointJobs(this IEnumerable<SPJobDefinition> jobs, string applicationName, TimeSpan timeout)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<Guid, SPJobDefinition> dictionary = jobs.ToDictionary((SPJobDefinition x) => ((SPPersistedObject)x).Id, (SPJobDefinition x) => x);
		List<Guid> list = new List<Guid>();
		bool flag = false;
		Stopwatch stopwatch = new Stopwatch();
		int num = 0;
		stopwatch.Start();
		while (!flag && stopwatch.Elapsed < timeout)
		{
			num++;
			foreach (KeyValuePair<Guid, SPJobDefinition> item in dictionary)
			{
				if (item.Value.IsSharepointJobCompleted())
				{
					ULS.SendTraceTag(9303896u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "The job \"{0}\" for Application \"{2}\" has completed. LastRunTime : {1}", ((SPPersistedObject)item.Value).Name, item.Value.LastRunTime, applicationName);
					list.Add(((SPPersistedObject)item.Value).Id);
				}
				else
				{
					ULS.SendTraceTag(9303897u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "The job \"{0}\" for Application \"{6}\" has not yet completed. LastRunTime : {1} Status : {2} Server {3} IsDisabled {4} Iteration {5}", ((SPPersistedObject)item.Value).Name, item.Value.LastRunTime, ((SPPersistedObject)item.Value).Status, item.Value.Server, item.Value.IsDisabled, num, applicationName);
				}
			}
			foreach (Guid item2 in list)
			{
				dictionary.Remove(item2);
			}
			list.Clear();
			flag = dictionary.Count == 0;
			Thread.Sleep(10000);
		}
		if (flag)
		{
			ULS.SendTraceTag(9303898u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "All jobs (Count =  \"{0}\") for Application \"{1}\"  have already finished", jobs.Count(), applicationName);
			return;
		}
		string text = string.Join("; ", dictionary.Keys) + ";";
		throw new TimeoutException(string.Format(CultureInfo.CurrentCulture, "Timeout expired. Jobs with ID: {0} were not finished for Application {1}", new object[2] { text, applicationName }));
	}
}
