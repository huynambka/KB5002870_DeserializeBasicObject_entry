using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingMenu : WebControl
{
	private const string JavascriptHead = "javascript:";

	private const string SeparatorImage = "/_layouts/images/blank.gif";

	private PublishingMenuDisplayStyle displayStyle;

	private string dataSourceId;

	private string text;

	private string navigateUrl;

	private string separatorClass;

	private string separatorString;

	private bool enableHoverClasses = true;

	private MenuFormat menuFormat;

	private MenuAlignment menuAlignment;

	public string Text
	{
		get
		{
			return text;
		}
		set
		{
			text = value;
		}
	}

	public MenuAlignment MenuAlignment
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return menuAlignment;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			menuAlignment = value;
		}
	}

	public string NavigateUrl
	{
		get
		{
			return navigateUrl;
		}
		set
		{
			navigateUrl = value;
		}
	}

	public string DataSourceId
	{
		get
		{
			return dataSourceId;
		}
		set
		{
			dataSourceId = value;
		}
	}

	public PublishingMenuDisplayStyle DisplayStyle
	{
		get
		{
			return displayStyle;
		}
		set
		{
			displayStyle = value;
		}
	}

	public MenuFormat MenuFormat
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return menuFormat;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			menuFormat = value;
		}
	}

	public string SeparatorClass
	{
		get
		{
			return separatorClass;
		}
		set
		{
			separatorClass = value;
		}
	}

	public string SeparatorString
	{
		get
		{
			return separatorString;
		}
		set
		{
			separatorString = value;
		}
	}

	public bool EnableHoverClasses
	{
		get
		{
			return enableHoverClasses;
		}
		set
		{
			enableHoverClasses = value;
		}
	}

	public PublishingMenu()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		base.Attributes.Add("ControlType", GetType().Name);
		menuAlignment = (MenuAlignment)1;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		if (FindControl(dataSourceId) is IHierarchicalDataSource hierarchicalDataSource)
		{
			HierarchicalDataSourceView hierarchicalView = hierarchicalDataSource.GetHierarchicalView("");
			IHierarchicalEnumerable hierarchicalEnumerable = hierarchicalView.Select();
			int num = 0;
			foreach (object item in hierarchicalEnumerable)
			{
				_ = item;
				num = checked(num + 1);
			}
			bool flag = true;
			SortedList sortedList = new SortedList();
			foreach (object item2 in hierarchicalEnumerable)
			{
				if (!(hierarchicalEnumerable.GetHierarchyData(item2) is ConsoleHierarchyData data))
				{
					continue;
				}
				PublishingMenuItem publishingMenuItem = new PublishingMenuItem(data, item2);
				try
				{
					if (publishingMenuItem != null)
					{
						sortedList.Add(publishingMenuItem.Sequence, publishingMenuItem);
					}
				}
				catch (ArgumentException)
				{
					ConsoleError currentError = new ConsoleError(Resources.GetFormattedString("ConsoleDuplicateSequenceErrorMessage", publishingMenuItem.ID, publishingMenuItem.Sequence.ToString(CultureInfo.InvariantCulture)));
					ConsoleUtilities.SetCurrentError(currentError);
				}
			}
			foreach (object value in sortedList.Values)
			{
				if (!(value is PublishingMenuItem publishingMenuItem2))
				{
					continue;
				}
				IHierarchyData originalData = publishingMenuItem2.OriginalData;
				_ = publishingMenuItem2.OriginalItem;
				Menu val = new Menu();
				PublishingMenuTemplate publishingMenuTemplate = new PublishingMenuTemplate();
				if (originalData == null || originalData.GetChildren() == null)
				{
					continue;
				}
				PublishingMenuTemplate.addChildrenRecursive((Control)(object)publishingMenuTemplate, originalData.GetChildren(), val);
				val.Template = (MenuTemplate)(object)publishingMenuTemplate;
				val.MenuFormat = menuFormat;
				val.MenuAlignment = menuAlignment;
				if (!EnableHoverClasses)
				{
					val.HoverCellActiveCssClass = "";
					val.HoverCellInActiveCssClass = "";
				}
				val.Text = publishingMenuItem2.DisplayText;
				((WebControl)(object)val).ToolTip = publishingMenuItem2.DisplayText;
				((Control)(object)val).ID = publishingMenuItem2.ID;
				((WebControl)(object)val).AccessKey = publishingMenuItem2.AccessKey;
				val.NavigateUrl = publishingMenuItem2.NavigateUrl;
				if (publishingMenuItem2.Enabled)
				{
					if (!flag)
					{
						Controls.Add(new LiteralControl("</td><td class=ms-separator><img src=\"" + SPHttpUtility.HtmlUrlAttributeEncode("/_layouts/images/blank.gif") + "\" width=1 height=1 alt=\"\"></td><td nowrap class=\"ms-consoletoolbar\">"));
					}
					else if (num > 0)
					{
						Controls.Add(new LiteralControl("<table style=\"margin-left: 3px;\" cellpadding=\"2\" cellspacing=\"0\" border=\"0\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(ID) + "\" ><tr><td nowrap class=\"ms-consoletoolbar\">"));
					}
					Controls.Add((Control)(object)publishingMenuTemplate);
					Controls.Add((Control)(object)val);
					flag = false;
				}
			}
			foreach (object item3 in hierarchicalEnumerable)
			{
				_ = item3;
			}
			if (!flag && num > 0)
			{
				Controls.Add(new LiteralControl("</td></tr></table>"));
			}
		}
		base.OnPreRender(e);
	}
}
