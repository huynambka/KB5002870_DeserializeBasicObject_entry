using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class AppLicensingDataSource
{
	internal const string TotalLicensesItem = "TotalLicenses";

	private const string TotalUserAssignmentsItem = "TotalUserAssignments";

	private const string TotalLicenseDirectorsItem = "TotalLicenseDirectors";

	private const string SortOrderDescending = "DESC";

	private const string SortExpressionForAppName = "AppName";

	private const string SortExpressionForLicenseDirectorName = "UserFullName";

	public List<ManageableAppLicenseUIDataSource> SelectManageableApps(string appSpecificPage, string searchString, int maximumRows, int startRowIndex, string sortExpression)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = SPContext.Current.Web;
		SPAppLicenseManager val = new SPAppLicenseManager(web);
		int num = 0;
		bool flag = (int)web.Site.AdministrationSiteType != 1 && !SPFarm.Local.CurrentUserIsAdministrator();
		ManageableAppLicensesSortOrder val2;
		if (!string.IsNullOrEmpty(sortExpression))
		{
			string[] array = sortExpression.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			val2 = ((array == null) ? ((ManageableAppLicensesSortOrder)0) : ((array.Length == 1 && array[0] == "AppName") ? ((ManageableAppLicensesSortOrder)1) : ((array.Length != 2 || !(array[0] == "AppName") || !(array[1] == "DESC")) ? ((ManageableAppLicensesSortOrder)0) : ((ManageableAppLicensesSortOrder)2))));
		}
		else
		{
			val2 = (ManageableAppLicensesSortOrder)0;
		}
		SPAppLicenseCollection manageableAppLicenses = val.GetManageableAppLicenses(flag, searchString, maximumRows, startRowIndex, val2, ref num);
		HttpContext.Current.Items["TotalLicenses"] = num;
		List<ManageableAppLicenseUIDataSource> list = new List<ManageableAppLicenseUIDataSource>();
		Dictionary<string, string> userFullNameResolutionCache = new Dictionary<string, string>();
		if (num <= 2000)
		{
			foreach (SPAppLicense item in (ReadOnlyCollection<SPAppLicense>)(object)manageableAppLicenses)
			{
				SPManageableAppLicense val3 = (SPManageableAppLicense)(object)((item is SPManageableAppLicense) ? item : null);
				list.Add(new ManageableAppLicenseUIDataSource(val3, ResolveUserFullNameCached(userFullNameResolutionCache, val3.PurchaserSPIdentity), appSpecificPage));
			}
		}
		return list;
	}

	public int SelectManageableAppLicensesCount(string appSpecificPage, string searchString)
	{
		return (int)HttpContext.Current.Items["TotalLicenses"];
	}

	public List<UserUIDataSource> SelectUserAssignments(Guid licenseId, Guid productId, string[] searchedUsers, int maximumRows, int startRowIndex, string sortExpression)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		SPWeb web = SPContext.Current.Web;
		SPAppLicenseManager val = new SPAppLicenseManager(web);
		int num = 0;
		IEnumerable<SPAppLicenseUser> userAssignmentsForLicenseById = val.GetUserAssignmentsForLicenseById(licenseId, productId, SPAppLicenseManager.GetLicenseUsersFromUserIdentities((IEnumerable<string>)searchedUsers), maximumRows, startRowIndex, ref num);
		HttpContext.Current.Items["TotalUserAssignments"] = num;
		return GetSortedUserUIDataSources(sortExpression, userAssignmentsForLicenseById);
	}

	public int SelectUserAssignmentsCount(Guid licenseId, Guid productId, string[] searchedUsers)
	{
		return (int)HttpContext.Current.Items["TotalUserAssignments"];
	}

	public List<UserUIDataSource> SelectLicenseDirectors(Guid licenseId, Guid productId, int maximumRows, int startRowIndex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		SPWeb web = SPContext.Current.Web;
		SPAppLicenseManager val = new SPAppLicenseManager(web);
		IEnumerable<SPAppLicenseUser> licenseDirectorsForLicenseById = val.GetLicenseDirectorsForLicenseById(licenseId, productId);
		List<UserUIDataSource> sortedUserUIDataSources = GetSortedUserUIDataSources("UserFullName", licenseDirectorsForLicenseById);
		if (startRowIndex > sortedUserUIDataSources.Count)
		{
			startRowIndex = 0;
			maximumRows = 0;
		}
		else if (startRowIndex + maximumRows > sortedUserUIDataSources.Count)
		{
			maximumRows = sortedUserUIDataSources.Count - startRowIndex;
		}
		sortedUserUIDataSources = sortedUserUIDataSources.GetRange(startRowIndex, maximumRows);
		HttpContext.Current.Items["TotalLicenseDirectors"] = sortedUserUIDataSources.Count;
		return sortedUserUIDataSources;
	}

	public int SelectLicenseDirectorsCount(Guid licenseId, Guid productId)
	{
		return (int)HttpContext.Current.Items["TotalLicenseDirectors"];
	}

	public static string ResolveUserFullNameCached(Dictionary<string, string> userFullNameResolutionCache, string userIdentifier)
	{
		string value = null;
		if (!userFullNameResolutionCache.TryGetValue(userIdentifier, out value))
		{
			value = ResolveUserFullName(userIdentifier);
			userFullNameResolutionCache.Add(userIdentifier, value);
		}
		return value;
	}

	public static UserUIDataSource ResolveUserInformationCached(Dictionary<SPAppLicenseUser, UserUIDataSource> userInformationCache, SPAppLicenseUser user)
	{
		UserUIDataSource value = null;
		if (!userInformationCache.TryGetValue(user, out value))
		{
			value = ResolveUserInformation(user);
			userInformationCache.Add(user, value);
		}
		return value;
	}

	private static List<UserUIDataSource> GetSortedUserUIDataSources(string sortExpression, IEnumerable<SPAppLicenseUser> users)
	{
		List<UserUIDataSource> list = new List<UserUIDataSource>();
		Dictionary<SPAppLicenseUser, UserUIDataSource> userInformationCache = new Dictionary<SPAppLicenseUser, UserUIDataSource>();
		foreach (SPAppLicenseUser user in users)
		{
			UserUIDataSource item = ResolveUserInformationCached(userInformationCache, user);
			list.Add(item);
		}
		if (!string.IsNullOrEmpty(sortExpression))
		{
			string[] array = sortExpression.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			bool reverse = false;
			if (array != null && array.Length == 2)
			{
				reverse = array[1] == "DESC";
			}
			list.Sort(new LicenseUserAssignmentComparer(reverse));
		}
		return list;
	}

	private static string ResolveUserFullName(string userIdentity)
	{
		SPClaim val = SPClaimProviderManager.Local.DecodeClaim(userIdentity);
		PickerEntity[] array = SPClaimProviderOperations.Resolve(new Uri(SPContext.Current.Web.Site.Url), (SPClaimProviderOperationOptions)3, (string[])null, new string[1] { SPClaimEntityTypes.User }, val);
		string text = null;
		if (array != null && array.Length == 1)
		{
			return array[0].DisplayText;
		}
		return userIdentity;
	}

	private static UserUIDataSource ResolveUserInformation(SPAppLicenseUser user)
	{
		SPClaim val = SPClaimProviderManager.Local.DecodeClaim(user.Identity);
		PickerEntity[] array = SPClaimProviderOperations.Resolve(new Uri(SPContext.Current.Web.Site.Url), (SPClaimProviderOperationOptions)3, (string[])null, new string[1] { SPClaimEntityTypes.User }, val);
		UserUIDataSource userUIDataSource = null;
		if (array != null && array.Length == 1)
		{
			return new UserUIDataSource(user.Identity, user.Key, array[0].DisplayText, array[0].EntityData[PeopleEditorEntityDataKeys.Email] as string, array[0].EntityData[PeopleEditorEntityDataKeys.SIPAddress] as string);
		}
		return new UserUIDataSource(user.Identity, user.Key, user.Identity, "", "");
	}
}
