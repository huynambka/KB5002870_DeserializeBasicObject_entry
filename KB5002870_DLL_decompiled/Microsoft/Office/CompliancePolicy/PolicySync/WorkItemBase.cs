using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public abstract class WorkItemBase
{
	private string workItemId;

	private string externalIdentity;

	private TenantContext tenantContext;

	private DateTime? firstExecutionTimeUTC;

	private DateTime? lastExecutionTimeUTC;

	[NonSerialized]
	private List<SyncAgentExceptionBase> errors;

	public DateTime ExecuteTimeUTC { get; set; }

	public DateTime? FirstExecutionTimeUTC
	{
		get
		{
			return firstExecutionTimeUTC;
		}
		set
		{
			firstExecutionTimeUTC = value;
			lastExecutionTimeUTC = value;
		}
	}

	public DateTime? LastExecutionTimeUTC
	{
		get
		{
			return lastExecutionTimeUTC;
		}
		set
		{
			lastExecutionTimeUTC = value;
		}
	}

	public bool ProcessNow { get; set; }

	public string WorkItemId
	{
		get
		{
			return workItemId;
		}
		set
		{
			ArgumentValidator.ThrowIfNullOrEmpty("WorkItemId", value);
			workItemId = value;
		}
	}

	public string ExternalIdentity
	{
		get
		{
			return externalIdentity;
		}
		set
		{
			ArgumentValidator.ThrowIfNullOrEmpty("ExternalIdentity", value);
			externalIdentity = value;
		}
	}

	public TenantContext TenantContext
	{
		get
		{
			return tenantContext;
		}
		set
		{
			ArgumentValidator.ThrowIfNull("TenantContext", value);
			tenantContext = value;
		}
	}

	public bool HasPersistentBackUp { get; set; }

	public WorkItemStatus Status { get; set; }

	public List<SyncAgentExceptionBase> Errors
	{
		get
		{
			return errors;
		}
		set
		{
			errors = ((value != null) ? value : new List<SyncAgentExceptionBase>(0));
		}
	}

	public int TryCount { get; set; }

	internal List<SerializableException> SerializableErrors { get; private set; }

	public WorkItemBase(string externalIdentity, bool processNow, TenantContext tenantContext, bool hasPersistentBackup)
		: this(externalIdentity, default(DateTime), processNow, tenantContext, hasPersistentBackup)
	{
	}

	internal WorkItemBase(string externalIdentity, DateTime executeTimeUTC, bool processNow, TenantContext tenantContext, bool hasPersistentBackup)
	{
		ArgumentValidator.ThrowIfNullOrEmpty("externalIdentity", externalIdentity);
		ArgumentValidator.ThrowIfNull("tenantContext", tenantContext);
		ExternalIdentity = externalIdentity;
		ExecuteTimeUTC = executeTimeUTC;
		ProcessNow = processNow;
		this.tenantContext = tenantContext;
		HasPersistentBackUp = hasPersistentBackup;
		Status = WorkItemStatus.NotStarted;
		Errors = new List<SyncAgentExceptionBase>(0);
		SerializableErrors = new List<SerializableException>(0);
	}

	public static WorkItemBase Deserialize(byte[] binaryData)
	{
		if (binaryData == null || binaryData.Length == 0)
		{
			return null;
		}
		using (MemoryStream serializationStream = new MemoryStream(binaryData))
		{
			Type[] allowList = new Type[37]
			{
				typeof(TenantInfo),
				typeof(WorkItemBase),
				typeof(SyncStatusUpdateWorkitem),
				typeof(ConfigurationObjectType),
				typeof(Guid),
				typeof(TimeSpan),
				typeof(Workload),
				typeof(Dictionary<ConfigurationObjectType, SyncChangeInfo>),
				typeof(SyncChangeInfo),
				typeof(Dictionary<ConfigurationObjectType, SyncInfo>),
				typeof(KeyValuePair<ConfigurationObjectType, SyncInfo>),
				typeof(PolicyVersion),
				typeof(Queue<SyncNotificationInfo>),
				typeof(Queue<ObjectSyncDiagnosticsInfo>),
				typeof(Queue<Dictionary<string, string>>),
				typeof(SyncInfo),
				typeof(SyncNotificationInfo),
				typeof(ObjectSyncDiagnosticsInfo),
				typeof(Dictionary<string, string>),
				typeof(List<UnifiedPolicyStatus>),
				typeof(UnifiedPolicyStatus),
				typeof(Mode),
				typeof(TenantContext),
				typeof(WorkItemStatus),
				typeof(DateTime),
				typeof(List<SerializableException>),
				typeof(SerializableException),
				typeof(FileSyncWorkItem),
				typeof(SyncWorkItem),
				typeof(UnifiedPolicyErrorCode),
				typeof(Dictionary<ConfigurationObjectType, List<SyncChangeInfo>>),
				typeof(KeyValuePair<ConfigurationObjectType, List<SyncChangeInfo>>),
				typeof(List<ConfigurationObjectType>),
				typeof(List<SyncChangeInfo>),
				typeof(ChangeType),
				typeof(KeyValuePair<string, string>),
				Type.GetType("System.Collections.Generic.GenericEqualityComparer`1[[System.String]]")
			};
			if (!SafeSerialization.IsSafeBinaryFormatterStreamWithAllowList(serializationStream, allowList, allowAllEnums: false, null, "Deserialize"))
			{
				return null;
			}
		}
		WorkItemBase workItemBase = (WorkItemBase)CommonUtility.BytesToObject(binaryData);
		if (workItemBase != null)
		{
			if (workItemBase.Errors == null)
			{
				workItemBase.Errors = new List<SyncAgentExceptionBase>(0);
			}
			if (workItemBase.SerializableErrors == null)
			{
				workItemBase.SerializableErrors = new List<SerializableException>(0);
			}
		}
		return workItemBase;
	}

	public abstract bool Merge(WorkItemBase newWorkItem);

	public abstract bool IsEqual(WorkItemBase newWorkItem);

	public abstract Guid GetPrimaryKey();

	public byte[] Serialize()
	{
		if (Errors.Any())
		{
			foreach (SyncAgentExceptionBase error in Errors)
			{
				SerializableErrors.Add(new SerializableException(error));
			}
		}
		return CommonUtility.ObjectToBytes(this);
	}

	internal void ResetStatus()
	{
		Status = WorkItemStatus.NotStarted;
		Errors = new List<SyncAgentExceptionBase>(0);
		SerializableErrors = new List<SerializableException>(0);
	}

	internal virtual WorkItemBase Split()
	{
		return null;
	}

	internal virtual bool RoughCompare(object other)
	{
		if (!(other is WorkItemBase workItemBase))
		{
			return false;
		}
		if (ProcessNow == workItemBase.ProcessNow && ExternalIdentity.Equals(workItemBase.ExternalIdentity, StringComparison.OrdinalIgnoreCase) && Status == workItemBase.Status && TenantContext.TenantId == workItemBase.TenantContext.TenantId)
		{
			return TryCount == workItemBase.TryCount;
		}
		return false;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} [WorkitemId={1}, ExternalIdentity={2}, FirstExecutionTime={3}, LastExecutionTime={4}]", GetType().Name, workItemId, externalIdentity, firstExecutionTimeUTC ?? DateTime.MinValue, lastExecutionTimeUTC ?? DateTime.MinValue);
	}
}
