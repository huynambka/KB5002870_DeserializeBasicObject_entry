using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.PickerQuery;

[ClientCallableType(Name = "PeoplePickerWebServiceInterface", ServerTypeId = "8a000bc7-5d42-4c47-af0b-3dd25b28d26f", ClientLibraryTargets = ClientLibraryTargets.JavaScript)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class PeoplePickerWebServiceInterface
{
	[ClientCallable]
	public static string GetSearchResultsByHierarchy(string providerID, string hierarchyNodeID, string entityTypes, string contextUrl)
	{
		string result = "[]";
		Uri uri = null;
		if (string.IsNullOrEmpty(contextUrl))
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			uri = new Uri(contextWeb.Url);
		}
		else
		{
			uri = new Uri(contextUrl);
		}
		string[] entityTypes2 = null;
		if (!string.IsNullOrEmpty(entityTypes))
		{
			entityTypes2 = PeopleEditor.ConvertAccountSelectionToEntityTypes(uri, entityTypes);
		}
		if (providerID != null && hierarchyNodeID != null && string.Compare(hierarchyNodeID, "null", StringComparison.Ordinal) != 0 && string.Compare(providerID, "null", StringComparison.Ordinal) != 0)
		{
			SPProviderHierarchyTree[] array = new SPProviderHierarchyTree[1];
			SPProviderHierarchyTree hierarchy = SPClaimProviderOperations.GetHierarchy(uri, SPClaimProviderOperationOptions.None, providerID, entityTypes2, hierarchyNodeID, 2);
			if (hierarchy != null)
			{
				array[0] = hierarchy;
				array = HierarchyResultControl.PopulateTreeWithName(array);
				result = HierarchyResultControl.SerializeObjectToJson(array, typeof(SPProviderHierarchyTree[]));
			}
		}
		else if (providerID != null && string.Compare(providerID, "null", StringComparison.Ordinal) != 0)
		{
			SPProviderHierarchyTree[] array = new SPProviderHierarchyTree[1];
			SPProviderHierarchyTree hierarchy2 = SPClaimProviderOperations.GetHierarchy(uri, SPClaimProviderOperationOptions.None, providerID, entityTypes2, null, 2);
			if (hierarchy2 != null)
			{
				array[0] = hierarchy2;
				array = HierarchyResultControl.PopulateTreeWithName(array);
				result = HierarchyResultControl.SerializeObjectToJson(array, typeof(SPProviderHierarchyTree[]));
			}
		}
		else
		{
			SPProviderHierarchyTree[] array = SPClaimProviderOperations.GetHierarchy(uri, SPClaimProviderOperationOptions.None, null, entityTypes2, 2);
			if (array != null)
			{
				array = HierarchyResultControl.PopulateTreeWithName(array);
				result = HierarchyResultControl.SerializeObjectToJson(array, typeof(SPProviderHierarchyTree[]));
			}
		}
		return result;
	}

	[ClientCallable]
	public static string GetSearchResults(string searchPattern, string providerID, string hierarchyNodeID, string entityTypes)
	{
		string result = "[]";
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		Uri context = new Uri(contextWeb.Url);
		string[] entityTypes2 = null;
		if (!string.IsNullOrEmpty(entityTypes))
		{
			entityTypes2 = PeopleEditor.ConvertAccountSelectionToEntityTypes(context, entityTypes);
		}
		SPProviderHierarchyTree[] array2;
		if (providerID != null && string.Compare(providerID, "null", StringComparison.Ordinal) != 0 && hierarchyNodeID != null && string.Compare(hierarchyNodeID, "null", StringComparison.Ordinal) != 0)
		{
			SPProviderSearchArguments[] array = new SPProviderSearchArguments[1];
			SPProviderSearchArguments sPProviderSearchArguments = new SPProviderSearchArguments(providerID, hierarchyNodeID);
			sPProviderSearchArguments.MaxCount = 200;
			array[0] = sPProviderSearchArguments;
			array2 = SPClaimProviderOperations.Search(context, SPClaimProviderOperationOptions.None, array, entityTypes2, searchPattern);
		}
		else
		{
			array2 = SPClaimProviderOperations.Search(context, SPClaimProviderOperationOptions.None, null, entityTypes2, searchPattern, 200);
		}
		if (array2 != null)
		{
			array2 = HierarchyResultControl.PopulateTreeWithName(array2);
			result = HierarchyResultControl.SerializeObjectToJson(array2, typeof(SPProviderHierarchyTree[]));
		}
		return result;
	}
}
