using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.OData.Query;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Helpers;

internal abstract class ItemToItemBase
{
	private Guid? m_groupId;

	private ISPWeb m_ISPWeb;

	private Guid? m_itemId;

	private Guid? m_listId;

	private Guid? m_siteId;

	private Guid? m_tenantId;

	private Guid? m_webId;

	protected static readonly string Scope = "User.Read User.ReadWrite.All Directory.Read.Local Directory.Read.Global FileActivityStats.Read.Shared People.Read.All Files.Read.All Files.Read.Shared";

	private Lazy<ICredentials> m_credentialForSession = new Lazy<ICredentials>(() => AnalyticsHelper.GetExchangeCredentials(Scope), isThreadSafe: true);

	private static readonly string ItemFacetEmptyAnnotation = "oneDrive.emptyResponseReason";

	internal ResourceHandle ResourceHandle { get; private set; }

	internal ODataQueryOptions<Item> QueryOptions { get; private set; }

	protected virtual TimeSpan DefaultTimeOut => TimeSpan.FromSeconds(10.0);

	protected virtual TimeSpan DefaultTimeOutForFetchGroupMembershipToken => DefaultTimeOut;

	protected virtual TimeSpan DefaultTimeOutForFetchRelevantPeople => DefaultTimeOut;

	protected virtual TimeSpan DefaultTimeOutForFetchItemsForRelevantPeople => DefaultTimeOut;

	protected virtual TimeSpan DefaultTimeOutForRankFetchedItems => DefaultTimeOut;

	internal virtual Guid SiteId
	{
		get
		{
			if (m_siteId.HasValue)
			{
				return m_siteId.Value;
			}
			if (ResourceHandle != null && ResourceHandle.DriveKey != null && ResourceHandle.DriveKey.SiteKey != null)
			{
				m_siteId = ResourceHandle.DriveKey.SiteKey.SiteId;
				return m_siteId.Value;
			}
			return Guid.Empty;
		}
	}

	internal virtual Guid TenantId
	{
		get
		{
			if (m_tenantId.HasValue)
			{
				return m_tenantId.Value;
			}
			m_tenantId = AnalyticsHelper.GetTenantIdFromSiteSubscriptionId();
			return m_tenantId.Value;
		}
	}

	internal virtual Guid WebId
	{
		get
		{
			if (m_webId.HasValue)
			{
				return m_webId.Value;
			}
			m_webId = ResourceHandle.DriveKey.SiteKey.WebId;
			return m_webId.Value;
		}
	}

	internal virtual Guid ListId
	{
		get
		{
			if (m_listId.HasValue)
			{
				return m_listId.Value;
			}
			m_listId = ResourceHandle.DriveKey.ListKey.ListId;
			return m_listId.Value;
		}
	}

	internal virtual Guid ItemId
	{
		get
		{
			if (m_itemId.HasValue)
			{
				return m_itemId.Value;
			}
			if (ResourceHandle.ItemKey != null)
			{
				m_itemId = ResourceHandle.ItemKey.ItemId;
			}
			return m_itemId.Value;
		}
	}

	internal virtual Guid GroupId
	{
		get
		{
			if (m_groupId.HasValue)
			{
				return m_groupId.Value;
			}
			m_groupId = ResourceHandle.GetSite().GroupId;
			return m_groupId.Value;
		}
	}

	internal virtual ISPWeb ISPWeb
	{
		get
		{
			if (m_ISPWeb != null)
			{
				return m_ISPWeb;
			}
			m_ISPWeb = ResourceHandle.GetWeb();
			return m_ISPWeb;
		}
	}

	internal string GroupMembershipToken { get; set; }

	internal virtual ICredentials CredentialForSession => m_credentialForSession.Value;

	internal abstract IList<RequestQueryTemplate> FanOutQueryTemplateList { get; }

	internal virtual IList<ItemToItemPerson> ItemToItemPersonList { get; set; }

	internal virtual ItemsFacet ItemsFacet { get; set; }

