using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPAsyncFeatureActivationJobDefinition : SPWorkItemJobDefinition
{
	[Serializable]
	internal class AsyncFeatureActivationProperties : ISerializable
	{
		private bool alertRaised;

		private int retryCount;

		private int lcid;

		public bool AlertRaised
		{
			get
			{
				return alertRaised;
			}
			set
			{
				alertRaised = value;
			}
		}

		public int RetryCount
		{
			get
			{
				return retryCount;
			}
			set
			{
				retryCount = value;
			}
		}

		public int PreferredLanguage
		{
			get
			{
				return lcid;
			}
			set
			{
				lcid = value;
			}
		}

		public AsyncFeatureActivationProperties()
		{
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info != null)
			{
				info.AddValue("alertRaised", alertRaised, typeof(bool));
				info.AddValue("retryCount", retryCount, typeof(int));
				info.AddValue("lcid", lcid, typeof(int));
			}
		}

		public AsyncFeatureActivationProperties(SerializationInfo info, StreamingContext context)
		{
			if (info != null)
			{
				alertRaised = (bool)info.GetValue("alertRaised", typeof(bool));
				retryCount = (int)info.GetValue("retryCount", typeof(int));
				lcid = (int)info.GetValue("lcid", typeof(int));
			}
		}
	}

	internal class AsyncFeatureActivationTimerJobContext
	{
		internal string DisplayName { get; set; }

		internal SPSite RootSite { get; set; }

		internal AsyncFeatureActivationProperties AsyncFeatureActivationProperties { get; set; }

		internal SPWorkItem WorkItem { get; set; }

		internal SPWorkItemCollection WorkItemCollection { get; set; }
	}

	internal const string DefaultName = "job-async-feature-activation";

	internal const int MaxRetryCount = 4;

	internal static readonly Guid AsyncFeatureActivationWorkType = new Guid("b889cbeb-2b39-4916-830c-68cc565d4b92");

	private static readonly Guid FeatureActivationLockerId = new Guid("8db70563-432e-4283-b235-d7a1e074d938");

	private static int featureActivationOverrunThresholdSeconds = 5;

	private static SPJobLockType _lockType = SPJobLockType.None;

	private static readonly Type[] expectedTypes = new Type[4]
	{
		typeof(AsyncFeatureActivationProperties),
		typeof(string),
		typeof(int),
		typeof(bool)
	};

	public override string DisplayName => SPResource.GetString(CultureInfo.CurrentUICulture, "SPAsyncFeatureActivationJobDefinitionTimerJobTitle");

	public override string Description => SPResource.GetString(CultureInfo.CurrentUICulture, "SPAsyncFeatureActivationJobDefinitionTimerJobDescription");

	public override int BatchFetchLimit => 5;

	protected override bool EnableRandomDatabaseProcessing => true;

	internal static SPJobLockType JobLockType => _lockType;

	public SPAsyncFeatureActivationJobDefinition()
	{
	}

	public SPAsyncFeatureActivationJobDefinition(SPWebApplication webApplication)
		: base("job-async-feature-activation", webApplication, JobLockType)
	{
	}

	public SPAsyncFeatureActivationJobDefinition(string displayName, SPWebApplication webApplication)
		: base(displayName, webApplication, JobLockType)
	{
	}

	public override Guid WorkItemType()
	{
		return AsyncFeatureActivationWorkType;
	}

	public override void Execute(SPJobState jobState)
	{
		ULS.SendTraceTag(17367683u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "<LogTimerJobInstance> Starting timer {0} ({1}) for web application: {2}. Function: SPAsyncFeatureActivationJob:Execute", DisplayName, WorkItemType(), base.WebApplication.Name);
		base.Execute(jobState);
		ULS.SendTraceTag(17367684u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "<LogTimerJobInstance> Finishing on timer {0} ({1}) for web application: {2}.  Function: SPAsyncFeatureActivationJob:Execute", DisplayName, WorkItemType(), base.WebApplication.Name);
	}

	protected override bool ProcessWorkItem(SPContentDatabase db, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		SPSite rootSite = new SPSite(workItem.SiteId);
		AsyncFeatureActivationTimerJobContext asyncFeatureActivationTimerJobContext = new AsyncFeatureActivationTimerJobContext();
		asyncFeatureActivationTimerJobContext.DisplayName = DisplayName;
		asyncFeatureActivationTimerJobContext.RootSite = rootSite;
		asyncFeatureActivationTimerJobContext.WorkItem = workItem;
		asyncFeatureActivationTimerJobContext.WorkItemCollection = workItems;
		AsyncFeatureActivationTimerJobContext asyncFeatureActivationTimerJobContext2 = asyncFeatureActivationTimerJobContext;
		if (workItem.BinaryPayload != null)
		{
			asyncFeatureActivationTimerJobContext2.AsyncFeatureActivationProperties = TryDeserializeAsyncFeatureActivationProperties(workItem.BinaryPayload);
		}
		ProcessWorkItem(asyncFeatureActivationTimerJobContext2);
		return true;
	}

	private static void ProcessWorkItem(AsyncFeatureActivationTimerJobContext timerJobCtx)
	{
		SPSite sPSite = null;
		try
		{
			sPSite = timerJobCtx.RootSite;
			ULS.SendTraceTag(17367685u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AsyncFeatureActivationJobDefinition.ProcessWorkItem started for ManagerType ({0}) and site {1}", timerJobCtx.WorkItem.SubType, sPSite.SiteId);
			AsyncFeatureActivationProperties asyncFeatureActivationProperties = new AsyncFeatureActivationProperties();
			if (timerJobCtx.AsyncFeatureActivationProperties != null)
			{
				asyncFeatureActivationProperties = timerJobCtx.AsyncFeatureActivationProperties;
			}
			if (timerJobCtx.WorkItem == null)
			{
				ULS.SendTraceTag(17367686u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AsyncFeatureActivationJobDefintion.ProcessWorkItem: No Work Item Found!: {0}", timerJobCtx.WorkItem.SubType);
				return;
			}
			if (asyncFeatureActivationProperties.RetryCount >= 4)
			{
				ULS.SendTraceTag(17367688u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AsyncFeatureActivationJobDefintion.ProcessWorkItem: Reached maximum retry count for site : {0} not retrying", sPSite.SiteId);
				return;
			}
			bool flag = false;
			string error = string.Empty;
			long num = (long)DateTime.UtcNow.Subtract(timerJobCtx.WorkItem.Created).TotalSeconds;
			if (num < 0)
			{
				num = 0L;
			}
			using SPMonitoredScope scope = new SPMonitoredScope("AsyncFeatureActivationJobDefintion.ProcessWorkItemInternal: Calling ProcessWorkItemInternal for Site:  " + sPSite.SiteId, 1000u, new SPSqlQueryCounter(), new SPRequestUsageCounter(), new SPServiceCallCounter(int.MaxValue), new SPCPUCycleCounter());
			try
			{
				string textPayload = timerJobCtx.WorkItem.TextPayload;
				flag = ProcessWorkItemInternal(sPSite, textPayload, out error);
				if (flag)
				{
					timerJobCtx.WorkItemCollection.SubCollection(sPSite, sPSite.RootWeb, 0u, (uint)timerJobCtx.WorkItemCollection.Count).DeleteWorkItem(timerJobCtx.WorkItem.Id);
				}
			}
			catch (Exception ex)
			{
				error = ex.ToString();
				throw;
			}
			finally
			{
				if (!flag)
				{
					ULS.SendTraceTag(17367692u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AsyncFeatureActivationJobDefinition.ProcessWorkItem: Increasing failure count for Site {0} as work item did not succeed", sPSite.SiteId);
					asyncFeatureActivationProperties.RetryCount++;
					if (asyncFeatureActivationProperties.RetryCount == 4 && !asyncFeatureActivationProperties.AlertRaised)
					{
						ULS.SendTraceTag(17367687u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AsyncFeatureActivationJobDefinition.ProcessWorkItem: Reached maximum retry count for site : {0} Logging alert", sPSite.SiteId);
						RaiseFailureEvent(error, sPSite);
						asyncFeatureActivationProperties.AlertRaised = true;
					}
					timerJobCtx.WorkItem.BinaryPayload = SerializeObjectToBinaryFormat(asyncFeatureActivationProperties);
					timerJobCtx.WorkItem.Update();
				}
				try
				{
					SPAsyncFeatureActivationJobUsageProvider.LogUsage(scope, sPSite.SiteId, sPSite.ContentDatabase.Name, sPSite.RootWeb.WebTemplate, num, asyncFeatureActivationProperties.RetryCount, error, flag, timerJobCtx.DisplayName);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(17609993u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AsyncFeatureActivationJobDefinition.ProcessWorkItem: Usage Logging threw an exception: {0}", ex2.ToString());
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(17367693u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AsyncFeatureActivationJobDefintion.ProcessWorkItem: Failure to Process Site {0}: {1}", sPSite.SiteId, ex3.ToString());
		}
	}

	public void Dispose()
	{
	}

	private static void PerformNonFeatureActivationTasks(SPSite site)
	{
		try
		{
			if (SPFarm.CheckFlag((ServerDebugFlags)52009))
			{
				site.RecalculateStorageMetrics();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18916514u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AsyncFeatureActivationJobDefinition.PerformNonFeatureActivationTasks: Unknown Error while processing for Site {0}. Error {1}", site.SiteId, ex);
		}
	}

	private static bool ProcessWorkItemInternal(SPSite rootSite, string featuresToActivateString, out string error)
	{
		if (rootSite == null)
		{
			throw new ArgumentNullException("rootSite");
		}
		string errorMessage = string.Empty;
		SPFeatureLock featureLock = new SPFeatureLock(rootSite, FeatureActivationLockerId);
		bool lockAcquired = false;
		bool success = false;
		SPFeatureActivationInfoCollection faiCol = null;
		if (!SPFeatureActivationInfoCollection.TryParse(featuresToActivateString, out faiCol))
		{
			ULS.SendTraceTag(17367689u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AsyncFeatureActivationJobDefintition.ProcessWorkItem Could not Parse FeaturesToActivateString {0} for Site {1}", featuresToActivateString, rootSite.SiteId);
		}
		FeatureLockStatus lockStatus;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			try
			{
				PerformNonFeatureActivationTasks(rootSite);
				lockAcquired = featureLock.AcquireLock(Guid.Empty, out lockStatus);
				if (lockAcquired)
				{
					SPFeatureActivationContext.Current.Clear();
					SPFeatureActivationContext.Current.IsAsynchronousFeatureActivationPhase = true;
					SPFeatureActivationManager.ProvisionFieldsAndContentTypes(rootSite);
					foreach (SPFeatureActivationInfo item in faiCol)
					{
						ULS.SendTraceTag(17609994u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AsyncFeatureActivationJobDefintion.ProcessWorkItemInternal: Activating Feature {0} for Site", item.FeatureId, rootSite.SiteId);
						ActivateInternal(rootSite, item);
						if (stopwatch.ElapsedMilliseconds > featureActivationOverrunThresholdSeconds * 1000)
						{
							try
							{
								List<Guid> list = DequeueOnDemandActivationRequests(rootSite);
								foreach (Guid onDemandFeatureId in list)
								{
									SPFeatureActivationInfoCollection sPFeatureActivationInfoCollection = faiCol;
									Predicate<SPFeatureActivationInfo> match = (SPFeatureActivationInfo x) => x.FeatureId == onDemandFeatureId;
									SPFeatureActivationInfo sPFeatureActivationInfo = sPFeatureActivationInfoCollection.Find(match);
									if (sPFeatureActivationInfo != null)
									{
										ActivateInternal(rootSite, sPFeatureActivationInfo);
									}
									else
									{
										ULS.SendTraceTag(17908825u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AsyncFeatureActivationJobDefinition.ProcessWorkItemInternal: Feature {0} is not part of Async Feature Activation list. Skipping the Request", onDemandFeatureId);
									}
								}
								stopwatch.Reset();
								stopwatch.Start();
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(17908826u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AsyncFeatureActivationJobDefinition.ProcessWorkItemInternal: Could not Check or Activate Priority Feature for Site {0}. Error {1}", rootSite.SiteId, ex.ToString());
							}
						}
					}
					rootSite.AsyncFeatureActivationPending = false;
					rootSite.ResetRootWeb();
					success = true;
				}
				else
				{
					errorMessage = string.Format(CultureInfo.InvariantCulture, "AsyncFeatureActivationJobDefinition.ProcessWorkItem: Failure to Process Site {0} due to failure to acquire lock", new object[1] { rootSite.SiteId });
					ULS.SendTraceTag(17367691u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, errorMessage);
				}
			}
			finally
			{
				SPFeatureActivationContext.Current.IsAsynchronousFeatureActivationPhase = false;
				if (lockAcquired)
				{
					featureLock.ReleaseLock();
				}
			}
		});
		error = errorMessage;
		return success;
	}

	private static List<Guid> DequeueOnDemandActivationRequests(SPSite site)
	{
		List<Guid> list = new List<Guid>();
		if (!site.ContentDatabase.SupportsOnDemandFeatureActivation)
		{
			return list;
		}
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DequeueFeatureActivationRequests(site.SiteId))
		{
			using SqlDataReader sqlDataReader = site.ContentDatabase.SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				list.Add((Guid)sqlDataReader["FeatureId"]);
			}
		}
		ULS.SendTraceTag(17908827u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AsyncFeatureActivationJobDefinition.DequeueOnDemandActivationRequests: Returned {0} Requests for Activation", list.Count);
		return list;
	}

	private static void ActivateInternal(SPSite rootSite, SPFeatureActivationInfo fai)
	{
		if (fai.WebId == Guid.Empty)
		{
			SPFeatureActivationManager.AddFeature(rootSite, fai.FeatureId);
			return;
		}
		using SPWeb web = rootSite.OpenWeb(fai.WebId);
		SPFeatureActivationManager.AddFeature(web, fai.FeatureId);
	}

	private static void RaiseFailureEvent(string error, SPSite site)
	{
		Guid guid = Guid.Empty;
		if (site != null)
		{
			guid = site.SiteId;
		}
		try
		{
			ULSEvent.eventWSS_AsyncFeatureActivationFailure.Send(guid.ToString(), site.ContentDatabase.Name, error);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17609995u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AsyncFeatureActivationJobDefintion.RaiseFailureEvent: Failure to Raise Event for Site {0}: {1}", guid, ex.ToString());
		}
	}

	internal static byte[] SerializeObjectToBinaryFormat(object obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		IFormatter formatter = new BinaryFormatter();
		using MemoryStream memoryStream = new MemoryStream();
		formatter.Serialize(memoryStream, obj);
		return memoryStream.ToArray();
	}

	internal static AsyncFeatureActivationProperties TryDeserializeAsyncFeatureActivationProperties(byte[] payload)
	{
		AsyncFeatureActivationProperties result = null;
		try
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter(null, new StreamingContext(StreamingContextStates.All));
			using MemoryStream serializationStream = new MemoryStream(payload);
			binaryFormatter.Binder = new SafeSerialization.ValidatingBinder(new SafeSerialization.AllowList(expectedTypes), allowAllEnums: false, null);
			result = binaryFormatter.Deserialize(serializationStream) as AsyncFeatureActivationProperties;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17367694u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex.ToString());
		}
		return result;
	}
}
