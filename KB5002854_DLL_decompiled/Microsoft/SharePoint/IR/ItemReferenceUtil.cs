using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR;

internal static class ItemReferenceUtil
{
	internal const int ListItemsThreshold = 4999;

	internal static readonly Guid ItemReferenceFeatureId = new Guid("ad21dd2e-23f3-47ea-becd-713b21bcc8dd");

	internal static readonly Guid WriteToTrackedItemStorageProviderKillSwitch = new Guid("{47354765-FB12-41C2-9791-2656FB4E9AA2}");

	internal static readonly Guid MoveGetTenantNameToUtilClassKillSwitch = new Guid("{BA36CDC5-8B05-4995-8AE0-7F89790F058A}");

	internal static readonly Guid ClickThroughIdKillSwitch = new Guid("{3A33F829-93EB-479A-AFC0-A3FD78EFD5A8}");

	internal static readonly Guid ContentMigrationDateTimeKillSwitch = new Guid("{A70FE299-1CF1-42F5-8CD4-EDFA4DA14A88}");

	internal static readonly Guid ImproveSyncJobPerfKillSwitch = new Guid("{8B7C5F2F-B8C1-4DF5-987D-9E0A3E4CAC12}");

	internal static readonly Guid CILItemReferenceStorageKillSwitch = new Guid("{D7A5D314-04BE-4411-A37B-4BD9A1B49A60}");

	internal static readonly Guid CILItemReferenceEntryPointsKillSwitch = new Guid("{E2CD114A-2F37-455F-BA17-51C8A9A68DA1}");

	internal static string GetStorageSiteUrl()
	{
		string result = null;
		try
		{
			result = MySiteUtility.GetMySiteUrl();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24663953u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ItemReferenceUtil: Cannot retrieve tracked item storage site URL. Exception: {0}", ex);
		}
		return result;
	}

	internal static string GetMySiteUrl()
	{
		string result = null;
		ULS.SendTraceTag(19527683u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Retrieving My Site URL");
		try
		{
			result = MySiteUtility.GetMySiteUrl();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19527684u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ItemReferenceUtil: Cannot retrieve My Site URL. Exception: {0}", ex);
		}
		return result;
	}

	internal static void ValidateODBWeb(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.WebTemplateId != 21)
		{
			ArgumentException ex = new ArgumentException("Not an ODB site");
			ULS.SendTraceTag(19527685u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPIRStorageBase.SPIRStorageBase -The list was not created for the web. Exception: {0}", ex);
			throw ex;
		}
	}

	internal static void AddIndicesToList(SPList list, Dictionary<Guid, bool> indicesDict)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (indicesDict == null)
		{
			throw new ArgumentNullException("indicesDict");
		}
		SPFieldIndexCollection fieldIndexes = list.FieldIndexes;
		foreach (KeyValuePair<Guid, bool> item in indicesDict)
		{
			SPField sPField = list.Fields[item.Key];
			if (sPField != null)
			{
				fieldIndexes.Add(sPField);
				sPField.EnforceUniqueValues = item.Value;
				sPField.Update(pushChangesToLists: true);
				continue;
			}
			ULS.SendTraceTag(19527686u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPIRStorageBase.AddIndicesToList() - field [Guid = {0}] doesn't exist in list [{1}].", item.Key, list.ID);
			throw new ArgumentNullException(item.Key.ToString());
		}
	}

	internal static SPListItemCollection DoSPQueryWithSkipNew(SPList list, SPQuery spQuery, int skip, int limit)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (spQuery == null)
		{
			throw new ArgumentNullException("spQuery");
		}
		if (skip < 0)
		{
			throw new ArgumentOutOfRangeException("skip is " + skip + ", which should be greater or equal to 0.");
		}
		if (limit < 1)
		{
			throw new ArgumentOutOfRangeException("limit is " + limit + ", which should be greater or equal to 1.");
		}
		string text = null;
		if (skip > 0)
		{
			SPQuery sPQuery = new SPQuery();
			sPQuery.Query = spQuery.Query;
			sPQuery.ViewFields = "<FieldRef Name=\"ID\"/>";
			while (skip > 0)
			{
				int num = (int)(sPQuery.RowLimit = (uint)Math.Min(skip, 4999));
				if (!string.IsNullOrEmpty(text))
				{
					SPListItemCollectionPosition listItemCollectionPosition = new SPListItemCollectionPosition(text);
					sPQuery.ListItemCollectionPosition = listItemCollectionPosition;
				}
				SPListItemCollection items = list.GetItems(sPQuery);
				if (items.ListItemCollectionPosition == null || items.Count < num)
				{
					return null;
				}
				text = items.ListItemCollectionPosition.PagingInfo;
				skip -= num;
				ULS.SendTraceTag(35399320u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Skiped {0} rows", num);
			}
		}
		return DoSPQueryWithPagingInfo(list, spQuery, text, limit);
	}

	internal static SPListItemCollection DoSPQueryWithSkip(SPList list, SPQuery spQuery, int skip, int limit)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (spQuery == null)
		{
			throw new ArgumentNullException("spQuery");
		}
		if (skip < 0)
		{
			throw new ArgumentOutOfRangeException("skip, that should be greater or equal to 0.");
		}
		if (skip > 5000)
		{
			throw new ArgumentOutOfRangeException("skip, that should be less or equal to 5000.");
		}
		if (limit < 1)
		{
			throw new ArgumentOutOfRangeException("limit");
		}
		string pagingInfo = null;
		if (skip > 0)
		{
			SPQuery sPQuery = new SPQuery();
			sPQuery.Query = spQuery.Query;
			sPQuery.RowLimit = (uint)skip;
			SPListItemCollection items = list.GetItems(sPQuery);
			if (items.ListItemCollectionPosition == null)
			{
				return null;
			}
			pagingInfo = items.ListItemCollectionPosition.PagingInfo;
		}
		return DoSPQueryWithPagingInfo(list, spQuery, pagingInfo, limit);
	}

