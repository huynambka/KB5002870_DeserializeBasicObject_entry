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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F85 RID: 3973
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class PeopleQueryControl : SimpleQueryControl
	{
		// Token: 0x0600A1EE RID: 41454 RVA: 0x00417E50 File Offset: 0x00416050
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			PeoplePickerDialog peoplePickerDialog = (PeoplePickerDialog)base.PickerDialog;
			PeopleEditor.ConvertAccountSelectionToPrincipalTypes(peoplePickerDialog.AccountSelection);
			SPPrincipalSource principalSource = peoplePickerDialog.PrincipalSource;
			SPWeb web = SPContext.Current.Web;
			base.ColumnList.Visible = false;
		}

		// Token: 0x0600A1EF RID: 41455 RVA: 0x00417E9C File Offset: 0x0041609C
		protected override int IssueQuery(string search, string groupName, string providerid, string hierarchynodeid, int pageIndex, int pageSize)
		{
			SPProviderHierarchyTree spproviderHierarchyTree = null;
			PeoplePickerDialog peoplePickerDialog = base.PickerDialog as PeoplePickerDialog;
			bool flag = peoplePickerDialog != null && peoplePickerDialog.PrincipalSource == SPPrincipalSource.UserInfoList;
			string spgroupName = this.GetSPGroupName();
			int num;
			if (((PeopleEditor)base.PickerDialog.EditorControl).IsClaimsMode() && !flag && string.IsNullOrEmpty(spgroupName))
			{
				PeoplePickerDialog peoplePickerDialog2 = (PeoplePickerDialog)base.PickerDialog;
				if (peoplePickerDialog2.AccountSelection[3] && (string.IsNullOrEmpty(providerid) || providerid.Equals("SPGroup", StringComparison.Ordinal)))
				{
					num = this.IssueSPQuery(search, pageSize, true, ref spproviderHierarchyTree);
				}
				num = this.IssueClaimsQuery(search, providerid, hierarchynodeid, pageSize, spproviderHierarchyTree);
			}
			else
			{
				num = this.IssueSPQuery(search, pageSize, false, ref spproviderHierarchyTree);
			}
			return num;
		}

		// Token: 0x0600A1F0 RID: 41456 RVA: 0x00417F50 File Offset: 0x00416150
		private int IssueClaimsQuery(string searchPattern, string providerID, string hierarchyNodeID, int pageSize, SPProviderHierarchyTree spgroupTree)
		{
			int num = 200;
			pageSize = num - ((spgroupTree == null) ? 0 : spgroupTree.Count);
			if (pageSize < 0)
			{
				pageSize = 0;
			}
			int num2 = 0;
			Guid webApplicationId = ((PeoplePickerDialog)base.PickerDialog).WebApplicationId;
			try
			{
				Uri context = PeopleEditor.GetContext(this.Context, webApplicationId, ((PeoplePickerDialog)base.PickerDialog).UrlZone);
				bool flag = false;
				if (PeoplePickerDialog.IsClaimHierarchyProvider(providerID))
				{
					flag = true;
					providerID = null;
				}
				string[] array = PeopleEditor.ConvertAccountSelectionToEntityTypes(context, ((PeoplePickerDialog)base.PickerDialog).SelectionSet);
				SPClaimProviderOperationOptions operationOptions = PeopleEditor.GetOperationOptions(((PeopleEditor)((PeoplePickerDialog)base.PickerDialog).EditorControl).AllUrlZones, ((PeopleEditor)((PeoplePickerDialog)base.PickerDialog).EditorControl).ClaimProviderOperationOption);
				SPProviderHierarchyTree[] array2;
				if (!string.IsNullOrEmpty(providerID) && string.Compare(providerID, "null", true, CultureInfo.InvariantCulture) != 0 && string.Compare(hierarchyNodeID, "null", true, CultureInfo.InvariantCulture) != 0 && !string.IsNullOrEmpty(hierarchyNodeID))
				{
					array2 = SPClaimProviderOperations.Search(context, operationOptions, new SPProviderSearchArguments[]
					{
						new SPProviderSearchArguments(providerID, hierarchyNodeID)
						{
							MaxCount = pageSize
						}
					}, array, searchPattern);
				}
				else if (!string.IsNullOrEmpty(providerID) && string.Compare(providerID, "null", true, CultureInfo.InvariantCulture) != 0)
				{
					array2 = SPClaimProviderOperations.Search(context, operationOptions, new SPProviderSearchArguments[]
					{
						new SPProviderSearchArguments(providerID, "")
						{
							MaxCount = pageSize
						}
					}, array, searchPattern);
				}
				else if (flag)
				{
					string[] array3 = ((PeoplePickerDialog)base.PickerDialog).ClaimProviderNames(true);
					array2 = SPClaimProviderOperations.Search(context, operationOptions, array3, array, searchPattern, pageSize);
					if (array2.Length > 0)
					{
						array2 = new SPProviderHierarchyTree[] { array2[array2.Length - 1] };
					}
				}
				else
				{
					string[] array4 = ((PeoplePickerDialog)base.PickerDialog).ClaimProviderNames(true);
					array2 = SPClaimProviderOperations.Search(context, operationOptions, array4, array, searchPattern, pageSize);
				}
				if (spgroupTree != null)
				{
					array2 = array2.Union<SPProviderHierarchyTree>(new SPProviderHierarchyTree[] { spgroupTree }).ToArray<SPProviderHierarchyTree>();
				}
				if (!this.SearchHasResults(array2))
				{
					array2 = null;
					base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerNoSearchResultError", new object[0]);
				}
				else
				{
					num2 = PeopleQueryControl.PopulateCount(array2);
					array2 = HierarchyResultControl.PopulateTreeWithName(array2);
				}
				if (num2 >= num)
				{
					base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerTooManyResults", new object[0]);
				}
				if (base.PickerDialog.HierarchyDisplayEnabled)
				{
					PeopleQueryControl.AddAllSearchNode(ref array2);
					array2[0].Count = num2;
				}
				base.PickerDialog.SetResults(array2);
				base.PickerDialog.ResultControl.PageSize = num2;
			}
			catch (ArgumentNullException ex)
			{
				ULS.SendTraceTag(1651139129U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", new object[] { "Claims Search call failed", ex.Message, ex.StackTrace });
				base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerNoSearchResultError", new object[0]);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1633957240U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", new object[] { "Claims Search call failed", ex2.Message, ex2.StackTrace });
				base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerNoSearchResultError", new object[0]);
			}
			return num2;
		}

		// Token: 0x0600A1F1 RID: 41457 RVA: 0x004182EC File Offset: 0x004164EC
		private int IssueSPQuery(string search, int pageSize, bool isClaimsMode, ref SPProviderHierarchyTree spgroupTree)
		{
			pageSize = 200;
			string spgroupName = this.GetSPGroupName();
			if (search == null || search.Trim().Length == 0)
			{
				base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerNoQueryTextError", new object[0]);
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
			SPPrincipalType spprincipalType = PeopleEditor.ConvertAccountSelectionToPrincipalTypes(accountSelection);
			SPPrincipalSource principalSource = ((PeoplePickerDialog)base.PickerDialog).PrincipalSource;
			bool flag = false;
			IList<SPPrincipalInfo> list = null;
			Guid webApplicationId = ((PeoplePickerDialog)base.PickerDialog).WebApplicationId;
			if (webApplicationId == Guid.Empty)
			{
				SPUserCollection spusers = ((PeoplePickerDialog)base.PickerDialog).m_SPUsers;
				list = SPUtility.SearchPrincipals(SPControl.GetContextWeb(this.Context), search, spprincipalType, principalSource, spusers, pageSize, out flag);
			}
			else
			{
				SPWebApplication spwebApplication = (SPWebApplication)SPFarm.Local.GetObject(webApplicationId);
				if (((PeoplePickerDialog)base.PickerDialog).AllUrlZones)
				{
					list = SPUtility.SearchWindowsPrincipals(spwebApplication, search, spprincipalType, pageSize, out flag);
				}
				else
				{
					SPUrlZone? urlZone = ((PeoplePickerDialog)base.PickerDialog).UrlZone;
					list = SPUtility.SearchPrincipals(spwebApplication, urlZone, search, spprincipalType, principalSource, pageSize, out flag);
				}
			}
			List<PickerEntity> list2 = new List<PickerEntity>();
			foreach (SPPrincipalInfo spprincipalInfo in list)
			{
				PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(spprincipalInfo);
				if (pickerEntity != null)
				{
					list2.Add(pickerEntity);
				}
			}
			if (!isClaimsMode)
			{
				List<SPProviderHierarchyTree> list3 = new List<SPProviderHierarchyTree>();
				list3.Add(PeopleQueryControl.GetPlaceholderTree(PickerDialog.DefaultTreeName, list2, "0"));
				base.PickerDialog.SetResults(list3.ToArray());
				if (list2.Count == 0)
				{
					if (string.IsNullOrEmpty(spgroupName))
					{
						base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerNoSearchResultError", new object[0]);
					}
					else
					{
						base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerNoSearchResultErrorWithGroup", new object[] { spgroupName });
					}
				}
			}
			else if (list2.Count > 0)
			{
				spgroupTree = new SPProviderHierarchyTree("SPGroup");
				spgroupTree.Name = SPResource.GetString("PeoplePickerTitleSPGroup", new object[0]);
				foreach (PickerEntity pickerEntity2 in list2)
				{
					pickerEntity2.EntityGroupName = SPResource.GetString("PrincipalTypeGroup", new object[0]);
					pickerEntity2.ProviderDisplayName = SPResource.GetString("PeoplePickerTitleSPGroup", new object[0]);
					spgroupTree.AddEntity(pickerEntity2);
				}
				spgroupTree.CalculateCount();
			}
			if (flag && list.Count == pageSize)
			{
				base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerTooManyResults", new object[0]);
			}
			base.PickerDialog.ResultControl.PageSize = list2.Count;
			return list2.Count;
		}

		// Token: 0x0600A1F2 RID: 41458 RVA: 0x00418600 File Offset: 0x00416800
		private static void AddAllSearchNode(ref SPProviderHierarchyTree[] roots)
		{
			try
			{
				if (roots != null)
				{
					SPProviderHierarchyTree[] array = new SPProviderHierarchyTree[roots.Length + 1];
					List<PickerEntity> list = new List<PickerEntity>();
					array[0] = PeopleQueryControl.GetPlaceholderTree(PickerDialog.DefaultTreeName, list, "-1");
					for (int i = 1; i <= roots.Length; i++)
					{
						array[i] = roots[i - 1];
					}
					roots = array;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1634023218U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", new object[] { "Adding All Search node failed", ex.Message, ex.StackTrace });
			}
		}

		// Token: 0x0600A1F3 RID: 41459 RVA: 0x004186A4 File Offset: 0x004168A4
		private bool SearchHasResults(SPProviderHierarchyTree[] roots)
		{
			if (roots == null)
			{
				return false;
			}
			bool flag = false;
			foreach (SPProviderHierarchyTree spproviderHierarchyTree in roots)
			{
				if ((spproviderHierarchyTree.Children != null && spproviderHierarchyTree.Children.Length != 0) || !((null == spproviderHierarchyTree.DataResults) | (0 == spproviderHierarchyTree.DataResults.Count)))
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600A1F4 RID: 41460 RVA: 0x00418700 File Offset: 0x00416900
		internal static SPProviderHierarchyTree GetPlaceholderTree(string providerName, List<PickerEntity> entityData, string hierarchyNodeID)
		{
			SPProviderHierarchyTree spproviderHierarchyTree = new SPProviderHierarchyTree(providerName);
			spproviderHierarchyTree.HierarchyNodeID = hierarchyNodeID;
			spproviderHierarchyTree.AddEntities(entityData);
			return spproviderHierarchyTree;
		}

		// Token: 0x0600A1F5 RID: 41461 RVA: 0x00418724 File Offset: 0x00416924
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
					ULS.SendTraceTag(1633957241U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", new object[] { "Failed to Calculate count in search tree", ex.Message, ex.StackTrace });
				}
			}
			return num;
		}

		// Token: 0x0600A1F6 RID: 41462 RVA: 0x004187A8 File Offset: 0x004169A8
		private string GetSPGroupName()
		{
			PeoplePickerDialog peoplePickerDialog = (PeoplePickerDialog)base.PickerDialog;
			PeopleEditor peopleEditor = (PeopleEditor)peoplePickerDialog.EditorControl;
			return peopleEditor.SharePointGroup;
		}
	}
}