	internal ItemToItemBase(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)resourceHandle, "resourceHandle");
		ObjectExtensions.ThrowIfArgumentNull((object)queryOptions, "queryOptions");
		ResourceHandle = resourceHandle;
		QueryOptions = queryOptions;
	}

	protected ItemToItemBase()
	{
	}

	internal IncomingRequestQosEvent CreateQosEvent(SPOperationId operationId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		IncomingRequestQosEvent result = null;
		try
		{
			result = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)operationId), NullableEnum.op_Implicit((Enum)(object)(SPScenarioId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)4), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, (string)null, SiteId, ULS.CorrelationGetVisibleID());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36573328u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "CreateQosEvent : Exception = {0}", new object[1] { ex });
		}
		return result;
	}

	internal async Task<ItemsFacet> GetRecommendedItemsAsync()
	{
		if (Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.ItemToItemKillSwitch, "3/20/2018", "Analytics item to item feature"))
		{
			throw FluentExtensions.ExposeMessageToPublic<ApiNotFoundVroomException>(new ApiNotFoundVroomException((ErrorType)0, "ApiNotFound")).ID<ApiNotFoundVroomException>(TaggingUtilities.ReserveTag(36964443u));
		}
		IncomingRequestQosEvent monitor = CreateQosEvent((SPOperationId)40);
		bool currentFaultGenevaLogged = false;
		try
		{
			if (!AnalyticsHelper.IsTenantTypeSupported(((ODataQueryOptions)QueryOptions).Request.RequestUri.Host))
			{
				ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)1, "TenantTypeNotSupported");
				currentFaultGenevaLogged = true;
				throw FluentExtensions.ExposeMessageToPublic<NotSupportedVroomException>(new NotSupportedVroomException((ErrorType)0, "TenantTypeNotSupported")).ID<NotSupportedVroomException>(TaggingUtilities.ReserveTag(36964444u));
			}
			TaskManager taskManager = new TaskManager((SPOperationId)49, SiteId, TenantId);
			ItemsFacet = new ItemsFacet();
			bool reThrowOperationException = true;
			Task<TaskManagerOperationStatus> groupMemberShipTask = taskManager.PerformTaskWithTimeOut(FetchGroupMembershipToken, DefaultTimeOutForFetchGroupMembershipToken, reThrowOperationException, (SPOperationId)30);
			Task<TaskManagerOperationStatus> relevantPeopleTask = taskManager.PerformTaskWithTimeOut(FetchRelevantPeople, DefaultTimeOutForFetchRelevantPeople, reThrowOperationException, (SPOperationId)31);
			try
			{
				Task<TaskManagerOperationStatus[]> combinedTask = Task.WhenAll<TaskManagerOperationStatus>(groupMemberShipTask, relevantPeopleTask);
				await combinedTask;
			}
			catch (Exception)
			{
				string taskErrorStatus = TaskManager.GetTaskErrorStatus("FetchGroupMembershipToken", groupMemberShipTask);
				string taskErrorStatus2 = TaskManager.GetTaskErrorStatus("FetchRelevantPeople", relevantPeopleTask);
				string text = string.Format(CultureInfo.InvariantCulture, "CombinedTask_{0}{1}", new object[2] { taskErrorStatus, taskErrorStatus2 });
				ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, text);
				currentFaultGenevaLogged = true;
				throw FluentExtensions.ExposeMessageToPublic<GeneralVroomException>(new GeneralVroomException((ErrorType)1, text)).ID<GeneralVroomException>(TaggingUtilities.ReserveTag(36964445u));
			}
			if (groupMemberShipTask.Result != TaskManagerOperationStatus.Succeeded)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "FetchGroupMembershipToken_{0}", new object[1] { groupMemberShipTask.Result });
				ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, text2);
				currentFaultGenevaLogged = true;
				throw FluentExtensions.ExposeMessageToPublic<GeneralVroomException>(new GeneralVroomException((ErrorType)1, text2)).ID<GeneralVroomException>(TaggingUtilities.ReserveTag(36964446u));
			}
			if (relevantPeopleTask.Result != TaskManagerOperationStatus.Succeeded)
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "FetchRelevantPeople_{0}", new object[1] { relevantPeopleTask.Result });
				ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, text3);
				currentFaultGenevaLogged = true;
				throw FluentExtensions.ExposeMessageToPublic<GeneralVroomException>(new GeneralVroomException((ErrorType)1, text3)).ID<GeneralVroomException>(TaggingUtilities.ReserveTag(36964447u));
			}
			if (ItemToItemPersonList != null && ItemToItemPersonList.Count == 0)
			{
				ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)0, "NoRelevantPeopleFound");
				IAnnotatableExtensions.AddInstanceAnnotation((IAnnotatable)(object)ItemsFacet, ItemFacetEmptyAnnotation, (object)"noRelevantPeopleFound", true);
				return ItemsFacet;
			}
			TaskManagerOperationStatus operationStatus = await taskManager.PerformTaskWithTimeOut(FetchItemsForRelevantPeople, DefaultTimeOutForFetchItemsForRelevantPeople, reThrowOperationException: false, (SPOperationId)32);
			if (operationStatus != TaskManagerOperationStatus.Succeeded)
			{
				ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, "FetchItemsForRelevantPeople_" + operationStatus);
				currentFaultGenevaLogged = true;
			}
			operationStatus = taskManager.PerformOperation(RankFetchedItems, reThrowOperationException, (SPOperationId)33);
			if (operationStatus != TaskManagerOperationStatus.Succeeded)
			{
				string text4 = string.Format(CultureInfo.InvariantCulture, "RankFetchedItems_{0}", new object[1] { operationStatus });
				ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, text4);
				currentFaultGenevaLogged = true;
				throw FluentExtensions.ExposeMessageToPublic<GeneralVroomException>(new GeneralVroomException((ErrorType)1, text4)).ID<GeneralVroomException>(TaggingUtilities.ReserveTag(36964448u));
			}
			ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)0, "Success");
			return ItemsFacet;
		}
		catch (Exception ex2)
		{
			if (!currentFaultGenevaLogged)
			{
				ItemToItemHelper.LogQosEvent(monitor, (QosErrorType)2, "InternalException_" + ex2.GetType(), ex2.ToString());
				Exception ex3 = ItemToItemHelper.TranslateExceptionToVroomException(ex2, (ErrorType)1);
				throw ex3;
			}
			throw;
		}
	}

	protected abstract Task<bool> FetchGroupMembershipToken(TaskManagerErrorData errorData, CancellationToken cancellationToken);

	protected abstract Task<bool> FetchRelevantPeople(TaskManagerErrorData errorData, CancellationToken cancellationToken);

	protected abstract Task<bool> FetchItemsForRelevantPeople(TaskManagerErrorData errorData, CancellationToken cancellationToken);

	protected abstract bool RankFetchedItems(TaskManagerErrorData errorData);

	private bool GetTestOverrideFromRequestHeaders(string headerKey, out Guid guidOverride)
	{
		HttpContext current = HttpContext.Current;
		guidOverride = Guid.Empty;
		if (current != null)
		{
			string input = current.Request.Headers[headerKey];
			if (Guid.TryParse(input, out guidOverride))
			{
				return true;
			}
		}
		return false;
	}
}
