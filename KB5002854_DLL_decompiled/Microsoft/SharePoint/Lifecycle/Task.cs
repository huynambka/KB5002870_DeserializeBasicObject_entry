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

namespace Microsoft.SharePoint.Lifecycle;

internal abstract class Task
{
	private bool initializedThroughSerialization;

	private Guid jobId;

	private Guid id;

	private DateTime? pulledTime;

	private DateTime? finishedTime;

	private int retries;

	private Guid webId;

	private Guid siteId;

	private Guid appInstanceId;

	private Guid siteSubscriptionId;

	private Guid isolationKey;

	private SPUser user;

	private static readonly Type[] ExplicitKnownTypes = new Type[16]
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

	private static Type[] AllExplicitTypes = GetExplicitTypes();

	private static readonly Lazy<DataContractSerializer> lazySerializer = new Lazy<DataContractSerializer>(() => new DataContractSerializer(typeof(object), AllExplicitTypes));

	internal Guid SiteSubscriptionId => siteSubscriptionId;

	internal static int MaxRetries => 4;

	internal Guid DatabaseTaskId
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	public Guid AppInstanceId
	{
		get
		{
			return appInstanceId;
		}
		internal set
		{
			appInstanceId = value;
		}
	}

	public Guid JobId
	{
		get
		{
			return jobId;
		}
		set
		{
			jobId = value;
		}
	}

	public DateTime? PulledTime => pulledTime;

	public DateTime? FinishedTime => finishedTime;

	internal int Retries => retries;

	internal bool IsLastRetry => Retries == MaxRetries - 1;

	internal SPUser User => user;

	internal Guid SiteId
	{
		get
		{
			return siteId;
		}
		set
		{
			siteId = value;
		}
	}

	internal Guid WebId => webId;

	protected abstract ITaskData TaskState { get; set; }

	internal Guid IsolationKey
	{
		get
		{
			if (isolationKey.Equals(Guid.Empty))
			{
				isolationKey = GenerateIsolationKey();
			}
			return isolationKey;
		}
	}

	private static Type[] GetExplicitTypes()
	{
		ReadOnlyCollection<string> genericAllowedListValues = SPFarm.Local.GetGenericAllowedListValues(SPFarm.AdditionalExplicitTypesForSerialization);
		List<Type> list = new List<Type>();
		if (genericAllowedListValues != null && genericAllowedListValues.Count > 0)
		{
			foreach (string item in genericAllowedListValues)
			{
				Type type = SPTypeSerializer.DeserializeType(item, bThrowOnError: false);
				if (type != null)
				{
					ULS.SendTraceTag(503854428u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Monitorable, "Task: Warning additional explicit type '{0}' was added by admin and may have security issue", item);
					list.Add(type);
				}
			}
		}
		List<Type> list2 = new List<Type>(ExplicitKnownTypes);
		list2.AddRange(list);
		return list2.ToArray();
	}

	private Tuple<XmlObjectSerializer, XmlObjectSerializer> InitSerializers()
	{
		XmlObjectSerializer value = lazySerializer.Value;
		XmlObjectSerializer item = CreateNetDataContractSerializer();
		return Tuple.Create(value, item);
	}

	private NetDataContractSerializer CreateNetDataContractSerializer()
	{
		NetDataContractSerializer netDataContractSerializer = new NetDataContractSerializer();
		netDataContractSerializer.Binder = new SPValidatingBinder(AllExplicitTypes, allowAllEnums: false);
		return netDataContractSerializer;
	}

	public static Task DeserializeTask(Guid jobId, Guid id, string taskType, Stream taskData, DateTime? pulledTime, DateTime? finishedTime, int retries, Guid webId, Guid siteId, Guid appInstanceId, Guid siteSubscriptionId, Guid isolationKey, SPUser user)
	{
		Type type = SPTypeSerializer.DeserializeType(taskType, bThrowOnError: false);
		Task task = (Task)Activator.CreateInstance(type);
		task.Initialize(jobId, id, pulledTime, finishedTime, retries, webId, siteId, appInstanceId, siteSubscriptionId, isolationKey, user);
		task.SetSerializedTaskState(taskData);
		return task;
	}

	private void Initialize(Guid initialJobId, Guid initialId, DateTime? initialPulledTime, DateTime? initialFinishedTime, int initialRetries, Guid initialWebId, Guid initialSiteId, Guid initialAppInstanceId, Guid initialSiteSubscriptionId, Guid initialIsolationKey, SPUser initialUser)
	{
		jobId = initialJobId;
		id = initialId;
		pulledTime = initialPulledTime;
		finishedTime = initialFinishedTime;
		retries = initialRetries;
		webId = initialWebId;
		siteId = initialSiteId;
		appInstanceId = initialAppInstanceId;
		siteSubscriptionId = initialSiteSubscriptionId;
		isolationKey = initialIsolationKey;
		user = initialUser;
		initializedThroughSerialization = true;
	}

