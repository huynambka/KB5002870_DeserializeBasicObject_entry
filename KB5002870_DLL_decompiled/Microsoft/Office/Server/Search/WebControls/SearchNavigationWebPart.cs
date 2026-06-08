using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:SearchNavigationWebPart")]
public class SearchNavigationWebPart : WebPart
{
	private string queryGroupName = QueryGroup.DefaultName;

	private int maxLinksBeforeOverflow = 5;

	private IList<SPNavigationNode> navNodes;

	private SPNavigationNode selectedNode;

	private int selectedIndex = -1;

	private string overflowContainerId = string.Empty;

	private static readonly string ULSLogPrefix = "SearchNavigationWebPart::";

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string QueryGroupName
	{
		get
		{
			return queryGroupName;
		}
		set
		{
			queryGroupName = QueryGroup.NormalizeQueryGroupName(value);
		}
	}

	[DefaultValue(5)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public int MaxLinksBeforeOverflow
	{
		get
		{
			return maxLinksBeforeOverflow;
		}
		set
		{
			maxLinksBeforeOverflow = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		if (SPContext.Current == null)
		{
			ULS.SendTraceTag(4862929u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "{0}SPContext.Current is null. Aborting OnLoad in NavigationWebpart", ULSLogPrefix);
			return;
		}
		if (SPContext.Current.Web == null)
		{
			ULS.SendTraceTag(4862930u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "{0}SPContext.Current.Web is null. Aborting OnLoad in NavigationWebpart", ULSLogPrefix);
			return;
		}
		if (SPContext.Current.Web.Navigation == null)
		{
			ULS.SendTraceTag(4862931u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "{0}SPContext.Current.Web.Navigation is null. Aborting OnLoad in NavigationWebpart", ULSLogPrefix);
			return;
		}
		overflowContainerId = ((Control)(object)this).ClientID + "_navOverflow";
		((Control)this).OnLoad(e);
		SiteMapNode searchRootNode = SearchProvisionUtils.SearchRootNode;
		if (searchRootNode != null)
		{
			SPNavigationNodeCollection searchNav = SPContext.Current.Web.Navigation.SearchNav;
			if (searchNav != null)
			{
				navNodes = new List<SPNavigationNode>(((SPBaseCollection)searchNav).Count);
				int num = -1;
				foreach (SPNavigationNode item in (SPBaseCollection)searchNav)
				{
					SPNavigationNode val = item;
					string text = val.Properties[SearchAdminSettings.AudiencePropertyName] as string;
					if (!string.IsNullOrEmpty(text) && !SearchAdminUtils.IsSPFSKU())
					{
						if (!AudienceManager.IsCurrentUserInAudienceOf(text, showUntargetedAudience: true))
						{
							ULS.SendTraceTag(4862932u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "{0}Current user is not in audience '{1}', node '{2}' will not be rendered.", ULSLogPrefix, text, val.Title);
							continue;
						}
					}
					else
					{
						ULS.SendTraceTag(4862933u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "{0}Node '{1}' has no audience set.", ULSLogPrefix, val.Title);
					}
					num++;
					if (MatchesCurrentUrl(val.Url))
					{
						selectedIndex = num;
					}
					navNodes.Add(val);
				}
				selectedNode = navNodes.Cast<SPNavigationNode>().FirstOrDefault((SPNavigationNode n) => MatchesCurrentUrl(n.Url));
			}
		}
		CssRegistration.Register("Themable/searchv15.css");
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	public override ToolPart[] GetToolParts()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[2]
		{
			new SearchNavigationToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	public override void RenderBeginTag(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Id, ((Control)(object)this).ClientID + "_SRCHNAV");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-srchnav");
		((Panel)this).RenderBeginTag(writer);
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		if (navNodes == null || navNodes.Count == 0)
		{
			return;
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-srchnav-list");
		writer.RenderBeginTag(HtmlTextWriterTag.Ul);
		int num = maxLinksBeforeOverflow;
		if (selectedNode != null)
		{
			selectedIndex = navNodes.IndexOf(selectedNode);
			if (selectedIndex >= num)
			{
				num--;
			}
		}
		num = Math.Min(num, navNodes.Count);
		int index;
		for (index = 0; index < num; index++)
		{
			RenderItem(writer, navNodes[index], index == selectedIndex);
		}
		if (selectedIndex >= maxLinksBeforeOverflow)
		{
			RenderItem(writer, selectedNode, isSelected: true);
		}
		if (index < navNodes.Count && (index != selectedIndex || index != navNodes.Count - 1))
		{
			RenderOverflowContainer(writer, delegate
			{
				for (; index < navNodes.Count; index++)
				{
					if (index != selectedIndex)
					{
						RenderOverflowItem(writer, navNodes[index]);
					}
				}
			});
		}
		writer.RenderEndTag();
		string text = ((Control)(object)this).ClientID + "navstartupscript";
		if (!SPPageContentManager.IsStartupScriptRegistered(((Control)(object)this).Page, ((object)this).GetType(), text))
		{
			string text2 = "\r\n                $addHandler(document.body, 'click', Function.createDelegate(null, function(e) {\r\n                    var navOverflow = $get('" + SPHttpUtility.EcmaScriptStringLiteralEncode(overflowContainerId) + "');\r\n                    if (navOverflow != null) navOverflow.style.display = 'none';\r\n                }));";
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), text, text2);
		}
	}

	private void RenderItem(HtmlTextWriter writer, SPNavigationNode node, bool isSelected)
	{
		string text = string.Empty;
		if (node != null)
		{
			text = (node.Properties.ContainsKey(SearchAdminSettings.LinkTargetPropertyName) ? (node.Properties[SearchAdminSettings.LinkTargetPropertyName] as string) : string.Empty);
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-srchnav-item ms-verticalAlignTop");
		writer.RenderBeginTag(HtmlTextWriterTag.Li);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-displayInline");
		writer.RenderBeginTag(HtmlTextWriterTag.H2);
		writer.AddAttribute(HtmlTextWriterAttribute.Id, isSelected ? (((Control)(object)this).ClientID + "_SELECTED_SRCHNAVITEM") : (((Control)(object)this).ClientID + "_SRCHNAVITEM"));
		writer.AddAttribute(HtmlTextWriterAttribute.Href, "javascript: {}");
		writer.AddAttribute(HtmlTextWriterAttribute.Onclick, $"\r\n                EnsureScriptFunc(\"SearchUI.js\", \"Srch.SU\", function() {{ Srch.SU.navItemClicked(\"{SPHttpUtility.EcmaScriptStringLiteralEncode(QueryGroupName)}\", \"{SPHttpUtility.EcmaScriptStringLiteralEncode(node.Url)}\", \"{SPHttpUtility.EcmaScriptStringLiteralEncode(text)}\"); }})");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, isSelected ? "ms-srchnav-link-selected" : "ms-srchnav-link");
		string text2 = SearchCommon.ResolveResource(node.Title);
		writer.AddAttribute(HtmlTextWriterAttribute.Title, string.Format(WebPartPlatform.Current.GetLocResourceString(isSelected ? LocStringId.SearchNavigation_SelectedNode_AltText : LocStringId.SearchNavigation_UnselectedNode_AltText), text2));
		writer.RenderBeginTag(HtmlTextWriterTag.A);
		writer.Write(SPHttpUtility.HtmlEncode(text2));
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private void RenderOverflowItem(HtmlTextWriter writer, SPNavigationNode node)
	{
		string text = string.Empty;
		if (node != null)
		{
			text = (node.Properties.ContainsKey(SearchAdminSettings.LinkTargetPropertyName) ? (node.Properties[SearchAdminSettings.LinkTargetPropertyName] as string) : string.Empty);
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-srchnav-menu-item");
		writer.RenderBeginTag(HtmlTextWriterTag.Li);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-srchnav-menu-link");
		writer.AddAttribute(HtmlTextWriterAttribute.Href, $"javascript:EnsureScriptFunc(\"SearchUI.js\", \"Srch.SU\", function() {{ Srch.SU.navItemClicked(\"{SPHttpUtility.EcmaScriptStringLiteralEncode(QueryGroupName)}\", \"{SPHttpUtility.EcmaScriptStringLiteralEncode(node.Url)}\", \"{SPHttpUtility.EcmaScriptStringLiteralEncode(text)}\"); }})");
		string text2 = SearchCommon.ResolveResource(node.Title);
		writer.AddAttribute(HtmlTextWriterAttribute.Title, string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchNavigation_UnselectedNode_AltText), text2));
		writer.RenderBeginTag(HtmlTextWriterTag.A);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-srchnav-menu-label");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-srchnav-menu-title");
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		writer.Write(SPHttpUtility.HtmlEncode(text2));
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private void RenderOverflowContainer(HtmlTextWriter writer, Action renderOverflowItems)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-srchnav-overflow ms-srchnav-item ms-verticalAlignMiddle");
		writer.RenderBeginTag(HtmlTextWriterTag.Li);
		writer.AddAttribute(HtmlTextWriterAttribute.Id, ((Control)(object)this).ClientID + "_moreGlyph");
		writer.AddAttribute(HtmlTextWriterAttribute.Href, "javascript: {}");
		writer.AddAttribute(HtmlTextWriterAttribute.Onclick, "\r\n                var navOverflow = $get('" + SPHttpUtility.EcmaScriptStringLiteralEncode(overflowContainerId) + "');\r\n                if (navOverflow != null) {if (navOverflow.style.display == 'none') {navOverflow.style.display = '';} else {navOverflow.style.display = 'none';}}\r\n                if (event.stopPropagation) {\r\n                    event.stopPropagation();\r\n                }\r\n                else {\r\n                    event.cancelBubble = true;\r\n                }");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-srchnav-more-glyph");
		writer.RenderBeginTag(HtmlTextWriterTag.A);
		writer.RenderEndTag();
		writer.AddAttribute(HtmlTextWriterAttribute.Id, overflowContainerId);
		writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-shadow ms-core-defaultFont ms-srchnav-overflow-container");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-srchnav-menu-list");
		writer.RenderBeginTag(HtmlTextWriterTag.Ul);
		renderOverflowItems();
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private bool MatchesCurrentUrl(string url)
	{
		string text = SPAlternateUrl.ContextUri.ToString().ToUpper(CultureInfo.InvariantCulture);
		return text.IndexOf(url.ToUpper(CultureInfo.InvariantCulture), StringComparison.InvariantCultureIgnoreCase) >= 0;
	}
}
