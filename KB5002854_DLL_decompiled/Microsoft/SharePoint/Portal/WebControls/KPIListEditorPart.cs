using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class KPIListEditorPart : EditorPart
{
	private Table ToolPaneTable;

	private MessagePanel messagePanel;

	private DropDownList IconSetDropDown;

	private AssetUrlSelector KpiListPicker;

	private CheckBox ShowOnlyProblemsCheckBox;

	private CheckBox AlwaysFullToolBarCheckBox;

	private CheckBox HideToolbarCheckBox;

	private CheckBox showOnlyStatusIconCheckBox;

	private CheckBox displayMultipleIndicatorsCheckBox;

	private DropDownList kpisDropDown;

	private DropDownList columnsDropDown;

	private DropDownList hierarchyDropDown;

	private Label kpiDropDownLabel;

	private Label columnDropDownLabel;

	private Label hierarchyDropDownLabel;

	private Label membersToDisplayLabel;

	private PlaceHolder membersPlaceHolder;

	private AnalysisServicesFilterValuesPicker asPicker;

	private SpListFilterValuesPicker spPicker;

	private SPContentTypeId SharePointKpiCTID = new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA088402");

	private SPContentTypeId ASKpiCTID = new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA088404");

	private SPList currentKPIList;

	private SPListItem selectedKPIItem;

	private CubeDef selectedCube;

	private Dimension selectedDimension;

	private SPList CurrentKPIList
	{
		get
		{
			//IL_008f: Expected O, but got Unknown
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected O, but got Unknown
			if (currentKPIList == null)
			{
				try
				{
					if (KpiListPicker.AssetUrl != AssociatedWebPart.ListURL)
					{
						SPSite val = new SPSite(KPIHelper.GetAsAbsoluteUrl(KpiListPicker.AssetUrl));
						try
						{
							SPWeb val2 = val.OpenWeb();
							try
							{
								string asAbsoluteUrl = KPIHelper.GetAsAbsoluteUrl(KpiListPicker.AssetUrl);
								currentKPIList = KPIHelper.GetKpiList(val2, asAbsoluteUrl);
							}
							finally
							{
								((IDisposable)val2)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
					else
					{
						currentKPIList = AssociatedWebPart.KpiList;
					}
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(930115895u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "We can't get the KPI list from the webpart.  Exception {0}", ((Exception)(object)ex2).Message);
					currentKPIList = null;
					return currentKPIList;
				}
				catch (UnauthorizedAccessException)
				{
					ULS.SendTraceTag(1681221731u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "No permission on List Url: {0}.", KpiListPicker.AssetUrl);
					return currentKPIList;
				}
			}
			return currentKPIList;
		}
	}

	private SPListItem SelectedKPIItem
	{
		get
		{
			//IL_0054: Expected O, but got Unknown
			if (selectedKPIItem == null)
			{
				if (CurrentKPIList == null)
				{
					return null;
				}
				if (string.IsNullOrEmpty(kpisDropDown.SelectedValue))
				{
					return null;
				}
				string selectedValue = kpisDropDown.SelectedValue;
				try
				{
					selectedKPIItem = currentKPIList.GetItemById(Convert.ToInt32(selectedValue, CultureInfo.InvariantCulture));
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(947206251u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "We can't get the KPI list from the webpart. {0}", ((object)ex2).ToString());
					selectedKPIItem = null;
				}
				catch (ArgumentException ex3)
				{
					ULS.SendTraceTag(947206252u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "We can't get the KPI list from the webpart, probably because the item ID is invalid. ItemID: {0}. {1}", selectedValue, ex3.ToString());
					selectedKPIItem = null;
				}
			}
			return selectedKPIItem;
		}
	}

	private CubeDef SelectedCube
	{
		get
		{
			if (selectedCube == (CubeDef)null && SelectedKPIItem != null)
			{
				EnsureChildControls();
				string urlFromProperty = KPIHelper.GetUrlFromProperty(SelectedKPIItem, new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F"));
				if (!string.IsNullOrEmpty(urlFromProperty))
				{
					try
					{
						KPIHelper.OpenConnectionAndCube(KPIHelper.GetODCData(urlFromProperty), out var _, out selectedCube);
					}
					catch
					{
						selectedCube = null;
					}
				}
			}
			return selectedCube;
		}
	}

	private Dimension SelectedDimension
	{
		get
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (selectedDimension == (Dimension)null && SelectedKPIItem != null)
			{
				SPContentTypeId val = (SPContentTypeId)((SPItem)SelectedKPIItem)["ContentTypeId"];
				if (((SPContentTypeId)(ref val)).IsChildOf(ASKpiCTID))
				{
					CubeDef val2 = SelectedCube;
					if (val2 != (CubeDef)null)
					{
						EnsureChildControls();
						string selectedValue = columnsDropDown.SelectedValue;
						if (!string.IsNullOrEmpty(selectedValue))
						{
							selectedDimension = val2.Dimensions.Find(selectedValue);
						}
					}
				}
			}
			return selectedDimension;
		}
	}

	private string SelectedColumn => columnsDropDown.SelectedValue;

	private string SelectedHierarchy => hierarchyDropDown.SelectedValue;

	private KPIListWebPart AssociatedWebPart => (KPIListWebPart)(object)base.WebPartToEdit;

	public KPIListEditorPart()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Title = StringResourceManager.GetString((LocStringId)6034);
	}

	public override void SyncChanges()
	{
		EnsureChildControls();
		if (string.IsNullOrEmpty(AssociatedWebPart.ListURL))
		{
			KpiListPicker.DefaultOpenLocationUrl = SPControl.GetContextWeb(Context).Url;
		}
		else
		{
			KpiListPicker.DefaultOpenLocationUrl = AssociatedWebPart.ListURL;
			KpiListPicker.AssetUrl = AssociatedWebPart.ListURL;
		}
		if (IconSetDropDown.Items.FindByValue(AssociatedWebPart.IconPrefix) != null)
		{
			IconSetDropDown.SelectedValue = AssociatedWebPart.IconPrefix;
		}
		showOnlyStatusIconCheckBox.Checked = AssociatedWebPart.ShowOnlyStatusIcon;
		ShowOnlyProblemsCheckBox.Checked = AssociatedWebPart.ShowOnlyProblems;
		HideToolbarCheckBox.Checked = AssociatedWebPart.ToolbarHidden;
		AlwaysFullToolBarCheckBox.Checked = AssociatedWebPart.AlwaysShowFullToolbar;
		displayMultipleIndicatorsCheckBox.Checked = AssociatedWebPart.DisplayMultipleColumns;
		SetMultiColumnFilterControls();
	}

	public override bool ApplyChanges()
	{
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		EnsureChildControls();
		string assetUrl = KpiListPicker.AssetUrl;
		if (!KPIHelper.GetIsKpiList(assetUrl))
		{
			messagePanel.AddMessage(MessageKind.Error, StringResourceManager.GetString((LocStringId)6039));
			return false;
		}
		if (displayMultipleIndicatorsCheckBox.Checked)
		{
			if (SelectedKPIItem == null)
			{
				messagePanel.AddMessage(MessageKind.Error, StringResourceManager.GetString((LocStringId)6040));
				return false;
			}
			if (string.IsNullOrEmpty(SelectedColumn) || SelectedColumn == Guid.Empty.ToString("D"))
			{
				messagePanel.AddMessage(MessageKind.Error, StringResourceManager.GetString((LocStringId)6041));
				return false;
			}
			SPContentTypeId val = (SPContentTypeId)((SPItem)SelectedKPIItem)["ContentTypeId"];
			if (((SPContentTypeId)(ref val)).IsChildOf(ASKpiCTID))
			{
				if (string.IsNullOrEmpty(SelectedHierarchy))
				{
					messagePanel.AddMessage(MessageKind.Error, StringResourceManager.GetString((LocStringId)6042));
					return false;
				}
				if (asPicker.SelectedItems.Count == 0)
				{
					configurAsPicker(lookForPrevious: false);
					messagePanel.AddMessage(MessageKind.Error, StringResourceManager.GetString((LocStringId)6043));
					return false;
				}
			}
			else if (((SPContentTypeId)(ref val)).IsChildOf(SharePointKpiCTID) && spPicker.SelectedItems.Count == 0)
			{
				configurSpPicker(lookForPrevious: false);
				messagePanel.AddMessage(MessageKind.Error, StringResourceManager.GetString((LocStringId)6043));
				return false;
			}
		}
		AssociatedWebPart.ListURL = assetUrl;
		AssociatedWebPart.IconPrefix = IconSetDropDown.SelectedValue;
		if (AssociatedWebPart.ShowOnlyProblems != ShowOnlyProblemsCheckBox.Checked)
		{
			ViewState.Remove("ShowOnlyProblems");
		}
		AssociatedWebPart.ShowOnlyProblems = ShowOnlyProblemsCheckBox.Checked;
		AssociatedWebPart.ToolbarHidden = HideToolbarCheckBox.Checked;
		AssociatedWebPart.AlwaysShowFullToolbar = AlwaysFullToolBarCheckBox.Checked;
		AssociatedWebPart.ShowOnlyStatusIcon = showOnlyStatusIconCheckBox.Checked;
		if (displayMultipleIndicatorsCheckBox.Checked)
		{
			SPContentTypeId val2 = (SPContentTypeId)((SPItem)SelectedKPIItem)["ContentTypeId"];
			AssociatedWebPart.DisplayMultipleColumns = true;
			AssociatedWebPart.MultipleColumnsKpiId = ((SPItem)SelectedKPIItem).ID.ToString(CultureInfo.InvariantCulture);
			AssociatedWebPart.MultipleColumnsColumnName = SelectedColumn;
			if (((SPContentTypeId)(ref val2)).IsChildOf(ASKpiCTID))
			{
				AssociatedWebPart.MultipleColumnsHierarchyName = SelectedHierarchy;
				copyICollection(asPicker.SelectedItems, AssociatedWebPart.MultipleColumnsMembers);
				configurAsPicker(lookForPrevious: true);
			}
			else if (((SPContentTypeId)(ref val2)).IsChildOf(SharePointKpiCTID))
			{
				AssociatedWebPart.MultipleColumnsHierarchyName = "";
				copyICollection(spPicker.SelectedItems, AssociatedWebPart.MultipleColumnsMembers);
				configurSpPicker(lookForPrevious: true);
			}
		}
		else
		{
			AssociatedWebPart.DisplayMultipleColumns = false;
			AssociatedWebPart.MultipleColumnsKpiId = "";
			AssociatedWebPart.MultipleColumnsColumnName = "";
			AssociatedWebPart.MultipleColumnsHierarchyName = "";
			AssociatedWebPart.MultipleColumnsMembers.Clear();
		}
		return true;
	}

	protected override void CreateChildControls()
	{
		messagePanel = new MessagePanel();
		Controls.Add(messagePanel);
		ToolPaneTable = new Table();
		ToolPaneTable.CellSpacing = 0;
		ToolPaneTable.Attributes.Add("style", "border-width:0px;width:100%;border-collapse:collapse;");
		AddListUrlTextBox();
		AddChangeIconDropDown();
		AddShowOnlyStatusIconCheckBox();
		AddShowOnlyProblemsCheckBox();
		AddHideToolbarCheckBox();
		AddAlwaysFullToolbarCheckBox();
		AddDisplayMultipleIndicatorsColumns();
		AddKpisDropDownControl();
		AddColumnsDropDownControl();
		AddHierarchyDropDownControl();
		AddMembersToDisplay();
		Controls.Add(ToolPaneTable);
		base.CreateChildControls();
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (displayMultipleIndicatorsCheckBox.Checked)
		{
			if (SelectedKPIItem != null)
			{
				SPContentTypeId val = (SPContentTypeId)((SPItem)SelectedKPIItem)["ContentTypeId"];
				if (((SPContentTypeId)(ref val)).IsChildOf(SharePointKpiCTID))
				{
					if (membersPlaceHolder.Controls.Contains(asPicker))
					{
						membersPlaceHolder.Controls.Remove(asPicker);
					}
					goto IL_00bf;
				}
			}
			if (membersPlaceHolder.Controls.Contains(spPicker))
			{
				membersPlaceHolder.Controls.Remove(spPicker);
			}
		}
		else
		{
			membersPlaceHolder.Controls.Remove(spPicker);
			asPicker.Enabled = false;
		}
		goto IL_00bf;
		IL_00bf:
		base.OnPreRender(e);
	}

	protected void AddChangeIconDropDown()
	{
		IconSetDropDown = new DropDownList();
		KPIHelper.PopulateIconDropDown(IconSetDropDown);
		addToolPaneControl(StringResourceManager.GetString((LocStringId)6035), IconSetDropDown, insertDottedLine: false);
	}

	protected void AddListUrlTextBox()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		KpiListPicker = new AssetUrlSelector();
		KpiListPicker.ButtonType = ButtonType.Image;
		((Control)(object)KpiListPicker).ID = "KLTPKpiListTextBox";
		KpiListPicker.AutoPostBack = true;
		KpiListPicker.AssetUrlChanged += KpiListPicker_AssetUrlChanged;
		addToolPaneControl(StringResourceManager.GetString((LocStringId)6032), (Control)(object)KpiListPicker, insertDottedLine: false);
	}

	protected void AddShowOnlyProblemsCheckBox()
	{
		ShowOnlyProblemsCheckBox = new CheckBox();
		ShowOnlyProblemsCheckBox.ID = "KLTPShowOnlyProblemsCheckBox";
		ShowOnlyProblemsCheckBox.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6036));
		addToolPaneControl("", ShowOnlyProblemsCheckBox, insertDottedLine: false);
	}

	protected void AddShowOnlyStatusIconCheckBox()
	{
		showOnlyStatusIconCheckBox = new CheckBox();
		showOnlyStatusIconCheckBox.ID = "ShowOnlyStatusIcon";
		showOnlyStatusIconCheckBox.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6044));
		addToolPaneControl("", showOnlyStatusIconCheckBox, insertDottedLine: false);
	}

	protected void AddHideToolbarCheckBox()
	{
		HideToolbarCheckBox = new CheckBox();
		HideToolbarCheckBox.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6038));
		addToolPaneControl("", HideToolbarCheckBox, insertDottedLine: false);
	}

	protected void AddAlwaysFullToolbarCheckBox()
	{
		AlwaysFullToolBarCheckBox = new CheckBox();
		AlwaysFullToolBarCheckBox.ID = "KLTPAlwaysFullToolbarCheckBox";
		AlwaysFullToolBarCheckBox.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6037));
		addToolPaneControl("", AlwaysFullToolBarCheckBox, insertDottedLine: true);
	}

	protected void AddDisplayMultipleIndicatorsColumns()
	{
		displayMultipleIndicatorsCheckBox = new CheckBox();
		displayMultipleIndicatorsCheckBox.ID = "DisplayMultipleColumn";
		displayMultipleIndicatorsCheckBox.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6045));
		displayMultipleIndicatorsCheckBox.AutoPostBack = true;
		displayMultipleIndicatorsCheckBox.CheckedChanged += displayMultipleIndicatorsCheckBox_CheckedChanged;
		displayMultipleIndicatorsCheckBox.Enabled = false;
		addToolPaneControl("", displayMultipleIndicatorsCheckBox, insertDottedLine: false);
	}

	protected void AddKpisDropDownControl()
	{
		kpisDropDown = new DropDownList();
		kpisDropDown.ID = "KpisDropDown";
		kpisDropDown.AutoPostBack = true;
		kpisDropDown.Width = Unit.Pixel(176);
		kpisDropDown.SelectedIndexChanged += kpisDropDown_SelectedIndexChanged;
		kpiDropDownLabel = new Label();
		kpiDropDownLabel.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6046));
		addToolPaneControl(kpiDropDownLabel, kpisDropDown, insertDottedLine: false);
	}

	protected void AddColumnsDropDownControl()
	{
		columnsDropDown = new DropDownList();
		columnsDropDown.ID = "ColumnsDropDown";
		columnsDropDown.Width = Unit.Pixel(176);
		columnsDropDown.AutoPostBack = true;
		columnsDropDown.SelectedIndexChanged += columnsDropDown_SelectedIndexChanged;
		columnDropDownLabel = new Label();
		columnDropDownLabel.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6047));
		addToolPaneControl(columnDropDownLabel, columnsDropDown, insertDottedLine: false);
	}

	protected void AddHierarchyDropDownControl()
	{
		hierarchyDropDown = new DropDownList();
		hierarchyDropDown.ID = "HierarchyDropDown";
		hierarchyDropDown.AutoPostBack = true;
		hierarchyDropDown.Width = Unit.Pixel(176);
		hierarchyDropDown.SelectedIndexChanged += hierarchyDropDown_SelectedIndexChanged;
		hierarchyDropDownLabel = new Label();
		hierarchyDropDownLabel.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6048));
		addToolPaneControl(hierarchyDropDownLabel, hierarchyDropDown, insertDottedLine: false);
	}

	protected void AddMembersToDisplay()
	{
		asPicker = new AnalysisServicesFilterValuesPicker();
		asPicker.ID = "AsPicker";
		asPicker.Width = Unit.Pixel(176);
		asPicker.Enabled = false;
		spPicker = new SpListFilterValuesPicker();
		spPicker.ID = "SpPicker";
		spPicker.Width = Unit.Pixel(176);
		spPicker.Enabled = false;
		membersPlaceHolder = new PlaceHolder();
		membersPlaceHolder.Controls.Add(asPicker);
		membersPlaceHolder.Controls.Add(spPicker);
		membersToDisplayLabel = new Label();
		membersToDisplayLabel.Enabled = false;
		membersToDisplayLabel.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6049));
		addToolPaneControl(membersToDisplayLabel, membersPlaceHolder, insertDottedLine: false);
	}

	protected void PopulateMultiColumnControls()
	{
		EnsureChildControls();
		kpisDropDown.Items.Clear();
		kpisDropDown.Enabled = true;
		kpiDropDownLabel.Enabled = true;
		if (CurrentKPIList != null)
		{
			KPIHelper.PopulateSetOfKPIForFiltering(CurrentKPIList, kpisDropDown);
		}
		string multipleColumnsKpiId = AssociatedWebPart.MultipleColumnsKpiId;
		if (!string.IsNullOrEmpty(multipleColumnsKpiId) && kpisDropDown.Items.FindByValue(multipleColumnsKpiId) != null)
		{
			kpisDropDown.SelectedValue = multipleColumnsKpiId;
		}
		if (SelectedKPIItem != null)
		{
			PopulateColumnsDropDown(lookForPrevious: true);
		}
	}

	protected void PopulateColumnsDropDown(bool lookForPrevious)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		EnsureChildControls();
		columnsDropDown.Items.Clear();
		columnsDropDown.Enabled = true;
		columnDropDownLabel.Enabled = true;
		if (SelectedKPIItem != null)
		{
			columnsDropDown.Items.Add(new ListItem(string.Empty));
			KPIHelper.PopulateDimensionColumnDropdown(SelectedKPIItem, columnsDropDown);
		}
		if (lookForPrevious)
		{
			string multipleColumnsColumnName = AssociatedWebPart.MultipleColumnsColumnName;
			if (!string.IsNullOrEmpty(multipleColumnsColumnName) && multipleColumnsColumnName != Guid.Empty.ToString("D") && columnsDropDown.Items.FindByValue(multipleColumnsColumnName) != null)
			{
				columnsDropDown.SelectedValue = multipleColumnsColumnName;
			}
		}
		if (!string.IsNullOrEmpty(SelectedColumn) && SelectedColumn != Guid.Empty.ToString("D"))
		{
			SPContentTypeId val = (SPContentTypeId)((SPItem)SelectedKPIItem)["ContentTypeId"];
			if (((SPContentTypeId)(ref val)).IsChildOf(ASKpiCTID))
			{
				PopulateHierarchiesDropDown(lookForPrevious: true);
				return;
			}
			configurSpPicker(lookForPrevious: true);
			hierarchyDropDown.Enabled = false;
			hierarchyDropDownLabel.Enabled = false;
		}
	}

	protected void PopulateHierarchiesDropDown(bool lookForPrevious)
	{
		EnsureChildControls();
		hierarchyDropDown.Items.Clear();
		hierarchyDropDown.Enabled = true;
		hierarchyDropDownLabel.Enabled = true;
		if (SelectedDimension == (Dimension)null)
		{
			return;
		}
		KPIHelper.PopulateHierarchiesDropdown(SelectedDimension, hierarchyDropDown);
		if (lookForPrevious)
		{
			string multipleColumnsHierarchyName = AssociatedWebPart.MultipleColumnsHierarchyName;
			if (!string.IsNullOrEmpty(multipleColumnsHierarchyName) && hierarchyDropDown.Items.FindByValue(multipleColumnsHierarchyName) != null)
			{
				hierarchyDropDown.SelectedValue = multipleColumnsHierarchyName;
			}
		}
		if (!string.IsNullOrEmpty(SelectedHierarchy))
		{
			configurAsPicker(lookForPrevious: true);
		}
	}

	private void KpiListPicker_AssetUrlChanged(object sender, EventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		try
		{
			SPSite val = new SPSite(KPIHelper.GetAsAbsoluteUrl(KpiListPicker.AssetUrl));
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					string asAbsoluteUrl = KPIHelper.GetAsAbsoluteUrl(KpiListPicker.AssetUrl);
					currentKPIList = KPIHelper.GetKpiList(val2, asAbsoluteUrl);
					displayMultipleIndicatorsCheckBox.Checked = false;
					displayMultipleIndicatorsCheckBox.Enabled = false;
					SetMultiColumnFilterControls();
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException)
		{
			displayMultipleIndicatorsCheckBox.Checked = false;
			displayMultipleIndicatorsCheckBox.Enabled = false;
			messagePanel.AddMessage(MessageKind.Error, StringResourceManager.GetString((LocStringId)6039));
		}
	}

	private void addToolPaneControl(string label, Control newControl, bool insertDottedLine)
	{
		Label label2 = new Label();
		label2.Text = SPHttpUtility.HtmlEncode(label);
		addToolPaneControl(label2, newControl, insertDottedLine);
	}

	private void addToolPaneControl(Label label, Control newControl, bool insertDottedLine)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionHead\">"));
		tableCell.Controls.Add(label);
		tableCell.Controls.Add(new LiteralControl("</div>"));
		tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionBody\"><div class=\"UserControlGroup\"><nobr>"));
		tableCell.Controls.Add(newControl);
		tableCell.Controls.Add(new LiteralControl("</nobr></div></div>"));
		if (insertDottedLine)
		{
			tableCell.Controls.Add(new LiteralControl("<div style='width:100%' class='UserDottedLine'></div>"));
		}
		tableRow.Cells.Add(tableCell);
		ToolPaneTable.Rows.Add(tableRow);
	}

	private void resetAndDisableDropDowns()
	{
		kpisDropDown.Items.Clear();
		columnsDropDown.Items.Clear();
		hierarchyDropDown.Items.Clear();
		asPicker.SelectedItems.Clear();
		spPicker.SelectedItems.Clear();
		kpisDropDown.Enabled = false;
		kpiDropDownLabel.Enabled = false;
		columnsDropDown.Enabled = false;
		columnDropDownLabel.Enabled = false;
		hierarchyDropDown.Enabled = false;
		hierarchyDropDownLabel.Enabled = false;
		membersToDisplayLabel.Enabled = false;
		asPicker.Enabled = false;
		spPicker.Enabled = false;
	}

	private void kpisDropDown_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (SelectedKPIItem != null)
		{
			PopulateColumnsDropDown(lookForPrevious: false);
		}
		else
		{
			columnsDropDown.Items.Clear();
		}
		hierarchyDropDown.Items.Clear();
		asPicker.SelectedItems.Clear();
		spPicker.SelectedItems.Clear();
		hierarchyDropDown.Enabled = false;
		hierarchyDropDownLabel.Enabled = false;
		spPicker.Enabled = false;
		asPicker.Enabled = false;
		membersToDisplayLabel.Enabled = false;
	}

	private void columnsDropDown_SelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(SelectedColumn) && SelectedColumn != Guid.Empty.ToString("D"))
		{
			SPContentTypeId val = (SPContentTypeId)((SPItem)SelectedKPIItem)["ContentTypeId"];
			if (((SPContentTypeId)(ref val)).IsChildOf(ASKpiCTID))
			{
				selectedDimension = null;
				PopulateHierarchiesDropDown(lookForPrevious: false);
			}
			else if (((SPContentTypeId)(ref val)).IsChildOf(SharePointKpiCTID))
			{
				configurSpPicker(lookForPrevious: false);
			}
		}
		else
		{
			hierarchyDropDown.Enabled = false;
			hierarchyDropDown.Items.Clear();
			asPicker.Enabled = false;
			asPicker.SelectedItems.Clear();
			spPicker.Enabled = false;
			spPicker.SelectedItems.Clear();
		}
	}

	private void configurSpPicker(bool lookForPrevious)
	{
		spPicker.Configuration.ListUrl = KPIHelper.GetUrlFromProperty(SelectedKPIItem, new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F"));
		spPicker.Configuration.ViewGuid = new Guid((string)SelectedKPIItem[new Guid("2C7DB8AF-02B0-4177-B77F-15C942C08427")]);
		spPicker.Configuration.ValueFieldGuid = new Guid(SelectedColumn);
		spPicker.Configuration.MultiValue = true;
		spPicker.Enabled = true;
		membersToDisplayLabel.Enabled = true;
		spPicker.SelectedItems.Clear();
		if (membersPlaceHolder.Controls.Contains(asPicker))
		{
			membersPlaceHolder.Controls.Remove(asPicker);
		}
		if (lookForPrevious)
		{
			copyICollection(AssociatedWebPart.MultipleColumnsMembers, spPicker.SelectedItems);
		}
	}

	private void configurAsPicker(bool lookForPrevious)
	{
		asPicker.Configuration.OdcFile = KPIHelper.GetUrlFromProperty(SelectedKPIItem, new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F"));
		asPicker.Configuration.DimensionName = SelectedColumn;
		asPicker.Configuration.HierarchyName = SelectedHierarchy;
		asPicker.Enabled = true;
		membersToDisplayLabel.Enabled = true;
		if (membersPlaceHolder.Controls.Contains(spPicker))
		{
			membersPlaceHolder.Controls.Remove(spPicker);
		}
		if (lookForPrevious)
		{
			copyICollection(AssociatedWebPart.MultipleColumnsMembers, asPicker.SelectedItems);
		}
		else
		{
			asPicker.SelectedItems.Clear();
		}
	}

	private void hierarchyDropDown_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(SelectedHierarchy))
		{
			configurAsPicker(lookForPrevious: false);
			return;
		}
		asPicker.SelectedItems.Clear();
		asPicker.Enabled = false;
	}

	private void displayMultipleIndicatorsCheckBox_CheckedChanged(object sender, EventArgs e)
	{
		if (displayMultipleIndicatorsCheckBox.Checked)
		{
			PopulateMultiColumnControls();
		}
		else
		{
			resetAndDisableDropDowns();
		}
	}

	private static void copyICollection(ICollection<FilterValuePair> Source, ICollection<FilterValuePair> Destination)
	{
		Destination.Clear();
		foreach (FilterValuePair item in Source)
		{
			Destination.Add(item);
		}
	}

	private void SetMultiColumnFilterControls()
	{
		if (CurrentKPIList != null)
		{
			foreach (Kpi kpi in KpiFactory.GetKpis(CurrentKPIList))
			{
				if (kpi.SupportsFiltering)
				{
					displayMultipleIndicatorsCheckBox.Enabled = true;
					break;
				}
			}
		}
		if (displayMultipleIndicatorsCheckBox.Checked && CurrentKPIList != null)
		{
			if (kpisDropDown.Items.Count == 0 || kpisDropDown.SelectedIndex == -1)
			{
				PopulateMultiColumnControls();
			}
		}
		else
		{
			resetAndDisableDropDowns();
		}
	}
}
