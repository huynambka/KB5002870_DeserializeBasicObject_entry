using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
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
public class DriverDetailsPage : PJWebPage, IPostBackEventHandler
{
	protected PageProperty idPageProperty;

	protected InputFormSection idFormSectionNameAndDescription;

	protected InputFormSection idFormSectionImpact;

	protected InputFormSection idFormSectionDepartments;

	protected HtmlTable impactPlaceHolder;

	protected HtmlTextArea[] impacts;

	protected TextBox idName;

	protected HtmlTextArea idDescription;

	protected string driverName;

	protected string driverNameTruncated;

	protected bool driverIsNew;

	protected DriverDataSet dsDriverDataSet;

	protected LookupTableDataSet ltds;

	protected HtmlInputHidden idError;

	protected HtmlInputHidden idOperation;

	protected HtmlInputHidden idDataSet;

	protected HtmlInputHidden idDepartmentUids;

	protected HtmlInputHidden idXmlDataSet;

	protected TreePickerDropper DepartmentTreePicker;

	protected string origProjectName;

	protected string origProjectDescription;

	protected RadioButton idStatusActive;

	protected RadioButton idStatusInactive;

	private Hashtable htImpactStatements;

	private Guid driverUid;

	protected string currency;

	protected string sDepartmentNames;

	protected string sDepartmentUids;

