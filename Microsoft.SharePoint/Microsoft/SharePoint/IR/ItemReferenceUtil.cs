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

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BE4 RID: 7140
	internal static class ItemReferenceUtil
	{
		// Token: 0x06011B8A RID: 72586 RVA: 0x006D9E0C File Offset: 0x006D800C
		internal static string GetStorageSiteUrl()
		{
			string text = null;
			try
			{
				text = MySiteUtility.GetMySiteUrl();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24663953U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ItemReferenceUtil: Cannot retrieve tracked item storage site URL. Exception: {0}", new object[] { ex });
			}
			return text;
		}

		// Token: 0x06011B8B RID: 72587 RVA: 0x006D9E5C File Offset: 0x006D805C
		internal static string GetMySiteUrl()
		{
			string text = null;
			ULS.SendTraceTag(19527683U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Retrieving My Site URL");
			try
			{
				text = MySiteUtility.GetMySiteUrl();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19527684U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ItemReferenceUtil: Cannot retrieve My Site URL. Exception: {0}", new object[] { ex });
			}
			return text;
		}

		// Token: 0x06011B8C RID: 72588 RVA: 0x006D9EC0 File Offset: 0x006D80C0
		internal static void ValidateODBWeb(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (web.WebTemplateId != 21)
			{
				ArgumentException ex = new ArgumentException("Not an ODB site");
				ULS.SendTraceTag(19527685U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPIRStorageBase.SPIRStorageBase -The list was not created for the web. Exception: {0}", new object[] { ex });
				throw ex;
			}
		}

		// Token: 0x06011B8D RID: 72589 RVA: 0x006D9F14 File Offset: 0x006D8114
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
			foreach (KeyValuePair<Guid, bool> keyValuePair in indicesDict)
			{
				SPField spfield = list.Fields[keyValuePair.Key];
				if (spfield == null)
				{
					ULS.SendTraceTag(19527686U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPIRStorageBase.AddIndicesToList() - field [Guid = {0}] doesn't exist in list [{1}].", new object[] { keyValuePair.Key, list.ID });
					throw new ArgumentNullException(keyValuePair.Key.ToString());
				}
				fieldIndexes.Add(spfield);
				spfield.EnforceUniqueValues = keyValuePair.Value;
				spfield.Update(true);
			}
		}

		// Token: 0x06011B8E RID: 72590 RVA: 0x006DA014 File Offset: 0x006D8214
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
				throw new ArgumentOutOfRangeException("skip is " + skip.ToString() + ", which should be greater or equal to 0.");
			}
			if (limit < 1)
			{
				throw new ArgumentOutOfRangeException("limit is " + limit.ToString() + ", which should be greater or equal to 1.");
			}
			string text = null;
			if (skip > 0)
			{
				SPQuery spquery = new SPQuery();
				spquery.Query = spQuery.Query;
				spquery.ViewFields = "<FieldRef Name=\"ID\"/>";
				while (skip > 0)
				{
					int num = Math.Min(skip, 4999);
					spquery.RowLimit = (uint)num;
					if (!string.IsNullOrEmpty(text))
					{
						SPListItemCollectionPosition splistItemCollectionPosition = new SPListItemCollectionPosition(text);
						spquery.ListItemCollectionPosition = splistItemCollectionPosition;
					}
					SPListItemCollection items = list.GetItems(spquery);
					if (items.ListItemCollectionPosition == null || items.Count < num)
					{
						return null;
					}
					text = items.ListItemCollectionPosition.PagingInfo;
					skip -= num;
					ULS.SendTraceTag(35399320U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Skiped {0} rows", new object[] { num });
				}
			}
			return ItemReferenceUtil.DoSPQueryWithPagingInfo(list, spQuery, text, limit);
		}

		// Token: 0x06011B8F RID: 72591 RVA: 0x006DA13C File Offset: 0x006D833C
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
			string text = null;
			if (skip > 0)
			{
				SPListItemCollection items = list.GetItems(new SPQuery
				{
					Query = spQuery.Query,
					RowLimit = (uint)skip
				});
				if (items.ListItemCollectionPosition == null)
				{
					return null;
				}
				text = items.ListItemCollectionPosition.PagingInfo;
			}
			return ItemReferenceUtil.DoSPQueryWithPagingInfo(list, spQuery, text, limit);
		}

		// Token: 0x06011B90 RID: 72592 RVA: 0x006DA1DC File Offset: 0x006D83DC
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
				SPListItemCollectionPosition splistItemCollectionPosition = new SPListItemCollectionPosition(pagingInfo);
				spQuery.ListItemCollectionPosition = splistItemCollectionPosition;
			}
			spQuery.RowLimit = (uint)limit;
			return list.GetItems(spQuery);
		}

		// Token: 0x06011B91 RID: 72593 RVA: 0x006DA24C File Offset: 0x006D844C
		internal static string GetMemberName<U>(Expression<Func<U>> memberExpression)
		{
			MemberExpression memberExpression2 = (MemberExpression)memberExpression.Body;
			return memberExpression2.Member.Name;
		}

		// Token: 0x06011B92 RID: 72594 RVA: 0x006DA270 File Offset: 0x006D8470
		internal static void EnsureItemReferenceFeature(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (ItemReferenceUtil.GetItemReferenceFeature(web) == null)
			{
				bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
				try
				{
					ULS.SendTraceTag(23078153U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Activating feature '{0}' on web '{1}'", new object[]
					{
						ItemReferenceUtil.ItemReferenceFeatureId,
						web.ID
					});
					web.AllowUnsafeUpdates = true;
					web.Features.Add(ItemReferenceUtil.ItemReferenceFeatureId, true);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23349058U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Feature, ItemReference, is already activated. Exception {0}", new object[] { ex });
				}
				finally
				{
					web.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
		}

		// Token: 0x06011B93 RID: 72595 RVA: 0x006DA33C File Offset: 0x006D853C
		internal static Version GetItemReferenceFeatureVersion(SPWeb web, bool throwOnError)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			Version version = null;
			SPFeature itemReferenceFeature;
			if ((itemReferenceFeature = ItemReferenceUtil.GetItemReferenceFeature(web)) != null)
			{
				version = itemReferenceFeature.Version;
			}
			else if (throwOnError)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Feature ItemReference is not enabled on web [SiteId = {0}, WebId = {1}, Url = {2}].", new object[]
				{
					web.Site.ID,
					web.ID,
					web.Url
				});
				ULS.SendTraceTag(22857163U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, text);
				throw new SPException(text);
			}
			return version;
		}

		// Token: 0x06011B94 RID: 72596 RVA: 0x006DA3CD File Offset: 0x006D85CD
		private static SPFeature GetItemReferenceFeature(SPWeb web)
		{
			return web.Features.GetFeature(ItemReferenceUtil.ItemReferenceFeatureId);
		}

		// Token: 0x06011B95 RID: 72597 RVA: 0x006DA3DF File Offset: 0x006D85DF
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

		// Token: 0x06011B96 RID: 72598 RVA: 0x006DA408 File Offset: 0x006D8608
		internal static bool IsFlightEnabledForUser(string loginName, Guid contextTenantId, ExpFeatureId featureId)
		{
			if (string.IsNullOrEmpty(loginName))
			{
				throw new ArgumentNullException("loginName");
			}
			bool flag2;
			using (new SPMonitoredScope("IsFlightEnabledForUser.IsExpFeatureEnabledForUser"))
			{
				KeyValuePair<string, string> keyValuePair = new KeyValuePair<string, string>("user", loginName);
				KeyValuePair<string, string> keyValuePair2 = new KeyValuePair<string, string>("tenant", contextTenantId.ToString());
				VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[] { keyValuePair, keyValuePair2 });
				IExpFeatureToggle expFeature = newSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
				bool flag = expFeature != null && expFeature.Enabled;
				ULS.SendTraceTag(36545883U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Feature '{0}' {1} enabled for user '{2}'.", new object[]
				{
					featureId.ToString(),
					flag ? "is" : "is not",
					loginName
				});
				flag2 = flag;
			}
			return flag2;
		}

		// Token: 0x06011B97 RID: 72599 RVA: 0x006DA510 File Offset: 0x006D8710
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
			ULS.SendTraceTag(23909638U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot get context time zone.");
			return null;
		}

		// Token: 0x06011B98 RID: 72600 RVA: 0x006DA584 File Offset: 0x006D8784
		internal static IncomingRequestQosEvent GetSharedWithMeQosEvent(SPServiceContext serviceContext, SPOperationId operationId, NullableEnum callerProperty, bool trackDuration)
		{
			IncomingRequestQosEvent incomingRequestQosEvent = new IncomingRequestQosEvent(operationId, SPScenarioId.SharePoint, SPComponentId.Sharing, SPFeatureId.Sharing_SharedWithMe, SPPropertyId.SharePoint, callerProperty, trackDuration, null, default(Guid), default(Guid));
			ItemReferenceUtil.SetSubscriptionAndCorrelationId(incomingRequestQosEvent, serviceContext);
			return incomingRequestQosEvent;
		}

		// Token: 0x06011B99 RID: 72601 RVA: 0x006DA5F0 File Offset: 0x006D87F0
		internal static IncomingRequestQosEvent GetItemReferenceQosEvent(SPServiceContext serviceContext, SPFeatureId featureId, SPOperationId operationId)
		{
			NullableEnum nullableEnum = SPScenarioId.SharePoint;
			NullableEnum nullableEnum2 = SPComponentId.ItemReference;
			NullableEnum nullableEnum3 = featureId;
			NullableEnum nullableEnum4 = operationId;
			NullableEnum nullableEnum5 = nullableEnum;
			NullableEnum nullableEnum6 = nullableEnum2;
			NullableEnum nullableEnum7 = nullableEnum3;
			NullableEnum nullableEnum8 = null;
			string text = null;
			IncomingRequestQosEvent incomingRequestQosEvent = new IncomingRequestQosEvent(nullableEnum4, nullableEnum5, nullableEnum6, nullableEnum7, nullableEnum8, null, true, text, default(Guid), default(Guid));
			ItemReferenceUtil.SetSubscriptionAndCorrelationId(incomingRequestQosEvent, serviceContext);
			return incomingRequestQosEvent;
		}

		// Token: 0x06011B9A RID: 72602 RVA: 0x006DA664 File Offset: 0x006D8864
		private static void SetSubscriptionAndCorrelationId(IncomingRequestQosEvent qosEvent, SPServiceContext serviceContext)
		{
			Guid guid = Guid.Empty;
			Guid empty = Guid.Empty;
			if (serviceContext != null && serviceContext.SiteSubscriptionId != null)
			{
				guid = serviceContext.SiteSubscriptionId;
			}
			qosEvent.SiteSubscriptionId = guid;
			qosEvent.CorrelationId = ULS.CorrelationGetVisibleID();
		}

		// Token: 0x06011B9B RID: 72603 RVA: 0x006DA6B4 File Offset: 0x006D88B4
		internal static string GetTenantDisplayName(SPSite contextSite)
		{
			string empty;
			using (new SPMonitoredScope("ItemReferenceUtil.GetTenantDisplayName", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				try
				{
					if (contextSite.SiteSubscription != null)
					{
						using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(contextSite.SiteSubscription.Id, true))
						{
							if (sptenantStore != null)
							{
								return sptenantStore.GetProperty("DisplayName");
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25473682U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot get the display name for the current tenant. Error: {0}", new object[] { ex });
				}
				empty = string.Empty;
			}
			return empty;
		}

		// Token: 0x0400B9EE RID: 47598
		internal const int ListItemsThreshold = 4999;

		// Token: 0x0400B9EF RID: 47599
		internal static readonly Guid ItemReferenceFeatureId = new Guid("ad21dd2e-23f3-47ea-becd-713b21bcc8dd");

		// Token: 0x0400B9F0 RID: 47600
		internal static readonly Guid WriteToTrackedItemStorageProviderKillSwitch = new Guid("{47354765-FB12-41C2-9791-2656FB4E9AA2}");

		// Token: 0x0400B9F1 RID: 47601
		internal static readonly Guid MoveGetTenantNameToUtilClassKillSwitch = new Guid("{BA36CDC5-8B05-4995-8AE0-7F89790F058A}");

		// Token: 0x0400B9F2 RID: 47602
		internal static readonly Guid ClickThroughIdKillSwitch = new Guid("{3A33F829-93EB-479A-AFC0-A3FD78EFD5A8}");

		// Token: 0x0400B9F3 RID: 47603
		internal static readonly Guid ContentMigrationDateTimeKillSwitch = new Guid("{A70FE299-1CF1-42F5-8CD4-EDFA4DA14A88}");

		// Token: 0x0400B9F4 RID: 47604
		internal static readonly Guid ImproveSyncJobPerfKillSwitch = new Guid("{8B7C5F2F-B8C1-4DF5-987D-9E0A3E4CAC12}");

		// Token: 0x0400B9F5 RID: 47605
		internal static readonly Guid CILItemReferenceStorageKillSwitch = new Guid("{D7A5D314-04BE-4411-A37B-4BD9A1B49A60}");

		// Token: 0x0400B9F6 RID: 47606
		internal static readonly Guid CILItemReferenceEntryPointsKillSwitch = new Guid("{E2CD114A-2F37-455F-BA17-51C8A9A68DA1}");
	}
}
