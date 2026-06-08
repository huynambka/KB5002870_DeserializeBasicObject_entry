using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class HierarchicalListBox : Control, INamingContainer, ICallbackEventHandler
{
	private const string ButtonHtml = "<td style=\"width: {5};\"><table id=\"{0}\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"width: 100%;\"><tr><td style=\"width: 16px; padding-right: 2px;\"><a href=\"javascript:{1}\" tabIndex=\"-1\"><img id=\"{0}_image\" src=\"{2}\" alt=\"\" width=\"16\" height=\"16\" border=\"0\"/></a></td><td style=\"width: 100%; padding-left:2px;\" {6}><a href=\"javascript:{1}\" title=\"{4}\" id=\"{0}_link\">{3}</a></td></tr></table></td>";

	private const string TableCellCssStyleTemplate = "color: #3b3b3b; background-color: white; border-width: {0}px 1px 1px 1px; border-color: #000; border-style: solid; padding: 2px 2px 2px 4px;";

	private const string EncodedArraySeparator = "&quot;";

	private const string EncodedNodeSeparator = "&lt;";

	private const string EncodedPropertySeparator = "&gt;";

	private const string EncodedSingleQuote = "&squot;";

	private string width = "400px";

	private bool showInspector = true;

	private bool showEditingButtons = true;

	private string emptyListMessage;

	private string noSelectionMessage;

	private StringBuilder typesScript = new StringBuilder();

	private StringBuilder nodesScript = new StringBuilder("var parent = null;\nvar newNode = null;\n");

	private string customInitScript = string.Empty;

	private static readonly char[] ArraySeparator = new char[1] { '"' };

	private static readonly char[] NodeSeparator = new char[1] { '<' };

	private static readonly char[] PropertySeparator = new char[1] { '>' };

	private static readonly char[] SingleQuote = new char[1] { '\'' };

	private string arraysString;

	public string Width
	{
		get
		{
			return width;
		}
		set
		{
			width = value;
		}
	}

	public bool ShowInspector
	{
		get
		{
			return showInspector;
		}
		set
		{
			showInspector = value;
		}
	}

	public bool ShowEditingButtons
	{
		get
		{
			return showEditingButtons;
		}
		set
		{
			showEditingButtons = value;
		}
	}

	public string EmptyListMessage
	{
		get
		{
			return emptyListMessage;
		}
		set
		{
			emptyListMessage = value;
		}
	}

	public string NoSelectionMessage
	{
		get
		{
			return noSelectionMessage;
		}
		set
		{
			noSelectionMessage = value;
		}
	}

	public void RegisterType(string id, string name, string image, string hiddenImage, bool childrenAllowed, bool parentRequired, bool canShowHide, bool canDelete)
	{
		typesScript.Append("hierarchicalListBox.registerType('" + id + "', '" + name + "', '" + image + "', '" + hiddenImage + "', " + (childrenAllowed ? "true" : "false") + ", " + (parentRequired ? "true" : "false") + ", " + (canShowHide ? "true" : "false") + ", " + (canDelete ? "true" : "false") + ");\n");
	}

	public void AddNode(string parentId, string id, string title, string url, string description, string typeId, string state)
	{
		if (string.IsNullOrEmpty(parentId))
		{
			nodesScript.Append("hierarchicalListBox.root = " + NewJavaScriptNavigationNode(id, title, url, description, typeId, state) + ";\n");
			nodesScript.Append("hierarchicalListBox.nodeMap[hierarchicalListBox.root.id] = hierarchicalListBox.root;\n");
			return;
		}
		nodesScript.Append("parent = hierarchicalListBox.nodeMap['" + parentId + "'];\n");
		nodesScript.Append("newNode = " + NewJavaScriptNavigationNode(id, title, url, description, typeId, state) + ";\n");
		nodesScript.Append("hierarchicalListBox.nodeMap[newNode.id] = newNode;\n");
		nodesScript.Append("parent.addChildLast(newNode);\n");
	}

	public void AddNode(string parentId, string id, string title, string url, string description, string typeId, string state, string target, string audience, DateTime created, DateTime modified, bool secondaryRoot)
	{
		if (string.IsNullOrEmpty(parentId))
		{
			nodesScript.Append("hierarchicalListBox.root = " + NewJavaScriptNavigationNode(id, title, url, description, typeId, state, target, audience, created, modified) + ";\n");
			nodesScript.Append("hierarchicalListBox.nodeMap[hierarchicalListBox.root.id] = hierarchicalListBox.root;\n");
			return;
		}
		nodesScript.Append("parent = hierarchicalListBox.nodeMap['" + parentId + "'];\n");
		nodesScript.Append("newNode = " + NewJavaScriptNavigationNode(id, title, url, description, typeId, state, target, audience, created, modified) + ";\n");
		nodesScript.Append("hierarchicalListBox.nodeMap[newNode.id] = newNode;\n");
		nodesScript.Append("parent.addChildLast(newNode);\n");
		if (secondaryRoot)
		{
			nodesScript.Append("newNode.parent = null;\n");
			nodesScript.Append("hierarchicalListBox.secondaryRoots.push(newNode);\n");
		}
	}

	private static string NewJavaScriptNavigationNode(string id, string title, string url, string description, string typeId, string state)
	{
		return "new NavigationNode('" + id + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(title) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(url) + "', '" + (string.IsNullOrEmpty(description) ? "" : SPHttpUtility.EcmaScriptStringLiteralEncode(description)) + "', '" + typeId + "', '" + state + "')";
	}

	private static string NewJavaScriptNavigationNode(string id, string title, string url, string description, string typeId, string state, string target, string audience, DateTime created, DateTime modified)
	{
		return "new NavigationNode('" + id + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(title) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(url) + "', '" + (string.IsNullOrEmpty(description) ? "" : SPHttpUtility.EcmaScriptStringLiteralEncode(description)) + "', '" + typeId + "', '" + state + "', '" + (string.IsNullOrEmpty(target) ? "" : SPHttpUtility.EcmaScriptStringLiteralEncode(target)) + "', '" + (string.IsNullOrEmpty(audience) ? "" : SPHttpUtility.EcmaScriptStringLiteralEncode(audience)) + "', '" + created.ToString("u", CultureInfo.InvariantCulture) + "', '" + modified.ToString("u", CultureInfo.InvariantCulture) + "')";
	}

	public void RegisterCustomInitializationScript(string script)
	{
		customInitScript = script;
	}

	private string GenerateJavaScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\nfunction initializeHierarchicalListBox()\n{\n");
		stringBuilder.Append(typesScript);
		stringBuilder.Append(nodesScript);
		stringBuilder.Append("hierarchicalListBox.showEditingButtons = " + (showEditingButtons ? "true" : "false") + ";\n");
		stringBuilder.Append("hierarchicalListBox.showInspector = " + (showInspector ? "true" : "false") + ";\n");
		if (!string.IsNullOrEmpty(emptyListMessage))
		{
			stringBuilder.Append("hierarchicalListBox.emptyListMessage = '" + emptyListMessage + "';\n");
		}
		if (!string.IsNullOrEmpty(noSelectionMessage))
		{
			stringBuilder.Append("hierarchicalListBox.noSelectionMessage = '" + noSelectionMessage + "';\n");
		}
		if (!string.IsNullOrEmpty(customInitScript))
		{
			stringBuilder.Append(customInitScript);
		}
		else
		{
			stringBuilder.Append("hierarchicalListBox.refreshView();\n");
		}
		stringBuilder.Append("}\n");
		return stringBuilder.ToString();
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.Register(Page, "HierarchicalListBox.js", SPUtility.ContextCompatibilityLevel < 15);
		Page.Header.Controls.Add(new LiteralControl("<style type=\"text/css\">\n.DisabledNavigationButton\n{opacity: .4;filter: alpha(opacity=40);cursor: default;}\n.DisabledNavigationButton a:hover {color: #003399; text-decoration: none;cursor: default;}\n</style>\n"));
		Page.Header.Controls.Add(new LiteralControl("<style type=\"text/css\">\n" + ((SPUtility.ContextCompatibilityLevel < 15) ? string.Empty : "a {color:#0072c6;}") + "a.Accessibility, a:hover.Accessibility, a:visited.Accessibility\n{position:absolute;left:0px;top:-500px;width:1px;height:1px;overflow:hidden;}\na:active.Accessibility, a:focus.Accessibility\n{position:relative;left:5px;top:0px;width:auto;height:auto;background-color:white;border-color:black;border-width:1px;\n border-style:solid;color:black;padding-top:2px;padding-bottom:2px;padding-left:4px;padding-right:4px;}</style>\n"));
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(HierarchicalListBox), ClientID, GenerateJavaScript());
		SPPageContentManager.RegisterStartupScript(Page, typeof(HierarchicalListBox), ClientID + "_startup", "_spBodyOnLoadFunctionNames.push('initializeHierarchicalListBox');\n");
	}

	private static string HtmlForButton(string id, string function, string image, string text, string tip, string buttonWidth)
	{
		string text2 = (string.IsNullOrEmpty(buttonWidth) ? "nowrap" : string.Empty);
		return string.Format(CultureInfo.InvariantCulture, "<td style=\"width: {5};\"><table id=\"{0}\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"width: 100%;\"><tr><td style=\"width: 16px; padding-right: 2px;\"><a href=\"javascript:{1}\" tabIndex=\"-1\"><img id=\"{0}_image\" src=\"{2}\" alt=\"\" width=\"16\" height=\"16\" border=\"0\"/></a></td><td style=\"width: 100%; padding-left:2px;\" {6}><a href=\"javascript:{1}\" title=\"{4}\" id=\"{0}_link\">{3}</a></td></tr></table></td>", id, function, image, text, tip, buttonWidth, text2);
	}

	internal void RenderCallbackScript(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Type, "text/javascript");
		writer.RenderBeginTag(HtmlTextWriterTag.Script);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("// <![CDATA[");
		stringBuilder.AppendLine();
		stringBuilder.Append("function HierarchicalListBoxCallback(argValue, ctxValue){ ");
		stringBuilder.Append(Page.ClientScript.GetCallbackEventReference(this, "argValue", "callbackComplete", "ctxValue", "callbackError", useAsync: true));
		stringBuilder.Append("}");
		stringBuilder.AppendLine();
		stringBuilder.Append("// ]]>");
		stringBuilder.AppendLine();
		writer.Write(stringBuilder.ToString());
		writer.RenderEndTag();
	}

	protected override void Render(HtmlTextWriter writer)
	{
		RenderCallbackScript(writer);
		writer.AddAttribute(HtmlTextWriterAttribute.Id, "HierarchicalListBox");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPBody");
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "width: " + width);
		writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		writer.AddAttribute(HtmlTextWriterAttribute.Style, GetTableCellCssStyle(hasTopBorder: true));
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-toolbar");
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "width: 100%");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		int num = 16;
		string buttonWidth = (ShowEditingButtons ? (num.ToString(CultureInfo.InvariantCulture) + "%") : string.Empty);
		writer.Write(HtmlForButton("moveUp", "hierarchicalListBox.moveUp();", "images/arrupi.gif", Resources.GetString("NavigationMoveUp"), string.Empty, buttonWidth));
		buttonWidth = (ShowEditingButtons ? (num.ToString(CultureInfo.InvariantCulture) + "%") : "100%");
		writer.Write(HtmlForButton("moveDown", "hierarchicalListBox.moveDown();", "images/arrdowni.gif", Resources.GetString("NavigationMoveDown"), string.Empty, buttonWidth));
		if (showEditingButtons)
		{
			writer.Write(HtmlForButton("edit", "hierarchicalListBox.editItem();", "images/link.gif", Resources.GetString("NavigationEdit"), string.Empty, buttonWidth));
			writer.Write(HtmlForButton("remove", "hierarchicalListBox.removeItem();", "images/delitem.gif", Resources.GetString("NavigationDelete"), string.Empty, buttonWidth));
			writer.Write(HtmlForButton("addHeading", "hierarchicalListBox.addHeading();", "images/nfolder.gif", Resources.GetString("NavigationAddHeading"), string.Empty, buttonWidth));
			writer.Write(HtmlForButton("addLink", "hierarchicalListBox.addLink();", "images/link.gif", Resources.GetString("NavigationAddLink"), string.Empty, buttonWidth));
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		writer.AddAttribute(HtmlTextWriterAttribute.Style, GetTableCellCssStyle(hasTopBorder: false));
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "background-color: white;");
		writer.AddAttribute(HtmlTextWriterAttribute.Id, "InsertEditSortPane");
		writer.AddAttribute("onkeydown", "return handleKeyPress(event, true);");
		writer.AddAttribute("onkeyup", "return handleKeyPress(event, false);");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
		if (showInspector)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Src, "images/blank.gif");
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "0px");
			writer.AddAttribute(HtmlTextWriterAttribute.Height, "10px");
			writer.AddAttribute(HtmlTextWriterAttribute.Alt, "");
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "-1");
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.AddAttribute(HtmlTextWriterAttribute.Style, GetTableCellCssStyle(hasTopBorder: true));
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-toolbar");
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.Write(Resources.GetString("NavigationSelectedItem"));
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.AddAttribute(HtmlTextWriterAttribute.Style, GetTableCellCssStyle(hasTopBorder: false));
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, "InsertInspectorPane");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
		writer.Write("<input type=\"hidden\" name=\"nodes\" id=\"nodes\">");
	}

	private static string GetTableCellCssStyle(bool hasTopBorder)
	{
		int num = (hasTopBorder ? 1 : 0);
		return string.Format(CultureInfo.InvariantCulture, "color: #3b3b3b; background-color: white; border-width: {0}px 1px 1px 1px; border-color: #000; border-style: solid; padding: 2px 2px 2px 4px;", new object[1] { num });
	}

	private static string SimpleDecode(string data)
	{
		if (!string.IsNullOrEmpty(data))
		{
			data = data.Replace("&quot;", ArraySeparator[0].ToString());
			data = data.Replace("&lt;", NodeSeparator[0].ToString());
			data = data.Replace("&gt;", PropertySeparator[0].ToString());
			data = data.Replace("&squot;", SingleQuote[0].ToString());
		}
		return data;
	}

	public string GetCallbackResult()
	{
		List<PortalSiteMapNode> list = null;
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = arraysString.Split(ArraySeparator, StringSplitOptions.RemoveEmptyEntries);
		OrderingMethod ordering = (OrderingMethod)Enum.Parse(typeof(OrderingMethod), array[0]);
		AutomaticSortingMethod method = (AutomaticSortingMethod)Enum.Parse(typeof(AutomaticSortingMethod), array[1]);
		bool flag = bool.Parse(array[2]);
		PortalSiteMapProvider provider = new PortalSiteMapProvider();
		checked
		{
			for (int i = 3; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(NodeSeparator, StringSplitOptions.RemoveEmptyEntries);
				list = new List<PortalSiteMapNode>(array2.Length - 1);
				string text = array2[0];
				for (int j = 1; j < array2.Length; j++)
				{
					string[] array3 = array2[j].Split(PropertySeparator, StringSplitOptions.None);
					string text2 = SimpleDecode(array3[4]);
					string[] array4 = text2.Split('_');
					if (array4.Length == 2)
					{
						text2 = array4[1];
					}
					list.Add(new PortalSiteMapNode(provider, SimpleDecode(array3[0]), SimpleDecode(array3[1]), text2, SimpleDecode(array3[8]), SimpleDecode(array3[9])));
				}
				int lcid = (int)SPContext.Current.RegionalSettings.CollationLCID;
				NavigationComparer navigationComparer = new NavigationComparer(ordering, method, flag, lcid);
				navigationComparer.SortNavigationNodes(list);
				stringBuilder.Append(text + NodeSeparator[0]);
				foreach (PortalSiteMapNode item in list)
				{
					stringBuilder.Append(item.Key + NodeSeparator[0]);
				}
				stringBuilder.Append(ArraySeparator[0]);
			}
			return stringBuilder.ToString();
		}
	}

	public void RaiseCallbackEvent(string eventArgument)
	{
		arraysString = eventArgument;
	}

	public static SimpleTree DeserializeNodes(string nodes)
	{
		CommonUtilities.ConfirmNotNull(nodes, "nodes");
		string[] array = nodes.Split(ArraySeparator, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = new string[array.Length];
		string[][][] array3 = new string[array.Length][][];
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				string[] array4 = array[i].Split(NodeSeparator, StringSplitOptions.RemoveEmptyEntries);
				array2[i] = array4[0];
				array3[i] = new string[array4.Length - 1][];
				for (int j = 1; j < array4.Length; j++)
				{
					string[] array5 = array4[j].Split(PropertySeparator, StringSplitOptions.None);
					array3[i][j - 1] = new string[array5.Length];
					for (int k = 0; k < array5.Length; k++)
					{
						array3[i][j - 1][k] = SimpleDecode(array5[k]);
					}
				}
			}
			return new SimpleTree(array2, array3);
		}
	}
}
