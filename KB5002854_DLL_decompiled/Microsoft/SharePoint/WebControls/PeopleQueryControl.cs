using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PeopleQueryControl : SimpleQueryControl
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		PeoplePickerDialog peoplePickerDialog = (PeoplePickerDialog)base.PickerDialog;
		PeopleEditor.ConvertAccountSelectionToPrincipalTypes(peoplePickerDialog.AccountSelection);
		_ = peoplePickerDialog.PrincipalSource;
		_ = SPContext.Current.Web;
		base.ColumnList.Visible = false;
	}

	protected override int IssueQuery(string search, string groupName, string providerid, string hierarchynodeid, int pageIndex, int pageSize)
	{
		int num = 0;
		SPProviderHierarchyTree spgroupTree = null;
		bool flag = base.PickerDialog is PeoplePickerDialog peoplePickerDialog && peoplePickerDialog.PrincipalSource == SPPrincipalSource.UserInfoList;
		string sPGroupName = GetSPGroupName();
		if (((PeopleEditor)base.PickerDialog.EditorControl).IsClaimsMode() && !flag && string.IsNullOrEmpty(sPGroupName))
		{
			PeoplePickerDialog peoplePickerDialog2 = (PeoplePickerDialog)base.PickerDialog;
			if (peoplePickerDialog2.AccountSelection[3] && (string.IsNullOrEmpty(providerid) || providerid.Equals("SPGroup", StringComparison.Ordinal)))
			{
				num = IssueSPQuery(search, pageSize, isClaimsMode: true, ref spgroupTree);
			}
			return IssueClaimsQuery(search, providerid, hierarchynodeid, pageSize, spgroupTree);
		}
		return IssueSPQuery(search, pageSize, isClaimsMode: false, ref spgroupTree);
	}

	private int IssueClaimsQuery(string searchPattern, string providerID, string hierarchyNodeID, int pageSize, SPProviderHierarchyTree spgroupTree)
	{
		int num = 200;
		pageSize = num - (spgroupTree?.Count ?? 0);
		if (pageSize < 0)
		{
			pageSize = 0;
		}
		int num2 = 0;
		Uri uri = null;
		Guid webApplicationId = ((PeoplePickerDialog)base.PickerDialog).WebApplicationId;
		try
		{
			uri = PeopleEditor.GetContext(Context, webApplicationId, ((PeoplePickerDialog)base.PickerDialog).UrlZone);
			bool flag = false;
			if (PeoplePickerDialog.IsClaimHierarchyProvider(providerID))
			{
				flag = true;
				providerID = null;
			}
			string[] entityTypes = PeopleEditor.ConvertAccountSelectionToEntityTypes(uri, ((PeoplePickerDialog)base.PickerDialog).SelectionSet);
			SPClaimProviderOperationOptions operationOptions = PeopleEditor.GetOperationOptions(((PeopleEditor)((PeoplePickerDialog)base.PickerDialog).EditorControl).AllUrlZones, ((PeopleEditor)((PeoplePickerDialog)base.PickerDialog).EditorControl).ClaimProviderOperationOption);
			SPProviderHierarchyTree[] array2;
			if (!string.IsNullOrEmpty(providerID) && string.Compare(providerID, "null", ignoreCase: true, CultureInfo.InvariantCulture) != 0 && string.Compare(hierarchyNodeID, "null", ignoreCase: true, CultureInfo.InvariantCulture) != 0 && !string.IsNullOrEmpty(hierarchyNodeID))
			{
				SPProviderSearchArguments[] array = new SPProviderSearchArguments[1];
				SPProviderSearchArguments sPProviderSearchArguments = new SPProviderSearchArguments(providerID, hierarchyNodeID);
				sPProviderSearchArguments.MaxCount = pageSize;
				array[0] = sPProviderSearchArguments;
				array2 = SPClaimProviderOperations.Search(uri, operationOptions, array, entityTypes, searchPattern);
			}
			else if (!string.IsNullOrEmpty(providerID) && string.Compare(providerID, "null", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
			{
				SPProviderSearchArguments[] array3 = new SPProviderSearchArguments[1];
				SPProviderSearchArguments sPProviderSearchArguments2 = new SPProviderSearchArguments(providerID, "");
				sPProviderSearchArguments2.MaxCount = pageSize;
				array3[0] = sPProviderSearchArguments2;
				array2 = SPClaimProviderOperations.Search(uri, operationOptions, array3, entityTypes, searchPattern);
			}
			else if (flag)
			{
				string[] providerNames = ((PeoplePickerDialog)base.PickerDialog).ClaimProviderNames(isPickingMode: true);
				array2 = SPClaimProviderOperations.Search(uri, operationOptions, providerNames, entityTypes, searchPattern, pageSize);
				if (array2.Length > 0)
				{
					array2 = new SPProviderHierarchyTree[1] { array2[array2.Length - 1] };
				}
			}
			else
			{
				string[] providerNames2 = ((PeoplePickerDialog)base.PickerDialog).ClaimProviderNames(isPickingMode: true);
				array2 = SPClaimProviderOperations.Search(uri, operationOptions, providerNames2, entityTypes, searchPattern, pageSize);
			}
			if (spgroupTree != null)
			{
				array2 = array2.Union(new SPProviderHierarchyTree[1] { spgroupTree }).ToArray();
			}
			if (!SearchHasResults(array2))
			{
				array2 = null;
				base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerNoSearchResultError");
			}
			else
			{
				num2 = PopulateCount(array2);
				array2 = HierarchyResultControl.PopulateTreeWithName(array2);
			}
			if (num2 >= num)
			{
				base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerTooManyResults");
			}
			if (base.PickerDialog.HierarchyDisplayEnabled)
			{
				AddAllSearchNode(ref array2);
				array2[0].Count = num2;
			}
			base.PickerDialog.SetResults(array2);
			base.PickerDialog.ResultControl.PageSize = num2;
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendTraceTag(1651139129u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", "Claims Search call failed", ex.Message, ex.StackTrace);
			base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerNoSearchResultError");
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1633957240u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", "Claims Search call failed", ex2.Message, ex2.StackTrace);
			base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerNoSearchResultError");
		}
		return num2;
	}

	private int IssueSPQuery(string search, int pageSize, bool isClaimsMode, ref SPProviderHierarchyTree spgroupTree)
	{
		pageSize = 200;
		string sPGroupName = GetSPGroupName();
		if (search == null || search.Trim().Length == 0)
		{
			base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerNoQueryTextError");
			return 0;
		}
		search = search.Trim();
		bool[] accountSelection = ((PeoplePickerDialog)base.PickerDialog).AccountSelection;
		if (isClaimsMode)
		{
			accountSelection[1] = false;
			accountSelection[2] = false;
			accountSelection[0] = false;
		}
		SPPrincipalType scopes = PeopleEditor.ConvertAccountSelectionToPrincipalTypes(accountSelection);
		SPPrincipalSource principalSource = ((PeoplePickerDialog)base.PickerDialog).PrincipalSource;
		bool reachMaxCount = false;
		IList<SPPrincipalInfo> list = null;
		Guid webApplicationId = ((PeoplePickerDialog)base.PickerDialog).WebApplicationId;
		if (webApplicationId == Guid.Empty)
		{
			SPUserCollection sPUsers = ((PeoplePickerDialog)base.PickerDialog).m_SPUsers;
			list = SPUtility.SearchPrincipals(SPControl.GetContextWeb(Context), search, scopes, principalSource, sPUsers, pageSize, out reachMaxCount);
		}
		else
		{
			SPWebApplication webApp = (SPWebApplication)SPFarm.Local.GetObject(webApplicationId);
			if (((PeoplePickerDialog)base.PickerDialog).AllUrlZones)
			{
				list = SPUtility.SearchWindowsPrincipals(webApp, search, scopes, pageSize, out reachMaxCount);
			}
			else
			{
				SPUrlZone? urlZone = ((PeoplePickerDialog)base.PickerDialog).UrlZone;
				list = SPUtility.SearchPrincipals(webApp, urlZone, search, scopes, principalSource, pageSize, out reachMaxCount);
			}
		}
		List<PickerEntity> list2 = new List<PickerEntity>();
		foreach (SPPrincipalInfo item in list)
		{
			PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(item);
			if (pickerEntity != null)
			{
				list2.Add(pickerEntity);
			}
		}
		if (!isClaimsMode)
		{
			List<SPProviderHierarchyTree> list3 = new List<SPProviderHierarchyTree>();
			list3.Add(GetPlaceholderTree(PickerDialog.DefaultTreeName, list2, "0"));
			base.PickerDialog.SetResults(list3.ToArray());
			if (list2.Count == 0)
			{
				if (string.IsNullOrEmpty(sPGroupName))
				{
					base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerNoSearchResultError");
				}
				else
				{
					base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerNoSearchResultErrorWithGroup", sPGroupName);
				}
			}
		}
		else if (list2.Count > 0)
		{
			spgroupTree = new SPProviderHierarchyTree("SPGroup");
			spgroupTree.Name = SPResource.GetString("PeoplePickerTitleSPGroup");
			foreach (PickerEntity item2 in list2)
			{
				item2.EntityGroupName = SPResource.GetString("PrincipalTypeGroup");
				item2.ProviderDisplayName = SPResource.GetString("PeoplePickerTitleSPGroup");
				spgroupTree.AddEntity(item2);
			}
			spgroupTree.CalculateCount();
		}
		if (reachMaxCount && list.Count == pageSize)
		{
			base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerTooManyResults");
		}
		base.PickerDialog.ResultControl.PageSize = list2.Count;
		return list2.Count;
	}

	private static void AddAllSearchNode(ref SPProviderHierarchyTree[] roots)
	{
		try
		{
			if (roots != null)
			{
				SPProviderHierarchyTree[] array = new SPProviderHierarchyTree[roots.Length + 1];
				List<PickerEntity> entityData = new List<PickerEntity>();
				array[0] = GetPlaceholderTree(PickerDialog.DefaultTreeName, entityData, "-1");
				for (int i = 1; i <= roots.Length; i++)
				{
					array[i] = roots[i - 1];
				}
				roots = array;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1634023218u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", "Adding All Search node failed", ex.Message, ex.StackTrace);
		}
	}

	private bool SearchHasResults(SPProviderHierarchyTree[] roots)
	{
		if (roots == null)
		{
			return false;
		}
		bool result = false;
		foreach (SPProviderHierarchyTree sPProviderHierarchyTree in roots)
		{
			if ((sPProviderHierarchyTree.Children != null && sPProviderHierarchyTree.Children.Length != 0) || !((null == sPProviderHierarchyTree.DataResults) | (0 == sPProviderHierarchyTree.DataResults.Count)))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	internal static SPProviderHierarchyTree GetPlaceholderTree(string providerName, List<PickerEntity> entityData, string hierarchyNodeID)
	{
		SPProviderHierarchyTree sPProviderHierarchyTree = new SPProviderHierarchyTree(providerName);
		sPProviderHierarchyTree.HierarchyNodeID = hierarchyNodeID;
		sPProviderHierarchyTree.AddEntities(entityData);
		return sPProviderHierarchyTree;
	}

	private static int PopulateCount(SPProviderHierarchyTree[] roots)
	{
		int num = 0;
		if (roots != null)
		{
			try
			{
				for (int i = 0; i < roots.Length; i++)
				{
					roots[i].CalculateCount();
					num += roots[i].Count;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1633957241u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", "Failed to Calculate count in search tree", ex.Message, ex.StackTrace);
			}
		}
		return num;
	}

	private string GetSPGroupName()
	{
		PeoplePickerDialog peoplePickerDialog = (PeoplePickerDialog)base.PickerDialog;
		PeopleEditor peopleEditor = (PeopleEditor)peoplePickerDialog.EditorControl;
		return peopleEditor.SharePointGroup;
	}
}
