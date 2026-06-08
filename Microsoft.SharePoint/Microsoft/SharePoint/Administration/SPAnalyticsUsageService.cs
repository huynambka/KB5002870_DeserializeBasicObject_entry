using System;
using System.Globalization;
using System.Net;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BB3 RID: 2995
	[ClientCallableType(Name = "SPAnalyticsUsageService", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{D75AAFC0-CBE3-4930-9637-BB32DD276C8F}")]
	internal sealed class SPAnalyticsUsageService
	{
		// Token: 0x06007ECB RID: 32459 RVA: 0x0039C682 File Offset: 0x0039A882
		[ClientCallableMethod(RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
		public SPAnalyticsUsageService()
		{
		}

		// Token: 0x06007ECC RID: 32460 RVA: 0x0039C68C File Offset: 0x0039A88C
		[ClientCallableMethod(Name = "logevent", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal void LogEvent(UsageEntry usageEntry)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.UseRemoteAPIs))
			{
				if (usageEntry == null)
				{
					throw new SPAnalyticsUsageServiceException(SPResource.GetString("IBRESTUsageEntryCannotBeNull", new object[0]), HttpStatusCode.BadRequest);
				}
				if (string.IsNullOrWhiteSpace(usageEntry.ItemId))
				{
					throw new SPAnalyticsUsageServiceException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("IBRESTNullParameterInput", new object[0]), new object[] { "ItemId" }), HttpStatusCode.BadRequest);
				}
				if (!SPAnalyticsUsageEntry.IsValidEventTypeId(usageEntry.EventTypeId))
				{
					throw new SPAnalyticsUsageServiceException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("IBRESTInvalidParameterInput", new object[0]), new object[] { "EventTypeId" }), HttpStatusCode.BadRequest);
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
					ULS.SendTraceTag(2160333U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Exception caught in SPAnalyticsUsageService.LogEvent method. Exception: {0}", new object[] { ex.ToString() });
					throw new SPAnalyticsUsageServiceException(SPResource.GetString("IBRESTUnknownFailure", new object[0]), HttpStatusCode.InternalServerError, ex);
				}
			}
		}
	}
}
