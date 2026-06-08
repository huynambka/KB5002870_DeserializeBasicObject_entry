using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000623 RID: 1571
	[Guid("A398393A-6CA7-47E4-A89F-9F9D76F28CE4")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class SPComplianceSettings : SPPersistedObject
	{
		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x06003E42 RID: 15938 RVA: 0x001FCCC9 File Offset: 0x001FAEC9
		// (set) Token: 0x06003E43 RID: 15939 RVA: 0x001FCCD4 File Offset: 0x001FAED4
		public Uri DlpExpressLaneFrontEndUri
		{
			get
			{
				return this.m_DlpExpressLaneFrontEndUri;
			}
			set
			{
				ULS.SendTraceTag(17917969U, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set Express Lane Front End service URL as {0}", new object[] { value });
				this.m_DlpExpressLaneFrontEndUri = value;
			}
		}

		// Token: 0x17001139 RID: 4409
		// (get) Token: 0x06003E44 RID: 15940 RVA: 0x001FCD0A File Offset: 0x001FAF0A
		// (set) Token: 0x06003E45 RID: 15941 RVA: 0x001FCD14 File Offset: 0x001FAF14
		public string DlpExpressLaneCertThumbprint
		{
			get
			{
				return this.m_DlpExpressLaneCertThumbprint;
			}
			set
			{
				ULS.SendTraceTag(18110680U, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set Express Lane certificate thumbprint as {0}", new object[] { value });
				this.m_DlpExpressLaneCertThumbprint = value;
			}
		}

		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x06003E46 RID: 15942 RVA: 0x001FCD4A File Offset: 0x001FAF4A
		// (set) Token: 0x06003E47 RID: 15943 RVA: 0x001FCD54 File Offset: 0x001FAF54
		public int HighPriorityPolicyProcessingChangeCheckDatabaseCountThreshold
		{
			get
			{
				return this.m_HighPriorityPolicyProcessingChangeCheckDatabaseCountThreshold;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException("Invalid threshold value.", "value");
				}
				ULS.SendTraceTag(18474904U, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set high priority policy processing change check database count threshold as {0}.", new object[] { value });
				this.m_HighPriorityPolicyProcessingChangeCheckDatabaseCountThreshold = value;
			}
		}

		// Token: 0x1700113B RID: 4411
		// (get) Token: 0x06003E48 RID: 15944 RVA: 0x001FCDA3 File Offset: 0x001FAFA3
		// (set) Token: 0x06003E49 RID: 15945 RVA: 0x001FCDAC File Offset: 0x001FAFAC
		public int HighPriorityPolicyProcessingChangeCheckWindowInSeconds
		{
			get
			{
				return this.m_HighPriorityPolicyProcessingChangeCheckWindowInSeconds;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException("Invalid time window.", "value");
				}
				ULS.SendTraceTag(18474905U, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set high priority policy processing change check time window in seconds as {0}.", new object[] { value });
				this.m_HighPriorityPolicyProcessingChangeCheckWindowInSeconds = value;
			}
		}

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x06003E4A RID: 15946 RVA: 0x001FCDFB File Offset: 0x001FAFFB
		// (set) Token: 0x06003E4B RID: 15947 RVA: 0x001FCE04 File Offset: 0x001FB004
		public int HighPriorityPolicyPatrolProcessingIntervalInMinutes
		{
			get
			{
				return this.m_HighPriorityPolicyPatrolProcessingIntervalInMinutes;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException("Invalid interval value.", "value");
				}
				ULS.SendTraceTag(18474906U, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set high priority policy patrol mode processing interval in minutes as {0}.", new object[] { value });
				this.m_HighPriorityPolicyPatrolProcessingIntervalInMinutes = value;
			}
		}

		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x06003E4C RID: 15948 RVA: 0x001FCE53 File Offset: 0x001FB053
		// (set) Token: 0x06003E4D RID: 15949 RVA: 0x001FCE5C File Offset: 0x001FB05C
		public bool AllowDisableComplianceTimerJobs
		{
			get
			{
				return this.m_AllowDisableComplianceTimerJobs;
			}
			set
			{
				ULS.SendTraceTag(18961873U, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set allow disable compliance timer jobs as {0}.", new object[] { value });
				this.m_AllowDisableComplianceTimerJobs = value;
			}
		}

		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x06003E4E RID: 15950 RVA: 0x001FCE97 File Offset: 0x001FB097
		// (set) Token: 0x06003E4F RID: 15951 RVA: 0x001FCEA0 File Offset: 0x001FB0A0
		public Uri UnifiedPolicySyncServiceUri
		{
			get
			{
				return this.m_UnifiedPolicySyncServiceUri;
			}
			set
			{
				ULS.SendTraceTag(19498912U, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set UnifiedPolicySyncServiceUri as {0}.", new object[] { value });
				this.m_UnifiedPolicySyncServiceUri = value;
			}
		}

		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x06003E50 RID: 15952 RVA: 0x001FCED6 File Offset: 0x001FB0D6
		// (set) Token: 0x06003E51 RID: 15953 RVA: 0x001FCEE0 File Offset: 0x001FB0E0
		public int PolicyFileSyncSlaInMinutes
		{
			get
			{
				return this.m_PolicyFileSyncSlaInMinutes;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException("Invalid interval value.", "value");
				}
				ULS.SendTraceTag(19724438U, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set policy file sync SLA in minutes as {0}.", new object[] { value });
				this.m_PolicyFileSyncSlaInMinutes = value;
			}
		}

		// Token: 0x06003E52 RID: 15954 RVA: 0x001FCF2F File Offset: 0x001FB12F
		public SPComplianceSettings()
		{
		}

		// Token: 0x06003E53 RID: 15955 RVA: 0x001FCF5F File Offset: 0x001FB15F
		public SPComplianceSettings(SPPersistedObject parent)
			: base(string.Empty, parent)
		{
		}

		// Token: 0x040026F2 RID: 9970
		[Persisted]
		private Uri m_DlpExpressLaneFrontEndUri;

		// Token: 0x040026F3 RID: 9971
		[Persisted]
		private string m_DlpExpressLaneCertThumbprint;

		// Token: 0x040026F4 RID: 9972
		[Persisted]
		private int m_HighPriorityPolicyProcessingChangeCheckDatabaseCountThreshold = 3;

		// Token: 0x040026F5 RID: 9973
		[Persisted]
		private int m_HighPriorityPolicyProcessingChangeCheckWindowInSeconds = 7200;

		// Token: 0x040026F6 RID: 9974
		[Persisted]
		private int m_HighPriorityPolicyPatrolProcessingIntervalInMinutes = 720;

		// Token: 0x040026F7 RID: 9975
		[Persisted]
		private bool m_AllowDisableComplianceTimerJobs;

		// Token: 0x040026F8 RID: 9976
		[Persisted]
		private Uri m_UnifiedPolicySyncServiceUri;

		// Token: 0x040026F9 RID: 9977
		[Persisted]
		private int m_PolicyFileSyncSlaInMinutes = 1440;
	}
}
