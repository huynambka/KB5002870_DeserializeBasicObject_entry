using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BC4 RID: 3012
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPPersistedObjectStatisticsEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06007F87 RID: 32647 RVA: 0x0039F304 File Offset: 0x0039D504
		internal SPPersistedObjectStatisticsEntry()
		{
		}

		// Token: 0x06007F88 RID: 32648 RVA: 0x0039F358 File Offset: 0x0039D558
		internal SPPersistedObjectStatisticsEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("ObjectId", out this.objectId);
			info.TryGetValue<string>("ObjectType", out this.objectType);
			info.TryGetValue<string>("ObjectName", out this.objectName);
			info.TryGetValue<string>("Operation", out this.operation);
			info.TryGetValue<int>("CountOfChildObjectsAffected", out this.countOfChildObjectsAffected);
			info.TryGetValue<bool>("IsUserRequest", out this.isUserRequest);
			info.TryGetValue<int>("TotalDurationMs", out this.totalDurationMs);
			info.TryGetValue<long>("CPUDuration", out this.cpuDuration);
			info.TryGetValue<string>("ProcessName", out this.processName);
			info.TryGetValue<int>("ProcessId", out this.processId);
		}

		// Token: 0x06007F89 RID: 32649 RVA: 0x0039F460 File Offset: 0x0039D660
		public SPPersistedObjectStatisticsEntry(object[] data)
			: base(data)
		{
			int num = 0;
			this.ObjectId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
			this.ObjectType = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.ObjectName = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.Operation = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.CountOfChildObjectsAffected = (int)data[SPUsageEntry.CommonColumnCount + num++];
			this.IsUserRequest = (bool)data[SPUsageEntry.CommonColumnCount + num++];
			this.TotalDurationMs = (int)data[SPUsageEntry.CommonColumnCount + num++];
			this.CPUDuration = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.ProcessName = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.ProcessId = (int)data[SPUsageEntry.CommonColumnCount + num++];
		}

		// Token: 0x17002539 RID: 9529
		// (get) Token: 0x06007F8A RID: 32650 RVA: 0x0039F5A4 File Offset: 0x0039D7A4
		public override Type ParentType
		{
			get
			{
				return typeof(SPPersistedObjectStatisticsProvider);
			}
		}

		// Token: 0x1700253A RID: 9530
		// (get) Token: 0x06007F8B RID: 32651 RVA: 0x0039F5B0 File Offset: 0x0039D7B0
		// (set) Token: 0x06007F8C RID: 32652 RVA: 0x0039F5B8 File Offset: 0x0039D7B8
		public Guid ObjectId
		{
			get
			{
				return this.objectId;
			}
			set
			{
				this.objectId = value;
			}
		}

		// Token: 0x1700253B RID: 9531
		// (get) Token: 0x06007F8D RID: 32653 RVA: 0x0039F5C1 File Offset: 0x0039D7C1
		// (set) Token: 0x06007F8E RID: 32654 RVA: 0x0039F5C9 File Offset: 0x0039D7C9
		public string ObjectType
		{
			get
			{
				return this.objectType;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(7701888U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "ObjectType is null.");
					throw new ArgumentNullException("value");
				}
				this.objectType = value;
			}
		}

		// Token: 0x1700253C RID: 9532
		// (get) Token: 0x06007F8F RID: 32655 RVA: 0x0039F5F6 File Offset: 0x0039D7F6
		// (set) Token: 0x06007F90 RID: 32656 RVA: 0x0039F5FE File Offset: 0x0039D7FE
		public string ObjectName
		{
			get
			{
				return this.objectName;
			}
			set
			{
				this.objectName = value;
			}
		}

		// Token: 0x1700253D RID: 9533
		// (get) Token: 0x06007F91 RID: 32657 RVA: 0x0039F607 File Offset: 0x0039D807
		// (set) Token: 0x06007F92 RID: 32658 RVA: 0x0039F60F File Offset: 0x0039D80F
		public string Operation
		{
			get
			{
				return this.operation;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(7701889U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Operation is null.");
					throw new ArgumentNullException("value");
				}
				this.operation = value;
			}
		}

		// Token: 0x1700253E RID: 9534
		// (get) Token: 0x06007F93 RID: 32659 RVA: 0x0039F63C File Offset: 0x0039D83C
		// (set) Token: 0x06007F94 RID: 32660 RVA: 0x0039F644 File Offset: 0x0039D844
		public int CountOfChildObjectsAffected
		{
			get
			{
				return this.countOfChildObjectsAffected;
			}
			set
			{
				if (value < 0)
				{
					ULS.SendTraceTag(7701890U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "CountOfChildObjectsAffected is less than 0.");
					throw new ArgumentOutOfRangeException("value");
				}
				this.countOfChildObjectsAffected = value;
			}
		}

		// Token: 0x1700253F RID: 9535
		// (get) Token: 0x06007F95 RID: 32661 RVA: 0x0039F672 File Offset: 0x0039D872
		// (set) Token: 0x06007F96 RID: 32662 RVA: 0x0039F67A File Offset: 0x0039D87A
		public bool IsUserRequest
		{
			get
			{
				return this.isUserRequest;
			}
			set
			{
				this.isUserRequest = value;
			}
		}

		// Token: 0x17002540 RID: 9536
		// (get) Token: 0x06007F97 RID: 32663 RVA: 0x0039F683 File Offset: 0x0039D883
		// (set) Token: 0x06007F98 RID: 32664 RVA: 0x0039F68B File Offset: 0x0039D88B
		public int TotalDurationMs
		{
			get
			{
				return this.totalDurationMs;
			}
			set
			{
				if (value < 0)
				{
					ULS.SendTraceTag(7701891U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "TotalDurationMs is less than 0.");
					throw new ArgumentOutOfRangeException("value");
				}
				this.totalDurationMs = value;
			}
		}

		// Token: 0x17002541 RID: 9537
		// (get) Token: 0x06007F99 RID: 32665 RVA: 0x0039F6B9 File Offset: 0x0039D8B9
		// (set) Token: 0x06007F9A RID: 32666 RVA: 0x0039F6C1 File Offset: 0x0039D8C1
		public long CPUDuration
		{
			get
			{
				return this.cpuDuration;
			}
			set
			{
				this.cpuDuration = value;
			}
		}

		// Token: 0x17002542 RID: 9538
		// (get) Token: 0x06007F9B RID: 32667 RVA: 0x0039F6CA File Offset: 0x0039D8CA
		// (set) Token: 0x06007F9C RID: 32668 RVA: 0x0039F6D2 File Offset: 0x0039D8D2
		public string ProcessName
		{
			get
			{
				return this.processName;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(7701892U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "ProcessName is null.");
					throw new ArgumentNullException("value");
				}
				this.processName = value;
			}
		}

		// Token: 0x17002543 RID: 9539
		// (get) Token: 0x06007F9D RID: 32669 RVA: 0x0039F6FF File Offset: 0x0039D8FF
		// (set) Token: 0x06007F9E RID: 32670 RVA: 0x0039F707 File Offset: 0x0039D907
		public int ProcessId
		{
			get
			{
				return this.processId;
			}
			set
			{
				if (value < 0)
				{
					ULS.SendTraceTag(7701893U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "ProcessId is less than zero.");
					throw new ArgumentOutOfRangeException("value");
				}
				this.processId = value;
			}
		}

		// Token: 0x06007F9F RID: 32671 RVA: 0x0039F738 File Offset: 0x0039D938
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("ObjectId", this.objectId);
			info.AddValue("ObjectType", this.objectType);
			info.AddValue("ObjectName", this.objectName);
			info.AddValue("Operation", this.operation);
			info.AddValue("CountOfChildObjectsAffected", this.countOfChildObjectsAffected);
			info.AddValue("IsUserRequest", this.isUserRequest);
			info.AddValue("TotalDurationMs", this.totalDurationMs);
			info.AddValue("CPUDuration", this.cpuDuration);
			info.AddValue("ProcessName", this.processName);
			info.AddValue("ProcessId", this.processId);
		}

		// Token: 0x04004810 RID: 18448
		private Guid objectId = Guid.Empty;

		// Token: 0x04004811 RID: 18449
		private string objectType = string.Empty;

		// Token: 0x04004812 RID: 18450
		private string objectName = string.Empty;

		// Token: 0x04004813 RID: 18451
		private string operation = string.Empty;

		// Token: 0x04004814 RID: 18452
		private int countOfChildObjectsAffected;

		// Token: 0x04004815 RID: 18453
		private bool isUserRequest = true;

		// Token: 0x04004816 RID: 18454
		private int totalDurationMs;

		// Token: 0x04004817 RID: 18455
		private long cpuDuration;

		// Token: 0x04004818 RID: 18456
		private string processName = string.Empty;

		// Token: 0x04004819 RID: 18457
		private int processId;
	}
}