	internal static SPListItemCollection DoSPQueryWithPagingInfo(SPList list, SPQuery spQuery, string pagingInfo, int limit)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (spQuery == null)
		{
			throw new ArgumentNullException("spQuery");
		}
		if (limit > 5000)
		{
			throw new ArgumentOutOfRangeException("skip, that should be less or equal to 5000.");
		}
		if (limit < 1)
		{
			throw new ArgumentOutOfRangeException("limit, that should be greater or equal to 1.");
		}
		if (!string.IsNullOrEmpty(pagingInfo))
		{
			SPListItemCollectionPosition listItemCollectionPosition = new SPListItemCollectionPosition(pagingInfo);
			spQuery.ListItemCollectionPosition = listItemCollectionPosition;
		}
		spQuery.RowLimit = (uint)limit;
		return list.GetItems(spQuery);
	}

	internal static string GetMemberName<U>(Expression<Func<U>> memberExpression)
	{
		MemberExpression memberExpression2 = (MemberExpression)memberExpression.Body;
		return memberExpression2.Member.Name;
	}

	internal static void EnsureItemReferenceFeature(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (GetItemReferenceFeature(web) != null)
		{
			return;
		}
		bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
		try
		{
			ULS.SendTraceTag(23078153u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Activating feature '{0}' on web '{1}'", ItemReferenceFeatureId, web.ID);
			web.AllowUnsafeUpdates = true;
			web.Features.Add(ItemReferenceFeatureId, force: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23349058u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Feature, ItemReference, is already activated. Exception {0}", ex);
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	internal static Version GetItemReferenceFeatureVersion(SPWeb web, bool throwOnError)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		Version result = null;
		SPFeature sPFeature = null;
		if ((sPFeature = GetItemReferenceFeature(web)) != null)
		{
			result = sPFeature.Version;
		}
		else if (throwOnError)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Feature ItemReference is not enabled on web [SiteId = {0}, WebId = {1}, Url = {2}].", new object[3]
			{
				web.Site.ID,
				web.ID,
				web.Url
			});
			ULS.SendTraceTag(22857163u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, text);
			throw new SPException(text);
		}
		return result;
	}

	private static SPFeature GetItemReferenceFeature(SPWeb web)
	{
		return web.Features.GetFeature(ItemReferenceFeatureId);
	}

	internal static bool IsItemReferenceStorageEnabledForODB(SPSite odbSite)
	{
		if (odbSite == null)
		{
			throw new ArgumentNullException("odbSite");
		}
		if (odbSite.RootWebTemplateId != SPWebTemplate.WebTemplate.MySitePersonalWebTemplate)
		{
			throw new ArgumentException("Not an ODB site");
		}
		return true;
	}

	internal static bool IsFlightEnabledForUser(string loginName, Guid contextTenantId, ExpFeatureId featureId)
	{
		if (string.IsNullOrEmpty(loginName))
		{
			throw new ArgumentNullException("loginName");
		}
		using (new SPMonitoredScope("IsFlightEnabledForUser.IsExpFeatureEnabledForUser"))
		{
			KeyValuePair<string, string> keyValuePair = new KeyValuePair<string, string>("user", loginName);
			KeyValuePair<string, string> keyValuePair2 = new KeyValuePair<string, string>("tenant", contextTenantId.ToString());
			VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(keyValuePair, keyValuePair2);
			bool flag = newSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0])?.Enabled ?? false;
			ULS.SendTraceTag(36545883u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Feature '{0}' {1} enabled for user '{2}'.", featureId.ToString(), flag ? "is" : "is not", loginName);
			return flag;
		}
	}

	internal static SPTimeZone GetContextTimeZone(SPWeb contextWeb)
	{
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && SPContext.Current.RegionalSettings != null)
		{
			return SPContext.Current.RegionalSettings.TimeZone;
		}
		if (contextWeb != null)
		{
			return contextWeb.RegionalSettings.TimeZone;
		}
		ULS.SendTraceTag(23909638u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot get context time zone.");
		return null;
	}

	internal static IncomingRequestQosEvent GetSharedWithMeQosEvent(SPServiceContext serviceContext, SPOperationId operationId, NullableEnum callerProperty, bool trackDuration)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)operationId), NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint), NullableEnum.op_Implicit((Enum)SPComponentId.Sharing), NullableEnum.op_Implicit((Enum)SPFeatureId.Sharing_SharedWithMe), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), callerProperty, trackDuration, (string)null, default(Guid), default(Guid));
		SetSubscriptionAndCorrelationId(val, serviceContext);
		return val;
	}

	internal static IncomingRequestQosEvent GetItemReferenceQosEvent(SPServiceContext serviceContext, SPFeatureId featureId, SPOperationId operationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		NullableEnum val = NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint);
		NullableEnum val2 = NullableEnum.op_Implicit((Enum)SPComponentId.ItemReference);
		NullableEnum val3 = NullableEnum.op_Implicit((Enum)featureId);
		NullableEnum val4 = NullableEnum.op_Implicit((Enum)operationId);
		NullableEnum val5 = NullableEnum.op_Implicit((Enum)null);
		string text = null;
		IncomingRequestQosEvent val6 = new IncomingRequestQosEvent(val4, val, val2, val3, val5, NullableEnum.op_Implicit((Enum)null), true, text, default(Guid), default(Guid));
		SetSubscriptionAndCorrelationId(val6, serviceContext);
		return val6;
	}

	private static void SetSubscriptionAndCorrelationId(IncomingRequestQosEvent qosEvent, SPServiceContext serviceContext)
	{
		Guid siteSubscriptionId = Guid.Empty;
		_ = Guid.Empty;
		if (serviceContext != null && serviceContext.SiteSubscriptionId != null)
		{
			siteSubscriptionId = serviceContext.SiteSubscriptionId;
		}
		((QosEventBase)qosEvent).SiteSubscriptionId = siteSubscriptionId;
		((QosEventBase)qosEvent).CorrelationId = ULS.CorrelationGetVisibleID();
	}

	internal static string GetTenantDisplayName(SPSite contextSite)
	{
		using (new SPMonitoredScope("ItemReferenceUtil.GetTenantDisplayName", TraceSeverity.Medium))
		{
			try
			{
				if (contextSite.SiteSubscription != null)
				{
					using SPTenantStore sPTenantStore = SPTenantStore.LoadFromSiteSubscriptionId(contextSite.SiteSubscription.Id, useTenantStoreCache: true);
					if (sPTenantStore != null)
					{
						return sPTenantStore.GetProperty("DisplayName");
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25473682u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot get the display name for the current tenant. Error: {0}", ex);
			}
			return string.Empty;
		}
	}
}
