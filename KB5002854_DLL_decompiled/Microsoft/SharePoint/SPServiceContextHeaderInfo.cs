using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[DataContract(Name = "ServiceContext", Namespace = "http://schemas.microsoft.com/sharepoint/servicecontext")]
internal sealed class SPServiceContextHeaderInfo : ServiceCallHeaderInfo
{
	internal const string HeaderName = "ServiceContext";

	internal const string HeaderNamespace = "http://schemas.microsoft.com/sharepoint/servicecontext";

	[DataMember(Name = "language")]
	private string m_Language;

	[DataMember(Name = "region")]
	private string m_Region;

	[DataMember(Name = "correlationId")]
	private Guid m_CorrelationId;

	[DataMember(Name = "correlationVector")]
	private string m_CorrelationVector;

	[DataMember(Name = "siteSubscriptionId")]
	private Guid? m_SiteSubscriptionId;

	[DataMember(Name = "devdashboardIsEnabled")]
	private bool m_DeveloperDashboardIsEnabled;

	[DataMember(Name = "ulstraceOverrideLevel")]
	private int m_ULSTraceOverrideLevel;

	[DataMember(Name = "scopeId")]
	private long m_ScopeId;

	internal string Language => m_Language;

	internal string Region => m_Region;

	internal override Guid CorrelationId => m_CorrelationId;

	internal override string CorrelationVector => m_CorrelationVector;

	internal CultureInfo LanguageCultureInfo => CultureInfo.GetCultureInfo(m_Language);

	internal CultureInfo RegionCultureInfo => CultureInfo.GetCultureInfo(m_Region);

	internal Guid? SiteSubscriptionId => m_SiteSubscriptionId;

	internal override int ULSTraceOverrideLevel => m_ULSTraceOverrideLevel;

	internal override bool DeveloperDashboardIsEnabled => m_DeveloperDashboardIsEnabled;

	internal override long ScopeId => m_ScopeId;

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
			m_SiteSubscriptionId = serviceContext.SiteSubscriptionId;
		}
		m_Language = language.Name;
		m_Region = region.Name;
		m_CorrelationId = correlationId;
		m_CorrelationVector = correlationVector;
		m_DeveloperDashboardIsEnabled = developerDashboardIsEnabled;
		m_ULSTraceOverrideLevel = ulsTraceOverrideLevel;
		m_ScopeId = scopeId;
	}

	internal static SPServiceContextHeaderInfo Create()
	{
		ULSTraceLevel level = ULSTraceLevel.Unexpected;
		if (!ULS.GetOverrideTraceLevel(ref level))
		{
			level = ULSTraceLevel.Unexpected;
		}
		SPMonitoredScope current = SPMonitoredScope.Current;
		string correlationVector = ((current.Vector == null) ? string.Empty : ((object)current.Vector).ToString());
		return new SPServiceContextHeaderInfo(SPServiceContext.Current, Thread.CurrentThread.CurrentUICulture, Thread.CurrentThread.CurrentCulture, ULS.CorrelationGetVisibleID(), correlationVector, current.IsDeveloperDashboardEnabled, (int)level, current?.ScopeId ?? (-1));
	}
}
