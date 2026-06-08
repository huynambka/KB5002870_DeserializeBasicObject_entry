using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

internal sealed class SPUserSolutionAllowList : IDisposable
{
	private const string UserSolutionAllowListContainsSolutionQueryFormat = "\r\n<Where>\r\n    <Eq>\r\n        <FieldRef Name=\"SolutionHash\"/>\r\n        <Value Type=\"Text\">{0}</Value>\r\n    </Eq>\r\n</Where>";

	private const string UserSolutionAllowListContainsSolutionQueryViewFields = "<FieldRef Name=\"SolutionId\" /><FieldRef Name=\"SolutionHash\"/>";

	private SPList allowList;

	private SPUserSolutionAllowList(SPList allowList)
	{
		this.allowList = allowList;
	}

	public static SPUserSolutionAllowList GetUserSolutionAllowList(SPWebApplication webApplication)
	{
		SPUserSolutionAllowList result = null;
		SPList allowListInternal = GetAllowListInternal(webApplication, throwException: false);
		if (allowListInternal != null)
		{
			result = new SPUserSolutionAllowList(allowListInternal);
		}
		return result;
	}

	public bool ContainsSolutionWithSignature(SPUserSolution solution)
	{
		if (allowList == null)
		{
			ULS.SendTraceTag(19957717u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "The allow list is null.  This object may have been disposed.");
			return false;
		}
		string signature = solution.Signature;
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "\r\n<Where>\r\n    <Eq>\r\n        <FieldRef Name=\"SolutionHash\"/>\r\n        <Value Type=\"Text\">{0}</Value>\r\n    </Eq>\r\n</Where>", new object[1] { signature });
		sPQuery.ViewFields = "<FieldRef Name=\"SolutionId\" /><FieldRef Name=\"SolutionHash\"/>";
		sPQuery.RowLimit = 2u;
		SPListItemCollection items = allowList.GetItems(sPQuery);
		int count = items.Count;
		bool flag = count > 0;
		if (!flag)
		{
			ULS.SendTraceTag(19957718u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Could not find an item in the allow list matching signature {0}", signature);
		}
		else
		{
			if (count == 1)
			{
				ULS.SendTraceTag(19957719u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Found exactly one item in the allow list matching signature {0}", signature);
			}
			else
			{
				ULS.SendTraceTag(19957720u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Found more than one item in the allow list matching signature {0}", signature);
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
			{
				foreach (SPListItem item in items)
				{
					string text = item.GetValue("SolutionId", bThrowException: false) as string;
					string text2 = item.GetValue("SolutionHash", bThrowException: false) as string;
					ULS.SendTraceTag(19957721u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Allow list entry: Name {0}; Solution Id {1}; Solution Hash {2}", item.Name, text, text2);
				}
			}
		}
		return flag;
	}

	public void Dispose()
	{
		if (allowList != null)
		{
			allowList.ParentWeb.Site.Dispose();
			allowList = null;
		}
	}

	internal static SPList GetAllowListInternal(SPWebApplication webApplication, bool throwException)
	{
		SPList sPList = null;
		bool flag = true;
		flag &= SPUtility.GetPropertyValueFromPersistedObjectPropertyBag<Guid>(webApplication, "UserSolutionAllowListId", out var propertyValue);
		if (!(flag & SPUtility.GetPropertyValueFromPersistedObjectPropertyBag<Guid>(webApplication, "UserSolutionAllowListSiteId", out var propertyValue2)))
		{
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "UserSolutionAllowListCouldNotFindIds", propertyValue, propertyValue2);
			ULS.SendTraceTag(19957722u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, text);
			if (throwException)
			{
				throw new ArgumentException(text, "webApplication");
			}
		}
		else
		{
			ULS.SendTraceTag(19957723u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Monitorable, "User solution allow list ID's found. Allow list ID: {0}; Site ID: {1}", propertyValue, propertyValue2);
			SPSite sPSite = null;
			try
			{
				sPSite = new SPSite(propertyValue2);
			}
			catch (Exception ex)
			{
				string text2 = SPResource.GetString(CultureInfo.CurrentUICulture, "UserSolutionAllowListSiteNotFound", sPSite.ID);
				ULS.SendExceptionTag(19957724u, ULSCat.msoulscat_WSS_UserCode, ex, text2);
				if (throwException)
				{
					throw new ArgumentException(text2, "webApplication", ex);
				}
			}
			if (sPSite != null)
			{
				try
				{
					if (sPSite.WebApplication.Id != webApplication.Id)
					{
						string text3 = SPResource.GetString(CultureInfo.CurrentUICulture, "UserSolutionAllowListSiteNotInSameWebApplication", sPSite.ID, sPSite.WebApplication.Id, webApplication.Id);
						ULS.SendTraceTag(19957725u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, text3);
						if (throwException)
						{
							throw new ArgumentException(text3, "webApplication");
						}
					}
					else if (sPSite.SiteSubscription != null && sPSite.SiteSubscription.Id != SPSiteSubscriptionIdentifier.Default)
					{
						string text4 = SPResource.GetString(CultureInfo.CurrentUICulture, "UserSolutionAllowListSiteBelongsToSiteSubscription", sPSite.ID, sPSite.SiteSubscription.Id);
						ULS.SendTraceTag(19957726u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, text4);
						if (throwException)
						{
							throw new ArgumentException(text4, "webApplication");
						}
					}
					else
					{
						sPList = sPSite.RootWeb.Lists.GetListById(propertyValue, bThrowException: false);
						if (sPList == null)
						{
							string text5 = SPResource.GetString(CultureInfo.CurrentUICulture, "UserSolutionAllowListNotFound", propertyValue, propertyValue2);
							ULS.SendTraceTag(19957727u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, text5);
							if (throwException)
							{
								throw new ArgumentException(text5, "webApplication");
							}
						}
						else
						{
							ULS.SendTraceTag(19957728u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Monitorable, "Found user solution allow list");
						}
					}
				}
				finally
				{
					if (sPList == null)
					{
						sPSite.Dispose();
					}
				}
			}
		}
		return sPList;
	}
}
