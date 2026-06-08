using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class ListUrlEditor : FilterPropertyEditorControl<SpListFilterWebPart>
{
	private AssetUrlSelector assetPicker;

	private CustomValidator pickerValidator;

	private CustomValidator listUrlValidator;

	public string SelectedUrl
	{
		get
		{
			EnsureChildControls();
			return assetPicker.AssetUrl;
		}
	}

	public event EventHandler ListChanged;

	public ListUrlEditor()
		: base(WCUtil.Text(htmlEncode: false, (LocStringId)2178))
	{
		base.DisableWhenConnected = true;
	}

	private void OnListChanged()
	{
		if (this.ListChanged != null)
		{
			this.ListChanged(this, null);
		}
	}

	protected override void CreateChildControls()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		Panel panel = new Panel();
		panel.Attributes.Add("NOWRAP", string.Empty);
		panel.Style.Add("white-space", "nowrap");
		Controls.Add(panel);
		assetPicker = new AssetUrlSelector();
		((Control)(object)assetPicker).ID = "assetPicker";
		assetPicker.ButtonType = ButtonType.Image;
		assetPicker.PickerButtonImage = "/_layouts/images/ListPicker.gif";
		assetPicker.AutoPostBack = true;
		assetPicker.AllowExternalUrls = false;
		assetPicker.ValidateUrl = true;
		assetPicker.PickerTextBoxWidth = Unit.Pixel(176);
		assetPicker.AssetUrlChanged += delegate
		{
			OnListChanged();
		};
		panel.Controls.Add((Control)(object)assetPicker);
		panel.Controls.Add(CustomPropertyEditorControlBase.CreateRequiredValueMarkerLabel());
		pickerValidator = new CustomValidator();
		CustomPropertyEditorControlBase.ConfigureRequiredFieldValidator(pickerValidator);
		pickerValidator.ServerValidate += delegate(object source, ServerValidateEventArgs args)
		{
			args.IsValid = !string.IsNullOrEmpty(assetPicker.AssetUrl);
			listUrlValidator.Enabled = args.IsValid;
		};
		Controls.Add(pickerValidator);
		listUrlValidator = new CustomValidator();
		CustomPropertyEditorControlBase.ConfigureValidator(listUrlValidator);
		listUrlValidator.ErrorMessage = WCUtil.Text((LocStringId)2196);
		listUrlValidator.ServerValidate += listUrlValidator_ServerValidate;
		Controls.Add(listUrlValidator);
		base.CreateChildControls();
	}

	private void listUrlValidator_ServerValidate(object source, ServerValidateEventArgs args)
	{
		SPSite site;
		SPList selectedList = GetSelectedList(out site);
		if (selectedList == null)
		{
			args.IsValid = false;
			return;
		}
		args.IsValid = true;
		site.Close();
	}

	public override void ApplyChanges()
	{
		base.ApplyChanges();
		EnsureChildControls();
		base.AssociatedWebPart.ListUrl = assetPicker.AssetUrl;
	}

	public override void SyncChanges()
	{
		EnsureChildControls();
		assetPicker.AssetUrl = base.AssociatedWebPart.ListUrl;
	}

	public SPList GetSelectedList(out SPSite site)
	{
		EnsureChildControls();
		return SpListFilterWebPart.GetListFromUrl(assetPicker.AssetUrl, out site);
	}
}
