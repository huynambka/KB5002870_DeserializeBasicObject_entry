using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FeatureLinks : WebControl
{
	public enum Mode
	{
		LinksPage,
		CreatePage
	}

	private Mode m_displayMode;

	public string Location
	{
		get
		{
			if (ViewState["Location"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["Location"] = value;
		}
	}

	public string GroupId
	{
		get
		{
			if (ViewState["GroupId"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["GroupId"] = value;
		}
	}

	public Mode DisplayMode
	{
		get
		{
			return m_displayMode;
		}
		set
		{
			m_displayMode = value;
		}
	}

	public string FeatureScope
	{
		get
		{
			return ViewState["FeatureScope"] as string;
		}
		set
		{
			ViewState["FeatureScope"] = value;
		}
	}

	public string LinksTablePath
	{
		get
		{
			if (ViewState["LinksTablePath"] is string result)
			{
				return result;
			}
			return "~/" + SPUtility.ContextControlTemplatesFolder + "/";
		}
		set
		{
			ViewState["LinksTablePath"] = value;
		}
	}

	public event EventHandler<AddLinkEventArgs> AddLink;

	protected virtual void OnAddLink(AddLinkEventArgs e)
	{
		if (this.AddLink != null)
		{
			this.AddLink(this, e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		SPList list = SPContext.Current.List;
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		List<SPCustomActionElement> list2 = availableProvider.QueryForCustomActions(SPControl.GetContextWeb(Context), list, FeatureScope, Location, GroupId);
		if (list2.Count <= 0)
		{
			return;
		}
		SPListTemplateType listTemplate = SPContext.Current.ListTemplate;
		int num = (int)listTemplate;
		string str = num.ToString(NumberFormatInfo.InvariantInfo);
		LinksTable linksTable = null;
		if (m_displayMode == Mode.LinksPage)
		{
			linksTable = (LinksTable)Page.LoadControl(LinksTablePath + "LinksTable.ascx");
			Controls.Add(linksTable);
		}
		foreach (SPCustomActionElement item in list2)
		{
			bool flag = listTemplate == SPListTemplateType.InvalidType || item.RegistrationType == null || item.RegistrationId == null || !SPUtility.StsCompareStrings(item.RegistrationType, "List") || SPUtility.StsCompareStrings(item.RegistrationId, str);
			if (!flag && item.RegistrationType != null && item.RegistrationId != null && list != null && list.HasListScopedUserCustomActions && SPUtility.StsCompareStrings(item.RegistrationType, "List") && SPUtility.StsCompareStrings(item.RegistrationId, list.InternalName))
			{
				flag = true;
			}
			if (!flag)
			{
				continue;
			}
			HyperLink hyperLink = FeatureLinkHelper.ActionToHyperLink(item);
			OnAddLink(new AddLinkEventArgs(hyperLink, item));
			if (!hyperLink.Visible)
			{
				continue;
			}
			hyperLink.TabIndex = TabIndex;
			if (m_displayMode == Mode.CreatePage)
			{
				if (contextWeb != null && contextWeb.UIVersion < 4)
				{
					hyperLink.Attributes["title"] = string.Empty;
					HtmlTable htmlTable = new HtmlTable();
					htmlTable.Style.Add(HtmlTextWriterStyle.Padding, "3px 0px 3px 4px;");
					htmlTable.Attributes.Add("class", "ms-itemstatic");
					htmlTable.Attributes.Add("onclick", "javascript:NavigateInnerHref(event)");
					htmlTable.Border = 0;
					htmlTable.CellPadding = 0;
					htmlTable.CellSpacing = 0;
					htmlTable.Width = "100%";
					string text = item.ImageUrl;
					if (string.IsNullOrEmpty(text))
					{
						text = AdminPageNames.BlankImage;
					}
					htmlTable.Attributes.Add("onmouseover", string.Format(CultureInfo.InvariantCulture, "this.className='ms-itemhover';ShowListInformation('{0}','{1}','{2}');", new object[3]
					{
						SPHttpUtility.EcmaScriptStringLiteralEncode(item.Title),
						SPHttpUtility.EcmaScriptStringLiteralEncode(item.Description),
						SPHttpUtility.EcmaScriptStringLiteralEncode(text)
					}));
					htmlTable.Attributes.Add("onmouseout", "this.className='ms-itemstatic';HideListInformation();");
					HtmlTableRow htmlTableRow = new HtmlTableRow();
					HtmlTableCell htmlTableCell = new HtmlTableCell();
					htmlTableCell.VAlign = "top";
					htmlTableCell.NoWrap = true;
					htmlTableCell.Attributes.Add("class", "ms-descriptiontext");
					htmlTableCell.Style.Add(HtmlTextWriterStyle.PaddingTop, "1px");
					HtmlImage htmlImage = new HtmlImage();
					htmlImage.Src = "/" + SPUtility.ContextLayoutsFolder + "/images/setrect.gif";
					htmlImage.Width = 5;
					htmlImage.Height = 5;
					htmlImage.Alt = string.Empty;
					htmlTableCell.Controls.Add(htmlImage);
					htmlTableCell.Controls.Add(new LiteralControl("&#160;"));
					htmlTableRow.Cells.Add(htmlTableCell);
					htmlTableCell = new HtmlTableCell();
					htmlTableCell.VAlign = "top";
					htmlTableCell.Width = "100%";
					htmlTableCell.Attributes.Add("class", "ms-descriptiontext");
					htmlTableCell.Controls.Add(hyperLink);
					htmlTableRow.Cells.Add(htmlTableCell);
					htmlTable.Rows.Add(htmlTableRow);
					Controls.Add(htmlTable);
				}
				else
				{
					hyperLink.Attributes["title"] = string.Empty;
					string text2 = item.ImageUrl;
					if (string.IsNullOrEmpty(text2))
					{
						text2 = AdminPageNames.BlankImage;
					}
					string format = "<li class=\"ms-create-listitem\">\r\n    <a class=\"ms-create-listitem-a\" onmouseover=\"this.rel='';ShowListInformation('{0}','{1}','{2}')\" onmouseout=\"HideListInformation()\" href=\"{3}\" id=\"{4}\" tabindex=\"{5}\">\r\n        <img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" class=\"ms-create-listitem-a-img\" alt=\"{6}\" />\r\n        <span class=\"ms-create-listitem-a-text\">{7}</span>\r\n    </a>\r\n</li>";
					string text3 = string.Format(CultureInfo.InvariantCulture, format, SPHttpUtility.EcmaScriptStringLiteralEncode(item.Title), SPHttpUtility.EcmaScriptStringLiteralEncode(item.Description), SPHttpUtility.EcmaScriptStringLiteralEncode(text2), SPHttpUtility.HtmlEncode(hyperLink.NavigateUrl), SPHttpUtility.HtmlEncode(item.Id), SPHttpUtility.HtmlEncode(TabIndex), SPHttpUtility.HtmlEncode(item.Description), SPHttpUtility.HtmlEncode(item.Title));
					Literal literal = new Literal();
					literal.Text = text3;
					literal.Mode = LiteralMode.PassThrough;
					Controls.Add(literal);
				}
			}
			else
			{
				linksTable.Links.Controls.Add(hyperLink);
			}
		}
	}
}
