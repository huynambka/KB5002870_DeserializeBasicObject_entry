using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class EcbEnabledTreeNode : TreeNode
{
	private const string TreeViewMenuPrefix = "OL";

	private const string TreeNodeSpanTag = "<span id=\"CmsTreeNode_{0:S}\">";

	private const string ScalabilityTrimmingNodeImage = "/_layouts/images/gosearch.gif";

	private TreeViewEcbMenu ecbMenu;

	protected EcbEnabledTreeView ownerTreeView;

	internal bool IncludeDocSets { get; set; }

	internal EcbEnabledTreeNode(EcbEnabledTreeView owner)
		: base(owner, isRoot: false)
	{
		ownerTreeView = owner;
	}

	internal EcbEnabledTreeNode(EcbEnabledTreeView owner, SPWeb web)
		: base(SPHttpUtility.HtmlEncode(web.Title))
	{
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(web);
		base.Value = objectSerializer.Id;
		base.ImageUrl = objectSerializer.IconUrl;
		base.ImageToolTip = objectSerializer.IconToolTip;
		ownerTreeView = owner;
	}

	internal EcbEnabledTreeNode(EcbEnabledTreeView owner, PublishingWeb area)
		: base(SPHttpUtility.HtmlEncode(area.Title))
	{
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(area);
		base.Value = objectSerializer.Id;
		base.ImageUrl = objectSerializer.IconUrl;
		base.ImageToolTip = objectSerializer.IconToolTip;
		ownerTreeView = owner;
	}

	internal EcbEnabledTreeNode(EcbEnabledTreeView owner, SPList list)
		: base(SPHttpUtility.HtmlEncode(list.Title))
	{
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(list);
		base.Value = objectSerializer.Id;
		base.ImageUrl = objectSerializer.IconUrl;
		base.ImageToolTip = objectSerializer.IconToolTip;
		ownerTreeView = owner;
	}

	internal EcbEnabledTreeNode(EcbEnabledTreeView owner, SPFolder folder)
		: base(SPHttpUtility.HtmlEncode(folder.Name))
	{
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(folder);
		base.Value = objectSerializer.Id;
		base.ImageUrl = objectSerializer.IconUrl;
		base.ImageToolTip = objectSerializer.IconToolTip;
		ownerTreeView = owner;
	}

	internal EcbEnabledTreeNode(EcbEnabledTreeView owner, TreeNode parentTreeNode)
		: base(Resources.GetString("TreeViewScalabilityNodeText"))
	{
		base.Value = parentTreeNode.Value;
		base.ImageUrl = "/_layouts/images/gosearch.gif";
		base.ImageToolTip = Resources.GetString("TreeViewScalabilityNodeToolTip");
		ownerTreeView = owner;
	}

	protected virtual TreeViewEcbMenu createEcbMenu(Control ownerTreeView, ObjectSerializer treeViewObject, ObjectSerializer treeViewObjectParent)
	{
		return null;
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	protected override void RenderPreText(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "true");
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(ownerTreeView.SPSite, base.Value);
		string text = SPHttpUtility.HtmlEncode(HttpUtility.HtmlDecode(objectSerializer.AutomationId));
		writer.Write(string.Format(CultureInfo.InvariantCulture, "<span id=\"CmsTreeNode_{0:S}\">", new object[1] { text }));
		if (!ownerTreeView.DrawEcbMenus || !(base.ImageUrl != "/_layouts/images/gosearch.gif"))
		{
			return;
		}
		string context = ((base.Parent == null) ? base.Value : base.Parent.Value);
		ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(ownerTreeView.SPSite, context);
		if (!SPKillSwitch.IsActivated(new Guid("FBF007BF-B976-4277-8824-DB33AE9D6FA7"), "1/12/2016", "skip failed ECB item"))
		{
			try
			{
				ecbMenu = createEcbMenu(ownerTreeView, objectSerializer, objectSerializer2);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17647010u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "EcbEnabledTreeNode.createEcbMenu failed to create ECB menu.  SiteID: " + ((objectSerializer.Site == null) ? "treeViewObject.Site is null" : objectSerializer.Site.ID.ToString()) + " WebID: " + ((objectSerializer.Web == null) ? "treeViewObject.Web is null" : objectSerializer.Web.ID.ToString()) + " ListID: " + ((objectSerializer.List == null) ? "treeViewObject.List is null" : objectSerializer.List.ID.ToString()) + " Exception: " + ex.ToString());
				ecbMenu = null;
			}
		}
		else
		{
			ecbMenu = createEcbMenu(ownerTreeView, objectSerializer, objectSerializer2);
		}
		if (ecbMenu == null)
		{
			return;
		}
		string text2 = CommonUtilities.GetUniqueControlId("EcbEnabledTreeNode") + text;
		((Menu)ecbMenu).ClientIdOverride = text2;
		((Menu)ecbMenu).AlignmentElementOverrideClientId = text2 + "_t";
		((Menu)ecbMenu).GetMenuFromIdClientFunction = "Smt_GetMenuFromClientId";
		writer.Write(((Menu)ecbMenu).PreLinkHtml);
		Dictionary<string, string> linkExtraAttributesDictionary = ((Menu)ecbMenu).LinkExtraAttributesDictionary;
		foreach (KeyValuePair<string, string> item in linkExtraAttributesDictionary)
		{
			writer.AddAttribute(item.Key, item.Value);
		}
		writer.AddAttribute("__smtNodeId", ((Control)(object)ecbMenu).ClientID);
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	protected override void RenderPostText(HtmlTextWriter writer)
	{
		string text = string.Empty;
		if (ownerTreeView.DrawEcbMenus && base.ImageUrl != "/_layouts/images/gosearch.gif" && ecbMenu != null)
		{
			text += ((Menu)ecbMenu).PostLinkHtml;
		}
		text += "</span>";
		writer.Write(text);
	}
}
