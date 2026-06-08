using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B73 RID: 2931
	[DataContract(Name = "ServiceContext", Namespace = "http://schemas.microsoft.com/sharepoint/servicecontext")]
	internal sealed class SPServiceContextHeaderInfo : ServiceCallHeaderInfo
	{
		// Token: 0x06007CC2 RID: 31938 RVA: 0x003933A4 File Offset: 0x003915A4
		private SPServiceContextHeaderInfo(SPServiceContext serviceContext, CultureInfo language, CultureInfo region, Guid correlationId, string correlationVector, bool developerDashboardIsEnabled, int ulsTraceOverrideLevel, long scopeId)
		{
			if (language == null)
			{
				throw new ArgumentNullException("language");
			}
			if (region == null)
			{
				throw new ArgumentNullException("region");
			}
			if (null != serviceContext)
			{
				this.m_SiteSubscriptionId = new Guid?(serviceContext.SiteSubscriptionId);
			}
			this.m_Language = language.Name;
			this.m_Region = region.Name;
			this.m_CorrelationId = correlationId;
			this.m_CorrelationVector = correlationVector;
			this.m_DeveloperDashboardIsEnabled = developerDashboardIsEnabled;
			this.m_ULSTraceOverrideLevel = ulsTraceOverrideLevel;
			this.m_ScopeId = scopeId;
		}

		// Token: 0x06007CC3 RID: 31939 RVA: 0x00393434 File Offset: 0x00391634
		internal static SPServiceContextHeaderInfo Create()
		{
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.Unexpected;
			if (!ULS.GetOverrideTraceLevel(ref ulstraceLevel))
			{
				ulstraceLevel = ULSTraceLevel.Unexpected;
			}
			SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
			string text = ((spmonitoredScope.Vector == null) ? string.Empty : spmonitoredScope.Vector.ToString());
			return new SPServiceContextHeaderInfo(SPServiceContext.Current, Thread.CurrentThread.CurrentUICulture, Thread.CurrentThread.CurrentCulture, ULS.CorrelationGetVisibleID(), text, spmonitoredScope.IsDeveloperDashboardEnabled, (int)ulstraceLevel, (spmonitoredScope == null) ? (-1L) : spmonitoredScope.ScopeId);
		}

		// Token: 0x17002440 RID: 9280
		// (get) Token: 0x06007CC4 RID: 31940 RVA: 0x003934A9 File Offset: 0x003916A9
		internal string Language
		{
			get
			{
				return this.m_Language;
			}
		}

		// Token: 0x17002441 RID: 9281
		// (get) Token: 0x06007CC5 RID: 31941 RVA: 0x003934B1 File Offset: 0x003916B1
		internal string Region
		{
			get
			{
				return this.m_Region;
			}
		}

		// Token: 0x17002442 RID: 9282
		// (get) Token: 0x06007CC6 RID: 31942 RVA: 0x003934B9 File Offset: 0x003916B9
		internal override Guid CorrelationId
		{
			get
			{
				return this.m_CorrelationId;
			}
		}

		// Token: 0x17002443 RID: 9283
		// (get) Token: 0x06007CC7 RID: 31943 RVA: 0x003934C1 File Offset: 0x003916C1
		internal override string CorrelationVector
		{
			get
			{
				return this.m_CorrelationVector;
			}
		}

		// Token: 0x17002444 RID: 9284
		// (get) Token: 0x06007CC8 RID: 31944 RVA: 0x003934C9 File Offset: 0x003916C9
		internal CultureInfo LanguageCultureInfo
		{
			get
			{
				return CultureInfo.GetCultureInfo(this.m_Language);
			}
		}

		// Token: 0x17002445 RID: 9285
		// (get) Token: 0x06007CC9 RID: 31945 RVA: 0x003934D6 File Offset: 0x003916D6
		internal CultureInfo RegionCultureInfo
		{
			get
			{
				return CultureInfo.GetCultureInfo(this.m_Region);
			}
		}

		// Token: 0x17002446 RID: 9286
		// (get) Token: 0x06007CCA RID: 31946 RVA: 0x003934E3 File Offset: 0x003916E3
		internal Guid? SiteSubscriptionId
		{
			get
			{
				return this.m_SiteSubscriptionId;
			}
		}

		// Token: 0x17002447 RID: 9287
		// (get) Token: 0x06007CCB RID: 31947 RVA: 0x003934EB File Offset: 0x003916EB
		internal override int ULSTraceOverrideLevel
		{
			get
			{
				return this.m_ULSTraceOverrideLevel;
			}
		}

		// Token: 0x17002448 RID: 9288
		// (get) Token: 0x06007CCC RID: 31948 RVA: 0x003934F3 File Offset: 0x003916F3
		internal override bool DeveloperDashboardIsEnabled
		{
			get
			{
				return this.m_DeveloperDashboardIsEnabled;
			}
		}

		// Token: 0x17002449 RID: 9289
		// (get) Token: 0x06007CCD RID: 31949 RVA: 0x003934FB File Offset: 0x003916FB
		internal override long ScopeId
		{
			get
			{
				return this.m_ScopeId;
			}
		}

		// Token: 0x04004630 RID: 17968
		internal const string HeaderName = "ServiceContext";

		// Token: 0x04004631 RID: 17969
		internal const string HeaderNamespace = "http://schemas.microsoft.com/sharepoint/servicecontext";

		// Token: 0x04004632 RID: 17970
		[DataMember(Name = "language")]
		private string m_Language;

		// Token: 0x04004633 RID: 17971
		[DataMember(Name = "region")]
		private string m_Region;

		// Token: 0x04004634 RID: 17972
		[DataMember(Name = "correlationId")]
		private Guid m_CorrelationId;

		// Token: 0x04004635 RID: 17973
		[DataMember(Name = "correlationVector")]
		private string m_CorrelationVector;

		// Token: 0x04004636 RID: 17974
		[DataMember(Name = "siteSubscriptionId")]
		private Guid? m_SiteSubscriptionId;

		// Token: 0x04004637 RID: 17975
		[DataMember(Name = "devdashboardIsEnabled")]
		private bool m_DeveloperDashboardIsEnabled;

		// Token: 0x04004638 RID: 17976
		[DataMember(Name = "ulstraceOverrideLevel")]
		private int m_ULSTraceOverrideLevel;

		// Token: 0x04004639 RID: 17977
		[DataMember(Name = "scopeId")]
		private long m_ScopeId;
	}
}
