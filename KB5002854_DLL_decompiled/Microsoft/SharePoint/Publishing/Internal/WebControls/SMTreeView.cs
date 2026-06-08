using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SMTreeView : EcbEnabledTreeView, ISmtPageControl
{
	internal delegate void SmtContextChangedEventHandler(object sender, SmtContextChangedEventArgs e);

	private const string DeleteScriptName = "SmtTVEcbDelete";

	private const string DeleteWebScriptName = "SmtTVEcbDeleteWeb";

	private const string EcbDeleteScriptMask = "function SmtTVEcbDelete( smtObjectId ){{\n    var proceed = confirm('{0:S}'); \n    if(proceed)\n    {{         if(smtObjectId != null)\n        {{             theForm.{1:S}.value = smtObjectId;\n            {2:S}\n        }}\n    }}\n}}\n";

	private const string EcbDeleteScriptKey = "TVEcbDelete";

	internal const string EcbDeleteTargetHiddenFieldName = "TVEcbDeleteTarget";

	private const string EcbDeleteWebScriptMask = "function SmtTVEcbDeleteWeb( smtObjectId ){{ \n    var proceed = confirm('{0:S}');\n    if(proceed)\n    {{         if(smtObjectId != null)\n        {{\n            theForm.{1:S}.value = smtObjectId; \n\r            {2:S} \n\r        }}     }} \n\r}}\n\r ";

	private const string EcbDeleteWebScriptKey = "TVEcbDeleteWeb";

	private DateTime startTreeviewTime = DateTime.Now;

	private string ecbDeleteScript;

	private string ecbDeleteWebScript;

	private SmtContextManager smtContextManager;

	private string webTitleValue = string.Empty;

	internal SmtContextManager SmtContextManager
	{
		get
		{
			if (smtContextManager == null)
			{
				smtContextManager = new SmtContextManager();
			}
			return smtContextManager;
		}
		set
		{
			smtContextManager = value;
		}
	}

	public string WebTitle
	{
		get
		{
			if (string.IsNullOrEmpty(webTitleValue))
			{
				ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(base.SPSite, base.SelectedNode.Value);
				if (objectSerializer != null)
				{
					webTitleValue = objectSerializer.Web.Title;
				}
			}
			return webTitleValue;
		}
	}

	internal event SmtContextChangedEventHandler ContextChanged;

	internal void Delete(string smtObjectid)
	{
		object[] data = new object[1] { smtObjectid };
		ULS.SendTraceTag(895841650u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMTreeView: Deleting '{0}'", data);
		try
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(smtObjectid);
			SmtInvokeCommonOperations.DeleteList(arrayList, base.SPSite);
			UpdateTreeAfterDelete(smtObjectid, resetContext: true);
		}
		catch (ArgumentNullException)
		{
			ULS.SendTraceTag(1680961891u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "SMTreeView: ArgumentNullException when deleting '{0}'", data);
		}
	}

	internal void raiseContextChanged(SmtContextChangedEventArgs e)
	{
		if (this.ContextChanged != null)
		{
			this.ContextChanged(this, e);
		}
	}

	internal void selectContext(TreeNode newNode)
	{
		if (newNode != null)
		{
			newNode.Select();
			OnSelectedNodeChanged(new EventArgs());
		}
	}

	internal void UpdateTreeAfterDelete(string deletedSmtObjectId, bool resetContext)
	{
		TreeNode treeNode = TraverseToTreeNodeEx(base.Nodes[0], deletedSmtObjectId);
		string value = base.SelectedNode.Value;
		if (treeNode == null)
		{
			return;
		}
		TreeNode parent = treeNode.Parent;
		if (parent != null)
		{
			RefreshTreeNode(parent);
			if (resetContext && base.SelectedNode == null && treeNode.Value == value)
			{
				selectContext(parent);
			}
		}
	}

	internal override EcbEnabledTreeNode CreateNode(PublishingWeb area, EcbEnabledTreeNode parent)
	{
		return new SmtTreeNode(this, area);
	}

	internal override EcbEnabledTreeNode CreateNode(SPWeb web, EcbEnabledTreeNode parent)
	{
		return new SmtTreeNode(this, web);
	}

	internal override EcbEnabledTreeNode CreateNode(SPList list, EcbEnabledTreeNode parent)
	{
		return new SmtTreeNode(this, list);
	}

	internal override EcbEnabledTreeNode CreateNode(SPFolder folder, EcbEnabledTreeNode parent)
	{
		return new SmtTreeNode(this, folder);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		BorderStyle = BorderStyle.None;
		BorderWidth = new Unit(0.0, UnitType.Pixel);
		BorderColor = Color.Transparent;
		base.NodeStyle.BorderColor = Color.Transparent;
		base.NodeStyle.BorderStyle = BorderStyle.None;
		base.NodeStyle.BorderWidth = new Unit(0.0, UnitType.Pixel);
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!"SmtTVEcbDelete".Contains("Smt"))
		{
			"SmtTVEcbDeleteWeb".Contains("Smt");
		}
		if (this != null && ((ISmtPageControl)this).GetPostBackHandler() != null)
		{
			SPPageContentManager.RegisterHiddenField(Page, "TVEcbDeleteTarget", "");
			ecbDeleteScript = string.Format(CultureInfo.InvariantCulture, "function SmtTVEcbDelete( smtObjectId ){{\n    var proceed = confirm('{0:S}'); \n    if(proceed)\n    {{         if(smtObjectId != null)\n        {{             theForm.{1:S}.value = smtObjectId;\n            {2:S}\n        }}\n    }}\n}}\n", new object[3]
			{
				Resources.GetString("SmtItemDeleteWarning"),
				"TVEcbDeleteTarget",
				Page.ClientScript.GetPostBackEventReference(((ISmtPageControl)this).GetPostBackHandler(), "DeleteEvent")
			});
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "TVEcbDelete", ecbDeleteScript);
			ecbDeleteWebScript = string.Format(CultureInfo.InvariantCulture, "function SmtTVEcbDeleteWeb( smtObjectId ){{ \n    var proceed = confirm('{0:S}');\n    if(proceed)\n    {{         if(smtObjectId != null)\n        {{\n            theForm.{1:S}.value = smtObjectId; \n\r            {2:S} \n\r        }}     }} \n\r}}\n\r ", new object[3]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("SmtSiteDeleteWarning")),
				"TVEcbDeleteTarget",
				Page.ClientScript.GetPostBackEventReference(((ISmtPageControl)this).GetPostBackHandler(), "DeleteEvent")
			});
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "TVEcbDeleteWeb", ecbDeleteWebScript);
		}
		ObjectSerializer.LogElapsedTime("SmTreeView.OnInit - accumulated", startTreeviewTime);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		CssRegistration.Register("Themable/portal.css");
		ObjectSerializer.LogElapsedTime("SmTreeView.OnLoad - accumulated", startTreeviewTime);
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	protected override TreeNode CreateNode()
	{
		return new SmtTreeNode(this);
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	protected override void OnSelectedNodeChanged(EventArgs e)
	{
		string text = base.SelectedNode.Value;
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(base.SPSite, text);
		if (!objectSerializer.DoesObjectExist)
		{
			ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(base.RootWeb);
			text = objectSerializer2.Id;
			TreeNode treeNode = TraverseToTreeNode(text);
			RefreshTreeNode(treeNode);
			treeNode.Select();
		}
		updatePropertyOnSelectedNodeChanged(text);
		raiseContextChanged(new SmtContextChangedEventArgs(text));
		base.OnSelectedNodeChanged(e);
		ObjectSerializer.LogElapsedTime("SmTreeView.OnSelectedNodeChanged - accumulated", startTreeviewTime);
	}

	protected override TreeNode GetNodeForInitialSelection(TreeNode rootNode, ref bool expand)
	{
		TreeNode result = null;
		string currentSmtContext = SmtContextManager.CurrentSmtContext;
		expand = SmtContextManager.CurrentSmtContextExpanded;
		if (!string.IsNullOrEmpty(currentSmtContext))
		{
			result = TraverseToTreeNode(rootNode, currentSmtContext);
		}
		return result;
	}

	protected override TreeNode InitialLoadCreateRootNode()
	{
		SPWeb val = base.RootWeb;
		bool flag = false;
		if (val.ID != base.SPSite.RootWeb.ID)
		{
			SPWeb parentWeb = val.ParentWeb;
			while (parentWeb != null && ((SPSecurableObject)parentWeb).DoesUserHavePermissions((SPBasePermissions)67108864))
			{
				val = parentWeb;
				parentWeb = val.ParentWeb;
				flag = true;
			}
		}
		if (flag)
		{
			base.RootWeb = val;
		}
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(val);
		PublishingWeb area = objectSerializer.Area;
		EcbEnabledTreeNode ecbEnabledTreeNode = ((area == null) ? CreateNode(val, null) : CreateNode(area, null));
		ecbEnabledTreeNode.PopulateOnDemand = true;
		base.Nodes.Add(ecbEnabledTreeNode);
		return ecbEnabledTreeNode;
	}

	SmtContextManager ISmtPageControl.GetSmtContextManager()
	{
		return SmtContextManager;
	}

	Control ISmtPageControl.GetPostBackHandler()
	{
		return FindControl(base.PostBackEventHandlerId);
	}

	string ISmtPageControl.GetDeleteWebScript(string param)
	{
		if (string.IsNullOrEmpty(param))
		{
			return string.Empty;
		}
		return "SmtTVEcbDeleteWeb('" + param + "')";
	}

	string ISmtPageControl.GetDeleteScript(string param)
	{
		if (string.IsNullOrEmpty(param))
		{
			return string.Empty;
		}
		return "SmtTVEcbDelete('" + param + "')";
	}

	private void updatePropertyOnSelectedNodeChanged(string smtObjectId)
	{
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(base.SPSite, smtObjectId);
		webTitleValue = objectSerializer.Title;
	}
}
