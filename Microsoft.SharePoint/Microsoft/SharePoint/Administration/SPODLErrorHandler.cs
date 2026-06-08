using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020002BC RID: 700
	internal class SPODLErrorHandler
	{
		// Token: 0x060022DD RID: 8925 RVA: 0x001E4DF4 File Offset: 0x001E2FF4
		internal SPODLErrorHandler(string eventApplicationName)
		{
			this.eventApplicationName = eventApplicationName;
			this.logStartCaptureTime = DateTime.UtcNow;
			this.errorODLEventLogs = new List<Dictionary<string, object>>();
			this.whiteListEventIds = null;
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x001E4E20 File Offset: 0x001E3020
		internal bool ReadAndHandleErrorLogs(DateTime logStartCaptureTime)
		{
			this.SetLogStartCaptureTime(logStartCaptureTime);
			this.ClearAllErrorLogsCache();
			if (!this.ReadLogsFromEventViewer(new object[]
			{
				new List<EventLevel>
				{
					EventLevel.Critical,
					EventLevel.Error
				},
				logStartCaptureTime
			}))
			{
				ULS.SendTraceTag(20800469U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Failed to read error logs from Event Viewer.");
				return false;
			}
			return true;
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x001E4ED4 File Offset: 0x001E30D4
		internal bool ReadLogsFromEventViewer(params object[] arguments)
		{
			List<string> list = new List<string>();
			foreach (object obj in arguments)
			{
				if (obj.GetType().IsAssignableFrom(typeof(EventLevel)))
				{
					list.Add(string.Format("(Level={0})", (int)obj));
				}
				else if (obj.GetType().IsAssignableFrom(typeof(List<EventLevel>)))
				{
					List<EventLevel> list2 = (List<EventLevel>)obj;
					List<string> levels = new List<string>();
					list2.ForEach(delegate(EventLevel x)
					{
						levels.Add(string.Format("Level={0}", (int)x));
					});
					list.Add("(" + string.Join(" or ", levels.ToArray()) + ")");
				}
				else if (obj.GetType().IsAssignableFrom(typeof(int)))
				{
					list.Add(string.Format("(EventID={0})", (int)obj));
				}
				else if (obj.GetType().IsAssignableFrom(typeof(List<int>)))
				{
					List<int> list3 = (List<int>)obj;
					List<string> ids = new List<string>();
					list3.ForEach(delegate(int x)
					{
						ids.Add(string.Format("EventID={0}", x));
					});
					list.Add("(" + string.Join(" or ", ids.ToArray()) + ")");
				}
				else
				{
					if (!obj.GetType().IsAssignableFrom(typeof(DateTime)))
					{
						throw new ArgumentException("Invalid argument type: " + obj.GetType().FullName);
					}
					list.Add(string.Format("(TimeCreated/@SystemTime>='{0}')", ((DateTime)obj).ToString("o")));
				}
			}
			string text = string.Format("*[System[{0}]]", string.Join(" and ", list.ToArray()));
			EventLogQuery eventLogQuery = new EventLogQuery(this.eventApplicationName, PathType.LogName, text);
			try
			{
				using (EventLogReader eventLogReader = new EventLogReader(eventLogQuery))
				{
					for (EventRecord eventRecord = eventLogReader.ReadEvent(); eventRecord != null; eventRecord = eventLogReader.ReadEvent())
					{
						try
						{
							if (!this.IsInWhiteList(eventRecord.Id))
							{
								Dictionary<string, object> dictionary = new Dictionary<string, object>();
								dictionary["EventID"] = eventRecord.Id.ToString();
								dictionary["CreatedTime"] = eventRecord.TimeCreated.Value.ToUniversalTime().ToString("o");
								this.errorODLEventLogs.Add(dictionary);
							}
						}
						catch (Exception ex)
						{
							ULS.SendExceptionTag(20800471U, ULSCat.msoulscat_WSS_ODL, ex, "Unexpected exception when parse XML strings of event viewer logs.", new object[0]);
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(20800470U, ULSCat.msoulscat_WSS_ODL, ex2, "Unexpected exception when query error logs from Event Viewer.", new object[0]);
				return false;
			}
			return true;
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x001E5200 File Offset: 0x001E3400
		internal List<Dictionary<string, object>> GetODLUploaderErrors()
		{
			return this.errorODLEventLogs;
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x001E5208 File Offset: 0x001E3408
		internal void SetLogStartCaptureTime(DateTime logStartCaptureTime)
		{
			this.logStartCaptureTime = logStartCaptureTime;
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x001E5214 File Offset: 0x001E3414
		internal DateTime GetLastLogCreatedTime()
		{
			int count = this.errorODLEventLogs.Count;
			DateTime dateTime = DateTime.UtcNow;
			if (count > 0)
			{
				Dictionary<string, object> dictionary = this.errorODLEventLogs[count - 1];
				if (dictionary.ContainsKey("CreatedTime"))
				{
					DateTime.TryParse((string)dictionary["CreatedTime"], out dateTime);
					dateTime = dateTime.ToUniversalTime();
				}
			}
			return dateTime;
		}

		// Token: 0x060022E3 RID: 8931 RVA: 0x001E5274 File Offset: 0x001E3474
		internal void ClearAllErrorLogsCache()
		{
			this.errorODLEventLogs.Clear();
		}

		// Token: 0x060022E4 RID: 8932 RVA: 0x001E5284 File Offset: 0x001E3484
		private bool IsInWhiteList(int eventId)
		{
			if (this.whiteListEventIds != null)
			{
				return this.whiteListEventIds.Contains(eventId);
			}
			this.whiteListEventIds = new HashSet<int>();
			this.whiteListEventIds.Add(8004);
			this.whiteListEventIds.Add(8600);
			this.whiteListEventIds.Add(8602);
			this.whiteListEventIds.Add(8603);
			this.whiteListEventIds.Add(8606);
			this.whiteListEventIds.Add(8608);
			this.whiteListEventIds.Add(8610);
			this.whiteListEventIds.Add(8612);
			this.whiteListEventIds.Add(8614);
			this.whiteListEventIds.Add(8620);
			this.whiteListEventIds.Add(8621);
			this.whiteListEventIds.Add(8624);
			this.whiteListEventIds.Add(8626);
			this.whiteListEventIds.Add(8628);
			this.whiteListEventIds.Add(8629);
			this.whiteListEventIds.Add(8628);
			this.whiteListEventIds.Add(8631);
			this.whiteListEventIds.Add(8634);
			this.whiteListEventIds.Add(8635);
			this.whiteListEventIds.Add(8636);
			return this.whiteListEventIds.Contains(eventId);
		}

		// Token: 0x0400175A RID: 5978
		private const string EVENT_ERROR_LOG_KEY_EVENTID = "EventID";

		// Token: 0x0400175B RID: 5979
		private const string EVENT_ERROR_LOG_KEY_CREATEDTIME = "CreatedTime";

		// Token: 0x0400175C RID: 5980
		private string eventApplicationName;

		// Token: 0x0400175D RID: 5981
		private DateTime logStartCaptureTime;

		// Token: 0x0400175E RID: 5982
		private List<Dictionary<string, object>> errorODLEventLogs;

		// Token: 0x0400175F RID: 5983
		private HashSet<int> whiteListEventIds;
	}
}