	internal Stream GetAppPackageStream()
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Task: GetAppPackageStream - TaskId '{0}', JobId '{1}', AppInstanceId '{2}'", new object[3] { id, jobId, appInstanceId })))
		{
			PushContentDBErrorToContext();
			Stream result = SprocWrappers.ReadPackageForTask(TaskContext.Current.Session, this);
			PopErrorFromContext();
			return result;
		}
	}

	internal Stream GetPreviousVersionAppPackageStream()
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Task: GetPreviousVersionAppPackageStream - TaskId '{0}', JobId '{1}', AppInstanceId '{2}'", new object[3] { id, jobId, appInstanceId })))
		{
			PushContentDBErrorToContext();
			SPAppInstance appInstanceById = SprocWrappers.GetAppInstanceById(TaskContext.Current.Session, SiteId, WebId, AppInstanceId, 0);
			SPApp previousAppVersion = appInstanceById.GetPreviousAppVersion();
			if (previousAppVersion == null)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoPreviousVersionExists"));
			}
			Stream result = SprocWrappers.ReadPackage(TaskContext.Current.Session, previousAppVersion.GetFingerprint(), SiteId);
			PopErrorFromContext();
			return result;
		}
	}

	public Stream GetSerializedTaskState()
	{
		if (TaskState == null)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NullTaskData"));
		}
		DataContractSerializer value = lazySerializer.Value;
		MemoryStream memoryStream = null;
		MemoryStream memoryStream2 = null;
		try
		{
			memoryStream = new MemoryStream();
			SPUserEngagement.WriteLog("AppLifeCycleSerializeTask");
			ULS.SendTraceTag(401858u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Serializing task state for Task {0} of type {1}", DatabaseTaskId, GetType().FullName);
			SerializeTaskState(value, memoryStream, TaskState);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			memoryStream2 = memoryStream;
			memoryStream = null;
			return memoryStream2;
		}
		finally
		{
			memoryStream?.Dispose();
		}
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	private static void SerializeTaskState(DataContractSerializer serializer, Stream tempStream, ITaskData TaskState)
	{
		serializer.WriteObject(tempStream, TaskState);
	}

	public void SetSerializedTaskState(Stream stream)
	{
		Tuple<XmlObjectSerializer, XmlObjectSerializer> tuple = InitSerializers();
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
			catch (SerializationException exception)
			{
				ULS.SendTraceTag(504496283u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Task: Deserialize failed, use fallbackSerializer (expected): {0}", exception.GetMessageWithoutDataContract());
				memoryStream.Position = 0L;
				obj = item2.ReadObject(memoryStream);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(504496282u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Task: Deserialize failed, use fallbackSerializer: {0}", ex.Message);
				memoryStream.Position = 0L;
				obj = item2.ReadObject(memoryStream);
			}
		}
		TaskState = (ITaskData)obj;
	}

	public abstract int GetEstimatedDurationMinutes();

	public abstract TaskSuccess Deploy();

	public abstract TaskSuccess Rollback();

	public virtual TaskSuccess Recycle()
	{
		return Rollback();
	}

	public virtual TaskSuccess RestoreFromRecycleBin()
	{
		return Deploy();
	}

	protected string GetAppInstallationProperty(string key)
	{
		PushContentDBErrorToContext();
		string returnValue;
		bool flag = SprocWrappers.TryGetAppInstallationProperty(TaskContext.Current.Session, this, key, out returnValue);
		PopErrorFromContext();
		if (!flag)
		{
			return null;
		}
		return returnValue;
	}

	protected void SetAppInstallationProperty(string key, string value)
	{
		PushContentDBErrorToContext();
		SprocWrappers.SetAppInstallationProperty(TaskContext.Current.Session, this, key, value);
		PopErrorFromContext();
	}

	protected internal Uri FixupUrl(Uri url)
	{
		PushContentDBErrorToContext();
		SPAppInstance appInstanceById = SprocWrappers.GetAppInstanceById(TaskContext.Current.Session, SiteId, WebId, AppInstanceId, 0);
		PopErrorFromContext();
		PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_Callout_InvalidURL");
		Uri result = appInstanceById.ResolveUrl(url);
		PopErrorFromContext();
		return result;
	}

	internal abstract Guid GenerateIsolationKey();

	protected void PushErrorToContext(SPAppInstanceErrorType type, string detailToken)
	{
		SPAppInstanceErrorTracker.PushErrorContext(type, GetType(), detailToken);
	}

	protected void PushContentDBErrorToContext()
	{
		SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Transient, GetType(), "AppLifecycleError_Common_ContentDatabase");
	}

	protected void PopErrorFromContext()
	{
		SPAppInstanceErrorTracker.PopErrorContext();
	}

	protected void PushSearchErrorToContext()
	{
		SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Transient, GetType(), "AppLifecycleError_Common_SearchDatabase");
	}
}
