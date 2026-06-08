using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001B73 RID: 7027
	[DataContract(Name = "SecurityTokenServiceV2", Namespace = "http://schemas.microsoft.com/sharepoint/securitytokenservice")]
	internal sealed class SPSecurityTokenServiceHeaderInfoV2
	{
		// Token: 0x060117AD RID: 71597 RVA: 0x006CB2EB File Offset: 0x006C94EB
		private SPSecurityTokenServiceHeaderInfoV2(Guid correlationId, bool developerDashboardIsEnabled)
		{
			this.m_CorrelationId = correlationId;
			this.m_DeveloperDashboardIsEnabled = developerDashboardIsEnabled;
		}

		// Token: 0x060117AE RID: 71598 RVA: 0x006CB304 File Offset: 0x006C9504
		internal static SPSecurityTokenServiceHeaderInfoV2 Create()
		{
			SPSecurityTokenServiceHeaderInfoV2 spsecurityTokenServiceHeaderInfoV;
			try
			{
				spsecurityTokenServiceHeaderInfoV = new SPSecurityTokenServiceHeaderInfoV2(ULS.CorrelationGet(), DeveloperDashboard.IsEnabled);
			}
			catch (Exception ex)
			{
				spsecurityTokenServiceHeaderInfoV = null;
				ULS.SendTraceTag(25031368U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.High, "Exception while trying to create SPSecurityTokenServiceInfoHeader. Exception: '{0}'.", new object[] { ex });
			}
			return spsecurityTokenServiceHeaderInfoV;
		}

		// Token: 0x1700557C RID: 21884
		// (get) Token: 0x060117AF RID: 71599 RVA: 0x006CB35C File Offset: 0x006C955C
		public Guid CorrelationId
		{
			get
			{
				return this.m_CorrelationId;
			}
		}

		// Token: 0x1700557D RID: 21885
		// (get) Token: 0x060117B0 RID: 71600 RVA: 0x006CB364 File Offset: 0x006C9564
		public bool DeveloperDashboardIsEnabled
		{
			get
			{
				return this.m_DeveloperDashboardIsEnabled;
			}
		}

		// Token: 0x0400B7D9 RID: 47065
		internal const string HeaderName = "SecurityTokenServiceV2";

		// Token: 0x0400B7DA RID: 47066
		internal const string HeaderNamespace = "http://schemas.microsoft.com/sharepoint/securitytokenservice";

		// Token: 0x0400B7DB RID: 47067
		[DataMember(Name = "correlationId")]
		private Guid m_CorrelationId;

		// Token: 0x0400B7DC RID: 47068
		[DataMember(Name = "devdashboardIsEnabled")]
		private bool m_DeveloperDashboardIsEnabled;
	}
}
