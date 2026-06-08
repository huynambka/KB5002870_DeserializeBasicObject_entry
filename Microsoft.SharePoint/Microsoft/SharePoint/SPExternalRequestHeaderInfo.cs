using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B53 RID: 2899
	[DataContract(Name = "ExternalRequest", Namespace = "http://schemas.microsoft.com/sharepoint/externalrequest")]
	public class SPExternalRequestHeaderInfo : ServiceCallHeaderInfo
	{
		// Token: 0x06007BE3 RID: 31715 RVA: 0x0038E3F4 File Offset: 0x0038C5F4
		private SPExternalRequestHeaderInfo(Guid correlationId, string correlationVector, bool developerDashboardIsEnabled, int ulsTraceOverrideLevel, long scopeId)
		{
			this.m_CorrelationId = correlationId;
			this.m_CorrelationVector = correlationVector;
			this.m_DeveloperDashboardIsEnabled = developerDashboardIsEnabled;
			this.m_ULSTraceOverrideLevel = ulsTraceOverrideLevel;
			this.m_ScopeId = scopeId;
		}

		// Token: 0x06007BE4 RID: 31716 RVA: 0x0038E424 File Offset: 0x0038C624
		public static SPExternalRequestHeaderInfo Create()
		{
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.Unexpected;
			if (!ULS.GetOverrideTraceLevel(ref ulstraceLevel))
			{
				ulstraceLevel = ULSTraceLevel.Unexpected;
			}
			SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
			string text = ((SPKillSwitch.IsActivated(SPExternalRequestHeaderInfo.CorrelationVectorKillSwitch, "8/21/2017", "MI6 Correlation Vector") || spmonitoredScope.Vector == null) ? string.Empty : spmonitoredScope.Vector.ToString());
			return new SPExternalRequestHeaderInfo(ULS.CorrelationGetVisibleID(), text, spmonitoredScope.IsDeveloperDashboardEnabled, (int)ulstraceLevel, spmonitoredScope.ScopeId);
		}

		// Token: 0x1700240B RID: 9227
		// (get) Token: 0x06007BE5 RID: 31717 RVA: 0x0038E491 File Offset: 0x0038C691
		internal override Guid CorrelationId
		{
			get
			{
				return this.m_CorrelationId;
			}
		}

		// Token: 0x1700240C RID: 9228
		// (get) Token: 0x06007BE6 RID: 31718 RVA: 0x0038E499 File Offset: 0x0038C699
		internal override string CorrelationVector
		{
			get
			{
				return this.m_CorrelationVector;
			}
		}

		// Token: 0x1700240D RID: 9229
		// (get) Token: 0x06007BE7 RID: 31719 RVA: 0x0038E4A1 File Offset: 0x0038C6A1
		internal override int ULSTraceOverrideLevel
		{
			get
			{
				return this.m_ULSTraceOverrideLevel;
			}
		}

		// Token: 0x1700240E RID: 9230
		// (get) Token: 0x06007BE8 RID: 31720 RVA: 0x0038E4A9 File Offset: 0x0038C6A9
		internal override bool DeveloperDashboardIsEnabled
		{
			get
			{
				return this.m_DeveloperDashboardIsEnabled;
			}
		}

		// Token: 0x1700240F RID: 9231
		// (get) Token: 0x06007BE9 RID: 31721 RVA: 0x0038E4B1 File Offset: 0x0038C6B1
		internal override long ScopeId
		{
			get
			{
				return this.m_ScopeId;
			}
		}

		// Token: 0x040045D1 RID: 17873
		public const string HeaderName = "ExternalRequest";

		// Token: 0x040045D2 RID: 17874
		public const string HeaderNamespace = "http://schemas.microsoft.com/sharepoint/externalrequest";

		// Token: 0x040045D3 RID: 17875
		[DataMember(Name = "correlationId")]
		private Guid m_CorrelationId;

		// Token: 0x040045D4 RID: 17876
		[DataMember(Name = "correlationVector")]
		private string m_CorrelationVector;

		// Token: 0x040045D5 RID: 17877
		[DataMember(Name = "devdashboardIsEnabled")]
		private bool m_DeveloperDashboardIsEnabled;

		// Token: 0x040045D6 RID: 17878
		[DataMember(Name = "ulstraceOverrideLevel")]
		private int m_ULSTraceOverrideLevel;

		// Token: 0x040045D7 RID: 17879
		[DataMember(Name = "scopeId")]
		private long m_ScopeId;

		// Token: 0x040045D8 RID: 17880
		private static readonly Guid CorrelationVectorKillSwitch = new Guid("a7f29868-12f7-4bc2-af21-6bea7d2d5299");
	}
}
