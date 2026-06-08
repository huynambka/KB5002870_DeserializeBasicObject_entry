using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class PageLayoutPicker : Control, INamingContainer
{
	private const string DropDownId = "dropDownLayouts";

	private const string StartPickerHtml = "<table width=\"50%\"><tr><td valign=\"top\">";

	private const string TargetCTCollectionString = "storedTargetContentTypeCollection";

	private DropDownList dropDownLayouts;

	private List<string> layoutDescriptions = new List<string>();

	private List<string> layoutImageUrls = new List<string>();

	private List<string> layoutNames = new List<string>();

	private List<string> targets = new List<string>();

	private string[] targetContentTypes;

	private bool targetsLoaded;

	private string initialImageUrl = "";

	private string initialName = "";

	private string initialDescription = "";

	private string EndPickerHtml => "</td></tr><tr><td align=\"center\"><img alt=\"\" id=\"pickerchangeableimage\" src=\"" + initialImageUrl + "\"/><br><span class=\"ms-descriptiontext\" id=\"pickerchangeablename\">" + initialName + "</span><br><span class=\"ms-formdescription\" id=\"pickerchangeabledescription\">" + initialDescription + "</span></td></tr></table>";

	public int CurrentlySelectedLayoutId
	{
		get
		{
			EnsureChildControls();
			return Convert.ToInt32(dropDownLayouts.SelectedItem.Value, CultureInfo.InvariantCulture);
		}
	}

	public string ToolTip
	{
		get
		{
			EnsureChildControls();
			return dropDownLayouts.ToolTip;
		}
		set
		{
			EnsureChildControls();
			dropDownLayouts.ToolTip = value;
		}
	}

	internal string CurrentlySelectedTargetContentType
	{
		get
		{
			EnsureChildControls();
			try
			{
				LoadTargetCTCollection();
				return targets[dropDownLayouts.SelectedIndex];
			}
			catch (ArgumentOutOfRangeException)
			{
				return null;
			}
		}
	}

	public bool AutoPostBack
	{
		get
		{
			EnsureChildControls();
			return dropDownLayouts.AutoPostBack;
		}
		set
		{
			EnsureChildControls();
			dropDownLayouts.AutoPostBack = value;
		}
	}

	public unsafe void Add(PageLayout layout, SPSite site)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(layout, "layout");
		CommonUtilities.ConfirmNotNull(layout.File, "layout.File");
		CommonUtilities.ConfirmNotNull(layout.ListItem, "layout.ListItem");
		CommonUtilities.ConfirmNotNull(site, "site");
		SPContentTypeId associatedContentTypeId = layout.AssociatedContentTypeId;
		EnsureChildControls();
		LoadTargetCTCollection();
		string uIDisplayName = layout.UIDisplayName;
		string item = ((!string.IsNullOrEmpty(layout.PreviewImageUrl)) ? layout.PreviewImageUrl : CommonUtilities.GetDefaultPageLayoutPreviewImageUrl(site));
		layoutDescriptions.Add(layout.Description);
		layoutImageUrls.Add(item);
		layoutNames.Add(uIDisplayName);
		targets.Add(((object)(*(SPContentTypeId*)(&associatedContentTypeId))/*cast due to .constrained prefix*/).ToString());
		dropDownLayouts.Items.Add(new ListItem(uIDisplayName, ((SPItem)layout.ListItem).ID.ToString(CultureInfo.InvariantCulture)));
	}

	public void SetCurrentLayoutInUI(PageLayout layout)
	{
		CommonUtilities.ConfirmNotNull(layout, "layout");
		CommonUtilities.ConfirmNotNull(layout.ListItem, "layout.ListItem");
		EnsureChildControls();
		string value = ((SPItem)layout.ListItem).ID.ToString(CultureInfo.InvariantCulture);
		ListItemCollection items = dropDownLayouts.Items;
		for (int i = 0; i < items.Count; i = checked(i + 1))
		{
			ListItem listItem = items[i];
			if (listItem.Value.Equals(value))
			{
				initialImageUrl = layoutImageUrls[i];
				initialName = layoutNames[i];
				initialDescription = layoutDescriptions[i];
				dropDownLayouts.SelectedIndex = i;
				break;
			}
		}
	}

	private static string ListToJavaScriptArray(List<string> thelist, string name)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("var " + name + " = new Array(");
		foreach (string item in thelist)
		{
			stringBuilder.Append("\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(item) + "\",");
		}
		if (thelist.Count > 0 && stringBuilder.Length > 0)
		{
			stringBuilder.Remove(checked(stringBuilder.Length - 1), 1);
		}
		stringBuilder.Append(");");
		return stringBuilder.ToString();
	}

	private void SaveTargetCTCollection()
	{
		targetContentTypes = new string[targets.Count];
		for (int i = 0; i < targets.Count; i = checked(i + 1))
		{
			targetContentTypes[i] = targets[i];
		}
		ViewState["storedTargetContentTypeCollection"] = targetContentTypes;
	}

	private void LoadTargetCTCollection()
	{
		if (targetsLoaded)
		{
			return;
		}
		targetContentTypes = ViewState["storedTargetContentTypeCollection"] as string[];
		if (targetContentTypes != null)
		{
			for (int i = 0; i < targetContentTypes.Length; i = checked(i + 1))
			{
				targets.Add(targetContentTypes[i]);
			}
		}
		targetsLoaded = true;
	}

	protected override void OnLoad(EventArgs e)
	{
		if (Page.IsPostBack)
		{
			LoadTargetCTCollection();
		}
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		string text;
		if (!Page.IsPostBack)
		{
			text = ListToJavaScriptArray(layoutDescriptions, "descriptions") + ListToJavaScriptArray(layoutImageUrls, "imageurls") + ListToJavaScriptArray(layoutNames, "names");
			ViewState[ClientID + "_arrays"] = text;
		}
		else
		{
			text = (string)ViewState[ClientID + "_arrays"];
		}
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(PageLayoutPicker), ClientID, text + "function SetInnerText(e, t){ if (typeof(e.textContent) != 'undefined') e.textContent = t; else e.innerText = t; }function ChangePickerDescription(){var selected = document.getElementById(\"" + dropDownLayouts.ClientID + "\").selectedIndex;var changeablename = document.getElementById(\"pickerchangeablename\");var changeableimage = document.getElementById(\"pickerchangeableimage\");var changeabledescription = document.getElementById(\"pickerchangeabledescription\");SetInnerText(changeablename, names[selected]);changeableimage.src = imageurls[selected];SetInnerText(changeabledescription, descriptions[selected]);}function GetPageLayoutPickerDropDownList(){return document.getElementById(\"" + dropDownLayouts.ClientID + "\");}");
		SPPageContentManager.RegisterStartupScript(Page, typeof(PageLayoutPicker), ClientID + "_startup", "javascript:ChangePickerDescription();");
		SaveTargetCTCollection();
	}

	protected override void CreateChildControls()
	{
		Controls.Clear();
		dropDownLayouts = new DropDownList();
		dropDownLayouts.ID = "dropDownLayouts";
		Controls.Add(new LiteralControl("<table width=\"50%\"><tr><td valign=\"top\">"));
		dropDownLayouts.Attributes["onchange"] = "javascript:ChangePickerDescription();";
		Controls.Add(dropDownLayouts);
		Controls.Add(new LiteralControl(EndPickerHtml));
	}
}