	internal override ClientApi? JsApiType => ClientApi.AddModifyDriver;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.DriverDetails;
		}
	}

	protected bool IsDriverLocked
	{
		get
		{
			if (driverUid == Guid.Empty || dsDriverDataSet == null)
			{
				return false;
			}
			return dsDriverDataSet.Driver[0].DRIVER_IS_USED_IN_PRIORITIZATION;
		}
	}

	protected bool IsDriverUsedInAnalysis
	{
		get
		{
			if (driverUid == Guid.Empty || dsDriverDataSet == null)
			{
				return false;
			}
			return dsDriverDataSet.Driver[0].DRIVER_IS_USED_IN_ANALYSIS;
		}
	}

	private void FillControls()
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		idName.MaxLength = 255;
		if (driverIsNew)
		{
			driverNameTruncated = string.Empty;
			idPageProperty.Title = PJUtility.GetLocalizedString("OPTIMIZER_DRIVERDETAILS_PAGE_TITLE_NEW");
		}
		else
		{
			base.PjContext.TryPSITag(1446231u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				if (!((Control)(object)this).Page.IsPostBack)
				{
					dsDriverDataSet = psi.DriverWebService.ReadDriver(driverUid);
					idXmlDataSet.Value = GetDriverDataSet();
				}
				else
				{
					RebuildDataSetFromXml();
				}
			}, delegate(PSI psi, PSClientError errors)
			{
				if (errors.HasErrors)
				{
					PSErrorInfo[] allErrors = errors.GetAllErrors();
					for (int i = 0; i < allErrors.Length; i++)
					{
						HtmlInputHidden htmlInputHidden = idError;
						htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[i].ErrId + ",";
					}
				}
			}, () => false);
			if (dsDriverDataSet == null || dsDriverDataSet.Driver.Count == 0)
			{
				throw new SPException(PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_GENERAL_ITEM_DOES_NOT_EXISTS"));
			}
			if (driverUid != Guid.Empty)
			{
				DriverDataSet.DriverRow row = dsDriverDataSet.Driver[0];
				if (!((Control)(object)this).Page.IsPostBack)
				{
					idName.Text = PSDataTable.GetColumnAsString(row, "DRIVER_NAME");
					idDescription.Value = PSDataTable.GetColumnAsString(row, "DRIVER_DESCRIPTION");
					idStatusActive.Checked = PSDataTable.GetColumnAsBoolean(row, "DRIVER_IS_ACTIVE");
					idStatusInactive.Checked = !idStatusActive.Checked;
				}
				origProjectName = PSDataTable.GetColumnAsString(row, "DRIVER_NAME");
				origProjectDescription = PSDataTable.GetColumnAsString(row, "DRIVER_DESCRIPTION");
				driverName = origProjectName;
				driverNameTruncated = ((driverName.Length > 255) ? (driverName.Substring(0, 255) + "...") : driverName);
				idPageProperty.Title = string.Format(CultureInfo.InvariantCulture, PJUtility.GetLocalizedString("OPTIMIZER_DRIVERDETAILS_PAGE_TITLE_EDIT"), new object[1] { driverNameTruncated });
				htImpactStatements = new Hashtable();
				foreach (DriverDataSet.DriverImpactStatementsRow driverImpactStatement in dsDriverDataSet.DriverImpactStatements)
				{
					htImpactStatements.Add(driverImpactStatement.LT_STRUCT_UID, driverImpactStatement.DESCRIPTION);
				}
			}
		}
		idDescription.Attributes.Add("onkeyup", string.Format(CultureInfo.InvariantCulture, "EnforceMaxLength(this, {0}, false)", new object[1] { 1000 }));
		BuildImpactControl();
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		if (!base.PjContext.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageDrivers))
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		string qS = GetQS("driverUid");
		if (string.IsNullOrEmpty(qS))
		{
			driverIsNew = true;
			driverUid = Guid.Empty;
		}
		else
		{
			driverIsNew = false;
			driverUid = new Guid(qS);
		}
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ADDMODIFYDRIVER");
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon();
		AddClientIDReferences();
		FillControls();
		InitDepartments();
		((Control)(object)this).Page.DataBind();
		LogUserEngagement("AddModifyDriver");
	}

	private void InitRibbon()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		InitRibbon(RibbonTab.Ribbon_Tabs_AddModifyDrivers_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_AddModifyDrivers_Home }, null);
		List<IRibbonCommand> list = new List<IRibbonCommand>();
		list.Add((IRibbonCommand)new SPRibbonPostBackCommand("SaveDriver", (IPostBackEventHandler)this));
		SPRibbonScriptManager val = new SPRibbonScriptManager();
		val.RegisterHandleCommandFunction((Control)(object)this, "handleCommand", (IEnumerable<IRibbonCommand>)list);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.portfoliomanagers.js"), false);
	}

	private void InitDepartments()
	{
		currency = base.PjContext.ServerCurrency;
		List<string> list = new List<string>();
		ArrayList arrayList = new ArrayList();
		if (dsDriverDataSet != null && dsDriverDataSet.Driver.Count > 0)
		{
			DriverDataSet.DriverDepartmentsRow[] driverDepartmentsRows = dsDriverDataSet.Driver[0].GetDriverDepartmentsRows();
			DriverDataSet.DriverDepartmentsRow[] array = driverDepartmentsRows;
			foreach (DriverDataSet.DriverDepartmentsRow driverDepartmentsRow in array)
			{
				list.Add(driverDepartmentsRow.DEPARTMENT_NAME);
				arrayList.Add(driverDepartmentsRow.DEPARTMENT_UID);
			}
			list.Sort();
			sDepartmentNames = PSDBUtility.EnumerableToString(list, ", ");
			sDepartmentUids = PSDBUtility.EnumerableToString(arrayList, ";");
		}
		DepartmentTreePicker.TargetDivID = "idDivDepartmentTree";
		DepartmentTreePicker.FieldName = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_DEPARTMENT_LABEL");
		DepartmentTreePicker.Model = new TreePickerLookupTableModelDropper("idDivDepartmentTree", LookupTables.DEPARTMENTS_LT_UID);
		DepartmentTreePicker.SelectionMode = SelectionModel.MultiSelectWithOkCancel;
		DepartmentTreePicker.SelectionOptions = SelectionOptions.AllNodes;
		DepartmentTreePicker.Preselected = arrayList;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("idDivDepartmentTree", "txtDepartment");
		CustomFieldUtil.WriteDefaultTreePickerCallback(((Control)(object)this).Page, dictionary, base.PjContext);
		ScriptLink.RegisterOnDemand((Page)(object)this, PJUtility.PWALibraryPath("ps.core.js"), false);
	}

	private void BuildImpactControl()
	{
		ltds = PJContext.Current.PSI.LookupTableWebService.ReadLookupTablesByUids(new Guid[1] { LookupTables.PROJECT_IMPACT_LT_UID }, autoCheckOut: false, base.PjContext.LanguageCulture.LCID);
		int num = 0;
		impacts = new HtmlTextArea[ltds.LookupTableTrees.Count];
		foreach (LookupTableDataSet.LookupTableTreesRow lookupTableTree in ltds.LookupTableTrees)
		{
			impactPlaceHolder.Rows.Add(new HtmlTableRow());
			impactPlaceHolder.Rows[num * 2].Cells.Add(new HtmlTableCell());
			Literal literal = new Literal();
			literal.Text = SPHttpUtility.HtmlEncode(lookupTableTree.LT_VALUE_TEXT);
			impactPlaceHolder.Rows[num * 2].Cells[0].Controls.Add(literal);
			impactPlaceHolder.Rows[num * 2].Cells[0].Style.Add(HtmlTextWriterStyle.BackgroundColor, "#" + string.Format(CultureInfo.InvariantCulture, "{0:x}", new object[1] { lookupTableTree.LT_VALUE_DEFAULT_BACK_COLOR }));
			impactPlaceHolder.Rows[num * 2].Cells[0].Style.Add(HtmlTextWriterStyle.Color, "#" + string.Format(CultureInfo.InvariantCulture, "{0:x}", new object[1] { lookupTableTree.LT_VALUE_DEFAULT_FORE_COLOR }));
			impactPlaceHolder.Rows[num * 2].Cells[0].Style.Add(HtmlTextWriterStyle.PaddingTop, "3px");
			impactPlaceHolder.Rows[num * 2].Cells[0].Style.Add(HtmlTextWriterStyle.PaddingLeft, "3px");
			impactPlaceHolder.Rows[num * 2].Cells[0].Style.Add(HtmlTextWriterStyle.PaddingBottom, "3px");
			impactPlaceHolder.Rows.Add(new HtmlTableRow());
			impactPlaceHolder.Rows[num * 2 + 1].Cells.Add(new HtmlTableCell());
			impacts[num] = new HtmlTextArea();
			impacts[num].Attributes.Add("cols", "55");
			impacts[num].Attributes.Add("aria-label", lookupTableTree.LT_VALUE_TEXT);
			impacts[num].Style.Add(HtmlTextWriterStyle.Height, "70");
			impacts[num].Style.Add(HtmlTextWriterStyle.BorderStyle, "solid 1px");
			impacts[num].Style.Add(HtmlTextWriterStyle.BorderColor, "#" + string.Format(CultureInfo.InvariantCulture, "{0:x}", new object[1] { lookupTableTree.LT_VALUE_DEFAULT_BACK_COLOR }));
			impacts[num].ID = "textarea" + num.ToString(CultureInfo.InvariantCulture);
			impacts[num].Attributes.Add("onkeyup", string.Format(CultureInfo.InvariantCulture, "EnforceMaxLength(this, {0}, true)", new object[1] { 1000 }));
			impacts[num].Rows = 5;
			if (!driverIsNew && htImpactStatements.ContainsKey(lookupTableTree.LT_STRUCT_UID))
			{
				impacts[num].Value = Convert.ToString(htImpactStatements[lookupTableTree.LT_STRUCT_UID], CultureInfo.InvariantCulture);
			}
			impactPlaceHolder.Rows[num * 2 + 1].Cells[0].Controls.Add(impacts[num]);
			string innerHtml = string.Format(CultureInfo.CurrentCulture, PJUtility.GetLocalizedString("OPTIMIZER_DRIVERDETAILS_DRIVER_HINT_3"), new object[1] { lookupTableTree.LT_VALUE_TEXT });
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("label");
			htmlGenericControl.InnerHtml = innerHtml;
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.Display, "none");
			htmlGenericControl.Attributes.Add("for", impacts[num].ClientID);
			impactPlaceHolder.Rows[num * 2 + 1].Cells[0].Controls.Add(htmlGenericControl);
			num++;
		}
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idName);
		AddClientIDReference(idDescription);
		AddClientIDReference(idStatusActive);
		AddClientIDReference(idStatusInactive);
		AddClientIDReference(idError);
		AddClientIDReference(idOperation);
		AddClientIDReference(idDataSet);
		AddClientIDReference(idDepartmentUids);
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		SPRibbonPostBackEvent val = SPRibbonPostBackCommand.DeserializePostBackEvent(eventArgument);
		string id;
		if ((id = val.Id) != null && id == "SaveDriver")
		{
			SaveDriverDetails();
		}
	}

	private void SaveDriverDetails()
	{
		((Control)(object)this).Page.Validate();
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		base.PjContext.TryPSITag(1446232u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			Guid dRIVER_UID = (driverIsNew ? PSUtility.NewSequentialUid() : driverUid);
			DriverDataSet.DriverRow driverRow;
			if (driverIsNew)
			{
				dsDriverDataSet = new DriverDataSet();
				driverRow = dsDriverDataSet.Driver.NewDriverRow();
				driverRow.DRIVER_UID = dRIVER_UID;
			}
			else
			{
				driverRow = dsDriverDataSet.Driver[0];
			}
			driverRow.DRIVER_NAME = PJUtility.RemoveUnsafeControlCharacters(idName.Text.Trim());
			driverRow.DRIVER_DESCRIPTION = PJUtility.RemoveUnsafeControlCharacters(idDescription.Value.Trim());
			driverRow.DRIVER_IS_ACTIVE = idStatusActive.Checked;
			if (driverIsNew)
			{
				dsDriverDataSet.Driver.AddDriverRow(driverRow);
			}
			for (int i = 0; i < ltds.LookupTableTrees.Count; i++)
			{
				LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = ltds.LookupTableTrees[i];
				DriverDataSet.DriverImpactStatementsRow driverImpactStatementsRow = null;
				if (!driverIsNew)
				{
					driverImpactStatementsRow = dsDriverDataSet.DriverImpactStatements.FindByDRIVER_UIDPROJECT_IMPACT_CF_UIDLT_STRUCT_UID(dRIVER_UID, CustomField.PROJECT_IMPACT_MD_PROP_UID, lookupTableTreesRow.LT_STRUCT_UID);
				}
				if (driverImpactStatementsRow == null)
				{
					if (string.IsNullOrEmpty(impacts[i].Value))
					{
						continue;
					}
					driverImpactStatementsRow = dsDriverDataSet.DriverImpactStatements.NewDriverImpactStatementsRow();
					driverImpactStatementsRow.DRIVER_UID = dRIVER_UID;
					driverImpactStatementsRow.PROJECT_IMPACT_CF_UID = CustomField.PROJECT_IMPACT_MD_PROP_UID;
					driverImpactStatementsRow.LT_STRUCT_UID = lookupTableTreesRow.LT_STRUCT_UID;
					dsDriverDataSet.DriverImpactStatements.AddDriverImpactStatementsRow(driverImpactStatementsRow);
				}
				driverImpactStatementsRow.DESCRIPTION = PJUtility.RemoveUnsafeControlCharacters(impacts[i].Value);
			}
			string[] array = (string.IsNullOrEmpty(idDepartmentUids.Value) ? new string[0] : idDepartmentUids.Value.TrimEnd(';').Split(';'));
			List<Guid> list = new List<Guid>();
			string[] array2 = array;
			foreach (string g in array2)
			{
				list.Add(new Guid(g));
			}
			if (driverIsNew)
			{
				foreach (Guid item in list)
				{
					AddRowToDriverDepartmentsTable(dRIVER_UID, item);
				}
			}
			else
			{
				List<Guid> list2 = new List<Guid>();
				foreach (DriverDataSet.DriverDepartmentsRow driverDepartment in dsDriverDataSet.DriverDepartments)
				{
					if (!list.Contains(driverDepartment.DEPARTMENT_UID))
					{
						list2.Add(driverDepartment.DEPARTMENT_UID);
					}
				}
				foreach (Guid item2 in list)
				{
					DriverDataSet.DriverDepartmentsRow driverDepartmentsRow2 = dsDriverDataSet.DriverDepartments.FindByDRIVER_UIDDEPARTMENT_UID(dRIVER_UID, item2);
					if (driverDepartmentsRow2 == null)
					{
						AddRowToDriverDepartmentsTable(dRIVER_UID, item2);
					}
				}
				foreach (Guid item3 in list2)
				{
					dsDriverDataSet.DriverDepartments.FindByDRIVER_UIDDEPARTMENT_UID(dRIVER_UID, item3)?.Delete();
				}
			}
			if (driverIsNew)
			{
				psi.DriverWebService.CreateDriver(dsDriverDataSet);
			}
			else
			{
				psi.DriverWebService.UpdateDriver(dsDriverDataSet);
			}
			base.PjContext.RedirectPWAPage("PortfolioStrategy/Drivers.aspx");
		}, delegate(PSI psi, PSClientError errors)
		{
			PSErrorInfo[] allErrors = errors.GetAllErrors();
			Dictionary<int, int> dictionary = new Dictionary<int, int>(allErrors.Length);
			for (int i = 0; i < allErrors.Length; i++)
			{
				if (!dictionary.ContainsKey((int)allErrors[i].ErrId))
				{
					HtmlInputHidden htmlInputHidden = idError;
					htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[i].ErrId + ",";
					dictionary.Add((int)allErrors[i].ErrId, 1);
				}
			}
		}, () => false);
	}

	private void AddRowToDriverDepartmentsTable(Guid driverUid, Guid departmentUid)
	{
		DriverDataSet.DriverDepartmentsRow driverDepartmentsRow = dsDriverDataSet.DriverDepartments.NewDriverDepartmentsRow();
		driverDepartmentsRow.DRIVER_UID = driverUid;
		driverDepartmentsRow.DEPARTMENT_UID = departmentUid;
		dsDriverDataSet.DriverDepartments.AddDriverDepartmentsRow(driverDepartmentsRow);
	}

	private string GetDriverDataSet()
	{
		if (dsDriverDataSet == null)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		dsDriverDataSet.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	private void RebuildDataSetFromXml()
	{
		string value = idDataSet.Value;
		dsDriverDataSet = new DriverDataSet();
		if (value.Length > 0)
		{
			using (StringReader reader = new StringReader(value))
			{
				dsDriverDataSet.ReadXml(reader);
				dsDriverDataSet.AcceptChanges();
			}
		}
	}
}
