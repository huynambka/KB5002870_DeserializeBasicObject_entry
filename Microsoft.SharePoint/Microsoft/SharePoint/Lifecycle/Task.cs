using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006CD RID: 1741
	internal abstract class Task
	{
		// Token: 0x170012C1 RID: 4801
		// (get) Token: 0x0600442F RID: 17455 RVA: 0x0021B0AC File Offset: 0x002192AC
		internal Guid SiteSubscriptionId
		{
			get
			{
				return this.siteSubscriptionId;
			}
		}

		// Token: 0x170012C2 RID: 4802
		// (get) Token: 0x06004430 RID: 17456 RVA: 0x0021B0B4 File Offset: 0x002192B4
		internal static int MaxRetries
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170012C3 RID: 4803
		// (get) Token: 0x06004431 RID: 17457 RVA: 0x0021B0B7 File Offset: 0x002192B7
		// (set) Token: 0x06004432 RID: 17458 RVA: 0x0021B0BF File Offset: 0x002192BF
		internal Guid DatabaseTaskId
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		// Token: 0x170012C4 RID: 4804
		// (get) Token: 0x06004433 RID: 17459 RVA: 0x0021B0C8 File Offset: 0x002192C8
		// (set) Token: 0x06004434 RID: 17460 RVA: 0x0021B0D0 File Offset: 0x002192D0
		public Guid AppInstanceId
		{
			get
			{
				return this.appInstanceId;
			}
			internal set
			{
				this.appInstanceId = value;
			}
		}

		// Token: 0x170012C5 RID: 4805
		// (get) Token: 0x06004435 RID: 17461 RVA: 0x0021B0D9 File Offset: 0x002192D9
		// (set) Token: 0x06004436 RID: 17462 RVA: 0x0021B0E1 File Offset: 0x002192E1
		public Guid JobId
		{
			get
			{
				return this.jobId;
			}
			set
			{
				this.jobId = value;
			}
		}

		// Token: 0x170012C6 RID: 4806
		// (get) Token: 0x06004437 RID: 17463 RVA: 0x0021B0EA File Offset: 0x002192EA
		public DateTime? PulledTime
		{
			get
			{
				return this.pulledTime;
			}
		}

		// Token: 0x170012C7 RID: 4807
		// (get) Token: 0x06004438 RID: 17464 RVA: 0x0021B0F2 File Offset: 0x002192F2
		public DateTime? FinishedTime
		{
			get
			{
				return this.finishedTime;
			}
		}

		// Token: 0x170012C8 RID: 4808
		// (get) Token: 0x06004439 RID: 17465 RVA: 0x0021B0FA File Offset: 0x002192FA
		internal int Retries
		{
			get
			{
				return this.retries;
			}
		}

		// Token: 0x170012C9 RID: 4809
		// (get) Token: 0x0600443A RID: 17466 RVA: 0x0021B102 File Offset: 0x00219302
		internal bool IsLastRetry
		{
			get
			{
				return this.Retries == Task.MaxRetries - 1;
			}
		}

		// Token: 0x170012CA RID: 4810
		// (get) Token: 0x0600443B RID: 17467 RVA: 0x0021B113 File Offset: 0x00219313
		internal SPUser User
		{
			get
			{
				return this.user;
			}
		}

		// Token: 0x0600443C RID: 17468 RVA: 0x0021B11C File Offset: 0x0021931C
		private static Type[] GetExplicitTypes()
		{
			ReadOnlyCollection<string> genericAllowedListValues = SPFarm.Local.GetGenericAllowedListValues(SPFarm.AdditionalExplicitTypesForSerialization);
			List<Type> list = new List<Type>();
			if (genericAllowedListValues != null && genericAllowedListValues.Count > 0)
			{
				foreach (string text in genericAllowedListValues)
				{
					Type type = SPTypeSerializer.DeserializeType(text, false);
					if (type != null)
					{
						ULS.SendTraceTag(503854428U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Monitorable, "Task: Warning additional explicit type '{0}' was added by admin and may have security issue", new object[] { text });
						list.Add(type);
					}
				}
			}
			List<Type> list2 = new List<Type>(Task.ExplicitKnownTypes);
			list2.AddRange(list);
			return list2.ToArray();
		}

		// Token: 0x0600443D RID: 17469 RVA: 0x0021B1DC File Offset: 0x002193DC
		private Tuple<XmlObjectSerializer, XmlObjectSerializer> InitSerializers()
		{
			XmlObjectSerializer value = Task.lazySerializer.Value;
			XmlObjectSerializer xmlObjectSerializer = this.CreateNetDataContractSerializer();
			return Tuple.Create<XmlObjectSerializer, XmlObjectSerializer>(value, xmlObjectSerializer);
		}

		// Token: 0x0600443E RID: 17470 RVA: 0x0021B204 File Offset: 0x00219404
		private NetDataContractSerializer CreateNetDataContractSerializer()
		{
			return new NetDataContractSerializer
			{
				Binder = new SPValidatingBinder(Task.AllExplicitTypes, false, true, null)
			};
		}

		// Token: 0x0600443F RID: 17471 RVA: 0x0021B22C File Offset: 0x0021942C
		public static Task DeserializeTask(Guid jobId, Guid id, string taskType, Stream taskData, DateTime? pulledTime, DateTime? finishedTime, int retries, Guid webId, Guid siteId, Guid appInstanceId, Guid siteSubscriptionId, Guid isolationKey, SPUser user)
		{
			Type type = SPTypeSerializer.DeserializeType(taskType, false);
			Task task = (Task)Activator.CreateInstance(type);
			task.Initialize(jobId, id, pulledTime, finishedTime, retries, webId, siteId, appInstanceId, siteSubscriptionId, isolationKey, user);
			task.SetSerializedTaskState(taskData);
			return task;
		}

		// Token: 0x06004440 RID: 17472 RVA: 0x0021B270 File Offset: 0x00219470
		private void Initialize(Guid initialJobId, Guid initialId, DateTime? initialPulledTime, DateTime? initialFinishedTime, int initialRetries, Guid initialWebId, Guid initialSiteId, Guid initialAppInstanceId, Guid initialSiteSubscriptionId, Guid initialIsolationKey, SPUser initialUser)
		{
			this.jobId = initialJobId;
			this.id = initialId;
			this.pulledTime = initialPulledTime;
			this.finishedTime = initialFinishedTime;
			this.retries = initialRetries;
			this.webId = initialWebId;
			this.siteId = initialSiteId;
			this.appInstanceId = initialAppInstanceId;
			this.siteSubscriptionId = initialSiteSubscriptionId;
			this.isolationKey = initialIsolationKey;
			this.user = initialUser;
			this.initializedThroughSerialization = true;
		}

		// Token: 0x170012CB RID: 4811
		// (get) Token: 0x06004441 RID: 17473 RVA: 0x0021B2D9 File Offset: 0x002194D9
		// (set) Token: 0x06004442 RID: 17474 RVA: 0x0021B2E1 File Offset: 0x002194E1
		internal Guid SiteId
		{
			get
			{
				return this.siteId;
			}
			set
			{
				this.siteId = value;
			}
		}

		// Token: 0x170012CC RID: 4812
		// (get) Token: 0x06004443 RID: 17475 RVA: 0x0021B2EA File Offset: 0x002194EA
		internal Guid WebId
		{
			get
			{
				return this.webId;
			}
		}

		// Token: 0x06004444 RID: 17476 RVA: 0x0021B2F4 File Offset: 0x002194F4
		internal Stream GetAppPackageStream()
		{
			Stream stream2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Task: GetAppPackageStream - TaskId '{0}', JobId '{1}', AppInstanceId '{2}'", new object[] { this.id, this.jobId, this.appInstanceId })))
			{
				this.PushContentDBErrorToContext();
				Stream stream = SprocWrappers.ReadPackageForTask(TaskContext.Current.Session, this);
				this.PopErrorFromContext();
				stream2 = stream;
			}
			return stream2;
		}

		// Token: 0x06004445 RID: 17477 RVA: 0x0021B384 File Offset: 0x00219584
		internal Stream GetPreviousVersionAppPackageStream()
		{
			Stream stream2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Task: GetPreviousVersionAppPackageStream - TaskId '{0}', JobId '{1}', AppInstanceId '{2}'", new object[] { this.id, this.jobId, this.appInstanceId })))
			{
				this.PushContentDBErrorToContext();
				SPAppInstance appInstanceById = SprocWrappers.GetAppInstanceById(TaskContext.Current.Session, this.SiteId, this.WebId, this.AppInstanceId, 0);
				SPApp previousAppVersion = appInstanceById.GetPreviousAppVersion();
				if (previousAppVersion == null)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoPreviousVersionExists", new object[0]));
				}
				Stream stream = SprocWrappers.ReadPackage(TaskContext.Current.Session, previousAppVersion.GetFingerprint(), this.SiteId);
				this.PopErrorFromContext();
				stream2 = stream;
			}
			return stream2;
		}

		// Token: 0x06004446 RID: 17478 RVA: 0x0021B470 File Offset: 0x00219670
		public Stream GetSerializedTaskState()
		{
			if (this.TaskState == null)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NullTaskData", new object[0]));
			}
			DataContractSerializer value = Task.lazySerializer.Value;
			MemoryStream memoryStream = null;
			MemoryStream memoryStream2 = null;
			try
			{
				memoryStream = new MemoryStream();
				SPUserEngagement.WriteLog("AppLifeCycleSerializeTask", null);
				ULS.SendTraceTag(401858U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Serializing task state for Task {0} of type {1}", new object[]
				{
					this.DatabaseTaskId,
					base.GetType().FullName
				});
				Task.SerializeTaskState(value, memoryStream, this.TaskState);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				memoryStream2 = memoryStream;
				memoryStream = null;
			}
			finally
			{
				if (memoryStream != null)
				{
					memoryStream.Dispose();
				}
			}
			return memoryStream2;
		}

		// Token: 0x06004447 RID: 17479 RVA: 0x0021B534 File Offset: 0x00219734
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		private static void SerializeTaskState(DataContractSerializer serializer, Stream tempStream, ITaskData TaskState)
		{
			serializer.WriteObject(tempStream, TaskState);
		}

		// Token: 0x06004448 RID: 17480 RVA: 0x0021B540 File Offset: 0x00219740
		public void SetSerializedTaskState(Stream stream)
		{
			Tuple<XmlObjectSerializer, XmlObjectSerializer> tuple = this.InitSerializers();
			XmlObjectSerializer item = tuple.Item1;
			XmlObjectSerializer item2 = tuple.Item2;
			object obj = null;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				stream.CopyTo(memoryStream);
				try
				{
					memoryStream.Position = 0L;
					obj = item.ReadObject(memoryStream);
				}
				catch (SerializationException ex)
				{
					ULS.SendTraceTag(504496283U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Task: Deserialize failed, use fallbackSerializer (expected): {0}", new object[] { ex.GetMessageWithoutDataContract() });
					memoryStream.Position = 0L;
					obj = item2.ReadObject(memoryStream);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(504496282U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Task: Deserialize failed, use fallbackSerializer: {0}", new object[] { ex2.Message });
					memoryStream.Position = 0L;
					obj = item2.ReadObject(memoryStream);
				}
			}
			this.TaskState = (ITaskData)obj;
		}

		// Token: 0x06004449 RID: 17481
		public abstract int GetEstimatedDurationMinutes();

		// Token: 0x0600444A RID: 17482
		public abstract TaskSuccess Deploy();

		// Token: 0x0600444B RID: 17483
		public abstract TaskSuccess Rollback();

		// Token: 0x0600444C RID: 17484 RVA: 0x0021B650 File Offset: 0x00219850
		public virtual TaskSuccess Recycle()
		{
			return this.Rollback();
		}

		// Token: 0x0600444D RID: 17485 RVA: 0x0021B658 File Offset: 0x00219858
		public virtual TaskSuccess RestoreFromRecycleBin()
		{
			return this.Deploy();
		}

		// Token: 0x170012CD RID: 4813
		// (get) Token: 0x0600444E RID: 17486
		// (set) Token: 0x0600444F RID: 17487
		protected abstract ITaskData TaskState { get; set; }

		// Token: 0x06004450 RID: 17488 RVA: 0x0021B660 File Offset: 0x00219860
		protected string GetAppInstallationProperty(string key)
		{
			this.PushContentDBErrorToContext();
			string text;
			bool flag = SprocWrappers.TryGetAppInstallationProperty(TaskContext.Current.Session, this, key, out text);
			this.PopErrorFromContext();
			if (!flag)
			{
				return null;
			}
			return text;
		}

		// Token: 0x06004451 RID: 17489 RVA: 0x0021B693 File Offset: 0x00219893
		protected void SetAppInstallationProperty(string key, string value)
		{
			this.PushContentDBErrorToContext();
			SprocWrappers.SetAppInstallationProperty(TaskContext.Current.Session, this, key, value);
			this.PopErrorFromContext();
		}

		// Token: 0x06004452 RID: 17490 RVA: 0x0021B6B4 File Offset: 0x002198B4
		protected internal Uri FixupUrl(Uri url)
		{
			this.PushContentDBErrorToContext();
			SPAppInstance appInstanceById = SprocWrappers.GetAppInstanceById(TaskContext.Current.Session, this.SiteId, this.WebId, this.AppInstanceId, 0);
			this.PopErrorFromContext();
			this.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_Callout_InvalidURL");
			Uri uri = appInstanceById.ResolveUrl(url);
			this.PopErrorFromContext();
			return uri;
		}

		// Token: 0x06004453 RID: 17491
		internal abstract Guid GenerateIsolationKey();

		// Token: 0x170012CE RID: 4814
		// (get) Token: 0x06004454 RID: 17492 RVA: 0x0021B70B File Offset: 0x0021990B
		internal Guid IsolationKey
		{
			get
			{
				if (this.isolationKey.Equals(Guid.Empty))
				{
					this.isolationKey = this.GenerateIsolationKey();
				}
				return this.isolationKey;
			}
		}

		// Token: 0x06004455 RID: 17493 RVA: 0x0021B731 File Offset: 0x00219931
		protected void PushErrorToContext(SPAppInstanceErrorType type, string detailToken)
		{
			SPAppInstanceErrorTracker.PushErrorContext(type, base.GetType(), detailToken);
		}

		// Token: 0x06004456 RID: 17494 RVA: 0x0021B740 File Offset: 0x00219940
		protected void PushContentDBErrorToContext()
		{
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Transient, base.GetType(), "AppLifecycleError_Common_ContentDatabase");
		}

		// Token: 0x06004457 RID: 17495 RVA: 0x0021B753 File Offset: 0x00219953
		protected void PopErrorFromContext()
		{
			SPAppInstanceErrorTracker.PopErrorContext();
		}

		// Token: 0x06004458 RID: 17496 RVA: 0x0021B75A File Offset: 0x0021995A
		protected void PushSearchErrorToContext()
		{
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Transient, base.GetType(), "AppLifecycleError_Common_SearchDatabase");
		}

		// Token: 0x04002B5F RID: 11103
		private bool initializedThroughSerialization;

		// Token: 0x04002B60 RID: 11104
		private Guid jobId;

		// Token: 0x04002B61 RID: 11105
		private Guid id;

		// Token: 0x04002B62 RID: 11106
		private DateTime? pulledTime;

		// Token: 0x04002B63 RID: 11107
		private DateTime? finishedTime;

		// Token: 0x04002B64 RID: 11108
		private int retries;

		// Token: 0x04002B65 RID: 11109
		private Guid webId;

		// Token: 0x04002B66 RID: 11110
		private Guid siteId;

		// Token: 0x04002B67 RID: 11111
		private Guid appInstanceId;

		// Token: 0x04002B68 RID: 11112
		private Guid siteSubscriptionId;

		// Token: 0x04002B69 RID: 11113
		private Guid isolationKey;

		// Token: 0x04002B6A RID: 11114
		private SPUser user;

		// Token: 0x04002B6B RID: 11115
		private static readonly Type[] ExplicitKnownTypes = new Type[]
		{
			typeof(SPAppQuotaManagementTaskData),
			typeof(FinalFixupTaskState),
			typeof(AppPrincipalDisablerTaskState),
			typeof(SPAppLifecycleEventCalloutTaskState),
			typeof(SPAppPrincipalAccessTokenTaskState),
			typeof(SPAppRuntimeMetadataManagementTaskData),
			typeof(SPAppDeploymentGroupTaskData),
			typeof(SPDatabaseDeploymentGroupTaskData),
			typeof(SPIconDeploymentGroupTaskData),
			typeof(SPOfficeExtensionDeploymentGroupTaskData),
			typeof(SPQuickLaunchDeploymentGroupTaskData),
			typeof(SPTargetWebAppDeploymentGroupTaskData),
			typeof(SPUserCodeSolutionDeploymentGroupTaskData),
			typeof(SPRemoteWebSiteDeploymentGroupTaskData),
			typeof(SPWorkflowDeploymentGroupTaskData),
			typeof(SPSearchConfigDeploymentGroupTaskData)
		};

		// Token: 0x04002B6C RID: 11116
		private static Type[] AllExplicitTypes = Task.GetExplicitTypes();

		// Token: 0x04002B6D RID: 11117
		private static readonly Lazy<DataContractSerializer> lazySerializer = new Lazy<DataContractSerializer>(() => new DataContractSerializer(typeof(object), Task.AllExplicitTypes));
	}
}
