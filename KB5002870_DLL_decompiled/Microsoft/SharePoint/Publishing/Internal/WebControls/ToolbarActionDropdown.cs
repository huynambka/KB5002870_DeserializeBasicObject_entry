using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class ToolbarActionDropdown : ToolbarDropdown
{
	private const string ActionSelectionTemplate = "SmtActionMenuTemplate";

	private const string ToolbarDropdownAction = "SmtToolbarDropdownAction";

	private MenuTemplate menuTemplate;

	private string selectionControl;

	private bool incmodops;

	private bool incverops;

	private bool incdocops;

	private bool wkflwenabled;

	private Dictionary<string, ToolBarDropDownItem> extraActionItems = new Dictionary<string, ToolBarDropDownItem>();

	internal bool IncludeModerationOperations
	{
		get
		{
			return incmodops;
		}
		set
		{
			incmodops = value;
		}
	}

	internal bool IncludeVersionOperations
	{
		get
		{
			return incverops;
		}
		set
		{
			incverops = value;
		}
	}

	internal bool IncludeDocumentOperations
	{
		get
		{
			return incdocops;
		}
		set
		{
			incdocops = value;
		}
	}

	internal bool IsWorkflowEnabled
	{
		get
		{
			return wkflwenabled;
		}
		set
		{
			wkflwenabled = value;
		}
	}

	public ToolbarActionDropdown()
	{
	}

	public ToolbarActionDropdown(string id, string menuText, string title, string accessKey, string image, string imageAlt, string cssStyle, string width, bool displayState, bool enabledState, string nodeIdentity, string parentIdentity, string selectionControl)
		: base(id, menuText, title, accessKey, image, imageAlt, cssStyle, width, displayState, enabledState, nodeIdentity, parentIdentity)
	{
		this.selectionControl = selectionControl;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		EnsureChildControls();
	}

	internal void AddActionItem(ToolBarDropDownItem item)
	{
		string key = ID + item.ID;
		if (!extraActionItems.ContainsKey(key))
		{
			extraActionItems.Add(key, item);
		}
	}

	protected override void CreateChildControls()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Expected O, but got Unknown
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Expected O, but got Unknown
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Expected O, but got Unknown
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Expected O, but got Unknown
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Expected O, but got Unknown
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Expected O, but got Unknown
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected O, but got Unknown
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Expected O, but got Unknown
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Expected O, but got Unknown
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Expected O, but got Unknown
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Expected O, but got Unknown
		base.CreateChildControls();
		if (string.IsNullOrEmpty(parentNodeIdentity))
		{
			throw new ArgumentException("Toolbar in unknown container");
		}
		menuTemplate = new MenuTemplate();
		((Control)(object)menuTemplate).ID = CommonUtilities.GetUniqueControlId("SmtActionMenuTemplate");
		Controls.Add((Control)(object)menuTemplate);
		dropdownMenu = new Menu(base.Title);
		((Control)(object)dropdownMenu).ID = CommonUtilities.GetUniqueControlId("SmtToolbarDropdownAction");
		string uniqueControlId = CommonUtilities.GetUniqueControlId("SmtToolbarDropdownAction");
		dropdownMenu.ClientIdOverride = uniqueControlId;
		dropdownMenu.AlignmentElementOverrideClientId = uniqueControlId + "_t";
		dropdownMenu.Template = menuTemplate;
		((WebControl)(object)dropdownMenu).AccessKey = AccessKey;
		Controls.Add((Control)(object)dropdownMenu);
		dropdownMenu.MenuFormat = (MenuFormat)2;
		dropdownMenu.HoverCellActiveCssClass = "ms-menubuttonactivehover";
		dropdownMenu.HoverCellInActiveCssClass = "ms-menubuttoninactivehover";
		wssObject = ObjectSerializer.GetObjectSerializer(nodeIdentity);
		dropdownMenu.ClientOnClickPreMenuOpen = string.Format(CultureInfo.InstalledUICulture, "SmtTrimActionMenu(\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\");", ((Control)(object)dropdownMenu).ClientID, ((Control)(object)menuTemplate).ClientID, IncludeDocumentOperations, IncludeModerationOperations, IncludeVersionOperations);
		MenuItemTemplate val = new MenuItemTemplate(Resources.GetString("SmtCopyTitle"));
		((Control)(object)val).ID = ((Control)(object)menuTemplate).ID + "_Copy";
		val.ImageUrl = SMObjectList.IconCopy;
		val.Description = Resources.GetString("SmtCopyDescription");
		val.ClientOnClickScript = "SmtToolbarCopy('" + parentNodeIdentity + "' , '" + selectionControl + "')";
		((Control)(object)menuTemplate).Controls.Add((Control)(object)val);
		if (wssObject.DoesUserHaveThesePerms((SPBasePermissions)1174863872))
		{
			foreach (ToolBarDropDownItem value in extraActionItems.Values)
			{
				MenuItemTemplate val2 = new MenuItemTemplate(value.Text, value.ImageUrl);
				((Control)(object)val2).ID = ((Control)(object)menuTemplate).ID + value.ID;
				((Control)(object)menuTemplate).Controls.Add((Control)(object)val2);
				val2.Description = value.Description;
				val2.ClientOnClickScript = value.ClientOnClickScript;
			}
		}
		MenuItemTemplate val3 = new MenuItemTemplate(Resources.GetString("SmtDeleteTitle"));
		((Control)(object)val3).ID = ((Control)(object)menuTemplate).ID + "_Delete";
		val3.ImageUrl = SMObjectList.IconDelete;
		val3.Description = Resources.GetString("SmtDeleteDescription");
		val3.ClientOnClickScript = "SmtDelete(null, '" + selectionControl + "')";
		((Control)(object)menuTemplate).Controls.Add((Control)(object)val3);
		if (IncludeDocumentOperations)
		{
			MenuSeparatorTemplate val4 = new MenuSeparatorTemplate();
			((Control)(object)val4).ID = ((Control)(object)menuTemplate).ID + "_Separator1";
			((Control)(object)menuTemplate).Controls.Add((Control)(object)val4);
			MenuItemTemplate val5 = new MenuItemTemplate(Resources.GetString("SmtCheckOut"));
			((Control)(object)val5).ID = ((Control)(object)menuTemplate).ID + "_CheckOut";
			val5.ClientOnClickScript = "SmtCheckOut(null, '" + parentNodeIdentity + "')";
			((Control)(object)menuTemplate).Controls.Add((Control)(object)val5);
			if (wssObject.DoesUserHaveThesePerms((SPBasePermissions)256))
			{
				MenuItemTemplate val6 = new MenuItemTemplate(Resources.GetString("SmtUndoCheckOut"));
				((Control)(object)val6).ID = ((Control)(object)menuTemplate).ID + "_UndoCheckOut";
				val6.ClientOnClickScript = "SmtUndoCheckOut(null, '" + parentNodeIdentity + "')";
				((Control)(object)menuTemplate).Controls.Add((Control)(object)val6);
			}
			MenuItemTemplate val7 = new MenuItemTemplate(Resources.GetString("SmtCheckIn"));
			((Control)(object)val7).ID = ((Control)(object)menuTemplate).ID + "_CheckIn";
			val7.ClientOnClickScript = "SmtCheckIn(null, '" + parentNodeIdentity + "')";
			((Control)(object)menuTemplate).Controls.Add((Control)(object)val7);
			if (IncludeModerationOperations && wssObject.DoesUserHaveThesePerms((SPBasePermissions)16))
			{
				MenuItemTemplate val8 = new MenuItemTemplate(Resources.GetString("SmtDeny"));
				((Control)(object)val8).ID = ((Control)(object)menuTemplate).ID + "_Deny";
				val8.ClientOnClickScript = "SmtDeny(null, '" + parentNodeIdentity + "')";
				((Control)(object)menuTemplate).Controls.Add((Control)(object)val8);
				MenuItemTemplate val9 = new MenuItemTemplate(Resources.GetString("SmtApprove"));
				((Control)(object)val9).ID = ((Control)(object)menuTemplate).ID + "_Approve";
				val9.ClientOnClickScript = "SmtApprove(null, '" + parentNodeIdentity + "')";
				((Control)(object)menuTemplate).Controls.Add((Control)(object)val9);
			}
			if (IncludeVersionOperations && wssObject.DoesUserHaveThesePerms((SPBasePermissions)16))
			{
				if (!IsWorkflowEnabled)
				{
					MenuItemTemplate val10 = new MenuItemTemplate(Resources.GetString("SmtPublish"));
					((Control)(object)val10).ID = ((Control)(object)menuTemplate).ID + "_Publish";
					val10.ClientOnClickScript = "SmtPublish(null, '" + parentNodeIdentity + "')";
					((Control)(object)menuTemplate).Controls.Add((Control)(object)val10);
				}
				MenuItemTemplate val11 = new MenuItemTemplate(Resources.GetString("SmtUnpublish"));
				((Control)(object)val11).ID = ((Control)(object)menuTemplate).ID + "_UnPublish";
				val11.ClientOnClickScript = "SmtUnPublish(null, '" + parentNodeIdentity + "')";
				((Control)(object)menuTemplate).Controls.Add((Control)(object)val11);
			}
		}
		MenuSeparatorTemplate val12 = new MenuSeparatorTemplate();
		((Control)(object)val12).ID = ((Control)(object)menuTemplate).ID + "_Separator2";
		((Control)(object)menuTemplate).Controls.Add((Control)(object)val12);
		base.ChildControlsCreated = true;
	}

	protected override void SetupMenuItems()
	{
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
