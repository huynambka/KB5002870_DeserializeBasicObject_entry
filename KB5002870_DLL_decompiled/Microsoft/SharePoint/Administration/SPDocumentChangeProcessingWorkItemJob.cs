using System;
using System.Net;
using System.Text;
using Cil;
using Cil.Events.Internal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPDocumentChangeProcessingWorkItemJob : SPWorkItemJobDefinition
{
	internal enum FileProcessingResult
	{
		Succeeded,
		FileDoesNotExistOrAlreadyPostProcessed,
		ExtensionNotSupported,
		FileContentHasChanged,
		WorkItemIsFolder,
		SourceActionNotSupported,
		WebInProvisioning
	}

	private const int DefaultDelayProcessInMinute = 5;

	[Persisted]
	private long m_fetchLimit = 50L;

	[Persisted]
	private int m_workitemRunTime = 1;

	[Persisted]
	private int m_workitemReQueueInterval = 5;

	private ISPFileSystemEnumeratorFactory m_fileSystemEnumeratorFactory = new SPFileSystemEnumeratorFactory();

	public long FetchLimit
	{
		get
		{
			return m_fetchLimit;
		}
		set
		{
			m_fetchLimit = value;
		}
	}

	public int WorkItemRunTime
	{
		get
		{
			return m_workitemRunTime;
		}
		set
		{
			m_workitemRunTime = value;
		}
	}

	public int WorkItemRequeueInterval
	{
		get
		{
			return m_workitemReQueueInterval;
		}
		set
		{
			m_workitemReQueueInterval = value;
		}
	}

	protected SPDocumentChangeProcessingWorkItemJob()
	{
	}

	protected SPDocumentChangeProcessingWorkItemJob(string name, SPWebApplication webApp, SPJobLockType jobLockType)
		: base(name, webApp, jobLockType)
	{
	}

	protected SPDocumentChangeProcessingWorkItemJob(ISPFileSystemEnumeratorFactory fileSystemEnumeratorFactory)
	{
		m_fileSystemEnumeratorFactory = fileSystemEnumeratorFactory;
	}

	protected virtual bool IsEnabled(SPContentDatabase database)
	{
		return true;
	}

	protected abstract FileProcessingResult Process(SPContentDatabase database, SPFileSystemEnumerator.SPFileSlimToProcess file, SPDocumentChangeProcessingWorkItemPayload payload, ref SPSite cachedSite, ref SPWeb cachedWeb);

	protected abstract ISPFileSystemEnumeratorHost GetFileSystemEnumeratorHost(SPDocumentChangeProcessingWorkItemPayload payload);

	protected abstract SPDocumentChangeProcessingWorkItemPayload ParseTextPayload(string textPayload);

	protected abstract string SerializeWorkItemState(SPDocumentChangeProcessingWorkItemPayload payload, ISPFileSystemEnumerator enumerator);

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		return ProcessWorkItemInternal(contentDatabase, workItems, workItem);
	}

	internal bool ProcessWorkItemInternal(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem)
	{
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		using (new SPMonitoredScope(GetType().FullName + ".ProcessWorkItem"))
		{
			ULS.SendTraceTag(7120145u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Processing workitem with [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}] [WebId:{3}] [DeliveryDate:{4}] [DelayInProcessingMinutes:{5}].", workItem.Id, workItem.ItemGuid, workItem.SiteId, workItem.WebId, workItem.DeliveryDate, (DateTime.UtcNow - workItem.DeliveryDate).TotalMinutes);
			if (!IsEnabled(contentDatabase))
			{
				ULS.SendTraceTag(7120146u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Job is disabled. Completed processing work item [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}]. Deleting workitem.", workItem.Id, workItem.ItemGuid, workItem.SiteId);
				workItem.Delete();
				return true;
			}
			SPDocumentChangeProcessingWorkItemPayload sPDocumentChangeProcessingWorkItemPayload = null;
			try
			{
				sPDocumentChangeProcessingWorkItemPayload = ParseTextPayload(workItem.TextPayload);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7374294u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Payload parsing failed with exception - {0}. TextPayload - {1}", ex.ToString(), workItem.TextPayload);
				throw;
			}
			if (sPDocumentChangeProcessingWorkItemPayload == null)
			{
				ULS.SendTraceTag(7374295u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "payload object cannot be null");
				throw new NotSupportedException();
			}
			SPFilePostProcessQosEvent sPFilePostProcessQosEvent = new SPFilePostProcessQosEvent(workItem.Id, workItem.SiteId, workItem.ItemGuid, sPDocumentChangeProcessingWorkItemPayload.IsFolder, sPDocumentChangeProcessingWorkItemPayload.SourceAction);
			if (!NeedProcessing(workItem, sPDocumentChangeProcessingWorkItemPayload, out var processResult))
			{
				workItem.Delete();
				((QosEventBase)sPFilePostProcessQosEvent).SetResult((QosErrorType)1, processResult.ToString(), 0, (string)null);
				SPLogger.LogEvent(sPFilePostProcessQosEvent, SPLogLevel.Information, "ProcessWorkItemInternal", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\SPFilePostProcessorJob.cs", 334);
				return true;
			}
			sPDocumentChangeProcessingWorkItemPayload.WorkItemId = workItem.Id;
			ULS.SendTraceTag(7374296u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Payload Information - " + sPDocumentChangeProcessingWorkItemPayload.ToString());
			ISPFileSystemEnumerator iSPFileSystemEnumerator = null;
			ISPFileSystemEnumeratorHost fileSystemEnumeratorHost = GetFileSystemEnumeratorHost(sPDocumentChangeProcessingWorkItemPayload);
			iSPFileSystemEnumerator = ((sPDocumentChangeProcessingWorkItemPayload.EnumerationStateNode != null) ? m_fileSystemEnumeratorFactory.Create(fileSystemEnumeratorHost, contentDatabase, sPDocumentChangeProcessingWorkItemPayload.EnumerationStateNode) : m_fileSystemEnumeratorFactory.Create(fileSystemEnumeratorHost, contentDatabase, workItem.SiteId, workItem.WebId, workItem.ItemGuid, sPDocumentChangeProcessingWorkItemPayload.FileLevel, sPDocumentChangeProcessingWorkItemPayload.IsFolder));
			DateTime now = DateTime.Now;
			SPSite oldSite = null;
			SPWeb oldWeb = null;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			Exception ex2 = null;
			int num = 0;
			int num2 = 0;
			try
			{
				while (iSPFileSystemEnumerator.MoveNext() && CanProcessMoreFiles(now))
				{
					SPFileSystemEnumerator.SPFileSlimToProcess current = iSPFileSystemEnumerator.Current;
					try
					{
						ULS.SendTraceTag(7120147u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Starting to process the file [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}] [Level:{3}].", workItem.Id, current.DocId, current.SiteId, current.Level);
						SPSite cachedSite = oldSite;
						SPWeb cachedWeb = oldWeb;
						try
						{
							using (new SPMonitoredScope(GetType().Name + ".Process"))
							{
								processResult = Process(contentDatabase, current, sPDocumentChangeProcessingWorkItemPayload, ref cachedSite, ref cachedWeb);
								if (processResult != FileProcessingResult.Succeeded)
								{
									stringBuilder2.AppendFormat("DocId={0}, {1}; ", current.DocId, processResult.ToString());
								}
								if (processResult == FileProcessingResult.WebInProvisioning)
								{
									break;
								}
							}
						}
						finally
						{
							UpdateWebCache(ref oldSite, ref oldWeb, cachedSite, cachedWeb);
						}
						num++;
						ULS.SendTraceTag(7120148u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Finished processing the file [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}] [Level:{3}].", workItem.Id, current.DocId, current.SiteId, current.Level);
						continue;
					}
					catch (Exception ex3)
					{
						num2++;
						ULS.SendTraceTag(7120149u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Failed processing the file [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}] [Level:{3}]. Ignore and continue. Exception - {4}.", workItem.Id, current.DocId, workItem.SiteId, current.Level, ex3.ToString());
						stringBuilder.AppendFormat("DocId={0}: {1}; ", current.DocId, ex3.ToString());
						ex2 = ex3;
						continue;
					}
				}
			}
			catch (Exception ex4)
			{
				num2++;
				ULS.SendTraceTag(36819923u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFilePostProcessWorkItem: Unexpected exception occurred [WorkItemId:{0}]: {1}.", workItem.Id, ex4.ToString());
				stringBuilder.AppendFormat("WorkItemId={0}: {1}; ", workItem.Id, ex4.ToString());
				ex2 = ex4;
			}
			finally
			{
				UpdateWebCache(ref oldSite, ref oldWeb, null, null);
			}
			sPFilePostProcessQosEvent.SuccessfulCount = num;
			sPFilePostProcessQosEvent.FailedCount = num2;
			bool flag = ex2 == null && processResult == FileProcessingResult.Succeeded;
			QosErrorType val = (QosErrorType)((!flag) ? ((ex2 == null) ? 1 : 2) : 0);
			string text = (flag ? "Success" : ((ex2 != null) ? GetExceptionErrorCode(ex2) : processResult.ToString()));
			((QosEventBase)sPFilePostProcessQosEvent).SetResult(val, text, 0, stringBuilder.ToString() + stringBuilder2.ToString());
			SPLogger.LogEvent(sPFilePostProcessQosEvent, SPLogLevel.Information, "ProcessWorkItemInternal", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\SPFilePostProcessorJob.cs", 476);
			if (processResult == FileProcessingResult.WebInProvisioning)
			{
				ULS.SendTraceTag(36488013u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Web in provisioning, the work item [WorkItemId:{0}][DocId:{1}][SiteId:{2}] needs to be postponed in {3} minutes.", workItem.Id, workItem.ItemGuid, workItem.SiteId, 5);
				workItems.UpdateWorkItem(workItem.Id, DateTime.UtcNow.AddMinutes(5.0), null, workItem.TextPayload);
			}
			else if (iSPFileSystemEnumerator.Current != null)
			{
				string textPayload = SerializeWorkItemState(sPDocumentChangeProcessingWorkItemPayload, iSPFileSystemEnumerator);
				ULS.SendTraceTag(7120150u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Has more work to do, but ran out of time. Scheduling work item [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}] to be redelivered after [Delay:{3} minutes] .", workItem.Id, workItem.ItemGuid, workItem.SiteId, WorkItemRequeueInterval);
				workItems.UpdateWorkItem(workItem.Id, DateTime.UtcNow.AddMinutes(WorkItemRequeueInterval), null, textPayload);
			}
			else
			{
				ULS.SendTraceTag(7120151u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Completed processing work item [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}]. Deleting workitem.", workItem.Id, workItem.ItemGuid, workItem.SiteId);
				workItem.Delete();
			}
			return true;
		}
	}

	internal static bool IsExpFeatureEnabled(ExpFeatureId featureId, Guid siteSubscriptionId)
	{
		try
		{
			return DarkDeploymentUtility.IsFeatureEnabled(featureId, null, siteSubscriptionId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22288606u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Unexpected, "SPFilePostProcessorJob::IsExpFeatureEnabled: Unexpected failure when checking {0}: {1}", featureId.ToString(), ex.ToString());
		}
		return false;
	}

	private static string GetExceptionErrorCode(Exception ex)
	{
		if (ex is WebException ex2)
		{
			if (ex2.Response is HttpWebResponse httpWebResponse)
			{
				return httpWebResponse.StatusCode.ToString();
			}
			return ex2.Status.ToString();
		}
		if (ex == null)
		{
			return "";
		}
		return ex.GetType().Name;
	}

	private bool NeedProcessing(SPWorkItem workItem, SPDocumentChangeProcessingWorkItemPayload payload, out FileProcessingResult processResult)
	{
		processResult = FileProcessingResult.Succeeded;
		if (payload.IsFolder && !IsExpFeatureEnabled(ExpFeatureId.MediaTAPostProcessingForFolders, Guid.Empty))
		{
			ULS.SendTraceTag(24641688u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: The work item is for a folder [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}]. ", workItem.Id, workItem.ItemGuid, workItem.SiteId);
			processResult = FileProcessingResult.WorkItemIsFolder;
			return false;
		}
		if ((payload.SourceAction == SPFilePostProcessorWorkItemSourceAction.Checkout || payload.SourceAction == SPFilePostProcessorWorkItemSourceAction.Copy || payload.SourceAction == SPFilePostProcessorWorkItemSourceAction.Rename || payload.SourceAction == SPFilePostProcessorWorkItemSourceAction.Restore) && !IsExpFeatureEnabled(ExpFeatureId.MediaTAPostProcessingOnRestore, Guid.Empty))
		{
			ULS.SendTraceTag(24641689u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: the work item was added due to Checkout/Restore/Rename/Copy [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}][SourceAction: {3}].", workItem.Id, workItem.ItemGuid, workItem.SiteId, payload.SourceAction);
			processResult = FileProcessingResult.SourceActionNotSupported;
			return false;
		}
		return true;
	}

	private bool CanProcessMoreFiles(DateTime startTime)
	{
		return (DateTime.Now - startTime).TotalMinutes < (double)WorkItemRunTime;
	}

	private void UpdateWebCache(ref SPSite oldSite, ref SPWeb oldWeb, SPSite newSite, SPWeb newWeb)
	{
		if (!IsEqual(oldWeb, newWeb))
		{
			if (oldWeb != null)
			{
				ULS.SendTraceTag(7120152u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFilePostProcessWorkItem: Disposing web with Id={0} and SiteId={1}.", oldWeb.ID, oldWeb.Site.ID);
				oldWeb.Dispose();
			}
			oldWeb = newWeb;
		}
		if (!IsEqual(oldSite, newSite))
		{
			if (oldSite != null)
			{
				ULS.SendTraceTag(7120153u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFilePostProcessWorkItem: Disposing site with Id={0}.", oldSite.ID);
				oldSite.Dispose();
			}
			oldSite = newSite;
		}
	}

	private static bool IsEqual(SPSite site1, SPSite site2)
	{
		if (site1 == null && site2 == null)
		{
			return true;
		}
		if (site1 != null && site2 != null)
		{
			return site1.ID == site2.ID;
		}
		return false;
	}

	private static bool IsEqual(SPWeb web1, SPWeb web2)
	{
		if (web1 == null && web2 == null)
		{
			return true;
		}
		if (web1 != null && web2 != null)
		{
			if (web1.ID == web2.ID)
			{
				return web1.Site.ID == web2.Site.ID;
			}
			return false;
		}
		return false;
	}
}
