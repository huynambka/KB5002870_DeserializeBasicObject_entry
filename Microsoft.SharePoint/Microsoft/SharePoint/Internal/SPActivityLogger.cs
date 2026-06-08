using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x0200175F RID: 5983
	[ClientCallableType(Name = "ActivityLogger", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{D3E87991-ED24-4DB6-8F5C-1C37EC905250}")]
	internal sealed class SPActivityLogger
	{
		// Token: 0x0600F7DF RID: 63455 RVA: 0x0060BDEC File Offset: 0x00609FEC
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "LogActivity")]
		internal void LogActivity([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string Operation, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Guid ListId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Guid ListItemUniqueId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string AffectedResourceUrl, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string ItemType)
		{
			if (SPKillSwitch.IsActivated(SPActivityLogger.ActivityLoggerKillSwitch, "2017/05/30", "MISIX_ActivityLoggerKillSwitch"))
			{
				ULS.SendTraceTag(23205531U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "LogActivity: ActivityLoggerKillSwitch is activated");
				return;
			}
			if (!this.IsRequestFromTrustedApp() || !this.CheckIsUserAuthenticatedUser())
			{
				ULS.SendTraceTag(23205532U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Request not from trusted app or anonymous user.");
				throw new UnauthorizedAccessException("Request not from trusted app or anonymous user");
			}
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation validatedOperationOrThrow = this.GetValidatedOperationOrThrow(Operation);
			Microsoft.Office.Audit.Schema.SharePoint.ItemType validatedItemTypeOrThrow = this.GetValidatedItemTypeOrThrow(ItemType);
			Guid validatedGuidOrThrow = this.GetValidatedGuidOrThrow(ListId, "ListId");
			Guid validatedGuidOrThrow2 = this.GetValidatedGuidOrThrow(ListItemUniqueId, "ListItemUniqueId");
			string validatedStringOrThrow = this.GetValidatedStringOrThrow(AffectedResourceUrl);
			Guid siteId = this.GetSiteId();
			Guid webId = this.GetWebId();
			Guid siteSubscriptionID = this.GetSiteSubscriptionID();
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteItem(validatedOperationOrThrow, validatedItemTypeOrThrow, validatedStringOrThrow, null, siteId, siteSubscriptionID, webId, validatedGuidOrThrow2, validatedGuidOrThrow, null, false);
		}

		// Token: 0x0600F7E0 RID: 63456 RVA: 0x0060BEB8 File Offset: 0x0060A0B8
		private bool CheckIsUserAuthenticatedUser()
		{
			if (!SPUtilityInternal.IsUserAuthenticated)
			{
				ULS.SendTraceTag(23205533U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Anonymous access not allowed.");
				return false;
			}
			return true;
		}

		// Token: 0x0600F7E1 RID: 63457 RVA: 0x0060BEDC File Offset: 0x0060A0DC
		private string GetValidatedStringOrThrow(string stringVal)
		{
			if (string.IsNullOrWhiteSpace(stringVal))
			{
				ULS.SendTraceTag(23205534U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Null or Empty parameter SiteUrl : {0}", new object[] { stringVal });
				throw new ArgumentNullException("SiteUrl", "Null or Empty SiteUrl parameter");
			}
			return stringVal;
		}

		// Token: 0x0600F7E2 RID: 63458 RVA: 0x0060BF24 File Offset: 0x0060A124
		private Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation GetValidatedOperationOrThrow(string operation)
		{
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation sharePointAuditOperation;
			if (!Enum.TryParse<Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation>(operation, true, out sharePointAuditOperation) || !SPAuditLog.nonAuditOperations.Contains(operation))
			{
				ULS.SendTraceTag(23205535U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Invalid Operation value. Parameter value {0} not of type enum SharePointAuditOperation or non audit operation", new object[] { operation });
				throw new ArgumentOutOfRangeException("Operation", "Invalid Operation value. Parameter value not of type enum SharePointAuditOperation or non audit operation.");
			}
			return sharePointAuditOperation;
		}

		// Token: 0x0600F7E3 RID: 63459 RVA: 0x0060BF7C File Offset: 0x0060A17C
		private Microsoft.Office.Audit.Schema.SharePoint.ItemType GetValidatedItemTypeOrThrow(string enumval)
		{
			Microsoft.Office.Audit.Schema.SharePoint.ItemType itemType;
			if (!Enum.TryParse<Microsoft.Office.Audit.Schema.SharePoint.ItemType>(enumval, true, out itemType))
			{
				ULS.SendTraceTag(23205536U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Invalid ItemType value. Parameter value {0} not of type enum ItemType.", new object[] { enumval });
				throw new ArgumentOutOfRangeException("ItemType", "Invalid parameter value. Must of type Enum ItemType.");
			}
			return itemType;
		}

		// Token: 0x0600F7E4 RID: 63460 RVA: 0x0060BFC8 File Offset: 0x0060A1C8
		private Guid GetValidatedGuidOrThrow(Guid guid, string paramterName)
		{
			if (guid == Guid.Empty)
			{
				ULS.SendTraceTag(23205537U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Invalid {0} value. Empty Guid passed: {1}.", new object[] { paramterName, guid });
				throw new ArgumentOutOfRangeException(paramterName, "Invalid parameter value. Must be non empty Guid.");
			}
			return guid;
		}

		// Token: 0x0600F7E5 RID: 63461 RVA: 0x0060C01C File Offset: 0x0060A21C
		private SPContext GetSPContext()
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext == null)
			{
				ULS.SendTraceTag(23205538U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Null SPContext");
				throw new ArgumentNullException("SPContext", "Null SPContext.");
			}
			return spcontext;
		}

		// Token: 0x0600F7E6 RID: 63462 RVA: 0x0060C05C File Offset: 0x0060A25C
		private Guid GetWebId()
		{
			SPContext spcontext = this.GetSPContext();
			if (spcontext.Web == null)
			{
				ULS.SendTraceTag(23205539U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Could not get SPWeb from context.");
				throw new ArgumentNullException("SPContext.Web", "Null spcontext.Web");
			}
			return spcontext.Web.ID;
		}

		// Token: 0x0600F7E7 RID: 63463 RVA: 0x0060C0AC File Offset: 0x0060A2AC
		private Guid GetSiteId()
		{
			SPContext spcontext = this.GetSPContext();
			if (spcontext.Site == null)
			{
				ULS.SendTraceTag(23205568U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Could not get SPSite from context.");
				throw new ArgumentNullException("SPContext.Site", "Null spcontext.Site");
			}
			return spcontext.Site.ID;
		}

		// Token: 0x0600F7E8 RID: 63464 RVA: 0x0060C0FC File Offset: 0x0060A2FC
		private Guid GetSiteSubscriptionID()
		{
			SPContext spcontext = this.GetSPContext();
			if (spcontext.Site == null || spcontext.Site.SiteSubscription == null || spcontext.Site.SiteSubscription.Id == null || spcontext.Site.SiteSubscription.Id.Id == Guid.Empty)
			{
				ULS.SendTraceTag(23205569U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Could not extract site subscription id from given web: '{0}'.", new object[] { (spcontext.Site != null) ? spcontext.Site.ID.ToString() : string.Empty });
			}
			return spcontext.Site.SiteSubscription.Id.Id;
		}

		// Token: 0x0600F7E9 RID: 63465 RVA: 0x0060C1BC File Offset: 0x0060A3BC
		private bool IsRequestFromTrustedApp()
		{
			if (SPKillSwitch.IsActivated(SPActivityLogger.IsTrustedAppKillSwitch, "2017/05/30", "MISIX_TrustedAppKillSwitch"))
			{
				return true;
			}
			bool flag = false;
			string clientGuid = this.ClientGuid;
			if (string.IsNullOrEmpty(clientGuid))
			{
				ULS.SendTraceTag(23205570U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "LogActivity: Can't verify if request if from trusted APPID, skip logging.");
				return flag;
			}
			flag = SPActivityLogger.TrustedAppIds.Contains(clientGuid);
			ULS.SendTraceTag(23205571U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "LogActivity: Is request from trusted APPID: {0} , ClientGuid: {1}", new object[] { flag, clientGuid });
			return flag;
		}

		// Token: 0x17004C95 RID: 19605
		// (get) Token: 0x0600F7EA RID: 63466 RVA: 0x0060C244 File Offset: 0x0060A444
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

		// Token: 0x040099F1 RID: 39409
		private const string ClientGUIDHttpHeader = "ClientGUID";

		// Token: 0x040099F2 RID: 39410
		private static readonly Guid ActivityLoggerKillSwitch = new Guid("CC03AEC8-B4FB-42AB-B643-0B209287623F");

		// Token: 0x040099F3 RID: 39411
		private static readonly HashSet<string> TrustedAppIds = new HashSet<string> { "00000003-0000-0ff1-ce00-000000000000", "94c63fef-13a3-47bc-8074-75af8c65887a" };

		// Token: 0x040099F4 RID: 39412
		private static readonly Guid IsTrustedAppKillSwitch = new Guid("C8878E3B-9017-4752-8918-1A2FF87130B7");
	}
}
