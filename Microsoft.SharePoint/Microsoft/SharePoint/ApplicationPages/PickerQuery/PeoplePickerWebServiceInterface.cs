using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.PickerQuery
{
	// Token: 0x02000D92 RID: 3474
	[ClientCallableType(Name = "PeoplePickerWebServiceInterface", ServerTypeId = "8a000bc7-5d42-4c47-af0b-3dd25b28d26f", ClientLibraryTargets = ClientLibraryTargets.JavaScript)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class PeoplePickerWebServiceInterface
	{
		// Token: 0x060095E0 RID: 38368 RVA: 0x00403B74 File Offset: 0x00401D74
		[ClientCallable]
		public static string GetSearchResultsByHierarchy(string providerID, string hierarchyNodeID, string entityTypes, string contextUrl)
		{
			string text = "[]";
			Uri uri;
			if (string.IsNullOrEmpty(contextUrl))
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				uri = new Uri(contextWeb.Url);
			}
			else
			{
				uri = new Uri(contextUrl);
			}
			string[] array = null;
			if (!string.IsNullOrEmpty(entityTypes))
			{
				array = PeopleEditor.ConvertAccountSelectionToEntityTypes(uri, entityTypes);
			}
			if (providerID != null && hierarchyNodeID != null && string.Compare(hierarchyNodeID, "null", StringComparison.Ordinal) != 0 && string.Compare(providerID, "null", StringComparison.Ordinal) != 0)
			{
				SPProviderHierarchyTree[] array2 = new SPProviderHierarchyTree[1];
				SPProviderHierarchyTree hierarchy = SPClaimProviderOperations.GetHierarchy(uri, SPClaimProviderOperationOptions.None, providerID, array, hierarchyNodeID, 2);
				if (hierarchy != null)
				{
					array2[0] = hierarchy;
					array2 = HierarchyResultControl.PopulateTreeWithName(array2);
					text = HierarchyResultControl.SerializeObjectToJson(array2, typeof(SPProviderHierarchyTree[]));
				}
			}
			else if (providerID != null && string.Compare(providerID, "null", StringComparison.Ordinal) != 0)
			{
				SPProviderHierarchyTree[] array2 = new SPProviderHierarchyTree[1];
				SPProviderHierarchyTree hierarchy2 = SPClaimProviderOperations.GetHierarchy(uri, SPClaimProviderOperationOptions.None, providerID, array, null, 2);
				if (hierarchy2 != null)
				{
					array2[0] = hierarchy2;
					array2 = HierarchyResultControl.PopulateTreeWithName(array2);
					text = HierarchyResultControl.SerializeObjectToJson(array2, typeof(SPProviderHierarchyTree[]));
				}
			}
			else
			{
				SPProviderHierarchyTree[] array2 = SPClaimProviderOperations.GetHierarchy(uri, SPClaimProviderOperationOptions.None, null, array, 2);
				if (array2 != null)
				{
					array2 = HierarchyResultControl.PopulateTreeWithName(array2);
					text = HierarchyResultControl.SerializeObjectToJson(array2, typeof(SPProviderHierarchyTree[]));
				}
			}
			return text;
		}

		// Token: 0x060095E1 RID: 38369 RVA: 0x00403C94 File Offset: 0x00401E94
		[ClientCallable]
		public static string GetSearchResults(string searchPattern, string providerID, string hierarchyNodeID, string entityTypes)
		{
			string text = "[]";
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			Uri uri = new Uri(contextWeb.Url);
			string[] array = null;
			if (!string.IsNullOrEmpty(entityTypes))
			{
				array = PeopleEditor.ConvertAccountSelectionToEntityTypes(uri, entityTypes);
			}
			SPProviderHierarchyTree[] array2;
			if (providerID != null && string.Compare(providerID, "null", StringComparison.Ordinal) != 0 && hierarchyNodeID != null && string.Compare(hierarchyNodeID, "null", StringComparison.Ordinal) != 0)
			{
				array2 = SPClaimProviderOperations.Search(uri, SPClaimProviderOperationOptions.None, new SPProviderSearchArguments[]
				{
					new SPProviderSearchArguments(providerID, hierarchyNodeID)
					{
						MaxCount = 200
					}
				}, array, searchPattern);
			}
			else
			{
				array2 = SPClaimProviderOperations.Search(uri, SPClaimProviderOperationOptions.None, null, array, searchPattern, 200);
			}
			if (array2 != null)
			{
				array2 = HierarchyResultControl.PopulateTreeWithName(array2);
				text = HierarchyResultControl.SerializeObjectToJson(array2, typeof(SPProviderHierarchyTree[]));
			}
			return text;
		}
	}
}
