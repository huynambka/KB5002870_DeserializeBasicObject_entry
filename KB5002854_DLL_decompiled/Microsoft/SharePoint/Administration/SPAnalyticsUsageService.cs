using System;
using System.Globalization;
using System.Net;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration;

[ClientCallableType(Name = "SPAnalyticsUsageService", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{D75AAFC0-CBE3-4930-9637-BB32DD276C8F}")]
internal sealed class SPAnalyticsUsageService
{
	[ClientCallableMethod(RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
	public SPAnalyticsUsageService()
	{
	}

	[ClientCallableMethod(Name = "logevent", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal void LogEvent(UsageEntry usageEntry)
	{
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.UseRemoteAPIs))
		{
			if (usageEntry == null)
			{
				throw new SPAnalyticsUsageServiceException(SPResource.GetString("IBRESTUsageEntryCannotBeNull"), HttpStatusCode.BadRequest);
			}
			if (string.IsNullOrWhiteSpace(usageEntry.ItemId))
			{
				throw new SPAnalyticsUsageServiceException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("IBRESTNullParameterInput"), new object[1] { "ItemId" }), HttpStatusCode.BadRequest);
			}
			if (!SPAnalyticsUsageEntry.IsValidEventTypeId(usageEntry.EventTypeId))
			{
				throw new SPAnalyticsUsageServiceException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("IBRESTInvalidParameterInput"), new object[1] { "EventTypeId" }), HttpStatusCode.BadRequest);
			}
			if (usageEntry.Site == Guid.Empty)
			{
				usageEntry.Site = SPContext.Current.Site.ID;
			}
			try
			{
				SPAnalyticsUsageEntry.LogAnalyticsEvent2(usageEntry.EventTypeId, usageEntry.ItemId, usageEntry.ScopeId, usageEntry.Site, usageEntry.User);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2160333u, (ULSCat)1, (ULSTraceLevel)100, "Exception caught in SPAnalyticsUsageService.LogEvent method. Exception: {0}", new object[1] { ex.ToString() });
				throw new SPAnalyticsUsageServiceException(SPResource.GetString("IBRESTUnknownFailure"), HttpStatusCode.InternalServerError, ex);
			}
		}
	}
}
