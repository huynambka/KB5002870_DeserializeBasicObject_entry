using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Internal;

[ClientCallableType(Name = "ActivityLogger", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{D3E87991-ED24-4DB6-8F5C-1C37EC905250}")]
internal sealed class SPActivityLogger
{
	private const string ClientGUIDHttpHeader = "ClientGUID";

	private static readonly Guid ActivityLoggerKillSwitch = new Guid("CC03AEC8-B4FB-42AB-B643-0B209287623F");

	private static readonly HashSet<string> TrustedAppIds = new HashSet<string> { "00000003-0000-0ff1-ce00-000000000000", "94c63fef-13a3-47bc-8074-75af8c65887a" };

	private static readonly Guid IsTrustedAppKillSwitch = new Guid("C8878E3B-9017-4752-8918-1A2FF87130B7");

	private string ClientGuid
	{
		get
		{
			if (HttpContext.Current == null || HttpContext.Current.Request == null || HttpContext.Current.Request.Headers == null || string.IsNullOrEmpty(HttpContext.Current.Request.Headers["ClientGUID"]))
			{
				return string.Empty;
			}
			return HttpContext.Current.Request.Headers["ClientGUID"];
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "LogActivity")]
	internal void LogActivity([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string Operation, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Guid ListId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Guid ListItemUniqueId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string AffectedResourceUrl, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string ItemType)
	{
		if (SPKillSwitch.IsActivated(ActivityLoggerKillSwitch, "2017/05/30", "MISIX_ActivityLoggerKillSwitch"))
		{
			ULS.SendTraceTag(23205531u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "LogActivity: ActivityLoggerKillSwitch is activated");
			return;
		}
		if (!IsRequestFromTrustedApp() || !CheckIsUserAuthenticatedUser())
		{
			ULS.SendTraceTag(23205532u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Request not from trusted app or anonymous user.");
			throw new UnauthorizedAccessException("Request not from trusted app or anonymous user");
		}
		Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation validatedOperationOrThrow = GetValidatedOperationOrThrow(Operation);
		Microsoft.Office.Audit.Schema.SharePoint.ItemType validatedItemTypeOrThrow = GetValidatedItemTypeOrThrow(ItemType);
		Guid validatedGuidOrThrow = GetValidatedGuidOrThrow(ListId, "ListId");
		Guid validatedGuidOrThrow2 = GetValidatedGuidOrThrow(ListItemUniqueId, "ListItemUniqueId");
		string validatedStringOrThrow = GetValidatedStringOrThrow(AffectedResourceUrl);
		Guid siteId = GetSiteId();
		Guid webId = GetWebId();
		Guid siteSubscriptionID = GetSiteSubscriptionID();
		Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteItem(validatedOperationOrThrow, validatedItemTypeOrThrow, validatedStringOrThrow, null, siteId, siteSubscriptionID, webId, validatedGuidOrThrow2, validatedGuidOrThrow);
	}

	private bool CheckIsUserAuthenticatedUser()
	{
		if (!SPUtilityInternal.IsUserAuthenticated)
		{
			ULS.SendTraceTag(23205533u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Anonymous access not allowed.");
			return false;
		}
		return true;
	}

	private string GetValidatedStringOrThrow(string stringVal)
	{
		if (string.IsNullOrWhiteSpace(stringVal))
		{
			ULS.SendTraceTag(23205534u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Null or Empty parameter SiteUrl : {0}", stringVal);
			throw new ArgumentNullException("SiteUrl", "Null or Empty SiteUrl parameter");
		}
		return stringVal;
	}

	private Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation GetValidatedOperationOrThrow(string operation)
	{
		if (!Enum.TryParse<Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation>(operation, ignoreCase: true, out var result) || !SPAuditLog.nonAuditOperations.Contains(operation))
		{
			ULS.SendTraceTag(23205535u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Invalid Operation value. Parameter value {0} not of type enum SharePointAuditOperation or non audit operation", operation);
			throw new ArgumentOutOfRangeException("Operation", "Invalid Operation value. Parameter value not of type enum SharePointAuditOperation or non audit operation.");
		}
		return result;
	}

	private Microsoft.Office.Audit.Schema.SharePoint.ItemType GetValidatedItemTypeOrThrow(string enumval)
	{
		if (!Enum.TryParse<Microsoft.Office.Audit.Schema.SharePoint.ItemType>(enumval, ignoreCase: true, out var result))
		{
			ULS.SendTraceTag(23205536u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Invalid ItemType value. Parameter value {0} not of type enum ItemType.", enumval);
			throw new ArgumentOutOfRangeException("ItemType", "Invalid parameter value. Must of type Enum ItemType.");
		}
		return result;
	}

	private Guid GetValidatedGuidOrThrow(Guid guid, string paramterName)
	{
		if (guid == Guid.Empty)
		{
			ULS.SendTraceTag(23205537u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Invalid {0} value. Empty Guid passed: {1}.", paramterName, guid);
			throw new ArgumentOutOfRangeException(paramterName, "Invalid parameter value. Must be non empty Guid.");
		}
		return guid;
	}

	private SPContext GetSPContext()
	{
		SPContext current = SPContext.Current;
		if (current == null)
		{
			ULS.SendTraceTag(23205538u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Null SPContext");
			throw new ArgumentNullException("SPContext", "Null SPContext.");
		}
		return current;
	}

	private Guid GetWebId()
	{
		SPContext sPContext = GetSPContext();
		if (sPContext.Web == null)
		{
			ULS.SendTraceTag(23205539u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Could not get SPWeb from context.");
			throw new ArgumentNullException("SPContext.Web", "Null spcontext.Web");
		}
		return sPContext.Web.ID;
	}

	private Guid GetSiteId()
	{
		SPContext sPContext = GetSPContext();
		if (sPContext.Site == null)
		{
			ULS.SendTraceTag(23205568u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Could not get SPSite from context.");
			throw new ArgumentNullException("SPContext.Site", "Null spcontext.Site");
		}
		return sPContext.Site.ID;
	}

	private Guid GetSiteSubscriptionID()
	{
		SPContext sPContext = GetSPContext();
		if (sPContext.Site == null || sPContext.Site.SiteSubscription == null || sPContext.Site.SiteSubscription.Id == null || sPContext.Site.SiteSubscription.Id.Id == Guid.Empty)
		{
			ULS.SendTraceTag(23205569u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Could not extract site subscription id from given web: '{0}'.", (sPContext.Site != null) ? sPContext.Site.ID.ToString() : string.Empty);
		}
		return sPContext.Site.SiteSubscription.Id.Id;
	}

	private bool IsRequestFromTrustedApp()
	{
		if (SPKillSwitch.IsActivated(IsTrustedAppKillSwitch, "2017/05/30", "MISIX_TrustedAppKillSwitch"))
		{
			return true;
		}
		bool result = false;
		string clientGuid = ClientGuid;
		if (string.IsNullOrEmpty(clientGuid))
		{
			ULS.SendTraceTag(23205570u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Can't verify if request if from trusted APPID, skip logging.");
			return result;
		}
		result = TrustedAppIds.Contains(clientGuid);
		ULS.SendTraceTag(23205571u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "LogActivity: Is request from trusted APPID: {0} , ClientGuid: {1}", result, clientGuid);
		return result;
	}
}
