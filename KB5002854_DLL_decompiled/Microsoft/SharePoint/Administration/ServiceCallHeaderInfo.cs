using System;

namespace Microsoft.SharePoint.Administration;

[Serializable]
public abstract class ServiceCallHeaderInfo
{
	internal virtual Guid CorrelationId => Guid.Empty;

	internal virtual string CorrelationVector => string.Empty;

	internal virtual int ULSTraceOverrideLevel => 0;

	internal virtual bool DeveloperDashboardIsEnabled => false;

	internal virtual long ScopeId => -1L;
}
