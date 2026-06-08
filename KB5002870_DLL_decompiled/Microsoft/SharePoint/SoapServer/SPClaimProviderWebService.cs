using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.SoapServer;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
[ServiceBehavior(Namespace = "http://schemas.microsoft.com/sharepoint/claims/")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPClaimProviderWebService : IClaimProviderWebService
{
	public string[] ClaimTypes(string[] providerNames)
	{
		string[] array = null;
		Uri contextUri = SPAlternateUrl.ContextUri;
		return SPClaimProviderOperations.ClaimTypes(contextUri, (SPClaimProviderOperationOptions)0, providerNames);
	}

	public string[] ClaimValueTypes(string[] providerNames)
	{
		string[] array = null;
		Uri contextUri = SPAlternateUrl.ContextUri;
		return SPClaimProviderOperations.ClaimValueTypes(contextUri, (SPClaimProviderOperationOptions)0, providerNames);
	}

	public string[] EntityTypes(string[] providerNames)
	{
		string[] array = null;
		Uri contextUri = SPAlternateUrl.ContextUri;
		return SPClaimProviderOperations.EntityTypes(contextUri, (SPClaimProviderOperationOptions)0, providerNames);
	}

	public SPProviderSchema[] ProviderSchemas(string[] providerNames)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPProviderSchema[] array = null;
		Uri contextUri = SPAlternateUrl.ContextUri;
		array = SPClaimProviderOperations.ProviderSchemas(contextUri, (SPClaimProviderOperationOptions)0, providerNames);
		SPProviderSchema val = new SPProviderSchema();
		val.ProviderName = "SPGroup";
		val.DisplayName = SPResource.GetString("PeoplePickerTitleSPGroup", new object[0]);
		val.SupportsHierarchy = false;
		return AppendToEnd(array, val);
	}

	public SPProviderSchema HierarchyProviderSchema()
	{
		return SPClaimProviderOperations.HierarchyProviderSchema();
	}

	public SPProviderHierarchyTree[] GetHierarchy(string[] providerNames, SPPrincipalType principalType, int numberOfLevels)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPProviderHierarchyTree[] array = null;
		Uri contextUri = SPAlternateUrl.ContextUri;
		string[] array2 = SPClaimEntityTypes.ConvertFromPrincipalType(contextUri, principalType);
		return SPClaimProviderOperations.GetHierarchy(contextUri, (SPClaimProviderOperationOptions)0, providerNames, array2, numberOfLevels);
	}

	public SPProviderHierarchyTree GetHierarchy(string providerName, SPPrincipalType principalType, string hierarchyNodeID, int numberOfLevels)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPProviderHierarchyTree val = null;
		Uri contextUri = SPAlternateUrl.ContextUri;
		string[] array = SPClaimEntityTypes.ConvertFromPrincipalType(contextUri, principalType);
		return SPClaimProviderOperations.GetHierarchy(contextUri, (SPClaimProviderOperationOptions)0, providerName, array, hierarchyNodeID, numberOfLevels);
	}

	public SPProviderHierarchyTree[] Search(string[] providerNames, SPPrincipalType principalType, string searchPattern, int maxCount)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		SPProviderHierarchyTree[] mainArray = null;
		SPProviderHierarchyTree val = null;
		Uri contextUri = SPAlternateUrl.ContextUri;
		string[] array = SPClaimEntityTypes.ConvertFromPrincipalType(contextUri, principalType);
		if ((principalType & 8) == 8)
		{
			foreach (string text in providerNames)
			{
				if (text.Equals("SPGroup", StringComparison.Ordinal))
				{
					val = SearchSPGroups(searchPattern, maxCount);
					break;
				}
			}
		}
		if (val == null || ((SPProviderHierarchyElement)val).Count < maxCount)
		{
			if (val != null)
			{
				maxCount -= ((SPProviderHierarchyElement)val).Count;
			}
			mainArray = SPClaimProviderOperations.Search(contextUri, (SPClaimProviderOperationOptions)0, providerNames, array, searchPattern, maxCount);
		}
		return AppendToEnd(mainArray, val);
	}

	public SPProviderHierarchyTree[] Search(SPProviderSearchArguments[] providerSearchArguments, SPPrincipalType principalType, string searchPattern)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		SPProviderHierarchyTree[] array = null;
		SPProviderHierarchyTree appendT = null;
		int maxCount = 200;
		Uri contextUri = SPAlternateUrl.ContextUri;
		string[] array2 = SPClaimEntityTypes.ConvertFromPrincipalType(contextUri, principalType);
		if ((principalType & 8) == 8)
		{
			foreach (SPProviderSearchArguments val in providerSearchArguments)
			{
				if (val.ProviderName.Equals("SPGroup", StringComparison.Ordinal))
				{
					appendT = SearchSPGroups(searchPattern, maxCount);
					break;
				}
			}
		}
		array = SPClaimProviderOperations.Search(contextUri, (SPClaimProviderOperationOptions)0, providerSearchArguments, array2, searchPattern);
		return AppendToEnd(array, appendT);
	}

	private SPProviderHierarchyTree SearchSPGroups(string searchPattern, int maxCount)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPProviderHierarchyTree val = null;
		val = new SPProviderHierarchyTree("SPGroup");
		((SPProviderHierarchyElement)val).Name = SPResource.GetString("PeoplePickerTitleSPGroup", new object[0]);
		PickerEntity[] array = SearchSPGroupPickerEntity(searchPattern, maxCount);
		if (array != null)
		{
			((SPProviderHierarchyElement)val).AddEntities((IEnumerable<PickerEntity>)array);
		}
		((SPProviderHierarchyElement)val).CalculateCount();
		return val;
	}

	internal static PickerEntity[] SearchSPGroupPickerEntity(string searchPattern, int maxCount)
	{
		bool flag = false;
		PickerEntity[] result = null;
		IList<SPPrincipalInfo> list = SPUtility.SearchPrincipals(SPControl.GetContextWeb(HttpContext.Current), searchPattern, (SPPrincipalType)8, (SPPrincipalSource)1, (SPUserCollection)null, maxCount, ref flag);
		List<PickerEntity> list2 = null;
		if (list != null && list.Count > 0)
		{
			list2 = new List<PickerEntity>();
			PickerEntity val = null;
			foreach (SPPrincipalInfo item in list)
			{
				val = PeopleEditor.ConvertPrincipalInfoToPickerEntity(item);
				val.IsResolved = true;
				SetDataForSPGroupPickerEntity(val);
				list2.Add(val);
			}
			result = list2.ToArray();
		}
		return result;
	}

	private static void SetDataForSPGroupPickerEntity(PickerEntity entity)
	{
		entity.EntityGroupName = SPResource.GetString("PrincipalTypeGroup", new object[0]);
		entity.ProviderDisplayName = SPResource.GetString("PeoplePickerTitleSPGroup", new object[0]);
		entity.EntityType = "SPGroup";
		if (entity.EntityData[PeopleInfo.SPGroupId] != null)
		{
			entity.EntityData["UserInfoId"] = entity.EntityData[PeopleInfo.SPGroupId];
		}
		entity.ProviderName = "SPGroup";
	}

	private static T[] AppendToEnd<T>(T[] mainArray, T appendT)
	{
		if (mainArray == null)
		{
			return new T[1] { appendT };
		}
		if (appendT == null)
		{
			return mainArray;
		}
		T[] array = new T[mainArray.Length + 1];
		mainArray.CopyTo(array, 0);
		array[array.Length - 1] = appendT;
		return array;
	}

	public PickerEntity[] Resolve(string[] providerNames, SPPrincipalType principalType, string resolveInput)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		PickerEntity[] array = null;
		Uri contextUri = SPAlternateUrl.ContextUri;
		string[] array2 = SPClaimEntityTypes.ConvertFromPrincipalType(contextUri, principalType);
		if (SPClaimProviderManager.IsEncodedClaim(resolveInput))
		{
			SPClaim val = SPClaimProviderManager.Local.DecodeClaim(resolveInput);
			array = SPClaimProviderOperations.Resolve(contextUri, (SPClaimProviderOperationOptions)0, providerNames, array2, val);
		}
		else
		{
			array = SPClaimProviderOperations.Resolve(contextUri, (SPClaimProviderOperationOptions)0, providerNames, array2, resolveInput);
		}
		PickerEntity[] first = null;
		if ((principalType & 8) == 8)
		{
			first = ResolveSPGroups(resolveInput);
		}
		return UnionResult(first, array);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public PickerEntity[] Resolve(string[] providerNames, SPPrincipalType principalType, string[] resolveInput)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		if (resolveInput == null)
		{
			throw new ArgumentNullException("resolveInput");
		}
		PickerEntity[] array = (PickerEntity[])(object)new PickerEntity[resolveInput.Length];
		Uri contextUri = SPAlternateUrl.ContextUri;
		string[] array2 = SPClaimEntityTypes.ConvertFromPrincipalType(contextUri, principalType);
		PickerEntity[] array3 = null;
		int num = 0;
		foreach (string text in resolveInput)
		{
			if (SPClaimProviderManager.IsEncodedClaim(text))
			{
				SPClaim val = SPClaimProviderManager.Local.DecodeClaim(text);
				array3 = SPClaimProviderOperations.Resolve(contextUri, (SPClaimProviderOperationOptions)0, providerNames, array2, val);
			}
			else
			{
				array3 = SPClaimProviderOperations.Resolve(contextUri, (SPClaimProviderOperationOptions)0, providerNames, array2, text);
				PickerEntity[] first = null;
				if ((principalType & 8) == 8)
				{
					first = ResolveSPGroups(text);
				}
				array3 = UnionResult(first, array3);
			}
			if (array3 == null || array3.Length < 1)
			{
				array[num] = null;
			}
			else if (array3.Length == 1)
			{
				array[num] = array3[0];
			}
			else
			{
				array[num] = new PickerEntity();
				array[num].DisplayText = resolveInput[num];
				array[num].ProviderName = array3[0].ProviderName;
				array[num].Key = string.Empty;
				array[num].IsResolved = false;
				array[num].MultipleMatches.AddRange(array3);
			}
			num++;
		}
		return array;
	}

	internal static PickerEntity[] ResolveSPGroups(string resolveInput)
	{
		List<PickerEntity> list = new List<PickerEntity>();
		SPPrincipalInfo val = SPUtility.ResolvePrincipal(SPControl.GetContextWeb(HttpContext.Current), resolveInput, (SPPrincipalType)8, (SPPrincipalSource)1, (SPUserCollection)null, false);
		if (val != null)
		{
			PickerEntity val2 = PeopleEditor.ConvertPrincipalInfoToPickerEntity(val);
			SetDataForSPGroupPickerEntity(val2);
			val2.IsResolved = true;
			list.Add(val2);
		}
		else
		{
			PickerEntity[] array = SearchSPGroupPickerEntity(resolveInput, 10);
			if (array != null)
			{
				list.AddRange(array);
			}
		}
		return list.ToArray();
	}

	internal static PickerEntity[] UnionResult(PickerEntity[] first, PickerEntity[] second)
	{
		if (first == null)
		{
			return second;
		}
		if (second == null)
		{
			return first;
		}
		List<PickerEntity> list = new List<PickerEntity>(first);
		list.AddRange(second);
		return list.ToArray();
	}

	public PickerEntity[] Resolve(string[] providerNames, SPPrincipalType principalType, SPClaim resolveInput)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		PickerEntity[] result = null;
		Uri contextUri = SPAlternateUrl.ContextUri;
		string[] array = SPClaimEntityTypes.ConvertFromPrincipalType(contextUri, principalType);
		if (resolveInput != null)
		{
			result = SPClaimProviderOperations.Resolve(contextUri, (SPClaimProviderOperationOptions)0, providerNames, array, resolveInput.Claim);
		}
		return result;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public PickerEntity[] Resolve(string[] providerNames, SPPrincipalType principalType, SPClaim[] resolveInput)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		if (resolveInput == null)
		{
			throw new ArgumentNullException("resolveInput");
		}
		PickerEntity[] array = (PickerEntity[])(object)new PickerEntity[resolveInput.Length];
		Uri contextUri = SPAlternateUrl.ContextUri;
		string[] array2 = SPClaimEntityTypes.ConvertFromPrincipalType(contextUri, principalType);
		PickerEntity[] array3 = null;
		int num = 0;
		foreach (SPClaim sPClaim in resolveInput)
		{
			array3 = SPClaimProviderOperations.Resolve(contextUri, (SPClaimProviderOperationOptions)0, providerNames, array2, sPClaim.Claim);
			if (array3 == null || array3.Length < 1)
			{
				array[num] = null;
			}
			else if (array3.Length == 1)
			{
				array[num] = array3[0];
			}
			else
			{
				array[num] = new PickerEntity();
				array[num].DisplayText = resolveInput[num].Value;
				array[num].ProviderName = array3[0].ProviderName;
				array[num].Key = string.Empty;
				array[num].IsResolved = false;
				array[num].MultipleMatches.AddRange(array3);
			}
			num++;
		}
		return array;
	}
}
