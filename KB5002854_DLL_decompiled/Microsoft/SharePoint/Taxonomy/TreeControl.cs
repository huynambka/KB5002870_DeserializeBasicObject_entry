using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TreeControl : HierarchicalDataBoundControl, IScriptControl, ICallbackEventHandler
{
	private ScriptManager smgr;

	private string datasourceJSON = string.Empty;

	private string viewPath = string.Empty;

	private TreeNodeCollection nodes;

	private string nameField;

	private string defaultMenuID;

	private string callbackresult;

	public string ViewPath
	{
		get
		{
			return viewPath;
		}
		set
		{
			if (value == null)
			{
				viewPath = string.Empty;
			}
			else
			{
				viewPath = value;
			}
		}
	}

	public TreeNodeCollection Nodes => nodes;

	public string NameField
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	public string DefaultMenuID
	{
		get
		{
			return defaultMenuID;
		}
		set
		{
			defaultMenuID = value;
		}
	}

	public TreeNodeCollection GetChildren(string path)
	{
		return null;
	}

	private string GetChildrenJSON(string path)
	{
		TreeNodeCollection children = GetChildren(path);
		return CovertChildNodesToJSON(children);
	}

	private static string CovertChildNodesToJSON(TreeNodeCollection childNodes)
	{
		if (childNodes == null && childNodes.Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder("[");
		foreach (TreeNode childNode in childNodes)
		{
			stringBuilder.Append(GetTreeNodeToJSON(childNode));
			stringBuilder.Append(",");
		}
		stringBuilder.Remove(checked(stringBuilder.Length - 2), 1);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	private static string GetTreeNodeToJSON(TreeNode node)
	{
		StringBuilder stringBuilder = new StringBuilder("{");
		stringBuilder.Append("ID:" + node.Text + ",");
		stringBuilder.Append("name:" + node.Text + ",");
		stringBuilder.Append("data:");
		stringBuilder.Append(node.Value);
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	private static string EncodeToJSON(object obj)
	{
		string result = string.Empty;
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		try
		{
			result = javaScriptSerializer.Serialize(obj);
		}
		catch (InvalidOperationException)
		{
			ULS.SendTraceTag(1651259749u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Exceeds max JSON length or data.item has circular reference");
		}
		catch (ArgumentException ex2)
		{
			ULS.SendTraceTag(1651259750u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, ex2.Message);
		}
		return result;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void PerformDataBinding()
	{
		base.PerformDataBinding();
		if (base.IsBoundUsingDataSourceID || DataSource != null)
		{
			HierarchicalDataSourceView data = GetData(ViewPath);
			if (data == null)
			{
				throw new InvalidOperationException("No view returned by data source control.");
			}
			IHierarchicalEnumerable hierarchicalEnumerable = data.Select();
			if (hierarchicalEnumerable != null)
			{
				TreeNode treeNode = new TreeNode();
				StringBuilder stringBuilder = new StringBuilder("[");
				stringBuilder.Append(RecurseDataBindInternal(treeNode, hierarchicalEnumerable));
				stringBuilder.Append("]");
				datasourceJSON = stringBuilder.ToString();
				nodes = treeNode.ChildNodes;
			}
		}
	}

	private string RecurseDataBindInternal(TreeNode node, IHierarchicalEnumerable enumerable)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (object item in enumerable)
		{
			IHierarchyData hierarchyData = enumerable.GetHierarchyData(item);
			if (hierarchyData == null)
			{
				continue;
			}
			TreeNode treeNode = new TreeNode();
			if (!string.IsNullOrEmpty(NameField))
			{
				try
				{
					treeNode.Text = DataBinder.GetPropertyValue(hierarchyData, NameField, null);
				}
				catch (HttpException)
				{
					treeNode.Text = string.Empty;
				}
			}
			else
			{
				treeNode.Text = string.Empty;
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(hierarchyData);
				if (properties.Count >= 1 && properties[0].GetValue(hierarchyData) != null)
				{
					treeNode.Text = properties[0].GetValue(hierarchyData).ToString();
				}
			}
			treeNode.Value = EncodeToJSON(hierarchyData.Item);
			node.ChildNodes.Add(treeNode);
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("{");
			stringBuilder.AppendFormat("Name:{0},", EncodeToJSON(treeNode.Text));
			stringBuilder.AppendFormat("Id:{0},", EncodeToJSON(treeNode.Text));
			stringBuilder.AppendFormat("Data:{0}", treeNode.Value);
			if (hierarchyData.HasChildren)
			{
				IHierarchicalEnumerable children = hierarchyData.GetChildren();
				if (children != null)
				{
					string value = RecurseDataBindInternal(treeNode, children);
					stringBuilder.Append(",Children:[");
					stringBuilder.Append(value);
					stringBuilder.Append("]");
				}
			}
			stringBuilder.Append("}");
		}
		return stringBuilder.ToString();
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void OnPreRender(EventArgs e)
	{
		if (!base.DesignMode)
		{
			smgr = ScriptManager.GetCurrent(Page);
			if (smgr == null)
			{
				throw new HttpException("A ScriptManager control must exist on the current page.");
			}
			smgr.RegisterScriptControl(this);
		}
		base.OnPreRender(e);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void Render(HtmlTextWriter writer)
	{
		if (!base.DesignMode)
		{
			smgr.RegisterScriptDescriptors(this);
		}
		base.Render(writer);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal IEnumerable<ScriptReference> GetScriptReferences()
	{
		ScriptReference scriptReference = new ScriptReference();
		scriptReference.Path = ResolveClientUrl("TreeControl.js");
		return new ScriptReference[1] { scriptReference };
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal IEnumerable<ScriptDescriptor> GetScriptDescriptors()
	{
		ScriptControlDescriptor scriptControlDescriptor = new ScriptControlDescriptor("Microsoft.SharePoint.Taxonomy.Tree", ClientID);
		scriptControlDescriptor.AddProperty("data", datasourceJSON);
		scriptControlDescriptor.AddProperty("defaultMenuID", defaultMenuID);
		return new ScriptDescriptor[1] { scriptControlDescriptor };
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	IEnumerable<ScriptReference> IScriptControl.GetScriptReferences()
	{
		return GetScriptReferences();
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	IEnumerable<ScriptDescriptor> IScriptControl.GetScriptDescriptors()
	{
		return GetScriptDescriptors();
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	string ICallbackEventHandler.GetCallbackResult()
	{
		return callbackresult;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
	{
		if (!string.IsNullOrEmpty(eventArgument))
		{
			callbackresult = GetChildrenJSON(eventArgument);
		}
	}
}
