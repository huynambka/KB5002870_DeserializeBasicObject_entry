using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SelectCustomFieldsForProjectPrioritiesPage : PJWebPage
{
	protected ItemSwapper idModifyCFItemSwapper;

	private Guid departmentUID;

	private CustomFieldDataSet cfs;

	private ArrayList betaItems = new ArrayList();

	protected override PWAMasterPageType PWAMasterPage => PWAMasterPageType.PWADlg;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			ProcessParameters();
			InitItemSwapperModifyCF();
		}
		LogUserEngagement("SelectCustomFieldsForProjectPriorities");
	}

	private void InitItemSwapperModifyCF()
	{
		idModifyCFItemSwapper.ShowRemoveAllButton = false;
		idModifyCFItemSwapper.ShowBetaUpDownButtons = false;
		idModifyCFItemSwapper.ShowRestoreAllButton = true;
		idModifyCFItemSwapper.DisplaySelectedItemText = true;
		idModifyCFItemSwapper.ListWidth = "15em";
		idModifyCFItemSwapper.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("OPTIMIZER_CONSTRAINTS_FROM_CF_ALPHA_LIST_LABEL"));
		idModifyCFItemSwapper.LblAlphaList.Attributes.Add("accesskey", "$");
		idModifyCFItemSwapper.LblAlphaList.ToolTip = PJUtility.GetLocalizedString("OPTIMIZER_CONSTRAINTS_FROM_CF_ALPHA_LIST_TOOLTIP");
		idModifyCFItemSwapper.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("OPTIMIZER_CONSTRAINTS_FROM_CF_BETA_LIST_LABEL"));
		idModifyCFItemSwapper.LblBetaList.Attributes.Add("accesskey", "$");
		idModifyCFItemSwapper.LblBetaList.ToolTip = PJUtility.GetLocalizedString("OPTIMIZER_CONSTRAINTS_FROM_CF_BETA_LIST_TOOLTIP");
		idModifyCFItemSwapper.BtnRestoreAll.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TEXT");
		idModifyCFItemSwapper.BtnRestoreAll.Attributes.Add("accesskey", "$");
		idModifyCFItemSwapper.BtnRestoreAll.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TOOLTIP"));
		idModifyCFItemSwapper.BtnRestoreItem.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TEXT");
		idModifyCFItemSwapper.BtnRestoreItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TOOLTIP"));
		idModifyCFItemSwapper.BtnRemoveItem.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TEXT");
		idModifyCFItemSwapper.BtnRemoveItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TOOLTIP"));
		cfs = PJContext.Current.PSI.CustomFieldsWebService.ReadCustomFieldsByEntity2(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId));
		idModifyCFItemSwapper.BetaSelect.DataSource = PopulateModifyCFCustomFieldsBetaSelect();
		idModifyCFItemSwapper.AlphaSelect.DataSource = PopulateModifyCFCustomFieldsAlphaSelect();
		idModifyCFItemSwapper.TrackBetaListChanges = true;
	}

	private DataTable PopulateModifyCFCustomFieldsAlphaSelect()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Fixed", typeof(bool)));
		CustomFieldDataSet.CustomFieldsDataTable customFieldsDataTable = ReadRequiredTaskCustomFields();
		if (customFieldsDataTable == null)
		{
			return dataTable;
		}
		for (int i = 0; i < customFieldsDataTable.Rows.Count; i++)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = customFieldsDataTable[i].MD_PROP_UID;
			dataRow[1] = customFieldsDataTable[i].MD_PROP_NAME;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private CustomFieldDataSet.CustomFieldsDataTable ReadRequiredTaskCustomFields()
	{
		CustomFieldDataSet.CustomFieldsDataTable customFieldsDataTable = new CustomFieldDataSet.CustomFieldsDataTable();
		betaItems.Sort();
		foreach (CustomFieldDataSet.CustomFieldsRow row in cfs.CustomFields.Rows)
		{
			if (betaItems.BinarySearch(row.MD_PROP_UID) < 0 && (row.MD_PROP_TYPE_ENUM == 9 || row.MD_PROP_TYPE_ENUM == 15) && (row.IsMD_PROP_DEPARTMENT_UIDNull() || row.MD_PROP_DEPARTMENT_UID == departmentUID))
			{
				customFieldsDataTable.ImportRow(row);
			}
		}
		return customFieldsDataTable;
	}

	private DataTable PopulateModifyCFCustomFieldsBetaSelect()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Fixed", typeof(bool)));
		if (cfs == null)
		{
			return dataTable;
		}
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = null;
		for (int i = 0; i < betaItems.Count; i++)
		{
			customFieldsRow = cfs.CustomFields.FindByMD_PROP_UID((Guid)betaItems[i]);
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = betaItems[i].ToString();
			dataRow[1] = ((customFieldsRow == null) ? PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_FIELD") : customFieldsRow.MD_PROP_NAME.ToString());
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private void ProcessParameters()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string qS = GetQS("DepartmentUid");
			departmentUID = (string.IsNullOrEmpty(qS) ? Guid.Empty : new Guid(qS));
			qS = GetQS("CFUids");
			if (qS.Length > 0)
			{
				string[] array = qS.Split(',');
				for (int i = 0; i < array.Length; i++)
				{
					Guid guid = new Guid(array[i]);
					betaItems.Add(guid);
				}
			}
		}
		catch (Exception)
		{
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PAGE_LOAD_FAILURE"));
		}
	}
}
