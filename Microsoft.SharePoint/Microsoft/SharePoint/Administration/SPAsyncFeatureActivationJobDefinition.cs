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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000756 RID: 1878
	internal class SPAsyncFeatureActivationJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x06004925 RID: 18725 RVA: 0x0023E430 File Offset: 0x0023C630
		public SPAsyncFeatureActivationJobDefinition()
		{
		}

		// Token: 0x06004926 RID: 18726 RVA: 0x0023E438 File Offset: 0x0023C638
		public SPAsyncFeatureActivationJobDefinition(SPWebApplication webApplication)
			: base("job-async-feature-activation", webApplication, SPAsyncFeatureActivationJobDefinition.JobLockType)
		{
		}

		// Token: 0x06004927 RID: 18727 RVA: 0x0023E44B File Offset: 0x0023C64B
		public SPAsyncFeatureActivationJobDefinition(string displayName, SPWebApplication webApplication)
			: base(displayName, webApplication, SPAsyncFeatureActivationJobDefinition.JobLockType)
		{
		}

		// Token: 0x17001401 RID: 5121
		// (get) Token: 0x06004928 RID: 18728 RVA: 0x0023E45A File Offset: 0x0023C65A
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "SPAsyncFeatureActivationJobDefinitionTimerJobTitle", new object[0]);
			}
		}

		// Token: 0x17001402 RID: 5122
		// (get) Token: 0x06004929 RID: 18729 RVA: 0x0023E471 File Offset: 0x0023C671
		public override string Description
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "SPAsyncFeatureActivationJobDefinitionTimerJobDescription", new object[0]);
			}
		}

		// Token: 0x0600492A RID: 18730 RVA: 0x0023E488 File Offset: 0x0023C688
		public override Guid WorkItemType()
		{
			return SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationWorkType;
		}

		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x0600492B RID: 18731 RVA: 0x0023E48F File Offset: 0x0023C68F
		public override int BatchFetchLimit
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x0600492C RID: 18732 RVA: 0x0023E492 File Offset: 0x0023C692
		protected override bool EnableRandomDatabaseProcessing
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600492D RID: 18733 RVA: 0x0023E498 File Offset: 0x0023C698
		public override void Execute(SPJobState jobState)
		{
			ULS.SendTraceTag(17367683U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "<LogTimerJobInstance> Starting timer {0} ({1}) for web application: {2}. Function: SPAsyncFeatureActivationJob:Execute", new object[]
			{
				this.DisplayName,
				this.WorkItemType(),
				base.WebApplication.Name
			});
			base.Execute(jobState);
			ULS.SendTraceTag(17367684U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "<LogTimerJobInstance> Finishing on timer {0} ({1}) for web application: {2}.  Function: SPAsyncFeatureActivationJob:Execute", new object[]
			{
				this.DisplayName,
				this.WorkItemType(),
				base.WebApplication.Name
			});
		}

		// Token: 0x0600492E RID: 18734 RVA: 0x0023E534 File Offset: 0x0023C734
		protected override bool ProcessWorkItem(SPContentDatabase db, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
		{
			SPSite spsite = new SPSite(workItem.SiteId);
			SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationTimerJobContext asyncFeatureActivationTimerJobContext = new SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationTimerJobContext
			{
				DisplayName = this.DisplayName,
				RootSite = spsite,
				WorkItem = workItem,
				WorkItemCollection = workItems
			};
			if (workItem.BinaryPayload != null)
			{
				asyncFeatureActivationTimerJobContext.AsyncFeatureActivationProperties = SPAsyncFeatureActivationJobDefinition.TryDeserializeAsyncFeatureActivationProperties(workItem.BinaryPayload);
			}
			SPAsyncFeatureActivationJobDefinition.ProcessWorkItem(asyncFeatureActivationTimerJobContext);
			return true;
		}

		// Token: 0x0600492F RID: 18735 RVA: 0x0023E598 File Offset: 0x0023C798
		private static void ProcessWorkItem(SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationTimerJobContext timerJobCtx)
		{
			SPSite spsite = null;
			try
			{
				spsite = timerJobCtx.RootSite;
				ULS.SendTraceTag(17367685U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AsyncFeatureActivationJobDefinition.ProcessWorkItem started for ManagerType ({0}) and site {1}", new object[]
				{
					timerJobCtx.WorkItem.SubType,
					spsite.SiteId
				});
				SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationProperties asyncFeatureActivationProperties = new SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationProperties();
				if (timerJobCtx.AsyncFeatureActivationProperties != null)
				{
					asyncFeatureActivationProperties = timerJobCtx.AsyncFeatureActivationProperties;
				}
				if (timerJobCtx.WorkItem == null)
				{
					ULS.SendTraceTag(17367686U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AsyncFeatureActivationJobDefintion.ProcessWorkItem: No Work Item Found!: {0}", new object[] { timerJobCtx.WorkItem.SubType });
				}
				else if (asyncFeatureActivationProperties.RetryCount >= 4)
				{
					ULS.SendTraceTag(17367688U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AsyncFeatureActivationJobDefintion.ProcessWorkItem: Reached maximum retry count for site : {0} not retrying", new object[] { spsite.SiteId });
				}
				else
				{
					bool flag = false;
					string text = string.Empty;
					long num = (long)DateTime.UtcNow.Subtract(timerJobCtx.WorkItem.Created).TotalSeconds;
					if (num < 0L)
					{
						num = 0L;
					}
					using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("AsyncFeatureActivationJobDefintion.ProcessWorkItemInternal: Calling ProcessWorkItemInternal for Site:  " + spsite.SiteId, 1000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter(),
						new SPRequestUsageCounter(),
						new SPServiceCallCounter(int.MaxValue),
						new SPCPUCycleCounter()
					}))
					{
						try
						{
							string textPayload = timerJobCtx.WorkItem.TextPayload;
							flag = SPAsyncFeatureActivationJobDefinition.ProcessWorkItemInternal(spsite, textPayload, out text);
							if (flag)
							{
								timerJobCtx.WorkItemCollection.SubCollection(spsite, spsite.RootWeb, 0U, (uint)timerJobCtx.WorkItemCollection.Count).DeleteWorkItem(timerJobCtx.WorkItem.Id);
							}
						}
						catch (Exception ex)
						{
							text = ex.ToString();
							throw;
						}
						finally
						{
							if (!flag)
							{
								ULS.SendTraceTag(17367692U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AsyncFeatureActivationJobDefinition.ProcessWorkItem: Increasing failure count for Site {0} as work item did not succeed", new object[] { spsite.SiteId });
								asyncFeatureActivationProperties.RetryCount++;
								if (asyncFeatureActivationProperties.RetryCount == 4 && !asyncFeatureActivationProperties.AlertRaised)
								{
									ULS.SendTraceTag(17367687U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AsyncFeatureActivationJobDefinition.ProcessWorkItem: Reached maximum retry count for site : {0} Logging alert", new object[] { spsite.SiteId });
									SPAsyncFeatureActivationJobDefinition.RaiseFailureEvent(text, spsite);
									asyncFeatureActivationProperties.AlertRaised = true;
								}
								timerJobCtx.WorkItem.BinaryPayload = SPAsyncFeatureActivationJobDefinition.SerializeObjectToBinaryFormat(asyncFeatureActivationProperties);
								timerJobCtx.WorkItem.Update();
							}
							try
							{
								SPAsyncFeatureActivationJobUsageProvider.LogUsage(spmonitoredScope, spsite.SiteId, spsite.ContentDatabase.Name, spsite.RootWeb.WebTemplate, num, asyncFeatureActivationProperties.RetryCount, text, flag, timerJobCtx.DisplayName);
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(17609993U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AsyncFeatureActivationJobDefinition.ProcessWorkItem: Usage Logging threw an exception: {0}", new object[] { ex2.ToString() });
							}
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(17367693U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AsyncFeatureActivationJobDefintion.ProcessWorkItem: Failure to Process Site {0}: {1}", new object[]
				{
					spsite.SiteId,
					ex3.ToString()
				});
			}
		}

		// Token: 0x17001405 RID: 5125
		// (get) Token: 0x06004930 RID: 18736 RVA: 0x0023E948 File Offset: 0x0023CB48
		internal static SPJobLockType JobLockType
		{
			get
			{
				return SPAsyncFeatureActivationJobDefinition._lockType;
			}
		}

		// Token: 0x06004931 RID: 18737 RVA: 0x0023E94F File Offset: 0x0023CB4F
		public void Dispose()
		{
		}

		// Token: 0x06004932 RID: 18738 RVA: 0x0023E954 File Offset: 0x0023CB54
		private static void PerformNonFeatureActivationTasks(SPSite site)
		{
			try
			{
				if (SPFarm.CheckFlag(ServerDebugFlags.EnableTablesToExcludeForCopy))
				{
					site.RecalculateStorageMetrics();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18916514U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AsyncFeatureActivationJobDefinition.PerformNonFeatureActivationTasks: Unknown Error while processing for Site {0}. Error {1}", new object[] { site.SiteId, ex });
			}
		}

		// Token: 0x06004933 RID: 18739 RVA: 0x0023ECDC File Offset: 0x0023CEDC
		private static bool ProcessWorkItemInternal(SPSite rootSite, string featuresToActivateString, out string error)
		{
			if (rootSite == null)
			{
				throw new ArgumentNullException("rootSite");
			}
			string errorMessage = string.Empty;
			SPFeatureLock featureLock = new SPFeatureLock(rootSite, SPAsyncFeatureActivationJobDefinition.FeatureActivationLockerId);
			bool lockAcquired = false;
			bool success = false;
			SPFeatureActivationInfoCollection faiCol = null;
			if (!SPFeatureActivationInfoCollection.TryParse(featuresToActivateString, out faiCol))
			{
				ULS.SendTraceTag(17367689U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AsyncFeatureActivationJobDefintition.ProcessWorkItem Could not Parse FeaturesToActivateString {0} for Site {1}", new object[] { featuresToActivateString, rootSite.SiteId });
			}
			FeatureLockStatus lockStatus;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				try
				{
					SPAsyncFeatureActivationJobDefinition.PerformNonFeatureActivationTasks(rootSite);
					lockAcquired = featureLock.AcquireLock(Guid.Empty, out lockStatus);
					if (lockAcquired)
					{
						SPFeatureActivationContext.Current.Clear();
						SPFeatureActivationContext.Current.IsAsynchronousFeatureActivationPhase = true;
						SPFeatureActivationManager.ProvisionFieldsAndContentTypes(rootSite);
						foreach (SPFeatureActivationInfo spfeatureActivationInfo in faiCol)
						{
							ULS.SendTraceTag(17609994U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AsyncFeatureActivationJobDefintion.ProcessWorkItemInternal: Activating Feature {0} for Site", new object[] { spfeatureActivationInfo.FeatureId, rootSite.SiteId });
							SPAsyncFeatureActivationJobDefinition.ActivateInternal(rootSite, spfeatureActivationInfo);
							if (stopwatch.ElapsedMilliseconds > (long)(SPAsyncFeatureActivationJobDefinition.featureActivationOverrunThresholdSeconds * 1000))
							{
								try
								{
									List<Guid> list = SPAsyncFeatureActivationJobDefinition.DequeueOnDemandActivationRequests(rootSite);
									using (List<Guid>.Enumerator enumerator2 = list.GetEnumerator())
									{
										while (enumerator2.MoveNext())
										{
											Guid onDemandFeatureId = enumerator2.Current;
											SPFeatureActivationInfo spfeatureActivationInfo2 = faiCol.Find((SPFeatureActivationInfo x) => x.FeatureId == onDemandFeatureId);
											if (spfeatureActivationInfo2 != null)
											{
												SPAsyncFeatureActivationJobDefinition.ActivateInternal(rootSite, spfeatureActivationInfo2);
											}
											else
											{
												ULS.SendTraceTag(17908825U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AsyncFeatureActivationJobDefinition.ProcessWorkItemInternal: Feature {0} is not part of Async Feature Activation list. Skipping the Request", new object[] { onDemandFeatureId });
											}
										}
									}
									stopwatch.Reset();
									stopwatch.Start();
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(17908826U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AsyncFeatureActivationJobDefinition.ProcessWorkItemInternal: Could not Check or Activate Priority Feature for Site {0}. Error {1}", new object[]
									{
										rootSite.SiteId,
										ex.ToString()
									});
								}
							}
						}
						rootSite.AsyncFeatureActivationPending = false;
						rootSite.ResetRootWeb();
						success = true;
					}
					else
					{
						errorMessage = string.Format(CultureInfo.InvariantCulture, "AsyncFeatureActivationJobDefinition.ProcessWorkItem: Failure to Process Site {0} due to failure to acquire lock", new object[] { rootSite.SiteId });
						ULS.SendTraceTag(17367691U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, errorMessage);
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

		// Token: 0x06004934 RID: 18740 RVA: 0x0023EDA4 File Offset: 0x0023CFA4
		private static List<Guid> DequeueOnDemandActivationRequests(SPSite site)
		{
			List<Guid> list = new List<Guid>();
			if (!site.ContentDatabase.SupportsOnDemandFeatureActivation)
			{
				return list;
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DequeueFeatureActivationRequests(new Guid?(site.SiteId)))
			{
				using (SqlDataReader sqlDataReader = site.ContentDatabase.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						list.Add((Guid)sqlDataReader["FeatureId"]);
					}
				}
			}
			ULS.SendTraceTag(17908827U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AsyncFeatureActivationJobDefinition.DequeueOnDemandActivationRequests: Returned {0} Requests for Activation", new object[] { list.Count });
			return list;
		}

		// Token: 0x06004935 RID: 18741 RVA: 0x0023EE70 File Offset: 0x0023D070
		private static void ActivateInternal(SPSite rootSite, SPFeatureActivationInfo fai)
		{
			if (fai.WebId == Guid.Empty)
			{
				SPFeatureActivationManager.AddFeature(rootSite, fai.FeatureId);
				return;
			}
			using (SPWeb spweb = rootSite.OpenWeb(fai.WebId))
			{
				SPFeatureActivationManager.AddFeature(spweb, fai.FeatureId);
			}
		}

		// Token: 0x06004936 RID: 18742 RVA: 0x0023EED4 File Offset: 0x0023D0D4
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
				ULS.SendTraceTag(17609995U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AsyncFeatureActivationJobDefintion.RaiseFailureEvent: Failure to Raise Event for Site {0}: {1}", new object[]
				{
					guid,
					ex.ToString()
				});
			}
		}

		// Token: 0x06004937 RID: 18743 RVA: 0x0023EF5C File Offset: 0x0023D15C
		internal static byte[] SerializeObjectToBinaryFormat(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			IFormatter formatter = new BinaryFormatter();
			byte[] array2;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				formatter.Serialize(memoryStream, obj);
				byte[] array = memoryStream.ToArray();
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06004938 RID: 18744 RVA: 0x0023EFB4 File Offset: 0x0023D1B4
		internal static SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationProperties TryDeserializeAsyncFeatureActivationProperties(byte[] payload)
		{
			SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationProperties asyncFeatureActivationProperties = null;
			try
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter(null, new StreamingContext(StreamingContextStates.All));
				using (MemoryStream memoryStream = new MemoryStream(payload))
				{
					binaryFormatter.Binder = new SafeSerialization.ValidatingBinder(new SafeSerialization.AllowList(SPAsyncFeatureActivationJobDefinition.expectedTypes), false, null);
					asyncFeatureActivationProperties = binaryFormatter.Deserialize(memoryStream) as SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationProperties;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17367694U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex.ToString());
			}
			return asyncFeatureActivationProperties;
		}

		// Token: 0x04002DB3 RID: 11699
		internal const string DefaultName = "job-async-feature-activation";

		// Token: 0x04002DB4 RID: 11700
		internal const int MaxRetryCount = 4;

		// Token: 0x04002DB5 RID: 11701
		internal static readonly Guid AsyncFeatureActivationWorkType = new Guid("b889cbeb-2b39-4916-830c-68cc565d4b92");

		// Token: 0x04002DB6 RID: 11702
		private static readonly Guid FeatureActivationLockerId = new Guid("8db70563-432e-4283-b235-d7a1e074d938");

		// Token: 0x04002DB7 RID: 11703
		private static int featureActivationOverrunThresholdSeconds = 5;

		// Token: 0x04002DB8 RID: 11704
		private static SPJobLockType _lockType = SPJobLockType.None;

		// Token: 0x04002DB9 RID: 11705
		private static readonly Type[] expectedTypes = new Type[]
		{
			typeof(SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationProperties),
			typeof(string),
			typeof(int),
			typeof(bool)
		};

		// Token: 0x02000757 RID: 1879
		[Serializable]
		internal class AsyncFeatureActivationProperties : ISerializable
		{
			// Token: 0x0600493A RID: 18746 RVA: 0x0023F0BC File Offset: 0x0023D2BC
			public AsyncFeatureActivationProperties()
			{
			}

			// Token: 0x17001406 RID: 5126
			// (get) Token: 0x0600493B RID: 18747 RVA: 0x0023F0C4 File Offset: 0x0023D2C4
			// (set) Token: 0x0600493C RID: 18748 RVA: 0x0023F0CC File Offset: 0x0023D2CC
			public bool AlertRaised
			{
				get
				{
					return this.alertRaised;
				}
				set
				{
					this.alertRaised = value;
				}
			}

			// Token: 0x17001407 RID: 5127
			// (get) Token: 0x0600493D RID: 18749 RVA: 0x0023F0D5 File Offset: 0x0023D2D5
			// (set) Token: 0x0600493E RID: 18750 RVA: 0x0023F0DD File Offset: 0x0023D2DD
			public int RetryCount
			{
				get
				{
					return this.retryCount;
				}
				set
				{
					this.retryCount = value;
				}
			}

			// Token: 0x17001408 RID: 5128
			// (get) Token: 0x0600493F RID: 18751 RVA: 0x0023F0E6 File Offset: 0x0023D2E6
			// (set) Token: 0x06004940 RID: 18752 RVA: 0x0023F0EE File Offset: 0x0023D2EE
			public int PreferredLanguage
			{
				get
				{
					return this.lcid;
				}
				set
				{
					this.lcid = value;
				}
			}

			// Token: 0x06004941 RID: 18753 RVA: 0x0023F0F8 File Offset: 0x0023D2F8
			public void GetObjectData(SerializationInfo info, StreamingContext context)
			{
				if (info != null)
				{
					info.AddValue("alertRaised", this.alertRaised, typeof(bool));
					info.AddValue("retryCount", this.retryCount, typeof(int));
					info.AddValue("lcid", this.lcid, typeof(int));
				}
			}

			// Token: 0x06004942 RID: 18754 RVA: 0x0023F168 File Offset: 0x0023D368
			public AsyncFeatureActivationProperties(SerializationInfo info, StreamingContext context)
			{
				if (info != null)
				{
					this.alertRaised = (bool)info.GetValue("alertRaised", typeof(bool));
					this.retryCount = (int)info.GetValue("retryCount", typeof(int));
					this.lcid = (int)info.GetValue("lcid", typeof(int));
				}
			}

			// Token: 0x04002DBA RID: 11706
			private bool alertRaised;

			// Token: 0x04002DBB RID: 11707
			private int retryCount;

			// Token: 0x04002DBC RID: 11708
			private int lcid;
		}

		// Token: 0x02000758 RID: 1880
		internal class AsyncFeatureActivationTimerJobContext
		{
			// Token: 0x17001409 RID: 5129
			// (get) Token: 0x06004943 RID: 18755 RVA: 0x0023F1DE File Offset: 0x0023D3DE
			// (set) Token: 0x06004944 RID: 18756 RVA: 0x0023F1E6 File Offset: 0x0023D3E6
			internal string DisplayName { get; set; }

			// Token: 0x1700140A RID: 5130
			// (get) Token: 0x06004945 RID: 18757 RVA: 0x0023F1EF File Offset: 0x0023D3EF
			// (set) Token: 0x06004946 RID: 18758 RVA: 0x0023F1F7 File Offset: 0x0023D3F7
			internal SPSite RootSite { get; set; }

			// Token: 0x1700140B RID: 5131
			// (get) Token: 0x06004947 RID: 18759 RVA: 0x0023F200 File Offset: 0x0023D400
			// (set) Token: 0x06004948 RID: 18760 RVA: 0x0023F208 File Offset: 0x0023D408
			internal SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationProperties AsyncFeatureActivationProperties { get; set; }

			// Token: 0x1700140C RID: 5132
			// (get) Token: 0x06004949 RID: 18761 RVA: 0x0023F211 File Offset: 0x0023D411
			// (set) Token: 0x0600494A RID: 18762 RVA: 0x0023F219 File Offset: 0x0023D419
			internal SPWorkItem WorkItem { get; set; }

			// Token: 0x1700140D RID: 5133
			// (get) Token: 0x0600494B RID: 18763 RVA: 0x0023F222 File Offset: 0x0023D422
			// (set) Token: 0x0600494C RID: 18764 RVA: 0x0023F22A File Offset: 0x0023D42A
			internal SPWorkItemCollection WorkItemCollection { get; set; }
		}
	}
}
