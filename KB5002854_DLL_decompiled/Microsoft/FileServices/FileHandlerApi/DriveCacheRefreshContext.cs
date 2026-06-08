using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.FileHandlerApi;

internal class DriveCacheRefreshContext
{
	public SPDiagnosticsState DiagnosticState { get; internal set; }

	public string UserPrincipalName { get; internal set; }

	public Guid ObjectId { get; internal set; }

	public bool ForceRefresh { get; internal set; }

	public DriveCacheRefreshContext(SPDiagnosticsState diagState, string upn, Guid objectId, bool forceRefresh)
	{
		DiagnosticState = diagState;
		UserPrincipalName = upn;
		ObjectId = objectId;
		ForceRefresh = forceRefresh;
	}
}
