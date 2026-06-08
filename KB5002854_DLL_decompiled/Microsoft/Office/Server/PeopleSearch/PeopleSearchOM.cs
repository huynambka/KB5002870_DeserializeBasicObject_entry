using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.PortalCrawl;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.PeopleSearch;

public class PeopleSearchOM : IPortalCrawl2
{
	private enum EnumPropValueType
	{
		Bucket,
		Item
	}

	private static class SPSSiteCrawlFactory
	{
		internal static ISPSSiteCrawl GetCrawl(string strFolder, string strCatalog, string strScope, SPServiceContext context)
		{
			strFolder = ((strFolder == null) ? string.Empty : strFolder.Trim());
			if (strFolder.Equals("people", StringComparison.OrdinalIgnoreCase))
			{
				return new UserProfileCrawlManager(context);
			}
			ULS.SendTraceTag(21100188u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "SPSSiteCrawlFactory.GetCrawl({0}, {1}, {2}): Invalid folder name '{3}' supplied.", strFolder, strCatalog, strScope, strFolder);
			throw new ArgumentOutOfRangeException();
		}
	}

	public uint GetMySiteHostFromTenant(string strSiteUrl, string strPartitionId, ref CPortalItem sItem)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PeopleSearchOM.GetMySiteHostFromTenant");
		try
		{
			if (!Guid.TryParse(strPartitionId, out var tenantPartitionId))
			{
				throw new ArgumentException("partitionId");
			}
			SPSite val2 = new SPSite(strSiteUrl);
			try
			{
				if (val2 != null)
				{
					SPServiceContext serviceContext = SPServiceContext.GetContext(val2);
					UserProfileApplicationProxy userProfileApplicationProxy = UserProfileApplicationProxy.GetProxy(serviceContext);
					userProfileApplicationProxy.DemandAdministrationAccess(UserProfileApplicationAdminRights.CrawlPeopleData);
					string tenantMySiteHostUrl = null;
					SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
					{
						if (tenantPartitionId == Guid.Empty || tenantPartitionId == SPServiceApplicationUtilities.DefaultPartitionId)
						{
							ULS.ShipAssertTag(21100180u, ULSCat.msoulscat_SEARCH_Common, SPPartitionOptions.UnPartitioned == SPServiceApplicationProxyUtilities.GetPartitionOptions((SPServiceApplicationProxy)(object)userProfileApplicationProxy));
							UserProfileManager userProfileManager = new UserProfileManager(serviceContext);
							if (userProfileManager == null)
							{
								ULS.SendTraceTag(21100181u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "PeopleSearchOM.GetMySiteHost. Null UserProfileManager for untenantized webapp. PartitionId: {0}", tenantPartitionId);
							}
							else if (string.IsNullOrEmpty(userProfileManager.MySiteHostUrl))
							{
								ULS.SendTraceTag(21100182u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "PeopleSearchOM.GetMySiteHost. Null UserProfileManager.MySiteHostUrl for untenantized webapp. PartitionId {0}", tenantPartitionId);
							}
							else
							{
								tenantMySiteHostUrl = userProfileManager.MySiteHostUrl.ToString();
								ULS.SendTraceTag(21100183u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "PeopleSearchOM.GetMySiteHost. Untenantized MySiteHost url: '{0}'.", tenantMySiteHostUrl);
							}
						}
						else
						{
							ULS.ShipAssertTag(21100184u, ULSCat.msoulscat_SEARCH_Common, SPPartitionOptions.UnPartitioned != SPServiceApplicationProxyUtilities.GetPartitionOptions((SPServiceApplicationProxy)(object)userProfileApplicationProxy));
							PartitionProperties partitionProperties = userProfileApplicationProxy.GetPartitionProperties(tenantPartitionId);
							if (partitionProperties != null)
							{
								tenantMySiteHostUrl = partitionProperties.CanonicalMySitePortalUrl;
								if (!string.IsNullOrEmpty(tenantMySiteHostUrl))
								{
									ULS.SendTraceTag(21100185u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "PeopleSearchOM.GetMySiteHost. PartitionId {0}, Found MySiteHost url: '{1}'.", strPartitionId, tenantMySiteHostUrl);
								}
								else
								{
									ULS.SendTraceTag(21100186u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "PeopleSearchOM.GetMySiteHost. PartitionId {0} Found empty MySiteHost url", strPartitionId);
									tenantMySiteHostUrl = string.Empty;
								}
							}
							else
							{
								ULS.SendTraceTag(21100187u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "PeopleSearchOM.GetMySiteHost. No entry for PartitionId {0}.", strPartitionId);
								tenantMySiteHostUrl = null;
							}
						}
					});
					sItem.ID = tenantMySiteHostUrl;
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return 0u;
	}

	public uint GetSite(string strSiteUrl, ref CPortalSite sSite)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPSite val = new SPSite(strSiteUrl);
		try
		{
			SPWeb val2 = val.OpenWeb();
			sSite.strSiteId = val2.Site.ID.ToString();
			sSite.iLocale = val2.Locale.LCID;
			sSite.strSiteName = val2.Title;
			SPServiceContext context = SPServiceContext.GetContext(val);
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(context);
			proxy.DemandAdministrationAccess(UserProfileApplicationAdminRights.CrawlPeopleData);
			sSite.strApplicationId = proxy.AppID.ToString();
			sSite.strPartitionId = UserProfileApplicationProxy.GetRawPartitionID(context).ToString();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return 0u;
	}

	public uint EnumerateFolder(string strSiteUrl, string strFolder, string strCatalog, string strScope, out CPortalItem[] vItems)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		vItems = null;
		SPSite val = new SPSite(strSiteUrl);
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(val);
			List<CPortalItem> list = new List<CPortalItem>();
			ISPSSiteCrawl crawl = SPSSiteCrawlFactory.GetCrawl(strFolder.ToLowerInvariant(), strCatalog, strScope, context);
			ArrayList arrayList = crawl.SPSEnumerateBuckets();
			if (arrayList != null && arrayList.Count > 0)
			{
				for (int i = 0; i < arrayList.Count; i = checked(i + 1))
				{
					SPSBucket sPSBucket = (SPSBucket)arrayList[i];
					list.Add(new CPortalItem
					{
						ID = sPSBucket.BucketID.ToString(),
						LastModified = sPSBucket.LastModified
					});
				}
			}
			vItems = list.ToArray();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return 0u;
	}

