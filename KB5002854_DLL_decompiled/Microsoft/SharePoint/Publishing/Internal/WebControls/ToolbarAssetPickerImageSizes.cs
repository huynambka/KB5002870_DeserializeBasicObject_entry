using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class ToolbarAssetPickerImageSizes : ToolbarDropdown
{
	private const string ViewLargeImageTiled = "APDMenuLargeImages";

	private const string ViewMediumImageTiled = "APDMenuMediumImages";

	private const string ViewSmallImageTiled = "APDMenuSmallImages";

	private const string ViewSimpleList = "APDMenuSimpleList";

	private const string APDImageSize = "ApdToolbarImageSize";

	private const string APDImageSizeTemplateId = "APDImageSizeTemplate";

	private const string ImageStyleId = "AssetPickerImageStyle";

	private MenuTemplate menuTemplate;

	public ToolbarAssetPickerImageSizes(string id, string menuText, string title, string accessKey, string image, string imageAlt, string cssStyle, string width, bool displayState, bool enabledState, string nodeIdentity, string parentIdentity)
		: base(id, menuText, title, accessKey, image, imageAlt, cssStyle, width, displayState, enabledState, nodeIdentity, parentIdentity)
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		EnsureChildControls();
	}

	internal static void InitializeStyleMenu(out MenuTemplate menuTemplate, out Menu dropdownMenu, string menuTitle)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected O, but got Unknown
		menuTemplate = new MenuTemplate();
		((Control)(object)menuTemplate).ID = "APDImageSizeTemplate";
		menuTemplate.UseShortId = false;
		dropdownMenu = new Menu(menuTitle);
		((Control)(object)dropdownMenu).ID = "ApdToolbarImageSize";
		dropdownMenu.NavigateUrl = "http://www.contoso.com";
		dropdownMenu.UseShortId = false;
		dropdownMenu.ClientIdOverride = "ApdToolbarImageSize";
		string uniqueControlId = CommonUtilities.GetUniqueControlId("ApdToolbarImageSize");
		dropdownMenu.AlignmentElementOverrideClientId = uniqueControlId + "_t";
		dropdownMenu.Template = menuTemplate;
		dropdownMenu.MenuFormat = (MenuFormat)2;
		dropdownMenu.HoverCellActiveCssClass = "ms-menubuttonactivehover";
		dropdownMenu.HoverCellInActiveCssClass = "ms-menubuttoninactivehover";
		dropdownMenu.ImageUrl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/tbnail.gif");
		string[] array = new string[3]
		{
			Resources.GetString("AssetpickerDialogMenuLargeImage"),
			Resources.GetString("AssetpickerDialogMenuMediumImage"),
			Resources.GetString("AssetpickerDialogMenuSmallImage")
		};
		string[] array2 = new string[3] { "APD_ShowImageStyle('large')", "APD_ShowImageStyle('medium')", "APD_ShowImageStyle('small')" };
		string[] array3 = new string[3]
		{
			CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/ApThbA.png"),
			CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/ApThbB.png"),
			CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/ApThbC.png")
		};
		string[] array4 = new string[3] { "large", "medium", "small" };
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			MenuItemTemplate val = new MenuItemTemplate(array[i]);
			((Control)(object)val).ID = "AssetPickerImageStyle" + array4[i];
			val.ClientOnClickScript = array2[i];
			val.ImageUrl = array3[i];
			val.UseShortId = false;
			((Control)(object)menuTemplate).Controls.Add((Control)(object)val);
		}
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		InitializeStyleMenu(out menuTemplate, out dropdownMenu, base.Title);
		Controls.Add((Control)(object)menuTemplate);
		wssObject = ObjectSerializer.GetObjectSerializer(nodeIdentity);
		base.ChildControlsCreated = true;
		dropdownMenu.InitializeControlIds(NamingContainer);
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Id, string.Format(CultureInfo.InvariantCulture, "SiteMgr_{0}_ButtonTable", new object[1] { ID }));
		writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "1");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		if (!string.IsNullOrEmpty(base.Image))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, CssClass);
			writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "true");
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "-1");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, string.Format(CultureInfo.InvariantCulture, "SiteMgr_{0}_ItemImg", new object[1] { ID }));
			writer.AddAttribute(HtmlTextWriterAttribute.Title, base.Text);
			writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, AccessKey);
			writer.AddAttribute(HtmlTextWriterAttribute.Target, "_self");
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, string.Format(CultureInfo.InvariantCulture, "tbbutton_{0}_img", new object[1] { ID }));
			writer.AddAttribute(HtmlTextWriterAttribute.Src, base.Image);
			writer.AddAttribute(HtmlTextWriterAttribute.Alt, base.ImageAlt);
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "16");
			writer.AddAttribute(HtmlTextWriterAttribute.Height, "16");
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, HttpEncodingUtility.HtmlAttributeEncode(CssClass));
		writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "true");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		((Control)(object)dropdownMenu).RenderControl(writer);
		((Control)(object)menuTemplate).RenderControl(writer);
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
	}
}
