using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Services;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.SoapServer;

internal class PeopleImpl : SPBaseImpl, IPeople
{
	public PeopleImpl(WebService webService)
		: base(webService)
	{
	}

	public PrincipalInfo[] ResolvePrincipals(string[] principalKeys, SPPrincipalType principalType, bool addToUserInfoList)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (base.Web.Site != null && (SPPersistedObject)null != (SPPersistedObject)(object)base.Web.Site.WebApplication && base.Web.Site.WebApplication.UseClaimsAuthentication)
		{
			return ResolvePrincipalsClaims(principalKeys, principalType, addToUserInfoList);
		}
		return ResolvePrincipalsLegacy(principalKeys, principalType, addToUserInfoList);
	}

	public PrincipalInfo[] SearchPrincipals(string searchText, int maxResults, SPPrincipalType principalType)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		List<PrincipalInfo> list = new List<PrincipalInfo>();
		bool flag = false;
		IList<SPPrincipalInfo> list2 = SPUtility.SearchPrincipals(base.Web, searchText, principalType, (SPPrincipalSource)15, (SPUserCollection)null, maxResults, ref flag);
		foreach (SPPrincipalInfo item in list2)
		{
			list.Add(ConvertSPPrincipalInfo(item, addToUserInfoList: false));
		}
		return list.ToArray();
	}

	private PrincipalInfo ConvertSPPrincipalInfo(SPPrincipalInfo pi, bool addToUserInfoList)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		PrincipalInfo result = new PrincipalInfo
		{
			AccountName = pi.LoginName,
			DisplayName = pi.DisplayName,
			IsResolved = true,
			Department = pi.Department,
			Title = pi.JobTitle,
			Email = pi.Email,
			PrincipalType = pi.PrincipalType
		};
		if (addToUserInfoList && pi.PrincipalId == -1)
		{
			base.Web.SiteUsers.Add(result.AccountName, result.Email, result.DisplayName, string.Empty);
			SPUser val = base.Web.SiteUsers[result.AccountName];
			result.UserInfoID = ((SPMember)val).ID;
		}
		else
		{
			result.UserInfoID = pi.PrincipalId;
		}
		return result;
	}

	private PrincipalInfo ConvertPickerEntity(PickerEntity pe, bool addToUserInfoList)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		PrincipalInfo result = new PrincipalInfo
		{
			AccountName = pe.Key,
			DisplayName = pe.DisplayText,
			IsResolved = pe.IsResolved,
			Department = (pe.EntityData[PeopleInfo.Department] as string),
			Title = (pe.EntityData[PeopleInfo.JobTitle] as string),
			Email = (pe.EntityData[PeopleInfo.Email] as string),
			PrincipalType = SPClaimEntityTypes.ConvertToPrincipalType(pe.EntityType)
		};
		string text = pe.EntityData[PeopleInfo.SPUserId] as string;
		string text2 = pe.EntityData[PeopleInfo.SPGroupId] as string;
		if (addToUserInfoList && string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
		{
			base.Web.SiteUsers.Add(result.AccountName, result.Email, result.DisplayName, string.Empty);
			SPUser val = base.Web.SiteUsers[result.AccountName];
			result.UserInfoID = ((SPMember)val).ID;
		}
		else if (!string.IsNullOrEmpty(text))
		{
			result.UserInfoID = int.Parse(text, CultureInfo.InvariantCulture);
		}
		else if (!string.IsNullOrEmpty(text2))
		{
			result.UserInfoID = int.Parse(text2, CultureInfo.InvariantCulture);
		}
		return result;
	}

	private PrincipalInfo[] ResolvePrincipalsClaims(string[] principalKeys, SPPrincipalType principalType, bool addToUserInfoList)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		List<PrincipalInfo> list = new List<PrincipalInfo>();
		Uri uri = new Uri(base.Web.Url);
		string[] array = SPClaimEntityTypes.ConvertFromPrincipalType(uri, principalType);
		foreach (string text in principalKeys)
		{
			PickerEntity[] array2 = null;
			if (SPClaimProviderManager.IsEncodedClaim(text))
			{
				SPClaim val = SPClaimProviderManager.Local.DecodeClaim(text);
				array2 = SPClaimProviderOperations.Resolve(uri, (SPClaimProviderOperationOptions)0, (string[])null, array, val);
			}
			else
			{
				PickerEntity[] first = null;
				if ((principalType & 8) == 8)
				{
					first = SPClaimProviderWebService.ResolveSPGroups(text);
				}
				array2 = SPClaimProviderOperations.Resolve(uri, (SPClaimProviderOperationOptions)0, (string[])null, array, text);
				array2 = SPClaimProviderWebService.UnionResult(first, array2);
			}
			if (array2 == null)
			{
				continue;
			}
			if (array2.GetLength(0) == 1 && array2[0].IsResolved)
			{
				list.Add(ConvertPickerEntity(array2[0], addToUserInfoList));
				continue;
			}
			List<PrincipalInfo> list2 = new List<PrincipalInfo>();
			PickerEntity[] array3 = array2;
			foreach (PickerEntity val2 in array3)
			{
				if (val2.IsResolved)
				{
					list2.Add(ConvertPickerEntity(val2, addToUserInfoList));
					continue;
				}
				foreach (PickerEntity multipleMatch in val2.MultipleMatches)
				{
					PickerEntity pe = multipleMatch;
					list2.Add(ConvertPickerEntity(pe, addToUserInfoList));
				}
			}
			list.Add(new PrincipalInfo
			{
				IsResolved = false,
				AccountName = text,
				UserInfoID = -1,
				PrincipalType = principalType,
				MoreMatches = list2.ToArray()
			});
		}
		return list.ToArray();
	}

	private PrincipalInfo[] ResolvePrincipalsLegacy(string[] principalKeys, SPPrincipalType principalType, bool addToUserInfoList)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		List<PrincipalInfo> list = new List<PrincipalInfo>();
		foreach (string text in principalKeys)
		{
			SPPrincipalInfo val = SPUtility.ResolvePrincipal(base.Web, text, principalType, (SPPrincipalSource)15, (SPUserCollection)null, false);
			if (val != null)
			{
				list.Add(ConvertSPPrincipalInfo(val, addToUserInfoList));
				continue;
			}
			PrincipalInfo[] moreMatches = SearchPrincipals(text, 10, principalType);
			list.Add(new PrincipalInfo
			{
				IsResolved = false,
				AccountName = text,
				UserInfoID = -1,
				PrincipalType = principalType,
				MoreMatches = moreMatches
			});
		}
		return list.ToArray();
	}
}
