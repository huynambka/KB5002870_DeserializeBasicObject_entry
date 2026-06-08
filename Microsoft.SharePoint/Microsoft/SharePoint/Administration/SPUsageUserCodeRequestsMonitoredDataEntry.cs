using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C4E RID: 3150
	[Obsolete("Use SPUsageSolutionSandboxResourceMeasureEntry instead.")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPUsageUserCodeRequestsMonitoredDataEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x060087B3 RID: 34739 RVA: 0x003C1908 File Offset: 0x003BFB08
		public SPUsageUserCodeRequestsMonitoredDataEntry(object[] value)
			: base(value)
		{
			this.m_UsagePID = (int)value[SPUsageEntry.CommonColumnCount];
			this.m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_SolutionId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_SolutionHash = (string)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_RequestId = (int)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_WorkerPid = (int)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_ProxyPid = (int)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_PercentProcessorTime = (double)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_ProcessVirtualBytes = (double)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_ProcessHandleCount = (double)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_ProcessThreadCount = (double)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_ProcessIOBytes = (double)value[SPUsageEntry.CommonColumnCount + 11];
			this.m_CPUExecutionTime = (double)value[SPUsageEntry.CommonColumnCount + 12];
			this.m_ProcessCPUCycles = (double)value[SPUsageEntry.CommonColumnCount + 13];
			this.m_AbnormalTerminationCount = (double)value[SPUsageEntry.CommonColumnCount + 14];
			this.m_CriticalExceptionsCount = (double)value[SPUsageEntry.CommonColumnCount + 15];
			this.m_UnhandledExceptionsCount = (double)value[SPUsageEntry.CommonColumnCount + 16];
			this.m_UnresponsiveProcessCount = (double)value[SPUsageEntry.CommonColumnCount + 17];
		}

		// Token: 0x060087B4 RID: 34740 RVA: 0x003C1A8B File Offset: 0x003BFC8B
		internal SPUsageUserCodeRequestsMonitoredDataEntry()
		{
		}

		// Token: 0x060087B5 RID: 34741 RVA: 0x003C1A94 File Offset: 0x003BFC94
		internal SPUsageUserCodeRequestsMonitoredDataEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<int>("UsagePID", out this.m_UsagePID);
			info.TryGetValue<Guid>("SiteId", out this.m_SiteId);
			info.TryGetValue<Guid>("SolutionId", out this.m_SolutionId);
			info.TryGetValue<string>("SolutionHash", out this.m_SolutionHash);
			info.TryGetValue<int>("RequestId", out this.m_RequestId);
			info.TryGetValue<int>("WorkerPID", out this.m_WorkerPid);
			info.TryGetValue<int>("ProxyPID", out this.m_ProxyPid);
			info.TryGetValue<double>("PercentProcessorTime", out this.m_PercentProcessorTime);
			info.TryGetValue<double>("ProcessVirtualBytes", out this.m_ProcessVirtualBytes);
			info.TryGetValue<double>("ProcessHandleCount", out this.m_ProcessHandleCount);
			info.TryGetValue<double>("ProcessThreadCount", out this.m_ProcessThreadCount);
			info.TryGetValue<double>("ProcessIOBytes", out this.m_ProcessIOBytes);
			info.TryGetValue<double>("CPUExecutionTime", out this.m_CPUExecutionTime);
			info.TryGetValue<double>("ProcessCPUCycles", out this.m_ProcessCPUCycles);
			info.TryGetValue<double>("AbnormalProcessTerminationCount", out this.m_AbnormalTerminationCount);
			info.TryGetValue<double>("CriticalExceptionCount", out this.m_CriticalExceptionsCount);
			info.TryGetValue<double>("UnhandledExceptionCount", out this.m_UnhandledExceptionsCount);
			info.TryGetValue<double>("UnresponsiveprocessCount", out this.m_UnresponsiveProcessCount);
		}

		// Token: 0x060087B6 RID: 34742 RVA: 0x003C1BEC File Offset: 0x003BFDEC
		internal void SetResourceMeasure(SPUsageUserCodeRequestsMonitoredDataEntry.ResourceMeasure resourceMeasureId, double value)
		{
			switch (resourceMeasureId)
			{
			case SPUsageUserCodeRequestsMonitoredDataEntry.ResourceMeasure.PercentProcessorTime:
				this.PercentProcessorTime = value;
				return;
			case SPUsageUserCodeRequestsMonitoredDataEntry.ResourceMeasure.ProcessVirtualBytes:
				this.ProcessVirtualBytes = value;
				return;
			case SPUsageUserCodeRequestsMonitoredDataEntry.ResourceMeasure.ProcessHandleCount:
				this.ProcessHandleCount = value;
				return;
			case SPUsageUserCodeRequestsMonitoredDataEntry.ResourceMeasure.ProcessThreadCount:
				this.ProcessThreadCount = value;
				return;
			case SPUsageUserCodeRequestsMonitoredDataEntry.ResourceMeasure.ProcessIOBytes:
				this.ProcessIOBytes = value;
				return;
			case SPUsageUserCodeRequestsMonitoredDataEntry.ResourceMeasure.CpuExecutionTime:
				this.CPUExecutionTime = value;
				return;
			case SPUsageUserCodeRequestsMonitoredDataEntry.ResourceMeasure.ProcessCPUCycles:
				this.ProcessCPUCycles = value;
				return;
			case SPUsageUserCodeRequestsMonitoredDataEntry.ResourceMeasure.AbnormalTerminationCount:
				this.AbnormalTerminationCount = value;
				return;
			case SPUsageUserCodeRequestsMonitoredDataEntry.ResourceMeasure.CriticalExceptionsCount:
				this.CriticalExceptionsCount = value;
				return;
			case SPUsageUserCodeRequestsMonitoredDataEntry.ResourceMeasure.UnhandledExceptionsCount:
				this.UnhandledExceptionsCount = value;
				return;
			case SPUsageUserCodeRequestsMonitoredDataEntry.ResourceMeasure.UnresponsiveProcessCount:
				this.UnresponsiveProcessCount = value;
				return;
			default:
				SPUtility.ThrowArgumentExceptionWithTraceTag(1115549U, ULSCat.msoulscat_WSS_Usage, "resourceMeasureId", typeof(ArgumentException));
				return;
			}
		}

		// Token: 0x17002884 RID: 10372
		// (get) Token: 0x060087B7 RID: 34743 RVA: 0x003C1CA5 File Offset: 0x003BFEA5
		public override Type ParentType
		{
			get
			{
				return typeof(SPUsageUserCodeRequestsMonitoredData);
			}
		}

		// Token: 0x17002885 RID: 10373
		// (get) Token: 0x060087B8 RID: 34744 RVA: 0x003C1CB1 File Offset: 0x003BFEB1
		// (set) Token: 0x060087B9 RID: 34745 RVA: 0x003C1CB9 File Offset: 0x003BFEB9
		public int UsagePid
		{
			get
			{
				return this.m_UsagePID;
			}
			set
			{
				this.m_UsagePID = value;
			}
		}

		// Token: 0x17002886 RID: 10374
		// (get) Token: 0x060087BA RID: 34746 RVA: 0x003C1CC2 File Offset: 0x003BFEC2
		// (set) Token: 0x060087BB RID: 34747 RVA: 0x003C1CCA File Offset: 0x003BFECA
		public Guid SiteId
		{
			get
			{
				return this.m_SiteId;
			}
			set
			{
				this.m_SiteId = value;
			}
		}

		// Token: 0x17002887 RID: 10375
		// (get) Token: 0x060087BC RID: 34748 RVA: 0x003C1CD3 File Offset: 0x003BFED3
		// (set) Token: 0x060087BD RID: 34749 RVA: 0x003C1CDB File Offset: 0x003BFEDB
		public Guid SolutionId
		{
			get
			{
				return this.m_SolutionId;
			}
			set
			{
				this.m_SolutionId = value;
			}
		}

		// Token: 0x17002888 RID: 10376
		// (get) Token: 0x060087BE RID: 34750 RVA: 0x003C1CE4 File Offset: 0x003BFEE4
		// (set) Token: 0x060087BF RID: 34751 RVA: 0x003C1CEC File Offset: 0x003BFEEC
		public string SolutionHash
		{
			get
			{
				return this.m_SolutionHash;
			}
			set
			{
				this.m_SolutionHash = value;
			}
		}

		// Token: 0x17002889 RID: 10377
		// (get) Token: 0x060087C0 RID: 34752 RVA: 0x003C1CF5 File Offset: 0x003BFEF5
		// (set) Token: 0x060087C1 RID: 34753 RVA: 0x003C1CFD File Offset: 0x003BFEFD
		public int RequestId
		{
			get
			{
				return this.m_RequestId;
			}
			set
			{
				this.m_RequestId = value;
			}
		}

		// Token: 0x1700288A RID: 10378
		// (get) Token: 0x060087C2 RID: 34754 RVA: 0x003C1D06 File Offset: 0x003BFF06
		// (set) Token: 0x060087C3 RID: 34755 RVA: 0x003C1D0E File Offset: 0x003BFF0E
		public int WorkerPid
		{
			get
			{
				return this.m_WorkerPid;
			}
			set
			{
				this.m_WorkerPid = value;
			}
		}

		// Token: 0x1700288B RID: 10379
		// (get) Token: 0x060087C4 RID: 34756 RVA: 0x003C1D17 File Offset: 0x003BFF17
		// (set) Token: 0x060087C5 RID: 34757 RVA: 0x003C1D1F File Offset: 0x003BFF1F
		public int ProxyPid
		{
			get
			{
				return this.m_ProxyPid;
			}
			set
			{
				this.m_ProxyPid = value;
			}
		}

		// Token: 0x1700288C RID: 10380
		// (get) Token: 0x060087C6 RID: 34758 RVA: 0x003C1D28 File Offset: 0x003BFF28
		// (set) Token: 0x060087C7 RID: 34759 RVA: 0x003C1D30 File Offset: 0x003BFF30
		public double PercentProcessorTime
		{
			get
			{
				return this.m_PercentProcessorTime;
			}
			set
			{
				this.m_PercentProcessorTime = value;
			}
		}

		// Token: 0x1700288D RID: 10381
		// (get) Token: 0x060087C8 RID: 34760 RVA: 0x003C1D39 File Offset: 0x003BFF39
		// (set) Token: 0x060087C9 RID: 34761 RVA: 0x003C1D41 File Offset: 0x003BFF41
		public double ProcessVirtualBytes
		{
			get
			{
				return this.m_ProcessVirtualBytes;
			}
			set
			{
				this.m_ProcessVirtualBytes = value;
			}
		}

		// Token: 0x1700288E RID: 10382
		// (get) Token: 0x060087CA RID: 34762 RVA: 0x003C1D4A File Offset: 0x003BFF4A
		// (set) Token: 0x060087CB RID: 34763 RVA: 0x003C1D52 File Offset: 0x003BFF52
		public double ProcessHandleCount
		{
			get
			{
				return this.m_ProcessHandleCount;
			}
			set
			{
				this.m_ProcessHandleCount = value;
			}
		}

		// Token: 0x1700288F RID: 10383
		// (get) Token: 0x060087CC RID: 34764 RVA: 0x003C1D5B File Offset: 0x003BFF5B
		// (set) Token: 0x060087CD RID: 34765 RVA: 0x003C1D63 File Offset: 0x003BFF63
		public double ProcessThreadCount
		{
			get
			{
				return this.m_ProcessThreadCount;
			}
			set
			{
				this.m_ProcessThreadCount = value;
			}
		}

		// Token: 0x17002890 RID: 10384
		// (get) Token: 0x060087CE RID: 34766 RVA: 0x003C1D6C File Offset: 0x003BFF6C
		// (set) Token: 0x060087CF RID: 34767 RVA: 0x003C1D74 File Offset: 0x003BFF74
		public double ProcessIOBytes
		{
			get
			{
				return this.m_ProcessIOBytes;
			}
			set
			{
				this.m_ProcessIOBytes = value;
			}
		}

		// Token: 0x17002891 RID: 10385
		// (get) Token: 0x060087D0 RID: 34768 RVA: 0x003C1D7D File Offset: 0x003BFF7D
		// (set) Token: 0x060087D1 RID: 34769 RVA: 0x003C1D85 File Offset: 0x003BFF85
		public double CPUExecutionTime
		{
			get
			{
				return this.m_CPUExecutionTime;
			}
			set
			{
				this.m_CPUExecutionTime = value;
			}
		}

		// Token: 0x17002892 RID: 10386
		// (get) Token: 0x060087D2 RID: 34770 RVA: 0x003C1D8E File Offset: 0x003BFF8E
		// (set) Token: 0x060087D3 RID: 34771 RVA: 0x003C1D96 File Offset: 0x003BFF96
		public double ProcessCPUCycles
		{
			get
			{
				return this.m_ProcessCPUCycles;
			}
			set
			{
				this.m_ProcessCPUCycles = value;
			}
		}

		// Token: 0x17002893 RID: 10387
		// (get) Token: 0x060087D4 RID: 34772 RVA: 0x003C1D9F File Offset: 0x003BFF9F
		// (set) Token: 0x060087D5 RID: 34773 RVA: 0x003C1DA7 File Offset: 0x003BFFA7
		public double AbnormalTerminationCount
		{
			get
			{
				return this.m_AbnormalTerminationCount;
			}
			set
			{
				this.m_AbnormalTerminationCount = value;
			}
		}

		// Token: 0x17002894 RID: 10388
		// (get) Token: 0x060087D6 RID: 34774 RVA: 0x003C1DB0 File Offset: 0x003BFFB0
		// (set) Token: 0x060087D7 RID: 34775 RVA: 0x003C1DB8 File Offset: 0x003BFFB8
		public double CriticalExceptionsCount
		{
			get
			{
				return this.m_CriticalExceptionsCount;
			}
			set
			{
				this.m_CriticalExceptionsCount = value;
			}
		}

		// Token: 0x17002895 RID: 10389
		// (get) Token: 0x060087D8 RID: 34776 RVA: 0x003C1DC1 File Offset: 0x003BFFC1
		// (set) Token: 0x060087D9 RID: 34777 RVA: 0x003C1DC9 File Offset: 0x003BFFC9
		public double UnhandledExceptionsCount
		{
			get
			{
				return this.m_UnhandledExceptionsCount;
			}
			set
			{
				this.m_UnhandledExceptionsCount = value;
			}
		}

		// Token: 0x17002896 RID: 10390
		// (get) Token: 0x060087DA RID: 34778 RVA: 0x003C1DD2 File Offset: 0x003BFFD2
		// (set) Token: 0x060087DB RID: 34779 RVA: 0x003C1DDA File Offset: 0x003BFFDA
		public double UnresponsiveProcessCount
		{
			get
			{
				return this.m_UnresponsiveProcessCount;
			}
			set
			{
				this.m_UnresponsiveProcessCount = value;
			}
		}

		// Token: 0x060087DC RID: 34780 RVA: 0x003C1DE4 File Offset: 0x003BFFE4
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("UsagePID", this.m_UsagePID);
			info.AddValue("SiteId", this.m_SiteId);
			info.AddValue("SolutionId", this.m_SolutionId);
			info.AddValue("SolutionHash", this.m_SolutionHash);
			info.AddValue("RequestId", this.m_RequestId);
			info.AddValue("WorkerPID", this.m_WorkerPid);
			info.AddValue("ProxyPID", this.m_ProxyPid);
			info.AddValue("PercentProcessorTime", this.m_PercentProcessorTime);
			info.AddValue("ProcessVirtualBytes", this.m_ProcessVirtualBytes);
			info.AddValue("ProcessHandleCount", this.m_ProcessHandleCount);
			info.AddValue("ProcessThreadCount", this.m_ProcessThreadCount);
			info.AddValue("ProcessIOBytes", this.m_ProcessIOBytes);
			info.AddValue("CPUExecutionTime", this.m_CPUExecutionTime);
			info.AddValue("ProcessCPUCycles", this.m_ProcessCPUCycles);
			info.AddValue("AbnormalProcessTerminationCount", this.m_AbnormalTerminationCount);
			info.AddValue("CriticalExceptionCount", this.m_CriticalExceptionsCount);
			info.AddValue("UnhandledExceptionCount", this.m_UnhandledExceptionsCount);
			info.AddValue("UnresponsiveprocessCount", this.m_UnresponsiveProcessCount);
		}

		// Token: 0x04004C23 RID: 19491
		private int m_UsagePID;

		// Token: 0x04004C24 RID: 19492
		private Guid m_SiteId;

		// Token: 0x04004C25 RID: 19493
		private Guid m_SolutionId;

		// Token: 0x04004C26 RID: 19494
		private string m_SolutionHash;

		// Token: 0x04004C27 RID: 19495
		private int m_RequestId;

		// Token: 0x04004C28 RID: 19496
		private int m_WorkerPid;

		// Token: 0x04004C29 RID: 19497
		private int m_ProxyPid;

		// Token: 0x04004C2A RID: 19498
		private double m_PercentProcessorTime;

		// Token: 0x04004C2B RID: 19499
		private double m_ProcessVirtualBytes;

		// Token: 0x04004C2C RID: 19500
		private double m_ProcessHandleCount;

		// Token: 0x04004C2D RID: 19501
		private double m_ProcessThreadCount;

		// Token: 0x04004C2E RID: 19502
		private double m_ProcessIOBytes;

		// Token: 0x04004C2F RID: 19503
		private double m_CPUExecutionTime;

		// Token: 0x04004C30 RID: 19504
		private double m_ProcessCPUCycles;

		// Token: 0x04004C31 RID: 19505
		private double m_AbnormalTerminationCount;

		// Token: 0x04004C32 RID: 19506
		private double m_CriticalExceptionsCount;

		// Token: 0x04004C33 RID: 19507
		private double m_UnhandledExceptionsCount;

		// Token: 0x04004C34 RID: 19508
		private double m_UnresponsiveProcessCount;

		// Token: 0x02000C4F RID: 3151
		internal enum ResourceMeasure
		{
			// Token: 0x04004C36 RID: 19510
			PercentProcessorTime,
			// Token: 0x04004C37 RID: 19511
			ProcessVirtualBytes,
			// Token: 0x04004C38 RID: 19512
			ProcessHandleCount,
			// Token: 0x04004C39 RID: 19513
			ProcessThreadCount,
			// Token: 0x04004C3A RID: 19514
			ProcessIOBytes,
			// Token: 0x04004C3B RID: 19515
			CpuExecutionTime,
			// Token: 0x04004C3C RID: 19516
			ProcessCPUCycles,
			// Token: 0x04004C3D RID: 19517
			AbnormalTerminationCount,
			// Token: 0x04004C3E RID: 19518
			CriticalExceptionsCount,
			// Token: 0x04004C3F RID: 19519
			UnhandledExceptionsCount,
			// Token: 0x04004C40 RID: 19520
			UnresponsiveProcessCount
		}
	}
}
