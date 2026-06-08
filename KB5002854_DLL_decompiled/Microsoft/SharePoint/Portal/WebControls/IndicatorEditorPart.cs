using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class IndicatorEditorPart : EditorPart
{
	private const string ValidationGroup = "IndicatorToolPartValidators";

	private Table ToolPaneTable;

	private DropDownList IconSetDropDown;

	private AssetUrlSelector KpiListPicker;

	private DropDownList kpiListItemsList;

	private SPContentTypeId BaseContentTypeId = new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA0884");

	private CustomValidator assetUrlValidator;

	private CustomValidator itemIdValidator;

	private IndicatorWebpart AssociatedWebPart => (IndicatorWebpart)(object)base.WebPartToEdit;

	public override bool ApplyChanges()
	{
		EnsureChildControls();
		bool flag = true;
		Page.Validate("IndicatorToolPartValidators");
		foreach (IValidator validator in Page.GetValidators("IndicatorToolPartValidators"))
		{
			validator.Validate();
			flag = flag && validator.IsValid;
		}
		if (flag)
		{
			int kpiItemID = int.Parse(kpiListItemsList.SelectedValue, NumberStyles.Any, CultureInfo.InvariantCulture);
			AssociatedWebPart.ListURL = KpiListPicker.AssetUrl;
			AssociatedWebPart.KpiItemID = kpiItemID;
			AssociatedWebPart.IconPrefix = IconSetDropDown.SelectedValue;
		}
		return flag;
	}

	public override void SyncChanges()
	{
		EnsureChildControls();
		if (!string.IsNullOrEmpty(AssociatedWebPart.IconPrefix))
		{
			IconSetDropDown.SelectedValue = AssociatedWebPart.IconPrefix;
		}
		if (string.IsNullOrEmpty(AssociatedWebPart.ListURL))
		{
			KpiListPicker.DefaultOpenLocationUrl = SPControl.GetContextWeb(Context).Url;
		}
		else
		{
			KpiListPicker.DefaultOpenLocationUrl = AssociatedWebPart.ListURL;
			KpiListPicker.AssetUrl = AssociatedWebPart.ListURL;
		}
		PopulateKpis();
	}

	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		base.OnLoad(e);
	}

	private void PopulateKpis()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		kpiListItemsList.Items.Clear();
		SPSite val = new SPSite(KPIHelper.GetAsAbsoluteUrl(KpiListPicker.AssetUrl));
		try
		{
			SPWeb val2 = val.OpenWeb();
			try
			{
				string asAbsoluteUrl = KPIHelper.GetAsAbsoluteUrl(KpiListPicker.AssetUrl);
				SPList kpiList = KPIHelper.GetKpiList(val2, asAbsoluteUrl);
				if (kpiList == null)
				{
					kpiListItemsList.Enabled = false;
					return;
				}
				List<int> kpiListItemIds = KPIHelper.GetKpiListItemIds(kpiList);
				foreach (int item in kpiListItemIds)
				{
					SPListItem itemById = kpiList.GetItemById(item);
					SPContentTypeId id = itemById.ContentType.Id;
					if (((SPContentTypeId)(ref id)).IsChildOf(BaseContentTypeId))
					{
						kpiListItemsList.Items.Add(new ListItem(itemById.Title, ((SPItem)itemById).ID.ToString(CultureInfo.InvariantCulture)));
					}
				}
				string text = AssociatedWebPart.KpiItemID.ToString(CultureInfo.InvariantCulture);
				if (kpiListItemsList.Items.FindByValue(text) != null)
				{
					kpiListItemsList.SelectedValue = text;
				}
				else
				{
					int num = asAbsoluteUrl.IndexOf('?');
					if (num != -1)
					{
						string text2 = asAbsoluteUrl.Substring(num).TrimStart('?');
						string[] array = text2.Split('&');
						string text3 = null;
						string[] array2 = array;
						foreach (string text4 in array2)
						{
							if (text4.StartsWith("ID=", StringComparison.OrdinalIgnoreCase))
							{
								text3 = text4.Substring(3);
								break;
							}
						}
						if (kpiListItemsList.Items.FindByValue(text3) != null)
						{
							kpiListItemsList.SelectedValue = text3;
						}
					}
				}
				kpiListItemsList.Enabled = true;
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

	protected override void CreateChildControls()
	{
		ToolPaneTable = new Table();
		Controls.Add(ToolPaneTable);
		ToolPaneTable.CellSpacing = 0;
		ToolPaneTable.Attributes.Add("style", "border-width:0px;width:100%;border-collapse:collapse;");
		AddListUrlPicker();
		AddKpiListItemsList();
		AddChangeIconDropDown();
		base.CreateChildControls();
	}

	protected void AddChangeIconDropDown()
	{
		IconSetDropDown = new DropDownList();
		IconSetDropDown.ID = "ITPIconDropdown";
		IconSetDropDown.Width = Unit.Pixel(176);
		KPIHelper.PopulateIconDropDown(IconSetDropDown);
		addToolPaneControl(StringResourceManager.GetString((LocStringId)6035), IconSetDropDown);
	}

	protected void AddKpiListItemsList()
	{
		kpiListItemsList = new DropDownList();
		kpiListItemsList.ID = "ITPItemIdTextBox";
		kpiListItemsList.Width = Unit.Pixel(176);
		itemIdValidator = new CustomValidator();
		itemIdValidator.ID = "ItemValidator";
		itemIdValidator.ValidationGroup = "IndicatorToolPartValidators";
		itemIdValidator.Display = ValidatorDisplay.Dynamic;
		itemIdValidator.EnableClientScript = false;
		itemIdValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)6055);
		itemIdValidator.ServerValidate += delegate(object sender, ServerValidateEventArgs args)
		{
			args.IsValid = int.TryParse(kpiListItemsList.SelectedValue, NumberStyles.Any, CultureInfo.InvariantCulture, out var _);
		};
		Panel panel = new Panel();
		Panel panel2 = new Panel();
		panel.Controls.Add(kpiListItemsList);
		panel2.Controls.Add(itemIdValidator);
		Panel panel3 = new Panel();
		panel3.Controls.Add(panel);
		panel3.Controls.Add(panel2);
		addToolPaneControl(StringResourceManager.GetString((LocStringId)6076), panel3);
	}

	protected void AddListUrlPicker()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		KpiListPicker = new AssetUrlSelector();
		KpiListPicker.ButtonType = ButtonType.Image;
		((Control)(object)KpiListPicker).ID = "ITPListUrlTextBox";
		KpiListPicker.AutoPostBack = true;
		KpiListPicker.AssetUrlChanged += KpiListPicker_AssetUrlChanged;
		assetUrlValidator = new CustomValidator();
		assetUrlValidator.ID = "UrlValidator";
		assetUrlValidator.ValidationGroup = "IndicatorToolPartValidators";
		assetUrlValidator.Display = ValidatorDisplay.Dynamic;
		assetUrlValidator.EnableClientScript = false;
		assetUrlValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)6039);
		assetUrlValidator.ServerValidate += delegate(object sender, ServerValidateEventArgs args)
		{
			args.IsValid = KPIHelper.GetIsKpiList(KpiListPicker.AssetUrl);
		};
		Panel panel = new Panel();
		Panel panel2 = new Panel();
		panel.Controls.Add((Control)(object)KpiListPicker);
		panel2.Controls.Add(assetUrlValidator);
		Panel panel3 = new Panel();
		panel3.Controls.Add(panel);
		panel3.Controls.Add(panel2);
		addToolPaneControl(StringResourceManager.GetString((LocStringId)6075), panel3);
	}

	protected override void OnPreRender(EventArgs e)
	{
		Title = StringResourceManager.GetString((LocStringId)6074);
		base.OnPreRender(e);
	}

	private void addToolPaneControl(string label, Control newControl)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionHead\">"));
		Label label2 = new Label();
		label2.Text = SPHttpUtility.HtmlEncode(label);
		tableCell.Controls.Add(label2);
		tableCell.Controls.Add(new LiteralControl("</div>"));
		tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionBody\"><div class=\"UserControlGroup\">"));
		tableCell.Controls.Add(newControl);
		tableCell.Controls.Add(new LiteralControl("</div></div>"));
		tableCell.Controls.Add(new LiteralControl("<div style='width:100%' class='UserDottedLine'></div>"));
		tableRow.Cells.Add(tableCell);
		ToolPaneTable.Rows.Add(tableRow);
	}

	private void KpiListPicker_AssetUrlChanged(object sender, EventArgs e)
	{
		PopulateKpis();
	}
}
