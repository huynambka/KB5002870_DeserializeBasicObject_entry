using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.ClientOM;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class PrioritizationPropertiesPage : AnalysisWizardPage
{
	protected PageProperty idPageProperty;

	protected InputFormSection idFormSectionNameDescription;

	protected InputFormSection idFormSectionDepartments;

	protected InputFormSection idFormSectionDrivers;

	protected TextBox idName;

	protected HtmlTextArea idDescription;

	protected ItemSwapper itemSwapperDrivers;

	protected HtmlInputHidden idError;

	protected HtmlInputHidden idDepartmentUid;

	protected HtmlInputHidden idDepartmentName;

	protected HtmlInputHidden idCurrentBetaValues;

	protected HtmlInputHidden idDepartmentChanged;

	protected HtmlInputHidden idDisplayConfirmation;

	protected HtmlInputHidden idOrigXmlPrioritization;

	protected HtmlInputHidden idOrigXmlPrioritizationEntities;

	protected HtmlInputHidden idOrigXmlDriverRelations;

	protected TreePickerDropper DepartmentTreePicker;

	protected Panel lockedExplanation;

	protected Label idPrioritizationContainsInactiveDrivers;

	protected RadioButton idTypeCalculated;

	protected RadioButton idTypeManual;

	protected DriverPrioritizationDataSet dsDriversPrioritization;

	protected DriverDataSet dsDrivers;

	protected Guid prioritizationUid;

	protected string prioritizationName;

	private bool editMode;

	protected bool bPrioritizationIsManual;

	protected bool bPrioritizationIsComplete;

	protected bool bDisplayConfirmation;

	protected Guid departmentUid;

	protected string departmentName;

	protected string currency;

	internal override ClientApi? JsApiType => ClientApi.AddModifyPrioritization;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.PrioritizationProperties;
		}
	}

	protected bool IsLocked
	{
		get
		{
			if (dsDriversPrioritization != null)
			{
				return dsDriversPrioritization.Prioritization[0].PRIORITIZATION_IS_USED_IN_ANALYSIS;
			}
			return false;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ADDMODIFYPRIORITIZATION");
		currency = base.PjContext.ServerCurrency;
		departmentName = string.Empty;
		AddClientIDReferences();
		ProcessParameters();
		InitControls();
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon();
		InitTreePicker();
		FillControls();
		((Control)(object)this).Page.DataBind();
		LogUserEngagement("AddModifyPrioritization");
	}

	private void InitRibbon()
	{
		RibbonItem[] trimmedItems = (bPrioritizationIsManual ? new RibbonItem[1] { RibbonItem.Ribbon_Tabs_AddModifyPrioritization_Home_Navigate_ReviewPriorities } : null);
		InitRibbon(RibbonTab.Ribbon_Tabs_AddModifyPrioritization_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_AddModifyPrioritization_Home }, null, trimmedItems);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.portfoliomanagers.js"), false);
	}

	private static DriverDataSet.DriverDataTable GetDriversByDepartment(DriverDataSet driverDataSet, Guid departmentUid)
	{
		DriverDataSet.DriverDataTable driverDataTable = (DriverDataSet.DriverDataTable)driverDataSet.Driver.Copy();
		foreach (DriverDataSet.DriverRow item in driverDataSet.Driver)
		{
			if (!item.DRIVER_IS_ACTIVE)
			{
				DriverDataSet.DriverRow row = driverDataTable.FindByDRIVER_UID(item.DRIVER_UID);
				driverDataTable.Rows.Remove(row);
				continue;
			}
			foreach (DriverDataSet.DriverDepartmentsRow driverDepartment in driverDataSet.DriverDepartments)
			{
				bool flag = false;
				if (driverDepartment.DRIVER_UID == item.DRIVER_UID)
				{
					if (departmentUid != Guid.Empty)
					{
						DriverDataSet.DriverDepartmentsRow driverDepartmentsRow2 = driverDataSet.DriverDepartments.FindByDRIVER_UIDDEPARTMENT_UID(driverDepartment.DRIVER_UID, departmentUid);
						if (driverDepartmentsRow2 == null)
						{
							DriverDataSet.DriverRow row2 = driverDataTable.FindByDRIVER_UID(item.DRIVER_UID);
							driverDataTable.Rows.Remove(row2);
							flag = true;
						}
					}
					else
					{
						DriverDataSet.DriverRow row3 = driverDataTable.FindByDRIVER_UID(item.DRIVER_UID);
						driverDataTable.Rows.Remove(row3);
						flag = true;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		return driverDataTable;
	}

	private void ProcessParameters()
	{
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string qS = GetQS("prioritizationUid");
			bDisplayConfirmation = GetQSNumber("dc") == 1;
			prioritizationUid = ((qS.Length == 0) ? Guid.Empty : new Guid(qS));
			if (prioritizationUid != Guid.Empty)
			{
				dsDriversPrioritization = base.PjContext.PSI.DriverWebService.ReadPrioritization(prioritizationUid);
				if (dsDriversPrioritization.Prioritization.Count == 0)
				{
					throw new ProjectServerUnauthorizedAccessException();
				}
				bPrioritizationIsComplete = dsDriversPrioritization.Prioritization[0].PRIORITIZATION_IS_COMPLETE;
				DriverPrioritizationDataSet.PrioritizationRow prioritizationRow = (DriverPrioritizationDataSet.PrioritizationRow)dsDriversPrioritization.Prioritization.Rows[0];
				bPrioritizationIsManual = prioritizationRow.PRIORITIZATION_IS_MANUAL;
				idTypeManual.Checked = bPrioritizationIsManual;
				idTypeCalculated.Checked = !idTypeManual.Checked;
				prioritizationName = dsDriversPrioritization.Prioritization[0].PRIORITIZATION_NAME;
				idName.Text = prioritizationName;
				idDescription.Value = (dsDriversPrioritization.Prioritization[0].IsPRIORITIZATION_DESCRIPTIONNull() ? string.Empty : dsDriversPrioritization.Prioritization[0].PRIORITIZATION_DESCRIPTION);
				editMode = true;
				idPageProperty.Title = string.Format(PJUtility.GetLocalizedString("OPTIMIZER_PRIORITIZATION_PROPERTIES_PAGE_TITLE_EDIT"), (prioritizationName.Length > 255) ? (prioritizationName.Substring(0, 255) + "...") : prioritizationName);
				if (!string.IsNullOrEmpty(idDepartmentUid.Value))
				{
					departmentUid = new Guid(idDepartmentUid.Value);
					departmentName = idDepartmentName.Value;
				}
				else if (dsDriversPrioritization != null && !dsDriversPrioritization.Prioritization[0].IsDEPARTMENT_UIDNull() && !dsDriversPrioritization.Prioritization[0].IsDEPARTMENT_NAMENull() && (!((Control)(object)this).Page.IsPostBack || !string.IsNullOrEmpty(idDepartmentUid.Value)))
				{
					departmentUid = dsDriversPrioritization.Prioritization[0].DEPARTMENT_UID;
					departmentName = dsDriversPrioritization.Prioritization[0].DEPARTMENT_NAME;
				}
			}
			else
			{
				editMode = false;
				idPageProperty.Title = PJUtility.GetLocalizedString("OPTIMIZER_PRIORITIZATION_PROPERTIES_PAGE_TITLE_NEW");
				if (!string.IsNullOrEmpty(idDepartmentUid.Value))
				{
					departmentUid = new Guid(idDepartmentUid.Value);
					departmentName = idDepartmentName.Value;
				}
				bPrioritizationIsManual = idTypeManual.Checked;
			}
		}
		catch (Exception)
		{
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PAGE_LOAD_FAILURE"));
		}
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idError);
		AddClientIDReference(idDepartmentUid);
		AddClientIDReference(idDepartmentName);
		AddClientIDReference(idCurrentBetaValues);
		AddClientIDReference(idDepartmentChanged);
		AddClientIDReference(idDepartmentChanged);
		AddClientIDReference(idDisplayConfirmation);
		AddClientIDReference(idName);
		AddClientIDReference(idDescription);
		AddClientIDReference(idTypeCalculated);
		AddClientIDReference(idTypeManual);
	}

	private void InitControls()
	{
		lockedExplanation.Visible = IsLocked;
		idName.MaxLength = 255;
		itemSwapperDrivers.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("OPTIMIZER_PRIORITIZATION_PROPERTIES_DRIVERS_SWAPPER_ALPHA_LIST_TITLE"));
		itemSwapperDrivers.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("OPTIMIZER_PRIORITIZATION_PROPERTIES_DRIVERS_SWAPPER_BETA_LIST_TITLE"));
		itemSwapperDrivers.DisplaySelectedItemText = true;
		itemSwapperDrivers.BetaListMaxItems = 15;
		idDescription.Attributes.Add("onkeyup", string.Format(CultureInfo.InvariantCulture, "EnforceMaxLength(this, {0})", new object[1] { 1000 }));
		idTypeManual.AutoPostBack = false;
		idTypeManual.Attributes.Add("onclick", "SetManualPrioritizationType(true);");
		idTypeCalculated.AutoPostBack = false;
		idTypeCalculated.Attributes.Add("onclick", "SetManualPrioritizationType(false);");
		if (editMode)
		{
			idTypeCalculated.Enabled = false;
			idTypeManual.Enabled = false;
		}
	}

	private void FillControls()
	{
		dsDrivers = base.PjContext.PSI.DriverWebService.ReadDriverList();
		DriverDataSet.DriverDataTable driversByDepartment = GetDriversByDepartment(dsDrivers, departmentUid);
		DriverDataSet.DriverDataTable driverDataTable = new DriverDataSet.DriverDataTable();
		if (!((Control)(object)this).Page.IsPostBack && editMode)
		{
			foreach (DriverDataSet.DriverRow row in dsDrivers.Driver.Rows)
			{
				DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntriesRow = dsDriversPrioritization.PrioritizationEntries.FindByPRIORITIZATION_UIDDRIVER_UID(prioritizationUid, row.DRIVER_UID);
				if (prioritizationEntriesRow != null)
				{
					UpdateAlphaAndBetaSources(driversByDepartment, driverDataTable, row.DRIVER_UID);
				}
			}
			idOrigXmlPrioritization.Value = GetPrioritizationXml();
			idOrigXmlPrioritizationEntities.Value = GetPrioritizationEntitiesXml();
			idOrigXmlDriverRelations.Value = GetDriverRelationsXml();
		}
		else if (((Control)(object)this).Page.IsPostBack)
		{
			idDepartmentChanged.Value = "1";
			if (!string.IsNullOrEmpty(idCurrentBetaValues.Value))
			{
				string[] array = idCurrentBetaValues.Value.Split(',');
				for (int i = 0; i < array.Length; i++)
				{
					Guid driverUid = new Guid(array[i]);
					UpdateAlphaAndBetaSources(driversByDepartment, driverDataTable, driverUid);
				}
			}
		}
		if (departmentUid != Guid.Empty)
		{
			idDepartmentUid.Value = departmentUid.ToString();
		}
		ItemSwapper.SetSortedSource(driversByDepartment, "DRIVER_NAME", itemSwapperDrivers.AlphaSelect);
		itemSwapperDrivers.AlphaSelect.DataSource = driversByDepartment;
		itemSwapperDrivers.AlphaSelect.DataTextField = "DRIVER_NAME";
		itemSwapperDrivers.AlphaSelect.DataValueField = "DRIVER_UID";
		ItemSwapper.SetSortedSource(driverDataTable, "DRIVER_NAME", itemSwapperDrivers.BetaSelect);
		itemSwapperDrivers.BetaSelect.DataSource = driverDataTable;
		itemSwapperDrivers.BetaSelect.DataTextField = "DRIVER_NAME";
		itemSwapperDrivers.BetaSelect.DataValueField = "DRIVER_UID";
	}

	private void UpdateAlphaAndBetaSources(DriverDataSet.DriverDataTable alphaSource, DriverDataSet.DriverDataTable betaSource, Guid driverUid)
	{
		DriverDataSet.DriverRow driverRow = dsDrivers.Driver.FindByDRIVER_UID(driverUid);
		if (driverRow != null)
		{
			if (!driverRow.DRIVER_IS_ACTIVE)
			{
				driverRow.DRIVER_NAME = PJUtility.GetLocalizedString("SHARED_INACTIVE_ITEM_PREAMBLE_TEXT") + driverRow.DRIVER_NAME;
				idPrioritizationContainsInactiveDrivers.Visible = true;
			}
			betaSource.ImportRow(driverRow);
			DriverDataSet.DriverRow driverRow2 = alphaSource.FindByDRIVER_UID(driverUid);
			if (driverRow2 != null)
			{
				alphaSource.Rows.Remove(driverRow2);
			}
		}
	}

	private void InitTreePicker()
	{
		DepartmentTreePicker.TargetDivID = "idDivDepartmentTree";
		DepartmentTreePicker.FieldName = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_DEPARTMENT_LABEL");
		DepartmentTreePicker.Model = new TreePickerLookupTableModelDropper("idDivDepartmentTree", LookupTables.DEPARTMENTS_LT_UID);
		DepartmentTreePicker.SelectionMode = SelectionModel.SingleSelect;
		DepartmentTreePicker.SelectionOptions = SelectionOptions.AllNodes;
		if (departmentUid != Guid.Empty)
		{
			DepartmentTreePicker.Preselected = new ArrayList();
			DepartmentTreePicker.Preselected.Add(departmentUid);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("idDivDepartmentTree", "txtDepartment");
		CustomFieldUtil.WriteDefaultTreePickerCallback(((Control)(object)this).Page, dictionary, base.PjContext);
	}

	private string GetPrioritizationXml()
	{
		if (!editMode)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
		dsDriversPrioritization.Prioritization.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	private string GetPrioritizationEntitiesXml()
	{
		if (!editMode)
		{
			return string.Empty;
		}
		string empty = string.Empty;
		if (dsDriversPrioritization.PrioritizationEntries.Count == 0)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
		dsDriversPrioritization.PrioritizationEntries.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	private string GetDriverRelationsXml()
	{
		if (!editMode)
		{
			return string.Empty;
		}
		string empty = string.Empty;
		if (dsDriversPrioritization.DriverRelations.Count == 0)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
		dsDriversPrioritization.DriverRelations.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected override string ProcessCallback(string arg)
	{
		return new PrioritizationPropertiesCallBack().ProcessCallBack(arg);
	}
}
