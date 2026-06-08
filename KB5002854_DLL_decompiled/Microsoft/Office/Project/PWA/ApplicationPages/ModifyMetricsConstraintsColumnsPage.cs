using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class ModifyMetricsConstraintsColumnsPage : PJWebPage
{
	protected enum DialogType
	{
		Undefined = -1,
		Totals,
		Constraints
	}

	protected ItemSwapper idModifyConstraintsItemSwapper;

	protected Label idModifyConstraintsLbl;

	protected Guid _hardConstraintUID = Guid.Empty;

	private Guid departmentUID;

	private Guid analysisUID;

	protected DialogType _mode = DialogType.Undefined;

	private CustomFieldDataSet cfs;

	private ArrayList betaItems = new ArrayList();

	protected string _wrnMessage = string.Empty;

	private bool forPlanner;

	protected override PWAMasterPageType PWAMasterPage => PWAMasterPageType.PWADlg;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		AddClientIDReferences();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			ProcessParameters();
			SetupPage();
			InitItemSwapperModifyConstraints();
		}
		LogUserEngagement("ModifyMetricsConstraintsColumns");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idModifyConstraintsLbl);
	}

	private void InitItemSwapperModifyConstraints()
	{
		idModifyConstraintsItemSwapper.ShowRemoveAllButton = false;
		idModifyConstraintsItemSwapper.ShowBetaUpDownButtons = true;
		idModifyConstraintsItemSwapper.ShowRestoreAllButton = true;
		idModifyConstraintsItemSwapper.DisplaySelectedItemText = true;
		idModifyConstraintsItemSwapper.ListWidth = "15em";
		switch (_mode)
		{
		case DialogType.Totals:
			idModifyConstraintsItemSwapper.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("OPTIMIZER_MODIFY_METRICS_CONSTRAINTS_COLUMNS_ALPHA_LIST_LABEL_TOTALS"));
			idModifyConstraintsItemSwapper.LblAlphaList.ToolTip = PJUtility.GetLocalizedString("OPTIMIZER_MODIFY_METRICS_CONSTRAINTS_COLUMNS_ALPHA_LIST_TOOLTIP_TOTALS");
			idModifyConstraintsItemSwapper.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("OPTIMIZER_MODIFY_METRICS_CONSTRAINTS_COLUMNS_BETA_LIST_LABEL_TOTALS"));
			idModifyConstraintsItemSwapper.LblBetaList.ToolTip = PJUtility.GetLocalizedString("OPTIMIZER_MODIFY_METRICS_CONSTRAINTS_COLUMNS_BETA_LIST_TOOLTIP_TOTALS");
			break;
		case DialogType.Constraints:
			idModifyConstraintsItemSwapper.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("OPTIMIZER_MODIFY_METRICS_CONSTRAINTS_COLUMNS_ALPHA_LIST_LABEL_CONSTRAINTS"));
			idModifyConstraintsItemSwapper.LblAlphaList.ToolTip = PJUtility.GetLocalizedString("OPTIMIZER_MODIFY_METRICS_CONSTRAINTS_COLUMNS_ALPHA_LIST_TOOLTIP_CONSTRAINTS");
			idModifyConstraintsItemSwapper.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("OPTIMIZER_MODIFY_METRICS_CONSTRAINTS_COLUMNS_BETA_LIST_LABEL_CONSTRAINTS"));
			idModifyConstraintsItemSwapper.LblBetaList.ToolTip = PJUtility.GetLocalizedString("OPTIMIZER_MODIFY_METRICS_CONSTRAINTS_COLUMNS_BETA_LIST_TOOLTIP_CONSTRAINTS");
			break;
		default:
			throw new ProjectServerUnauthorizedAccessException();
		}
		idModifyConstraintsItemSwapper.LblAlphaList.Attributes.Add("accesskey", "$");
		idModifyConstraintsItemSwapper.LblBetaList.Attributes.Add("accesskey", "$");
		idModifyConstraintsItemSwapper.BtnRestoreAll.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TEXT");
		idModifyConstraintsItemSwapper.BtnRestoreAll.Attributes.Add("accesskey", "$");
		idModifyConstraintsItemSwapper.BtnRestoreAll.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TOOLTIP"));
		idModifyConstraintsItemSwapper.BtnRestoreItem.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TEXT");
		idModifyConstraintsItemSwapper.BtnRestoreItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TOOLTIP"));
		idModifyConstraintsItemSwapper.BtnRemoveItem.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TEXT");
		idModifyConstraintsItemSwapper.BtnRemoveItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TOOLTIP"));
		cfs = PJContext.Current.PSI.CustomFieldsWebService.ReadCustomFieldsByEntity2(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId));
		idModifyConstraintsItemSwapper.BetaSelect.DataSource = PopulateModifyConstraintsCustomFieldsBetaSelect();
		idModifyConstraintsItemSwapper.AlphaSelect.DataSource = PopulateModifyConstraintsCustomFieldsAlphaSelect();
		idModifyConstraintsItemSwapper.TrackBetaListChanges = true;
	}

	private DataTable PopulateModifyConstraintsCustomFieldsAlphaSelect()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Fixed", typeof(bool)));
		CustomFieldDataSet.CustomFieldsDataTable customFieldsDataTable = ReadProjectCustomFields();
		if (customFieldsDataTable == null)
		{
			return dataTable;
		}
		if (_mode.Equals(DialogType.Constraints))
		{
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFieldsDataTable.FindByMD_PROP_UID(_hardConstraintUID);
			if (customFieldsRow != null)
			{
				customFieldsDataTable.Rows.Remove(customFieldsRow);
				customFieldsDataTable.AcceptChanges();
			}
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

	private CustomFieldDataSet.CustomFieldsDataTable ReadProjectCustomFields()
	{
		CustomFieldDataSet.CustomFieldsDataTable customFieldsDataTable = new CustomFieldDataSet.CustomFieldsDataTable();
		betaItems.Sort();
		foreach (CustomFieldDataSet.CustomFieldsRow row in cfs.CustomFields.Rows)
		{
			if (betaItems.BinarySearch(row.MD_PROP_UID) < 0 && (row.MD_PROP_TYPE_ENUM == 9 || row.MD_PROP_TYPE_ENUM == 15) && (row.IsMD_PROP_DEPARTMENT_UIDNull() || row.MD_PROP_DEPARTMENT_UID == departmentUID) && (!_mode.Equals(DialogType.Constraints) || row.IsMD_LOOKUP_TABLE_UIDNull()))
			{
				customFieldsDataTable.ImportRow(row);
			}
		}
		return customFieldsDataTable;
	}

	private DataTable PopulateModifyConstraintsCustomFieldsBetaSelect()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Fixed", typeof(bool)));
		if (_mode.Equals(DialogType.Totals))
		{
			DataTable dataTable2 = base.PjContext.PSI.PWAWebService.OptimizerReadOptimizerAnalysisMetrics(analysisUID, 0, 0);
			for (int i = 0; i < dataTable2.Rows.Count; i++)
			{
				Guid guid = (Guid)dataTable2.Rows[i]["METRIC_UID"];
				if (!(guid == Planner.MetricUidAdditionalResourcesCost) || forPlanner)
				{
					CustomFieldDataSet.CustomFieldsRow customFieldsRow = ((cfs != null) ? cfs.CustomFields.FindByMD_PROP_UID(guid) : null);
					DataRow dataRow = dataTable.NewRow();
					dataRow[0] = guid.ToString();
					if (guid == Optimizer.MetricUidStrategicValue || guid == Optimizer.MetricUidProjectsSelected || guid == Planner.MetricUidAdditionalResourcesCost)
					{
						dataRow[1] = dataTable2.Rows[i]["METRIC_NAME"].ToString();
						dataRow[2] = true;
					}
					else
					{
						dataRow[1] = ((customFieldsRow == null) ? PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_FIELD") : customFieldsRow.MD_PROP_NAME.ToString());
						dataRow[2] = false;
					}
					dataTable.Rows.Add(dataRow);
					betaItems.Add(guid);
				}
			}
		}
		if (_mode.Equals(DialogType.Constraints))
		{
			if (cfs == null)
			{
				return dataTable;
			}
			CustomFieldDataSet.CustomFieldsRow customFieldsRow2 = cfs.CustomFields.FindByMD_PROP_UID(_hardConstraintUID);
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = _hardConstraintUID.ToString();
			dataRow[1] = ((customFieldsRow2 == null) ? PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_FIELD") : customFieldsRow2.MD_PROP_NAME.ToString());
			dataRow[2] = true;
			dataTable.Rows.Add(dataRow);
			_wrnMessage = string.Format(CultureInfo.CurrentCulture, PJUtility.GetLocalizedString("OPTIMIZER_MODIFY_CONSTRAINTS_WARNING"), new object[1] { dataRow[1] });
			for (int j = 0; j < betaItems.Count; j++)
			{
				customFieldsRow2 = cfs.CustomFields.FindByMD_PROP_UID((Guid)betaItems[j]);
				dataRow = dataTable.NewRow();
				dataRow[0] = betaItems[j].ToString();
				dataRow[1] = ((customFieldsRow2 == null) ? PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_FIELD") : customFieldsRow2.MD_PROP_NAME.ToString());
				dataRow[2] = false;
				dataTable.Rows.Add(dataRow);
			}
		}
		return dataTable;
	}

	private void SetupPage()
	{
		switch (_mode)
		{
		case DialogType.Totals:
			idModifyConstraintsLbl.Text = PJUtility.GetLocalizedString("OPTIMIZER_MODIFY_METRICS_CONSTRAINTS_COLUMNS_TOTALS_DESCRIPTION");
			break;
		case DialogType.Constraints:
			idModifyConstraintsLbl.Text = PJUtility.GetLocalizedString("OPTIMIZER_MODIFY_METRICS_CONSTRAINTS_COLUMNS_CONSTRAINTS_DESCRIPTION");
			break;
		default:
			throw new ProjectServerUnauthorizedAccessException();
		}
	}

	private void ProcessParameters()
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string qS = GetQS("mode");
			if (!((Control)(object)this).Page.IsPostBack)
			{
				_mode = DialogType.Constraints;
				short result = 1;
				if (!string.IsNullOrEmpty(qS) && short.TryParse(qS, out result))
				{
					_mode = (DialogType)result;
				}
			}
			qS = GetQS("forPlanner");
			forPlanner = !string.IsNullOrEmpty(qS);
			qS = GetQS("AnalysisUid");
			analysisUID = new Guid(qS);
			qS = GetQS("DepartmentUid");
			departmentUID = (string.IsNullOrEmpty(qS) ? Guid.Empty : new Guid(qS));
			if (!_mode.Equals(DialogType.Constraints))
			{
				return;
			}
			qS = GetQS("hardConstraintUID");
			_hardConstraintUID = new Guid(qS);
			qS = GetQS("ConstraintsUids");
			if (qS.Length <= 0)
			{
				return;
			}
			string[] array = qS.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				Guid guid = new Guid(array[i]);
				if (!(guid == _hardConstraintUID))
				{
					betaItems.Add(guid);
				}
			}
		}
		catch (Exception)
		{
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_GENERIC_ACCESS_DENIED_PAGE"));
		}
	}
}