	public uint EnumerateBucket(string strSiteUrl, string strFolder, string strBucketId, string strCatalog, string strScope, out CPortalItem[] vItems)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		vItems = null;
		SPSite val = new SPSite(strSiteUrl);
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(val);
			ISPSSiteCrawl crawl = SPSSiteCrawlFactory.GetCrawl(strFolder.ToLowerInvariant(), strCatalog, strScope, context);
			ArrayList arrayList = crawl.SPSEnumerateItems(strBucketId);
			if (arrayList != null && arrayList.Count > 0)
			{
				vItems = new CPortalItem[arrayList.Count];
				for (int i = 0; i < arrayList.Count; i = checked(i + 1))
				{
					SPSItem sPSItem = (SPSItem)arrayList[i];
					vItems[i].ID = sPSItem.ItemID;
					vItems[i].LastModified = sPSItem.LastModified;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return 0u;
	}

	public uint GetBucket(string strSiteUrl, string strFolder, string strBucketId, out CPortalPropValue[] vPropValues)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		vPropValues = null;
		SPSite val = new SPSite(strSiteUrl);
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(val);
			ISPSSiteCrawl crawl = SPSSiteCrawlFactory.GetCrawl(strFolder.ToLowerInvariant(), "", "", context);
			ArrayList propValueList = crawl.SPSGetBucket(strBucketId);
			vPropValues = ArrayListToPropValues(propValueList, EnumPropValueType.Bucket);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return 0u;
	}

