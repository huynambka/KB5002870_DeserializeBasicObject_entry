using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class TabStrip : Control
{
	public string TabLeftOnImageUrl;

	public int TabLeftOnImageWidth = 9;

	public int TabLeftOnImageHeight = 24;

	public string TabLeftOnCssClass = "ms-ptabln";

	public string TabLeftOnBottomImageUrl;

	public int TabLeftOnBottomImageWidth = 9;

	public int TabLeftOnBottomImageHeight = 1;

	public string TabLeftOnBottomCssClass = "ms-ptablnb";

	public string TabLeftOffImageUrl;

	public int TabLeftOffImageWidth = 9;

	public int TabLeftOffImageHeight = 24;

	public string TabLeftOffCssClass = "ms-ptablf";

	public string TabLeftOffBottomImageUrl;

	public int TabLeftOffBottomImageWidth = 9;

	public int TabLeftOffBottomImageHeight = 1;

	public string TabLeftOffBottomCssClass = "ms-ptablfb";

	public string TabMiddleOffOffImageUrl;

	public int TabMiddleOffOffImageWidth = 26;

	public int TabMiddleOffOffImageHeight = 24;

	public string TabMiddleOffOffCssClass = "ms-ptabmff";

	public string TabMiddleOffOffBottomImageUrl;

	public int TabMiddleOffOffBottomImageWidth = 26;

	public int TabMiddleOffOffBottomImageHeight = 1;

	public string TabMiddleOffOffBottomCssClass = "ms-ptabmffb";

	public string TabMiddleOffOnImageUrl;

	public int TabMiddleOffOnImageWidth = 26;

	public int TabMiddleOffOnImageHeight = 24;

	public string TabMiddleOffOnCssClass = "ms-ptabmfn";

	public string TabMiddleOffOnBottomImageUrl;

	public int TabMiddleOffOnBottomImageWidth = 26;

	public int TabMiddleOffOnBottomImageHeight = 1;

	public string TabMiddleOffOnBottomCssClass = "ms-ptabmfnb";

	public string TabMiddleOnOffImageUrl;

	public int TabMiddleOnOffImageWidth = 26;

	public int TabMiddleOnOffImageHeight = 24;

	public string TabMiddleOnOffCssClass = "ms-ptabmnf";

	public string TabMiddleOnOffBottomImageUrl;

	public int TabMiddleOnOffBottomImageWidth = 26;

	public int TabMiddleOnOffBottomImageHeight = 1;

	public string TabMiddleOnOffBottomCssClass = "ms-ptabmnfb";

	public string TabRightOnImageUrl;

	public int TabRightOnImageWidth = 24;

	public int TabRightOnImageHeight = 24;

	public string TabRightOnCssClass = "ms-ptabrn";

	public string TabRightOnBottomImageUrl;

	public int TabRightOnBottomImageWidth = 24;

	public int TabRightOnBottomImageHeight = 1;

	public string TabRightOnBottomCssClass = "ms-ptabrnb";

	public string TabRightOffImageUrl;

	public int TabRightOffImageWidth = 24;

	public int TabRightOffImageHeight = 24;

	public string TabRightOffCssClass = "ms-ptabrf";

	public string TabRightOffBottomImageUrl;

	public int TabRightOffBottomImageWidth = 24;

	public int TabRightOffBottomImageHeight = 1;

	public string TabRightOffBottomCssClass = "ms-ptabrfb";

	public string TabAreaCssClass = "ms-ptabarea";

	public string TabOnCssClass = "ms-ptabcn";

	public string TabOnHoverCssClass = "ms-ptabcnhover";

	public string TabOnBottomCssClass = "ms-ptabcnb";

	public string TabOffCssClass = "ms-ptabcf";

	public string TabOffHoverCssClass = "ms-ptabcfhover";

	public string TabOffBottomCssClass = "ms-ptabcfb";

	public string TabRightExtensionCssClass = "ms-ptabrx";

	private StringBuilder sbBottomRowHtml = new StringBuilder(1024);

	public string GroupSwitcher = string.Empty;

	public string TabLeftOnImageUrlFileName
	{
		get
		{
			object obj = ViewState["TabLeftOnImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["TabLeftOnImageUrlFileName"] = value;
			TabLeftOnImageUrlFileContext = TabLeftOnImageUrlFileContext;
		}
	}

	public ResourceFileContext TabLeftOnImageUrlFileContext
	{
		get
		{
			object obj = ViewState["TabLeftOnImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["TabLeftOnImageUrlFileContext"] = value;
			if (TabLeftOnImageUrlFileName != null && TabLeftOnImageUrlFileName.Length > 0)
			{
				TabLeftOnImageUrl = ResourceFilePath.GetResourceFileUrl(value, TabLeftOnImageUrlFileName);
			}
			else
			{
				TabLeftOnImageUrl = string.Empty;
			}
		}
	}

	public string TabLeftOnBottomImageUrlFileName
	{
		get
		{
			object obj = ViewState["TabLeftOnBottomImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["TabLeftOnBottomImageUrlFileName"] = value;
			TabLeftOnBottomImageUrlFileContext = TabLeftOnBottomImageUrlFileContext;
		}
	}

	public ResourceFileContext TabLeftOnBottomImageUrlFileContext
	{
		get
		{
			object obj = ViewState["TabLeftOnBottomImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["TabLeftOnBottomImageUrlFileContext"] = value;
			if (TabLeftOnBottomImageUrlFileName != null && TabLeftOnBottomImageUrlFileName.Length > 0)
			{
				TabLeftOnBottomImageUrl = ResourceFilePath.GetResourceFileUrl(value, TabLeftOnBottomImageUrlFileName);
			}
			else
			{
				TabLeftOnBottomImageUrl = string.Empty;
			}
		}
	}

	public string TabLeftOffImageUrlFileName
	{
		get
		{
			object obj = ViewState["TabLeftOffImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["TabLeftOffImageUrlFileName"] = value;
			TabLeftOffImageUrlFileContext = TabLeftOffImageUrlFileContext;
		}
	}

	public ResourceFileContext TabLeftOffImageUrlFileContext
	{
		get
		{
			object obj = ViewState["TabLeftOffImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["TabLeftOffImageUrlFileContext"] = value;
			if (TabLeftOffImageUrlFileName != null && TabLeftOffImageUrlFileName.Length > 0)
			{
				TabLeftOffImageUrl = ResourceFilePath.GetResourceFileUrl(value, TabLeftOffImageUrlFileName);
			}
			else
			{
				TabLeftOffImageUrl = string.Empty;
			}
		}
	}

	public string TabLeftOffBottomImageUrlFileName
	{
		get
		{
			object obj = ViewState["TabLeftOffBottomImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["TabLeftOffBottomImageUrlFileName"] = value;
			TabLeftOffBottomImageUrlFileContext = TabLeftOffBottomImageUrlFileContext;
		}
	}

	public ResourceFileContext TabLeftOffBottomImageUrlFileContext
	{
		get
		{
			object obj = ViewState["TabLeftOffBottomImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["TabLeftOffBottomImageUrlFileContext"] = value;
			if (TabLeftOffBottomImageUrlFileName != null && TabLeftOffBottomImageUrlFileName.Length > 0)
			{
				TabLeftOffBottomImageUrl = ResourceFilePath.GetResourceFileUrl(value, TabLeftOffBottomImageUrlFileName);
			}
			else
			{
				TabLeftOffBottomImageUrl = string.Empty;
			}
		}
	}

	public string TabMiddleOffOffImageUrlFileName
	{
		get
		{
			object obj = ViewState["TabMiddleOffOffImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["TabMiddleOffOffImageUrlFileName"] = value;
			TabMiddleOffOffImageUrlFileContext = TabMiddleOffOffImageUrlFileContext;
		}
	}

	public ResourceFileContext TabMiddleOffOffImageUrlFileContext
	{
		get
		{
			object obj = ViewState["TabMiddleOffOffImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["TabMiddleOffOffImageUrlFileContext"] = value;
			if (TabMiddleOffOffImageUrlFileName != null && TabMiddleOffOffImageUrlFileName.Length > 0)
			{
				TabMiddleOffOffImageUrl = ResourceFilePath.GetResourceFileUrl(value, TabMiddleOffOffImageUrlFileName);
			}
			else
			{
				TabMiddleOffOffImageUrl = string.Empty;
			}
		}
	}

	public string TabMiddleOffOffBottomImageUrlFileName
	{
		get
		{
			object obj = ViewState["TabMiddleOffOffBottomImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["TabMiddleOffOffBottomImageUrlFileName"] = value;
			TabMiddleOffOffBottomImageUrlFileContext = TabMiddleOffOffBottomImageUrlFileContext;
		}
	}

	public ResourceFileContext TabMiddleOffOffBottomImageUrlFileContext
	{
		get
		{
			object obj = ViewState["TabMiddleOffOffBottomImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["TabMiddleOffOffBottomImageUrlFileContext"] = value;
			if (TabMiddleOffOffBottomImageUrlFileName != null && TabMiddleOffOffBottomImageUrlFileName.Length > 0)
			{
				TabMiddleOffOffBottomImageUrl = ResourceFilePath.GetResourceFileUrl(value, TabMiddleOffOffBottomImageUrlFileName);
			}
			else
			{
				TabMiddleOffOffBottomImageUrl = string.Empty;
			}
		}
	}

	public string TabMiddleOffOnImageUrlFileName
	{
		get
		{
			object obj = ViewState["TabMiddleOffOnImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["TabMiddleOffOnImageUrlFileName"] = value;
			TabMiddleOffOnImageUrlFileContext = TabMiddleOffOnImageUrlFileContext;
		}
	}

	public ResourceFileContext TabMiddleOffOnImageUrlFileContext
	{
		get
		{
			object obj = ViewState["TabMiddleOffOnImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["TabMiddleOffOnImageUrlFileContext"] = value;
			if (TabMiddleOffOnImageUrlFileName != null && TabMiddleOffOnImageUrlFileName.Length > 0)
			{
				TabMiddleOffOnImageUrl = ResourceFilePath.GetResourceFileUrl(value, TabMiddleOffOnImageUrlFileName);
			}
			else
			{
				TabMiddleOffOnImageUrl = string.Empty;
			}
		}
	}

	public string TabMiddleOffOnBottomImageUrlFileName
	{
		get
		{
			object obj = ViewState["TabMiddleOffOnBottomImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["TabMiddleOffOnBottomImageUrlFileName"] = value;
			TabMiddleOffOnBottomImageUrlFileContext = TabMiddleOffOnBottomImageUrlFileContext;
		}
	}

	public ResourceFileContext TabMiddleOffOnBottomImageUrlFileContext
	{
		get
		{
			object obj = ViewState["TabMiddleOffOnBottomImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["TabMiddleOffOnBottomImageUrlFileContext"] = value;
			if (TabMiddleOffOnBottomImageUrlFileName != null && TabMiddleOffOnBottomImageUrlFileName.Length > 0)
			{
				TabMiddleOffOnBottomImageUrl = ResourceFilePath.GetResourceFileUrl(value, TabMiddleOffOnBottomImageUrlFileName);
			}
			else
			{
				TabMiddleOffOnBottomImageUrl = string.Empty;
			}
		}
	}

	public string TabMiddleOnOffImageUrlFileName
	{
		get
		{
			object obj = ViewState["TabMiddleOnOffImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["TabMiddleOnOffImageUrlFileName"] = value;
			TabMiddleOnOffImageUrlFileContext = TabMiddleOnOffImageUrlFileContext;
		}
	}

	public ResourceFileContext TabMiddleOnOffImageUrlFileContext
	{
		get
		{
			object obj = ViewState["TabMiddleOnOffImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["TabMiddleOnOffImageUrlFileContext"] = value;
			if (TabMiddleOnOffImageUrlFileName != null && TabMiddleOnOffImageUrlFileName.Length > 0)
			{
				TabMiddleOnOffImageUrl = ResourceFilePath.GetResourceFileUrl(value, TabMiddleOnOffImageUrlFileName);
			}
			else
			{
				TabMiddleOnOffImageUrl = string.Empty;
			}
		}
	}

	public string TabMiddleOnOffBottomImageUrlFileName
	{
		get
		{
			object obj = ViewState["TabMiddleOnOffBottomImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["TabMiddleOnOffBottomImageUrlFileName"] = value;
			TabMiddleOnOffBottomImageUrlFileContext = TabMiddleOnOffBottomImageUrlFileContext;
		}
	}

	public ResourceFileContext TabMiddleOnOffBottomImageUrlFileContext
	{
		get
		{
			object obj = ViewState["TabMiddleOnOffBottomImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["TabMiddleOnOffBottomImageUrlFileContext"] = value;
			if (TabMiddleOnOffBottomImageUrlFileName != null && TabMiddleOnOffBottomImageUrlFileName.Length > 0)
			{
				TabMiddleOnOffBottomImageUrl = ResourceFilePath.GetResourceFileUrl(value, TabMiddleOnOffBottomImageUrlFileName);
			}
			else
			{
				TabMiddleOnOffBottomImageUrl = string.Empty;
			}
		}
	}

	public string TabRightOnImageUrlFileName
	{
		get
		{
			object obj = ViewState["TabRightOnImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["TabRightOnImageUrlFileName"] = value;
			TabRightOnImageUrlFileContext = TabRightOnImageUrlFileContext;
		}
	}

	public ResourceFileContext TabRightOnImageUrlFileContext
	{
		get
		{
			object obj = ViewState["TabRightOnImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["TabRightOnImageUrlFileContext"] = value;
			if (TabRightOnImageUrlFileName != null && TabRightOnImageUrlFileName.Length > 0)
			{
				TabRightOnImageUrl = ResourceFilePath.GetResourceFileUrl(value, TabRightOnImageUrlFileName);
			}
			else
			{
				TabRightOnImageUrl = string.Empty;
			}
		}
	}

	public string TabRightOnBottomImageUrlFileName
	{
		get
		{
			object obj = ViewState["TabRightOnBottomImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["TabRightOnBottomImageUrlFileName"] = value;
			TabRightOnBottomImageUrlFileContext = TabRightOnBottomImageUrlFileContext;
		}
	}

	public ResourceFileContext TabRightOnBottomImageUrlFileContext
	{
		get
		{
			object obj = ViewState["TabRightOnBottomImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["TabRightOnBottomImageUrlFileContext"] = value;
			if (TabRightOnBottomImageUrlFileName != null && TabRightOnBottomImageUrlFileName.Length > 0)
			{
				TabRightOnBottomImageUrl = ResourceFilePath.GetResourceFileUrl(value, TabRightOnBottomImageUrlFileName);
			}
			else
			{
				TabRightOnBottomImageUrl = string.Empty;
			}
		}
	}

	public string TabRightOffImageUrlFileName
	{
		get
		{
			object obj = ViewState["TabRightOffImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["TabRightOffImageUrlFileName"] = value;
			TabRightOffImageUrlFileContext = TabRightOffImageUrlFileContext;
		}
	}

	public ResourceFileContext TabRightOffImageUrlFileContext
	{
		get
		{
			object obj = ViewState["TabRightOffImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["TabRightOffImageUrlFileContext"] = value;
			if (TabRightOffImageUrlFileName != null && TabRightOffImageUrlFileName.Length > 0)
			{
				TabRightOffImageUrl = ResourceFilePath.GetResourceFileUrl(value, TabRightOffImageUrlFileName);
			}
			else
			{
				TabRightOffImageUrl = string.Empty;
			}
		}
	}

	public string TabRightOffBottomImageUrlFileName
	{
		get
		{
			object obj = ViewState["TabRightOffBottomImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["TabRightOffBottomImageUrlFileName"] = value;
			TabRightOffBottomImageUrlFileContext = TabRightOffBottomImageUrlFileContext;
		}
	}

	public ResourceFileContext TabRightOffBottomImageUrlFileContext
	{
		get
		{
			object obj = ViewState["TabRightOffBottomImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["TabRightOffBottomImageUrlFileContext"] = value;
			if (TabRightOffBottomImageUrlFileName != null && TabRightOffBottomImageUrlFileName.Length > 0)
			{
				TabRightOffBottomImageUrl = ResourceFilePath.GetResourceFileUrl(value, TabRightOffBottomImageUrlFileName);
			}
			else
			{
				TabRightOffBottomImageUrl = string.Empty;
			}
		}
	}

	public string Selected
	{
		get
		{
			object obj = ViewState["Selected"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Selected"] = value;
		}
	}

	public event TabClickEventHandler TabClick;

	public TabStrip()
	{
		string text = string.Empty;
		if (SiteInfo.IsUICultureRTL)
		{
			text = "rtl";
		}
		TabLeftOnImageUrlFileContext = ResourceFileContext.SharedOrSpsGlobalAdminImage;
		TabLeftOnImageUrlFileName = "tabln" + text + ".gif";
		TabLeftOnBottomImageUrlFileContext = ResourceFileContext.SharedOrSpsGlobalAdminImage;
		TabLeftOnBottomImageUrlFileName = "tablnb" + text + ".gif";
		TabLeftOffImageUrlFileContext = ResourceFileContext.SharedOrSpsGlobalAdminImage;
		TabLeftOffImageUrlFileName = "tablf" + text + ".gif";
		TabLeftOffBottomImageUrlFileContext = ResourceFileContext.SharedOrSpsGlobalAdminImage;
		TabLeftOffBottomImageUrlFileName = "tablfb" + text + ".gif";
		TabMiddleOffOffImageUrlFileContext = ResourceFileContext.SharedOrSpsGlobalAdminImage;
		TabMiddleOffOffImageUrlFileName = "tabmff" + text + ".gif";
		TabMiddleOffOffBottomImageUrlFileContext = ResourceFileContext.SharedOrSpsGlobalAdminImage;
		TabMiddleOffOffBottomImageUrlFileName = "tabmffb" + text + ".gif";
		TabMiddleOffOnImageUrlFileContext = ResourceFileContext.SharedOrSpsGlobalAdminImage;
		TabMiddleOffOnImageUrlFileName = "tabmfn" + text + ".gif";
		TabMiddleOffOnBottomImageUrlFileContext = ResourceFileContext.SharedOrSpsGlobalAdminImage;
		TabMiddleOffOnBottomImageUrlFileName = "tabmfnb" + text + ".gif";
		TabMiddleOnOffImageUrlFileContext = ResourceFileContext.SharedOrSpsGlobalAdminImage;
		TabMiddleOnOffImageUrlFileName = "tabmnf" + text + ".gif";
		TabMiddleOnOffBottomImageUrlFileContext = ResourceFileContext.SharedOrSpsGlobalAdminImage;
		TabMiddleOnOffBottomImageUrlFileName = "tabmnfb" + text + ".gif";
		TabRightOnImageUrlFileContext = ResourceFileContext.SharedOrSpsGlobalAdminImage;
		TabRightOnImageUrlFileName = "tabrn" + text + ".gif";
		TabRightOnBottomImageUrlFileContext = ResourceFileContext.SharedOrSpsGlobalAdminImage;
		TabRightOnBottomImageUrlFileName = "tabrnb" + text + ".gif";
		TabRightOffImageUrlFileContext = ResourceFileContext.SharedOrSpsGlobalAdminImage;
		TabRightOffImageUrlFileName = "tabrf" + text + ".gif";
		TabRightOffBottomImageUrlFileContext = ResourceFileContext.SharedOrSpsGlobalAdminImage;
		TabRightOffBottomImageUrlFileName = "tabrfb" + text + ".gif";
	}

	protected virtual void OnTabClick(TabClickEventArgs tcea)
	{
		InputFormSectionGroupSwitcher inputFormSectionGroupSwitcher = null;
		if (GroupSwitcher != null && GroupSwitcher.Length > 0)
		{
			inputFormSectionGroupSwitcher = FindControl(GroupSwitcher) as InputFormSectionGroupSwitcher;
		}
		Page.Validate();
		if (!Page.IsValid && GroupSwitcher != null && GroupSwitcher.Length > 0)
		{
			foreach (IValidator validator in Page.Validators)
			{
				if (validator.IsValid)
				{
					continue;
				}
				Control control = validator as Control;
				while (control != null && !(control is InputFormSectionGroupSwitcher))
				{
					if (control is InputFormSectionGroup && inputFormSectionGroupSwitcher.Selected == control.ID)
					{
						return;
					}
					control = control.Parent;
				}
			}
		}
		if (tcea.TabClicked != null)
		{
			Selected = tcea.TabClicked.ID;
		}
		if (inputFormSectionGroupSwitcher != null && tcea.TabClicked != null && tcea.TabClicked.SectionGroup != null && tcea.TabClicked.SectionGroup.Length > 0)
		{
			inputFormSectionGroupSwitcher.Selected = tcea.TabClicked.SectionGroup;
		}
		if (this.TabClick != null)
		{
			this.TabClick(this, tcea);
		}
	}

	protected override bool OnBubbleEvent(object source, EventArgs ea)
	{
		bool result = false;
		if (ea is TabClickEventArgs tcea)
		{
			OnTabClick(tcea);
			result = true;
		}
		return result;
	}

	protected override void RenderChildren(HtmlTextWriter output)
	{
		if (!HasControls())
		{
			return;
		}
		string text = "<img alt=\"\" src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GlobalAdminImageUrl("trans.gif")) + "\"/>";
		sbBottomRowHtml = new StringBuilder(1024);
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		string empty4 = string.Empty;
		string empty5 = string.Empty;
		string empty6 = string.Empty;
		bool flag = false;
		bool flag2 = false;
		int num = -1;
		ControlCollection controls = Controls;
		int count = controls.Count;
		Tab tab = null;
		checked
		{
			for (int i = 0; i < count; i++)
			{
				if (!(controls[i] is Tab { Visible: not false } tab2))
				{
					continue;
				}
				num++;
				flag2 = ((Selected == tab2.ID) ? true : false);
				empty3 = string.Empty;
				empty6 = string.Empty;
				if (num == 0)
				{
					if (flag2)
					{
						empty = TabLeftOnCssClass;
						empty2 = TabLeftOnImageUrl;
						empty3 = WidthHeightAttributesIfNotNegative(TabLeftOnImageWidth, TabLeftOnImageHeight);
						empty4 = TabLeftOnBottomCssClass;
						empty5 = TabLeftOnBottomImageUrl;
						empty6 = WidthHeightAttributesIfNotNegative(TabLeftOnBottomImageWidth, TabLeftOnBottomImageHeight);
					}
					else
					{
						empty = TabLeftOffCssClass;
						empty2 = TabLeftOffImageUrl;
						empty3 = WidthHeightAttributesIfNotNegative(TabLeftOffImageWidth, TabLeftOffImageHeight);
						empty4 = TabLeftOffBottomCssClass;
						empty5 = TabLeftOffBottomImageUrl;
						empty6 = WidthHeightAttributesIfNotNegative(TabLeftOffBottomImageWidth, TabLeftOffBottomImageHeight);
					}
				}
				else if (flag)
				{
					empty = TabMiddleOnOffCssClass;
					empty2 = TabMiddleOnOffImageUrl;
					empty3 = WidthHeightAttributesIfNotNegative(TabMiddleOnOffImageWidth, TabMiddleOnOffImageHeight);
					empty4 = TabMiddleOnOffBottomCssClass;
					empty5 = TabMiddleOnOffBottomImageUrl;
					empty6 = WidthHeightAttributesIfNotNegative(TabMiddleOnOffBottomImageWidth, TabMiddleOnOffBottomImageHeight);
				}
				else if (flag2)
				{
					empty = TabMiddleOffOnCssClass;
					empty2 = TabMiddleOffOnImageUrl;
					empty3 = WidthHeightAttributesIfNotNegative(TabMiddleOffOnImageWidth, TabMiddleOffOnImageHeight);
					empty4 = TabMiddleOffOnBottomCssClass;
					empty5 = TabMiddleOffOnBottomImageUrl;
					empty6 = WidthHeightAttributesIfNotNegative(TabMiddleOffOnBottomImageWidth, TabMiddleOffOnBottomImageHeight);
				}
				else
				{
					empty = TabMiddleOffOffCssClass;
					empty2 = TabMiddleOffOffImageUrl;
					empty3 = WidthHeightAttributesIfNotNegative(TabMiddleOffOffImageWidth, TabMiddleOffOffImageHeight);
					empty4 = TabMiddleOffOffBottomCssClass;
					empty5 = TabMiddleOffOffBottomImageUrl;
					empty6 = WidthHeightAttributesIfNotNegative(TabMiddleOffOffBottomImageWidth, TabMiddleOffOffBottomImageHeight);
				}
				if (empty2 != null && empty2.Length > 0)
				{
					output.Write("<td valign=\"top\" ");
					HttpEncodingUtility.HtmlAttributeEncode("class", empty, output);
					output.Write("><img\talt=\"\" ");
					HttpEncodingUtility.HtmlUrlAttributeEncode("src", empty2, output);
					output.Write(empty3 + "/></td>");
				}
				if (empty5 != null && empty5.Length > 0)
				{
					sbBottomRowHtml.Append("<td class=\"");
					sbBottomRowHtml.Append(HttpEncodingUtility.HtmlAttributeEncode(TabLeftOnBottomCssClass));
					sbBottomRowHtml.Append("\"><img\talt=\"\" src=\"");
					sbBottomRowHtml.Append(SPHttpUtility.HtmlUrlAttributeEncode(empty5));
					sbBottomRowHtml.Append("\"" + empty6 + "/></td>");
				}
				string empty7 = string.Empty;
				if (flag2)
				{
					empty = TabOnCssClass;
					empty7 = TabOnHoverCssClass;
					empty4 = TabOnBottomCssClass;
				}
				else
				{
					empty = TabOffCssClass;
					empty7 = TabOffHoverCssClass;
					empty4 = TabOffBottomCssClass;
				}
				output.Write("<td nowrap");
				HttpEncodingUtility.HtmlAttributeEncode("class", empty, output);
				output.Write(" onmouseover=\"ChangeTabTdClass(this, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(empty7) + "');\"");
				output.Write(" onmouseout=\"ChangeTabTdClass(this, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(empty) + "');\"");
				output.Write('>');
				sbBottomRowHtml.Append("<td class=\"");
				sbBottomRowHtml.Append(HttpEncodingUtility.HtmlAttributeEncode(empty4));
				sbBottomRowHtml.Append("\">");
				if (tab2.ImageUrl != null && tab2.ImageUrl.Length > 0)
				{
					output.Write("<img alt=\"\"\t");
					HttpEncodingUtility.HtmlUrlAttributeEncode("src", tab2.ImageUrl, output);
					output.Write(" hspace=2 width=16 height=16></td><td ");
					HttpEncodingUtility.HtmlAttributeEncode("class", empty, output);
					output.Write('>');
					sbBottomRowHtml.Append(text);
					sbBottomRowHtml.Append("</td><td class=\"");
					sbBottomRowHtml.Append(HttpEncodingUtility.HtmlAttributeEncode(empty4));
					sbBottomRowHtml.Append("\">");
				}
				tab2.RenderControl(output);
				sbBottomRowHtml.Append(text);
				output.Write("</td>");
				sbBottomRowHtml.Append("</td>");
				flag = flag2;
			}
			if (flag2)
			{
				empty = TabRightOnCssClass;
				empty2 = TabRightOnImageUrl;
				empty3 = WidthHeightAttributesIfNotNegative(TabRightOnImageWidth, TabRightOnImageHeight);
				empty4 = TabRightOnBottomCssClass;
				empty5 = TabRightOnBottomImageUrl;
				empty6 = WidthHeightAttributesIfNotNegative(TabRightOnBottomImageWidth, TabRightOnBottomImageHeight);
			}
			else
			{
				empty = TabRightOffCssClass;
				empty2 = TabRightOffImageUrl;
				empty3 = WidthHeightAttributesIfNotNegative(TabRightOffImageWidth, TabRightOffImageHeight);
				empty4 = TabRightOffBottomCssClass;
				empty5 = TabRightOffBottomImageUrl;
				empty6 = WidthHeightAttributesIfNotNegative(TabRightOffBottomImageWidth, TabRightOffBottomImageHeight);
			}
			if (empty2 != null && empty2.Length > 0)
			{
				output.Write("<td valign=\"top\" ");
				HttpEncodingUtility.HtmlAttributeEncode("class", empty, output);
				output.Write("><img\talt=\"\" ");
				HttpEncodingUtility.HtmlUrlAttributeEncode("src", empty2, output);
				output.Write(empty3 + "/></td>");
			}
			if (empty5 != null && empty5.Length > 0)
			{
				sbBottomRowHtml.Append("<td\tclass=\"");
				sbBottomRowHtml.Append(HttpEncodingUtility.HtmlAttributeEncode(TabLeftOnBottomCssClass));
				sbBottomRowHtml.Append("\"><img\talt=\"\" src=\"");
				sbBottomRowHtml.Append(SPHttpUtility.HtmlUrlAttributeEncode(empty5));
				sbBottomRowHtml.Append("\"" + empty6 + "/></td>");
			}
			output.Write("<td valign=\"top\" ");
			HttpEncodingUtility.HtmlAttributeEncode("class", TabRightExtensionCssClass, output);
			output.Write(">" + text);
			output.Write("</td>");
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<table cellspacing=\"0\" cellpadding=\"0\" border=\"0\"");
		HttpEncodingUtility.HtmlAttributeEncode("class", TabAreaCssClass, output);
		output.Write("><tr>");
		base.Render(output);
		output.Write("</tr><tr>");
		output.Write(sbBottomRowHtml.ToString());
		output.Write("</tr></table>");
	}

	protected override void OnPreRender(EventArgs e)
	{
		string text = "\r\n                    function ChangeTabTdClass(td, className)\r\n                    {\r\n                       if(td == null)\r\n                          return;\r\n                       td.className = className;\r\n                    }\r\n             ";
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "__TabstripScript__", text);
		CssRegistration.Register("Themable/portal.css");
	}

	private string WidthHeightAttributesIfNotNegative(int nWidth, int nHeight)
	{
		string text = string.Empty;
		if (nWidth >= 0)
		{
			text = text + " width=\"" + nWidth.ToString(CultureInfo.CurrentCulture) + "\"";
		}
		if (nHeight >= 0)
		{
			text = text + " height=\"" + nHeight.ToString(CultureInfo.CurrentCulture) + "\"";
		}
		return text;
	}
}
