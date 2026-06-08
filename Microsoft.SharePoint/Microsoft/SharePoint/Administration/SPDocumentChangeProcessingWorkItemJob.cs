using System;
using System.Net;
using System.Text;
using Cil;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008CA RID: 2250
	internal abstract class SPDocumentChangeProcessingWorkItemJob : SPWorkItemJobDefinition
	{
		// Token: 0x06005D44 RID: 23876 RVA: 0x002C9A37 File Offset: 0x002C7C37
		protected SPDocumentChangeProcessingWorkItemJob()
		{
		}

		// Token: 0x06005D45 RID: 23877 RVA: 0x002C9A61 File Offset: 0x002C7C61
		protected SPDocumentChangeProcessingWorkItemJob(string name, SPWebApplication webApp, SPJobLockType jobLockType)
			: base(name, webApp, jobLockType)
		{
		}

		// Token: 0x06005D46 RID: 23878 RVA: 0x002C9A8E File Offset: 0x002C7C8E
		protected SPDocumentChangeProcessingWorkItemJob(ISPFileSystemEnumeratorFactory fileSystemEnumeratorFactory)
		{
			this.m_fileSystemEnumeratorFactory = fileSystemEnumeratorFactory;
		}

		// Token: 0x17001A1A RID: 6682
		// (get) Token: 0x06005D47 RID: 23879 RVA: 0x002C9ABF File Offset: 0x002C7CBF
		// (set) Token: 0x06005D48 RID: 23880 RVA: 0x002C9AC7 File Offset: 0x002C7CC7
		public long FetchLimit
		{
			get
			{
				return this.m_fetchLimit;
			}
			set
			{
				this.m_fetchLimit = value;
			}
		}

		// Token: 0x06005D49 RID: 23881 RVA: 0x002C9AD0 File Offset: 0x002C7CD0
		protected virtual bool IsEnabled(SPContentDatabase database)
		{
			return true;
		}

		// Token: 0x06005D4A RID: 23882
		protected abstract SPDocumentChangeProcessingWorkItemJob.FileProcessingResult Process(SPContentDatabase database, SPFileSystemEnumerator.SPFileSlimToProcess file, SPDocumentChangeProcessingWorkItemPayload payload, ref SPSite cachedSite, ref SPWeb cachedWeb);

		// Token: 0x06005D4B RID: 23883
		protected abstract ISPFileSystemEnumeratorHost GetFileSystemEnumeratorHost(SPDocumentChangeProcessingWorkItemPayload payload);

		// Token: 0x06005D4C RID: 23884
		protected abstract SPDocumentChangeProcessingWorkItemPayload ParseTextPayload(string textPayload);

		// Token: 0x06005D4D RID: 23885
		protected abstract string SerializeWorkItemState(SPDocumentChangeProcessingWorkItemPayload payload, ISPFileSystemEnumerator enumerator);

		// Token: 0x17001A1B RID: 6683
		// (get) Token: 0x06005D4E RID: 23886 RVA: 0x002C9AD3 File Offset: 0x002C7CD3
		// (set) Token: 0x06005D4F RID: 23887 RVA: 0x002C9ADB File Offset: 0x002C7CDB
		public int WorkItemRunTime
		{
			get
			{
				return this.m_workitemRunTime;
			}
			set
			{
				this.m_workitemRunTime = value;
			}
		}

		// Token: 0x17001A1C RID: 6684
		// (get) Token: 0x06005D50 RID: 23888 RVA: 0x002C9AE4 File Offset: 0x002C7CE4
		// (set) Token: 0x06005D51 RID: 23889 RVA: 0x002C9AEC File Offset: 0x002C7CEC
		public int WorkItemRequeueInterval
		{
			get
			{
				return this.m_workitemReQueueInterval;
			}
			set
			{
				this.m_workitemReQueueInterval = value;
			}
		}

		// Token: 0x06005D52 RID: 23890 RVA: 0x002C9AF5 File Offset: 0x002C7CF5
		protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
		{
			return this.ProcessWorkItemInternal(contentDatabase, workItems, workItem);
		}

		// Token: 0x06005D53 RID: 23891 RVA: 0x002C9B00 File Offset: 0x002C7D00
		internal bool ProcessWorkItemInternal(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem)
		{
			bool flag;
			using (new SPMonitoredScope(base.GetType().FullName + ".ProcessWorkItem"))
			{
				ULS.SendTraceTag(7120145U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Processing workitem with [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}] [WebId:{3}] [DeliveryDate:{4}] [DelayInProcessingMinutes:{5}].", new object[]
				{
					workItem.Id,
					workItem.ItemGuid,
					workItem.SiteId,
					workItem.WebId,
					workItem.DeliveryDate,
					(DateTime.UtcNow - workItem.DeliveryDate).TotalMinutes
				});
				if (!this.IsEnabled(contentDatabase))
				{
					ULS.SendTraceTag(7120146U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Job is disabled. Completed processing work item [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}]. Deleting workitem.", new object[] { workItem.Id, workItem.ItemGuid, workItem.SiteId });
					workItem.Delete();
					flag = true;
				}
				else
				{
					SPDocumentChangeProcessingWorkItemPayload spdocumentChangeProcessingWorkItemPayload = null;
					try
					{
						spdocumentChangeProcessingWorkItemPayload = this.ParseTextPayload(workItem.TextPayload);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(7374294U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Payload parsing failed with exception - {0}. TextPayload - {1}", new object[]
						{
							ex.ToString(),
							workItem.TextPayload
						});
						throw;
					}
					if (spdocumentChangeProcessingWorkItemPayload == null)
					{
						ULS.SendTraceTag(7374295U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "payload object cannot be null");
						throw new NotSupportedException();
					}
					SPFilePostProcessQosEvent spfilePostProcessQosEvent = new SPFilePostProcessQosEvent(workItem.Id, workItem.SiteId, workItem.ItemGuid, spdocumentChangeProcessingWorkItemPayload.IsFolder, spdocumentChangeProcessingWorkItemPayload.SourceAction);
					SPDocumentChangeProcessingWorkItemJob.FileProcessingResult fileProcessingResult;
					if (!this.NeedProcessing(workItem, spdocumentChangeProcessingWorkItemPayload, out fileProcessingResult))
					{
						workItem.Delete();
						spfilePostProcessQosEvent.SetResult(QosErrorType.ExpectedFailure, fileProcessingResult.ToString(), 0, null);
						SPLogger.LogEvent(spfilePostProcessQosEvent, SPLogLevel.Information, "ProcessWorkItemInternal", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\SPFilePostProcessorJob.cs", 334);
						flag = true;
					}
					else
					{
						spdocumentChangeProcessingWorkItemPayload.WorkItemId = workItem.Id;
						ULS.SendTraceTag(7374296U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Payload Information - " + spdocumentChangeProcessingWorkItemPayload.ToString());
						ISPFileSystemEnumerator ispfileSystemEnumerator = null;
						ISPFileSystemEnumeratorHost fileSystemEnumeratorHost = this.GetFileSystemEnumeratorHost(spdocumentChangeProcessingWorkItemPayload);
						if (spdocumentChangeProcessingWorkItemPayload.EnumerationStateNode == null)
						{
							ispfileSystemEnumerator = this.m_fileSystemEnumeratorFactory.Create(fileSystemEnumeratorHost, contentDatabase, workItem.SiteId, workItem.WebId, workItem.ItemGuid, spdocumentChangeProcessingWorkItemPayload.FileLevel, spdocumentChangeProcessingWorkItemPayload.IsFolder);
						}
						else
						{
							ispfileSystemEnumerator = this.m_fileSystemEnumeratorFactory.Create(fileSystemEnumeratorHost, contentDatabase, spdocumentChangeProcessingWorkItemPayload.EnumerationStateNode);
						}
						DateTime now = DateTime.Now;
						SPSite spsite = null;
						SPWeb spweb = null;
						StringBuilder stringBuilder = new StringBuilder();
						StringBuilder stringBuilder2 = new StringBuilder();
						Exception ex2 = null;
						int num = 0;
						int num2 = 0;
						try
						{
							while (ispfileSystemEnumerator.MoveNext() && this.CanProcessMoreFiles(now))
							{
								SPFileSystemEnumerator.SPFileSlimToProcess spfileSlimToProcess = ispfileSystemEnumerator.Current;
								try
								{
									ULS.SendTraceTag(7120147U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Starting to process the file [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}] [Level:{3}].", new object[] { workItem.Id, spfileSlimToProcess.DocId, spfileSlimToProcess.SiteId, spfileSlimToProcess.Level });
									SPSite spsite2 = spsite;
									SPWeb spweb2 = spweb;
									try
									{
										using (new SPMonitoredScope(base.GetType().Name + ".Process"))
										{
											fileProcessingResult = this.Process(contentDatabase, spfileSlimToProcess, spdocumentChangeProcessingWorkItemPayload, ref spsite2, ref spweb2);
											if (fileProcessingResult != SPDocumentChangeProcessingWorkItemJob.FileProcessingResult.Succeeded)
											{
												stringBuilder2.AppendFormat("DocId={0}, {1}; ", spfileSlimToProcess.DocId, fileProcessingResult.ToString());
											}
											if (fileProcessingResult == SPDocumentChangeProcessingWorkItemJob.FileProcessingResult.WebInProvisioning)
											{
												break;
											}
										}
									}
									finally
									{
										this.UpdateWebCache(ref spsite, ref spweb, spsite2, spweb2);
									}
									num++;
									ULS.SendTraceTag(7120148U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Finished processing the file [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}] [Level:{3}].", new object[] { workItem.Id, spfileSlimToProcess.DocId, spfileSlimToProcess.SiteId, spfileSlimToProcess.Level });
								}
								catch (Exception ex3)
								{
									num2++;
									ULS.SendTraceTag(7120149U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Failed processing the file [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}] [Level:{3}]. Ignore and continue. Exception - {4}.", new object[]
									{
										workItem.Id,
										spfileSlimToProcess.DocId,
										workItem.SiteId,
										spfileSlimToProcess.Level,
										ex3.ToString()
									});
									stringBuilder.AppendFormat("DocId={0}: {1}; ", spfileSlimToProcess.DocId, ex3.ToString());
									ex2 = ex3;
								}
							}
						}
						catch (Exception ex4)
						{
							num2++;
							ULS.SendTraceTag(36819923U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFilePostProcessWorkItem: Unexpected exception occurred [WorkItemId:{0}]: {1}.", new object[]
							{
								workItem.Id,
								ex4.ToString()
							});
							stringBuilder.AppendFormat("WorkItemId={0}: {1}; ", workItem.Id, ex4.ToString());
							ex2 = ex4;
						}
						finally
						{
							this.UpdateWebCache(ref spsite, ref spweb, null, null);
						}
						spfilePostProcessQosEvent.SuccessfulCount = num;
						spfilePostProcessQosEvent.FailedCount = num2;
						bool flag2 = ex2 == null && fileProcessingResult == SPDocumentChangeProcessingWorkItemJob.FileProcessingResult.Succeeded;
						QosErrorType qosErrorType = (flag2 ? QosErrorType.Success : ((ex2 != null) ? QosErrorType.UnexpectedFailure : QosErrorType.ExpectedFailure));
						string text = (flag2 ? "Success" : ((ex2 != null) ? SPDocumentChangeProcessingWorkItemJob.GetExceptionErrorCode(ex2) : fileProcessingResult.ToString()));
						spfilePostProcessQosEvent.SetResult(qosErrorType, text, 0, stringBuilder.ToString() + stringBuilder2.ToString());
						SPLogger.LogEvent(spfilePostProcessQosEvent, SPLogLevel.Information, "ProcessWorkItemInternal", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\SPFilePostProcessorJob.cs", 476);
						if (fileProcessingResult == SPDocumentChangeProcessingWorkItemJob.FileProcessingResult.WebInProvisioning)
						{
							ULS.SendTraceTag(36488013U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Web in provisioning, the work item [WorkItemId:{0}][DocId:{1}][SiteId:{2}] needs to be postponed in {3} minutes.", new object[] { workItem.Id, workItem.ItemGuid, workItem.SiteId, 5 });
							workItems.UpdateWorkItem(workItem.Id, DateTime.UtcNow.AddMinutes(5.0), null, workItem.TextPayload);
						}
						else if (ispfileSystemEnumerator.Current != null)
						{
							string text2 = this.SerializeWorkItemState(spdocumentChangeProcessingWorkItemPayload, ispfileSystemEnumerator);
							ULS.SendTraceTag(7120150U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Has more work to do, but ran out of time. Scheduling work item [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}] to be redelivered after [Delay:{3} minutes] .", new object[] { workItem.Id, workItem.ItemGuid, workItem.SiteId, this.WorkItemRequeueInterval });
							workItems.UpdateWorkItem(workItem.Id, DateTime.UtcNow.AddMinutes((double)this.WorkItemRequeueInterval), null, text2);
						}
						else
						{
							ULS.SendTraceTag(7120151U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: Completed processing work item [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}]. Deleting workitem.", new object[] { workItem.Id, workItem.ItemGuid, workItem.SiteId });
							workItem.Delete();
						}
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x06005D54 RID: 23892 RVA: 0x002CA2D4 File Offset: 0x002C84D4
		internal static bool IsExpFeatureEnabled(ExpFeatureId featureId, Guid siteSubscriptionId)
		{
			try
			{
				return DarkDeploymentUtility.IsFeatureEnabled(featureId, null, siteSubscriptionId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22288606U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Unexpected, "SPFilePostProcessorJob::IsExpFeatureEnabled: Unexpected failure when checking {0}: {1}", new object[]
				{
					featureId.ToString(),
					ex.ToString()
				});
			}
			return false;
		}

		// Token: 0x06005D55 RID: 23893 RVA: 0x002CA338 File Offset: 0x002C8538
		private static string GetExceptionErrorCode(Exception ex)
		{
			WebException ex2 = ex as WebException;
			if (ex2 != null)
			{
				HttpWebResponse httpWebResponse = ex2.Response as HttpWebResponse;
				if (httpWebResponse != null)
				{
					return httpWebResponse.StatusCode.ToString();
				}
				return ex2.Status.ToString();
			}
			else
			{
				if (ex == null)
				{
					return "";
				}
				return ex.GetType().Name;
			}
		}

		// Token: 0x06005D56 RID: 23894 RVA: 0x002CA394 File Offset: 0x002C8594
		private bool NeedProcessing(SPWorkItem workItem, SPDocumentChangeProcessingWorkItemPayload payload, out SPDocumentChangeProcessingWorkItemJob.FileProcessingResult processResult)
		{
			processResult = SPDocumentChangeProcessingWorkItemJob.FileProcessingResult.Succeeded;
			if (payload.IsFolder && !SPDocumentChangeProcessingWorkItemJob.IsExpFeatureEnabled(ExpFeatureId.MediaTAPostProcessingForFolders, Guid.Empty))
			{
				ULS.SendTraceTag(24641688U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: The work item is for a folder [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}]. ", new object[] { workItem.Id, workItem.ItemGuid, workItem.SiteId });
				processResult = SPDocumentChangeProcessingWorkItemJob.FileProcessingResult.WorkItemIsFolder;
				return false;
			}
			if ((payload.SourceAction == SPFilePostProcessorWorkItemSourceAction.Checkout || payload.SourceAction == SPFilePostProcessorWorkItemSourceAction.Copy || payload.SourceAction == SPFilePostProcessorWorkItemSourceAction.Rename || payload.SourceAction == SPFilePostProcessorWorkItemSourceAction.Restore) && !SPDocumentChangeProcessingWorkItemJob.IsExpFeatureEnabled(ExpFeatureId.MediaTAPostProcessingOnRestore, Guid.Empty))
			{
				ULS.SendTraceTag(24641689U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFilePostProcessWorkItem: the work item was added due to Checkout/Restore/Rename/Copy [WorkItemId:{0}] [DocId:{1}] [SiteId:{2}][SourceAction: {3}].", new object[] { workItem.Id, workItem.ItemGuid, workItem.SiteId, payload.SourceAction });
				processResult = SPDocumentChangeProcessingWorkItemJob.FileProcessingResult.SourceActionNotSupported;
				return false;
			}
			return true;
		}

		// Token: 0x06005D57 RID: 23895 RVA: 0x002CA49C File Offset: 0x002C869C
		private bool CanProcessMoreFiles(DateTime startTime)
		{
			return (DateTime.Now - startTime).TotalMinutes < (double)this.WorkItemRunTime;
		}

		// Token: 0x06005D58 RID: 23896 RVA: 0x002CA4C8 File Offset: 0x002C86C8
		private void UpdateWebCache(ref SPSite oldSite, ref SPWeb oldWeb, SPSite newSite, SPWeb newWeb)
		{
			if (!SPDocumentChangeProcessingWorkItemJob.IsEqual(oldWeb, newWeb))
			{
				if (oldWeb != null)
				{
					ULS.SendTraceTag(7120152U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFilePostProcessWorkItem: Disposing web with Id={0} and SiteId={1}.", new object[]
					{
						oldWeb.ID,
						oldWeb.Site.ID
					});
					oldWeb.Dispose();
				}
				oldWeb = newWeb;
			}
			if (!SPDocumentChangeProcessingWorkItemJob.IsEqual(oldSite, newSite))
			{
				if (oldSite != null)
				{
					ULS.SendTraceTag(7120153U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFilePostProcessWorkItem: Disposing site with Id={0}.", new object[] { oldSite.ID });
					oldSite.Dispose();
				}
				oldSite = newSite;
			}
		}

		// Token: 0x06005D59 RID: 23897 RVA: 0x002CA575 File Offset: 0x002C8775
		private static bool IsEqual(SPSite site1, SPSite site2)
		{
			return (site1 == null && site2 == null) || (site1 != null && site2 != null && site1.ID == site2.ID);
		}

		// Token: 0x06005D5A RID: 23898 RVA: 0x002CA598 File Offset: 0x002C8798
		private static bool IsEqual(SPWeb web1, SPWeb web2)
		{
			return (web1 == null && web2 == null) || (web1 != null && web2 != null && web1.ID == web2.ID && web1.Site.ID == web2.Site.ID);
		}

		// Token: 0x04003841 RID: 14401
		private const int DefaultDelayProcessInMinute = 5;

		// Token: 0x04003842 RID: 14402
		[Persisted]
		private long m_fetchLimit = 50L;

		// Token: 0x04003843 RID: 14403
		[Persisted]
		private int m_workitemRunTime = 1;

		// Token: 0x04003844 RID: 14404
		[Persisted]
		private int m_workitemReQueueInterval = 5;

		// Token: 0x04003845 RID: 14405
		private ISPFileSystemEnumeratorFactory m_fileSystemEnumeratorFactory = new SPFileSystemEnumeratorFactory();

		// Token: 0x020008CB RID: 2251
		internal enum FileProcessingResult
		{
			// Token: 0x04003847 RID: 14407
			Succeeded,
			// Token: 0x04003848 RID: 14408
			FileDoesNotExistOrAlreadyPostProcessed,
			// Token: 0x04003849 RID: 14409
			ExtensionNotSupported,
			// Token: 0x0400384A RID: 14410
			FileContentHasChanged,
			// Token: 0x0400384B RID: 14411
			WorkItemIsFolder,
			// Token: 0x0400384C RID: 14412
			SourceActionNotSupported,
			// Token: 0x0400384D RID: 14413
			WebInProvisioning
		}
	}
}