	public uint GetItem(string strSiteUrl, string strFolder, string strItemId, out CPortalPropValue[] vPropValues)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		vPropValues = null;
		SPSite val = new SPSite(strSiteUrl);
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(val);
			ISPSSiteCrawl crawl = SPSSiteCrawlFactory.GetCrawl(strFolder.ToLowerInvariant(), "", "", context);
			ArrayList propValueList = crawl.SPSGetItem(strItemId);
			vPropValues = ArrayListToPropValues(propValueList, EnumPropValueType.Item);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return 0u;
	}

	private static CPortalPropValue[] ArrayListToPropValues(ArrayList PropValueList, EnumPropValueType type)
	{
		CPortalPropValue[] array = null;
		int num = 0;
		int num2 = 0;
		checked
		{
			if (PropValueList != null && PropValueList.Count > 0)
			{
				for (int i = 0; i < PropValueList.Count; i++)
				{
					SPSPropValue sPSPropValue = (SPSPropValue)PropValueList[i];
					num = ((sPSPropValue.GetPropertyType() == SPSPropertyType.TypeMultiValue) ? (num + sPSPropValue.GetPropertyMultiValue().Count) : (num + 1));
				}
			}
			if (num > 0)
			{
				array = new CPortalPropValue[num];
				for (int j = 0; j < PropValueList.Count; j++)
				{
					SPSPropValue sPSPropValue2 = (SPSPropValue)PropValueList[j];
					array[num2].URI = sPSPropValue2.GetPropertyURI();
					array[num2].UseLCID = sPSPropValue2.GetPropertyUseLCID();
					array[num2].LCID = sPSPropValue2.GetPropertyLCID();
					try
					{
						switch (sPSPropValue2.GetPropertyType())
						{
						case SPSPropertyType.TypeString:
							array[num2].Type = "string";
							array[num2].Count = 1;
							array[num2].Value = (string)sPSPropValue2.GetPropertySingleValue();
							num2++;
							break;
						case SPSPropertyType.TypeDateTime:
							array[num2].Type = "datetime";
							array[num2].Count = 1;
							array[num2].Value = ((DateTime)sPSPropValue2.GetPropertySingleValue()).ToString("u", CultureInfo.CurrentCulture);
							num2++;
							break;
						case SPSPropertyType.TypeInt32:
							array[num2].Type = "int32";
							array[num2].Count = 1;
							array[num2].Value = ((int)sPSPropValue2.GetPropertySingleValue()).ToString(CultureInfo.CurrentCulture);
							num2++;
							break;
						case SPSPropertyType.TypeInt64:
							array[num2].Type = "int64";
							array[num2].Count = 1;
							array[num2].Value = ((long)sPSPropValue2.GetPropertySingleValue()).ToString(CultureInfo.CurrentCulture);
							num2++;
							break;
						case SPSPropertyType.TypeFloat:
							array[num2].Type = "float";
							array[num2].Count = 1;
							array[num2].Value = ((float)sPSPropValue2.GetPropertySingleValue()).ToString(CultureInfo.CurrentCulture);
							num2++;
							break;
						case SPSPropertyType.TypeBoolean:
							array[num2].Type = "boolean";
							array[num2].Count = 1;
							array[num2].Value = (((bool)sPSPropValue2.GetPropertySingleValue()) ? "1" : "0");
							num2++;
							break;
						case SPSPropertyType.TypeMultiValue:
						{
							ArrayList propertyMultiValue = sPSPropValue2.GetPropertyMultiValue();
							int num3 = num2;
							array[num2].Type = "multistring";
							for (int k = 0; k < propertyMultiValue.Count; k++)
							{
								try
								{
									array[num2].Value = (string)propertyMultiValue[k];
									num2++;
								}
								catch (InvalidCastException)
								{
								}
							}
							array[num3].Count = num2 - num3;
							break;
						}
						}
					}
					catch (InvalidCastException)
					{
					}
				}
				if (array.Length != num2)
				{
					Array.Resize(ref array, num2);
				}
			}
			return array;
		}
	}
}
