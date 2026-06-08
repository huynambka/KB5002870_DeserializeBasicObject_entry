using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormASKPIPicking : Control, INamingContainer
{
	private CustomValidator asKpiValidator;

	private LiteralControl errorMessageControl;

	private LiteralControl ssoLoginMessageControl;

	private Table pickingControlTable;

	private DropDownList displayFolderDropDownList;

	private CheckBox includeChildCheckBox;

	private ListBox kpiListBox;

	private Hashtable displayFolderHashtable;

	private Hashtable kpiParentHashtable;

	private LiteralControl descriptionValue;

	private LiteralControl kpiValueValue;

	private LiteralControl goalValue;

	private Image statusIcon;

	private Image trendIcon;

	private LiteralControl parentIndicatorValue;

	private LiteralControl childIndicatorValue;

	private LiteralControl defaultTimeSliceValue;

	private string displayFolder = "";

	private string kpiName = "";

	private KPIConsts.ODCData connectionInfo;

	private KPIConsts.ASKPIData kpiData;

	private bool populated;

	public string DisplayFolder
	{
		get
		{
			return displayFolderDropDownList.SelectedValue;
		}
		set
		{
			if (displayFolderDropDownList == null || displayFolderDropDownList.Items.Count == 0)
			{
				displayFolder = value;
			}
			else
			{
				displayFolderDropDownList.SelectedValue = value;
			}
		}
	}

	public string KpiName
	{
		get
		{
			return kpiListBox.SelectedValue;
		}
		set
		{
			if (kpiListBox == null || kpiListBox.Items.Count == 0)
			{
				kpiName = value;
			}
			else
			{
				kpiListBox.SelectedValue = value;
			}
		}
	}

	public bool IncludeChildIndicators
	{
		get
		{
			return includeChildCheckBox.Checked;
		}
		set
		{
			includeChildCheckBox.Checked = value;
		}
	}

	public KPIConsts.ODCData ConnectionInfo
	{
		get
		{
			if (connectionInfo == null && ViewState["ConnectionInfo"] != null)
			{
				connectionInfo = (KPIConsts.ODCData)ViewState["ConnectionInfo"];
			}
			return connectionInfo;
		}
		set
		{
			if (KPIConsts.ODCData.Compare(ConnectionInfo, value) != 0)
			{
				resetData();
				connectionInfo = value;
			}
			ViewState["ConnectionInfo"] = connectionInfo;
			ViewState["displayFolder"] = null;
			ViewState["kpiParent"] = null;
		}
	}

	public KPIConsts.ASKPIData KpiData
	{
		get
		{
			if (kpiData == null)
			{
				populateKPIData(kpiListBox.SelectedValue);
			}
			return kpiData;
		}
		set
		{
			kpiData = value;
		}
	}

	private bool ConnectionInfoIsValid
	{
		get
		{
			if (ConnectionInfo != null && !string.IsNullOrEmpty(ConnectionInfo.ConnectionString))
			{
				return !string.IsNullOrEmpty(ConnectionInfo.Cube);
			}
			return false;
		}
	}

	protected override void CreateChildControls()
	{
		pickingControlTable = new Table();
		pickingControlTable.CellPadding = 5;
		pickingControlTable.CellSpacing = 0;
		pickingControlTable.CssClass = "ms-authoringcontrols";
		pickingControlTable.Attributes.Add("width", "100%");
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		LiteralControl child = new LiteralControl(StringResourceManager.GetString((LocStringId)2388) + " <span class=\"required\">*</span>");
		tableCell.Controls.Add(child);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		displayFolderDropDownList = new DropDownList();
		displayFolderDropDownList.ID = "DisplayFolderDropDown";
		displayFolderDropDownList.Width = 300;
		displayFolderDropDownList.Enabled = false;
		displayFolderDropDownList.SelectedIndexChanged += DisplayFolderDropDownList_SelectedIndexChanged;
		displayFolderDropDownList.AutoPostBack = true;
		displayFolderDropDownList.ToolTip = StringResourceManager.GetString((LocStringId)2388);
		tableCell.Controls.Add(displayFolderDropDownList);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		LiteralControl child2 = new LiteralControl(StringResourceManager.GetString((LocStringId)2389) + " <span class=\"required\">*</span>");
		tableCell.Controls.Add(child2);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		kpiListBox = new ListBox();
		kpiListBox.ID = "KpiListBox";
		kpiListBox.Width = 300;
		kpiListBox.Rows = 8;
		kpiListBox.AutoPostBack = true;
		kpiListBox.SelectedIndexChanged += KpiListBox_SelectedIndexChanged;
		kpiListBox.ToolTip = StringResourceManager.GetString((LocStringId)2389);
		tableCell.Controls.Add(kpiListBox);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		errorMessageControl = new LiteralControl();
		Panel panel = new Panel();
		panel.CssClass = "ms-error";
		panel.Controls.Add(errorMessageControl);
		tableCell.Controls.Add(panel);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		ssoLoginMessageControl = new LiteralControl();
		panel = new Panel();
		panel.CssClass = "ms-error";
		panel.Controls.Add(ssoLoginMessageControl);
		tableCell.Controls.Add(panel);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		asKpiValidator = new CustomValidator();
		asKpiValidator.ID = "AsKpiValidator";
		asKpiValidator.Display = ValidatorDisplay.Dynamic;
		asKpiValidator.ServerValidate += asKpiValidator_ServerValidate;
		tableCell.Controls.Add(asKpiValidator);
		tableRow = new TableRow();
		tableCell = new TableCell();
		includeChildCheckBox = new CheckBox();
		includeChildCheckBox.ID = "IncludeChildCheckBox";
		includeChildCheckBox.Checked = true;
		includeChildCheckBox.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2391));
		includeChildCheckBox.Enabled = false;
		tableCell.Controls.Add(includeChildCheckBox);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		LiteralControl child3 = new LiteralControl(StringResourceManager.GetString((LocStringId)2392));
		tableCell.Controls.Add(child3);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		LiteralControl child4 = new LiteralControl(StringResourceManager.GetString((LocStringId)2393));
		tableCell.Controls.Add(child4);
		descriptionValue = new LiteralControl();
		tableCell.Controls.Add(descriptionValue);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		LiteralControl child5 = new LiteralControl(StringResourceManager.GetString((LocStringId)2394));
		tableCell.Controls.Add(child5);
		kpiValueValue = new LiteralControl();
		tableCell.Controls.Add(kpiValueValue);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		LiteralControl child6 = new LiteralControl(StringResourceManager.GetString((LocStringId)2395));
		tableCell.Controls.Add(child6);
		goalValue = new LiteralControl();
		tableCell.Controls.Add(goalValue);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		LiteralControl child7 = new LiteralControl(StringResourceManager.GetString((LocStringId)2396));
		tableCell.Controls.Add(child7);
		statusIcon = new Image();
		statusIcon.EnableViewState = false;
		statusIcon.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "blank.gif");
		statusIcon.GenerateEmptyAlternateText = true;
		tableCell.Controls.Add(statusIcon);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		LiteralControl child8 = new LiteralControl(StringResourceManager.GetString((LocStringId)2397));
		tableCell.Controls.Add(child8);
		trendIcon = new Image();
		trendIcon.EnableViewState = false;
		trendIcon.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "blank.gif");
		trendIcon.GenerateEmptyAlternateText = true;
		tableCell.Controls.Add(trendIcon);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		LiteralControl child9 = new LiteralControl(StringResourceManager.GetString((LocStringId)2398));
		tableCell.Controls.Add(child9);
		parentIndicatorValue = new LiteralControl();
		tableCell.Controls.Add(parentIndicatorValue);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		LiteralControl child10 = new LiteralControl(StringResourceManager.GetString((LocStringId)2399));
		tableCell.Controls.Add(child10);
		childIndicatorValue = new LiteralControl();
		tableCell.Controls.Add(childIndicatorValue);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		LiteralControl child11 = new LiteralControl(StringResourceManager.GetString((LocStringId)2400));
		tableCell.Controls.Add(child11);
		defaultTimeSliceValue = new LiteralControl();
		tableCell.Controls.Add(defaultTimeSliceValue);
		tableRow.Cells.Add(tableCell);
		pickingControlTable.Rows.Add(tableRow);
		Controls.Add(new LiteralControl("<tr width=\"100%\"><td class=\"ms-formspacer\"></td><td width=\"100%\">"));
		Controls.Add(pickingControlTable);
		Controls.Add(new LiteralControl("</td></tr>"));
		base.CreateChildControls();
	}

	private void asKpiValidator_ServerValidate(object source, ServerValidateEventArgs args)
	{
		if (kpiListBox.Items.Count == 0)
		{
			args.IsValid = false;
			asKpiValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)2404);
		}
		else if (kpiListBox.SelectedIndex == -1)
		{
			args.IsValid = false;
			asKpiValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)2402);
		}
		else if (KpiData == null)
		{
			args.IsValid = false;
		}
		else
		{
			args.IsValid = true;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		populate();
		base.OnPreRender(e);
	}

	private void populate()
	{
		if (populated)
		{
			return;
		}
		EnsureChildControls();
		if (!ConnectionInfoIsValid && displayFolderDropDownList.Items.Count > 0)
		{
			resetData();
		}
		try
		{
			if (displayFolderDropDownList.Items.Count == 0)
			{
				if (ConnectionInfoIsValid)
				{
					displayFolderDropDownList.Enabled = true;
					if (displayFolderHashtable == null || kpiParentHashtable == null)
					{
						getDisplayFolderAndKpiParent();
					}
					if (displayFolderHashtable != null || displayFolderHashtable.Count > 0)
					{
						displayFolderDropDownList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2390), "AllKpis"));
						string[] array = new string[displayFolderHashtable.Keys.Count];
						displayFolderHashtable.Keys.CopyTo(array, 0);
						Array.Sort(array);
						for (int i = 0; i < array.Length; i = checked(i + 1))
						{
							if (!string.IsNullOrEmpty(array[i]) && array[i] != "AllKpis")
							{
								displayFolderDropDownList.Items.Add(new ListItem(array[i], array[i]));
							}
						}
						if (!string.IsNullOrEmpty(displayFolder) && displayFolderDropDownList.Items.FindByValue(displayFolder) != null)
						{
							displayFolderDropDownList.SelectedValue = displayFolder;
						}
						if (displayFolderDropDownList.Items.Count > 0)
						{
							populateKpiListBox(displayFolderDropDownList.SelectedValue);
						}
					}
				}
			}
			else if (kpiListBox.Items.Count == 0)
			{
				displayFolderDropDownList.Enabled = true;
				populateKpiListBox(displayFolderDropDownList.SelectedValue);
			}
			else if (kpiListBox.SelectedIndex > -1)
			{
				displayFolderDropDownList.Enabled = true;
				populateKPIData(kpiListBox.SelectedValue);
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendExceptionTag(946108514u, ULSCat.msoulscat_SPS_BusinessData, ex, "There is an error when retrieving KPI data during AS KPI creation.");
			HandleValidationError(ex);
		}
		populated = true;
	}

	protected void DisplayFolderDropDownList_SelectedIndexChanged(object objSender, EventArgs ea)
	{
		populateKpiListBox(((DropDownList)objSender).SelectedValue);
		((DropDownList)objSender).Focus();
	}

	protected void KpiListBox_SelectedIndexChanged(object objSender, EventArgs ea)
	{
		((ListBox)objSender).Focus();
	}

	private void getDisplayFolderAndKpiParent()
	{
		if (ViewState["displayFolder"] == null || ViewState["kpiParent"] == null)
		{
			try
			{
				KPIHelper.getASKPIInfo(ConnectionInfo, out displayFolderHashtable, out kpiParentHashtable);
				ViewState.Add("displayFolder", displayFolderHashtable);
				ViewState.Add("kpiParent", kpiParentHashtable);
				return;
			}
			catch (ArgumentException e)
			{
				HandleValidationError(e);
				return;
			}
		}
		displayFolderHashtable = (Hashtable)ViewState["displayFolder"];
		kpiParentHashtable = (Hashtable)ViewState["kpiParent"];
	}

	private void populateKPIData(string kpiName)
	{
		try
		{
			KpiData = KPIHelper.getASKPI(ConnectionInfo, kpiName);
		}
		catch (ArgumentException e)
		{
			HandleValidationError(e);
			return;
		}
		descriptionValue.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpiData.Description);
		kpiValueValue.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpiData.AsKpiValue);
		goalValue.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpiData.Goal);
		if (!string.IsNullOrEmpty(kpiData.Status))
		{
			try
			{
				double num = double.Parse(kpiData.Status, CultureInfo.CurrentCulture);
				double status = KPIHelper.NormalizedStatus(Convert.ToDouble(num, CultureInfo.CurrentCulture));
				statusIcon.ImageUrl = KPIHelper.getIconLink(status, "KPIDefault");
				statusIcon.AlternateText = KPIHelper.getStatusIconAltText(status);
			}
			catch (FormatException)
			{
				KpiData = null;
				errorMessageControl.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)2403));
				return;
			}
		}
		if (!string.IsNullOrEmpty(kpiData.Trend))
		{
			try
			{
				double num2 = double.Parse(kpiData.Trend, CultureInfo.CurrentCulture);
				double trend = KPIHelper.NormalizedTrend(Convert.ToDouble(num2, CultureInfo.CurrentCulture));
				trendIcon.ImageUrl = KPIHelper.getTrendIconLink(trend, "KPITrend");
				trendIcon.AlternateText = KPIHelper.getTrendIconAltText(trend);
			}
			catch (FormatException)
			{
				KpiData = null;
				errorMessageControl.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)2403));
				return;
			}
		}
		if (!string.IsNullOrEmpty(kpiData.ParentIndicator))
		{
			parentIndicatorValue.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpiData.ParentIndicator);
		}
		else
		{
			parentIndicatorValue.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2418));
		}
		if (kpiData.ChildIndicators > 0)
		{
			childIndicatorValue.Text = SPHttpUtility.HtmlEncode(kpiData.ChildIndicators.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			childIndicatorValue.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2418));
		}
		if (!string.IsNullOrEmpty(kpiData.DefaultTimeSlice))
		{
			defaultTimeSliceValue.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(kpiData.DefaultTimeSlice);
		}
		else
		{
			defaultTimeSliceValue.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2418));
		}
		includeChildCheckBox.Enabled = true;
	}

	private void populateKpiListBox(string displayFolder)
	{
		kpiListBox.Items.Clear();
		if (displayFolderHashtable == null || kpiParentHashtable == null)
		{
			getDisplayFolderAndKpiParent();
		}
		ArrayList arrayList = (ArrayList)displayFolderHashtable[displayFolder];
		if (arrayList != null && arrayList.Count != 0)
		{
			arrayList.Sort();
			for (int i = 0; i < arrayList.Count; i = checked(i + 1))
			{
				kpiListBox.Items.Add(new ListItem(arrayList[i].ToString(), arrayList[i].ToString()));
			}
			if (!string.IsNullOrEmpty(kpiName) && kpiListBox.Items.FindByValue(kpiName) != null)
			{
				kpiListBox.SelectedValue = kpiName;
				populateKPIData(kpiListBox.SelectedValue);
			}
		}
	}

	private void resetData()
	{
		if (displayFolderDropDownList != null)
		{
			displayFolderDropDownList.Items.Clear();
			displayFolderDropDownList.Enabled = false;
		}
		if (kpiListBox != null)
		{
			kpiListBox.Items.Clear();
		}
		includeChildCheckBox.Enabled = false;
		ViewState["displayFolder"] = null;
		ViewState["kpiParent"] = null;
		descriptionValue.Text = "";
		kpiValueValue.Text = "";
		goalValue.Text = "";
		statusIcon.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "blank.gif");
		trendIcon.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "blank.gif");
		defaultTimeSliceValue.Text = "";
	}

	private void HandleValidationError(ArgumentException e)
	{
		errorMessageControl.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(e.Message);
		Exception innerException = e.InnerException;
		SecureStoreCredentialsNotFoundException ex = (SecureStoreCredentialsNotFoundException)(object)((innerException is SecureStoreCredentialsNotFoundException) ? innerException : null);
		if (ex != null && ex.CredentialManagementUrl != null)
		{
			ssoLoginMessageControl.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2410), new object[1] { ex.CredentialManagementUrl }));
		}
	}

	protected override void OnInit(EventArgs e)
	{
		EnsureChildControls();
		base.OnInit(e);
	}
}
