using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Helpers;

internal static class RelevantPeopleHelper
{
	private const string ActivityStatsQueryString = "$select=ActivityStats,FileCreatedTime,AllTimeAnalyticsStats&$expand=ActivityStats&DisplayNamesOfFileViewers=True";

	private const string ActivityStatsPreferHeader = "exchange.behavior=\"FilesRead,ExtensionsAsCvt,EhamJitProvisioning\"";

	internal static async Task<ItemActivityStat> RetrieveActivityStatsAsync(bool isSiteApi, Guid siteId, Guid webId, Guid listId, Guid listItemId, Guid tenantId, string exofacet, int templateId, Guid groupId, HttpRequestMessage request, ISPWeb spwebWrapper, SPWeb spweb, ICredentials credentials)
	{
		string xAnchorMailbox = string.Empty;
		TaskManagerErrorData TaskManagerErrorData = new TaskManagerErrorData();
		SPOperationId operationId = (SPOperationId)46;
		string callerId = AnalyticsHelper.GetCallerId(request);
		new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)operationId), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)4), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, callerId, default(Guid), ULS.CorrelationGetVisibleID());
		Dictionary<string, object> properties = new Dictionary<string, object>();
		try
		{
			if (!AnalyticsHelper.IsTenantTypeSupported(request.RequestUri.Host))
			{
				throw FluentExtensions.ExposeMessageToPublic<NotSupportedVroomException>(new NotSupportedVroomException((ErrorType)0, "TenantTypeNotSupported"));
			}
			string encodedItemId = FileServiceHelper.EncodeId(siteId, webId, listItemId);
			string updatedFileID = AnalyticsHelper.GetGraphId(siteId.ToString(), webId.ToString(), listId.ToString(), encodedItemId);
			AnalyticsHelper.UpdateProperties(ref properties, "SiteId", siteId.ToString());
			AnalyticsHelper.UpdateProperties(ref properties, "GroupId", groupId.ToString());
			AnalyticsHelper.UpdateProperties(ref properties, "WebTemplateId", templateId.ToString());
			AnalyticsHelper.UpdateProperties(ref properties, "WebId", webId.ToString());
			AnalyticsHelper.UpdateProperties(ref properties, "ListId", listId.ToString());
			AnalyticsHelper.UpdateProperties(ref properties, "ListItemId", listItemId.ToString());
			AnalyticsHelper.UpdateProperties(ref properties, "EncodedItemId", encodedItemId);
			AnalyticsHelper.UpdateProperties(ref properties, "GraphId", updatedFileID);
			string mailboxId = AnalyticsHelper.GetMailboxId(siteId.ToString(), updatedFileID, tenantId, siteId);
			if (Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.XAnchorMailboxKillSwitch, "12/7/2017", "Set xAnchorMailbox to be empty.") && !isSiteApi)
			{
				xAnchorMailbox = mailboxId;
			}
			string outlookTimeZone = AnalyticsHelper.ExtractMsTimezoneHeader(request.Headers);
			if (AnalyticsHelper.IsGroup(templateId, groupId))
			{
				throw new InvalidOperationException("Cannot get Item viewers for Group");
			}
			string exchangePath = string.Format(AnalyticsHelper.ExchangeActivityStatsRequestTemplate, mailboxId, updatedFileID);
			_ = string.Empty;
			return AnalyticsHelper.ParseAnalyticsReturnFromExo(await ItemToItemHelper.SendHttpRequestToExo("GET", null, "application/json", exchangePath, "$select=ActivityStats,FileCreatedTime,AllTimeAnalyticsStats&$expand=ActivityStats&DisplayNamesOfFileViewers=True", credentials, outlookTimeZone, xAnchorMailbox, "exchange.behavior=\"FilesRead,ExtensionsAsCvt,EhamJitProvisioning\"", siteId.ToString(), NullableEnum.op_Implicit((Enum)(object)(SPOperationId)53), properties, TaskManagerErrorData), exofacet, outlookTimeZone, properties);
		}
		catch (Exception ex)
		{
			if (TaskManagerErrorData.ErrorCode == null)
			{
				TaskManagerErrorData.ErrorCode = $"RetrieveActivityStatsAsync_{ex.GetType()}:{ex.Message}";
			}
			TaskManagerErrorData.AppendToErrorInfo(" Exception = " + ex.ToString());
			ULS.SendTraceTag(36778397u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "SPO SiteId = {0} - SPO TenantId {1} : Exception {2}", new object[3]
			{
				siteId.ToString(),
				tenantId,
				ex
			});
			throw;
		}
	}
}
