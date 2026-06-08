using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[DataContract(Name = "ExternalRequest", Namespace = "http://schemas.microsoft.com/sharepoint/externalrequest")]
public class SPExternalRequestHeaderInfo : ServiceCallHeaderInfo
{
	public const string HeaderName = "ExternalRequest";

	public const string HeaderNamespace = "http://schemas.microsoft.com/sharepoint/externalrequest";

	[DataMember(Name = "correlationId")]
	private Guid m_CorrelationId;

	[DataMember(Name = "correlationVector")]
	private string m_CorrelationVector;

	[DataMember(Name = "devdashboardIsEnabled")]
	private bool m_DeveloperDashboardIsEnabled;

	[DataMember(Name = "ulstraceOverrideLevel")]
	private int m_ULSTraceOverrideLevel;

	[DataMember(Name = "scopeId")]
	private long m_ScopeId;

	private static readonly Guid CorrelationVectorKillSwitch = new Guid("a7f29868-12f7-4bc2-af21-6bea7d2d5299");

	internal override Guid CorrelationId => m_CorrelationId;

	internal override string CorrelationVector => m_CorrelationVector;

	internal override int ULSTraceOverrideLevel => m_ULSTraceOverrideLevel;

	internal override bool DeveloperDashboardIsEnabled => m_DeveloperDashboardIsEnabled;

	internal override long ScopeId => m_ScopeId;

	private SPExternalRequestHeaderInfo(Guid correlationId, string correlationVector, bool developerDashboardIsEnabled, int ulsTraceOverrideLevel, long scopeId)
	{
		m_CorrelationId = correlationId;
		m_CorrelationVector = correlationVector;
		m_DeveloperDashboardIsEnabled = developerDashboardIsEnabled;
		m_ULSTraceOverrideLevel = ulsTraceOverrideLevel;
		m_ScopeId = scopeId;
	}

	public static SPExternalRequestHeaderInfo Create()
	{
		ULSTraceLevel level = ULSTraceLevel.Unexpected;
		if (!ULS.GetOverrideTraceLevel(ref level))
		{
			level = ULSTraceLevel.Unexpected;
		}
		SPMonitoredScope current = SPMonitoredScope.Current;
		string correlationVector = ((SPKillSwitch.IsActivated(CorrelationVectorKillSwitch, "8/21/2017", "MI6 Correlation Vector") || current.Vector == null) ? string.Empty : ((object)current.Vector).ToString());
		return new SPExternalRequestHeaderInfo(ULS.CorrelationGetVisibleID(), correlationVector, current.IsDeveloperDashboardEnabled, (int)level, current.ScopeId);
	}
}
