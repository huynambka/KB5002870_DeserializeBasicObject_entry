using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Xml;

namespace Microsoft.Web.CommandUI;

internal static class RibbonRenderer
{
	private static string ctxTabText;

	private static string tabPositionText;

	private static bool AccessibilityStringsSet = false;

	internal static bool isCompatibilityMode = false;

	private static DataNode GetFirstChildWithName(DataNode xn, string name)
	{
		foreach (DataNode childNode in xn.ChildNodes)
		{
			if (childNode.Name == name)
			{
				return childNode;
			}
		}
		return null;
	}

	private static bool IsTrimmed(DataNode xn, RibbonRenderContext rrc)
	{
		if (rrc.TrimmedIds == null || xn.Attributes["Id"] == null)
		{
			return false;
		}
		return rrc.TrimmedIds.ContainsKey(xn.Attributes["Id"].Value);
	}

	internal static bool AllGroupsControlsTrimmed(DataNode xn, RibbonRenderContext rrc)
	{
		if (xn.ChildNodes.Count == 0)
		{
			return true;
		}
		foreach (DataNode childNode in xn.ChildNodes[0].ChildNodes)
		{
			if (!IsTrimmed(childNode, rrc))
			{
				return false;
			}
		}
		return true;
	}

	private static void RenderOpenTag(string nodeName, string className, string id, HtmlTextWriter writer)
	{
		RenderOpenTag(nodeName, className, id, endTag: true, writer);
	}

	private static void RenderOpenTag(string nodeName, string className, string id, string style, bool endTag, HtmlTextWriter writer)
	{
		writer.WriteBeginTag(nodeName);
		if (className != null)
		{
			writer.WriteAttribute("class", className, fEncode: true);
		}
		if (style != null)
		{
			writer.WriteAttribute("style", style, fEncode: true);
		}
		if (id != null)
		{
			writer.WriteAttribute("id", id, fEncode: true);
		}
		writer.WriteAttribute("unselectable", "on");
		if (endTag)
		{
			RenderEndTag(writer);
		}
	}

	private static void RenderOpenTag(string nodeName, string className, string id, bool endTag, HtmlTextWriter writer)
	{
		RenderOpenTag(nodeName, className, id, null, endTag, writer);
	}

	private static void RenderOpenTag(string tagName, NameValueCollection tagProperties, HtmlTextWriter writer, bool endTag)
	{
		if (string.IsNullOrEmpty(tagName) || writer == null)
		{
			return;
		}
		writer.WriteBeginTag(tagName);
		if (tagProperties != null)
		{
			string[] allKeys = tagProperties.AllKeys;
			foreach (string text in allKeys)
			{
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(tagProperties[text]))
				{
					writer.WriteAttribute(text, tagProperties[text], fEncode: true);
				}
			}
		}
		writer.WriteAttribute("unselectable", "on");
		if (endTag)
		{
			RenderEndTag(writer);
		}
	}

	private static void RenderEndTag(HtmlTextWriter writer)
	{
		writer.Write(">");
	}

	private static void RenderSelfClosingEndTag(HtmlTextWriter writer)
	{
		writer.Write("/>");
	}

	private static void RenderCloseTag(string nodeName, HtmlTextWriter writer)
	{
		writer.WriteEndTag(nodeName);
	}

	public static void RenderRibbon(DataNode xnData, RibbonRenderContext rrc, HtmlTextWriter writer)
	{
		string text = "ms-cui-ribbon ms-cui-needIEFilter";
		XmlAttribute xmlAttribute = xnData.Attributes["TextDirection"];
		if (xmlAttribute != null && xmlAttribute.Value != null && xmlAttribute.Value.ToUpperInvariant() == "RTL")
		{
			text += " ms-cui-rtl";
		}
		RenderOpenTag("div", text, xnData.Attributes["Id"].Value, endTag: false, writer);
		writer.WriteAttribute("aria-describedby", "ribboninstructions");
		writer.WriteAttribute("role", "toolbar");
		RenderEndTag(writer);
		RenderOpenTag("span", "ms-cui-hidden", "ribboninstructions", endTag: true, writer);
		if (xnData.Attributes["NavigationHelpText"] != null)
		{
			writer.WriteEncodedText(xnData.Attributes["NavigationHelpText"].Value);
		}
		RenderCloseTag("span", writer);
		RenderOpenTag("div", "ms-cui-ribbonTopBars", null, writer);
		RenderOpenTag("div", "ms-cui-topBar1", null, endTag: false, writer);
		if (string.IsNullOrEmpty(rrc.RibbonControl.ShowQATId) && rrc.RibbonControl.PeripheralSectionIsEmpty("QATRowLeft") && rrc.RibbonControl.PeripheralSectionIsEmpty("QATRowCenter") && rrc.RibbonControl.PeripheralSectionIsEmpty("QATRowRight"))
		{
			writer.WriteAttribute("style", "display:none");
		}
		RenderEndTag(writer);
		RenderOpenTag("div", "ms-cui-qat-container", null, writer);
		AppendQATIfPresent(writer, rrc);
		if (!rrc.RibbonControl.PeripheralSectionIsEmpty("QATRowLeft"))
		{
			string className = "ms-cui-QATRowLeft" + GetPeripheralCssClassWithSpacingForLocation(rrc, "QATRowLeft");
			string id = Utility.HtmlEncode(rrc.RibbonControl.GetRibbonId() + "-QATRowLeft");
			RenderOpenTag("div", className, id, writer);
			rrc.RibbonControl.PeripheralContents["QATRowLeft"].RenderControl(writer);
			RenderCloseTag("div", writer);
		}
		RenderCloseTag("div", writer);
		if (!rrc.RibbonControl.PeripheralSectionIsEmpty("QATRowCenter"))
		{
			string className = "ms-cui-QATRowCenter" + GetPeripheralCssClassWithSpacingForLocation(rrc, "QATRowCenter");
			string id = Utility.HtmlEncode(rrc.RibbonControl.GetRibbonId() + "-QATRowCenter");
			RenderOpenTag("div", className, id, writer);
			rrc.RibbonControl.PeripheralContents["QATRowCenter"].RenderControl(writer);
			RenderCloseTag("div", writer);
		}
		if (!rrc.RibbonControl.PeripheralSectionIsEmpty("QATRowRight"))
		{
			string className = "ms-cui-QATRowRight" + GetPeripheralCssClassWithSpacingForLocation(rrc, "QATRowRight");
			string id = Utility.HtmlEncode(rrc.RibbonControl.GetRibbonId() + "-QATRowRight");
			RenderOpenTag("div", className, id, writer);
			rrc.RibbonControl.PeripheralContents["QATRowRight"].RenderControl(writer);
			RenderCloseTag("div", writer);
		}
		RenderCloseTag("div", writer);
		StringBuilder stringBuilder = new StringBuilder("ms-cui-topBar2");
		if (!rrc.Minimized && rrc.InitialTabId != null)
		{
			stringBuilder.Append(" ms-cui-topBarMaximized");
			string format = "spui:Ribbon/spui:ContextualTabs/spui:ContextualGroup/spui:Tab[@Id='{0}']";
			DataNode dataNode = xnData.SelectSingleNode(string.Format(format, rrc.InitialTabId));
			if (dataNode != null)
			{
				DataNode parentNode = dataNode.ParentNode;
				if (parentNode != null && parentNode.Attributes["Color"] != null)
				{
					string value = parentNode.Attributes["Color"].Value;
					stringBuilder.Append(" ms-cui-ct-topBar-");
					stringBuilder.Append(GetColorNameForContextualTabColor(value));
				}
			}
			else
			{
				string format2 = "spui:Ribbon/spui:Tabs/spui:Tab[@Id='{0}']";
				DataNode dataNode2 = xnData.SelectSingleNode(string.Format(format2, rrc.InitialTabId));
				if (dataNode2 != null && dataNode2.Attributes["ContainerCssClass"] != null)
				{
					stringBuilder.Append(" " + dataNode2.Attributes["ContainerCssClass"]);
				}
			}
		}
		RenderOpenTag("div", stringBuilder.ToString(), null, writer);
		RenderOpenTag("div", "ms-cui-jewel-container", "jewelcontainer", endTag: false, writer);
		if (string.IsNullOrEmpty(rrc.RibbonControl.ShowJewelId))
		{
			writer.WriteAttribute("style", "display:none");
		}
		RenderEndTag(writer);
		AppendJewelIfPresent(writer, rrc);
		RenderCloseTag("div", writer);
		if (!rrc.RibbonControl.PeripheralSectionIsEmpty("TabRowLeft"))
		{
			string className = "ms-cui-TabRowLeft" + GetPeripheralCssClassWithSpacingForLocation(rrc, "TabRowLeft");
			string id = Utility.HtmlEncode(rrc.RibbonControl.GetRibbonId() + "-TabRowLeft");
			RenderOpenTag("div", className, id, writer);
			rrc.RibbonControl.PeripheralContents["TabRowLeft"].RenderControl(writer);
			RenderCloseTag("div", writer);
		}
		RibbonNodeList ribbonNodeList = xnData.SelectNodes("spui:Tabs/spui:Tab");
		RibbonNodeList ribbonNodeList2 = xnData.SelectNodes("spui:ContextualTabs/spui:ContextualGroup");
		int num = 0;
		int num2 = 0;
		if (xnData.Attributes["ATContextualTabText"] != null && xnData.Attributes["ATTabPositionText"] != null)
		{
			AccessibilityStringsSet = true;
			ctxTabText = xnData.Attributes["ATContextualTabText"].Value;
			tabPositionText = xnData.Attributes["ATTabPositionText"].Value;
		}
		ArrayList arrayList = new ArrayList();
		if (rrc.AvailableTabIds != null)
		{
			foreach (DataNode item in ribbonNodeList)
			{
				if (rrc.AvailableTabIds != null && rrc.AvailableTabIds.ContainsKey(item.Attributes["Id"].Value) && !IsTrimmed(item, rrc))
				{
					arrayList.Add(item);
				}
			}
		}
		num = arrayList.Count;
		ArrayList arrayList2 = new ArrayList();
		Hashtable hashtable = new Hashtable();
		if (rrc.InitiallyVisibleContextualGroups != null)
		{
			foreach (DataNode item2 in ribbonNodeList2)
			{
				string value2 = item2.Attributes["Id"].Value;
				ArrayList arrayList3 = new ArrayList();
				if (rrc.InitiallyVisibleContextualGroups.ContainsKey(value2) && !IsTrimmed(item2, rrc))
				{
					arrayList2.Add(item2);
					foreach (DataNode childNode in item2.ChildNodes)
					{
						if (rrc.AvailableTabIds.ContainsKey(childNode.Attributes["Id"].Value) && !IsTrimmed(childNode, rrc))
						{
							arrayList3.Add(childNode);
							num++;
						}
					}
				}
				hashtable.Add(value2, arrayList3);
			}
		}
		string text2 = "ms-cui-tts";
		if (!rrc.Minimized)
		{
			text2 += " ms-cui-disabled";
		}
		RenderOpenTag("ul", text2, null, endTag: false, writer);
		writer.WriteAttribute("role", "tablist");
		RenderEndTag(writer);
		foreach (DataNode item3 in arrayList)
		{
			num2++;
			RenderTabHead(item3, rrc, num2, num, writer);
		}
		foreach (DataNode item4 in arrayList2)
		{
			string value3 = item4.Attributes["Id"].Value;
			ArrayList arrayList4 = (ArrayList)hashtable[value3];
			int count = arrayList4.Count;
			if (arrayList4.Count <= 0)
			{
				continue;
			}
			bool flag = rrc.NormalizedContextualGroups.ContainsKey(value3) && (bool)rrc.NormalizedContextualGroups[value3];
			if (!flag)
			{
				RenderContextualGroup(item4, rrc, writer);
			}
			for (int i = 0; i < arrayList4.Count; i++)
			{
				string ctxTitle = "";
				XmlAttribute xmlAttribute2 = item4.Attributes["Title"];
				if (xmlAttribute2 != null)
				{
					ctxTitle = xmlAttribute2.Value;
				}
				DataNode xnTab2 = (DataNode)arrayList4[i];
				int tabPos = (isCompatibilityMode ? (i + 1) : (i + 1 + num2));
				count = num;
				if (!flag && arrayList4.Count == 1)
				{
					RenderTabHead(xnTab2, rrc, "ms-cui-ct-first ms-cui-ct-last", tabPos, count, ctxTitle, writer);
				}
				else if (!flag && i == 0)
				{
					RenderTabHead(xnTab2, rrc, "ms-cui-ct-first", tabPos, count, ctxTitle, writer);
				}
				else if (!flag && i == arrayList4.Count - 1)
				{
					RenderTabHead(xnTab2, rrc, "ms-cui-ct-last", tabPos, count, ctxTitle, writer);
				}
				else
				{
					RenderTabHead(xnTab2, rrc, null, tabPos, count, ctxTitle, writer);
				}
			}
			if (!flag)
			{
				RenderContextualGroupClose(writer);
			}
		}
		RenderCloseTag("ul", writer);
		if (!rrc.RibbonControl.PeripheralSectionIsEmpty("TabRowInline"))
		{
			string className = "ms-cui-TabRowInline" + GetPeripheralCssClassWithSpacingForLocation(rrc, "TabRowInline");
			string id = Utility.HtmlEncode(rrc.RibbonControl.GetRibbonId() + "-TabRowInline");
			RenderOpenTag("div", className, id, writer);
			rrc.RibbonControl.PeripheralContents["TabRowInline"].RenderControl(writer);
			RenderCloseTag("div", writer);
		}
		if (!rrc.RibbonControl.PeripheralSectionIsEmpty("TabRowRight"))
		{
			string className = "ms-cui-TabRowRight" + GetPeripheralCssClassWithSpacingForLocation(rrc, "TabRowRight");
			string id = Utility.HtmlEncode(rrc.RibbonControl.GetRibbonId() + "-TabRowRight");
			RenderOpenTag("div", className, id, writer);
			rrc.RibbonControl.PeripheralContents["TabRowRight"].RenderControl(writer);
			RenderCloseTag("div", writer);
		}
		RenderCloseTag("div", writer);
		RenderCloseTag("div", writer);
		if (!rrc.Minimized)
		{
			RenderOpenTag("div", "ms-cui-tabContainer  ms-cui-disabled", null, writer);
			bool flag2 = false;
			foreach (DataNode item5 in ribbonNodeList)
			{
				if (rrc.InitialTabId == item5.Attributes["Id"].Value && !IsTrimmed(item5, rrc))
				{
					RenderTabBody(item5, rrc, writer);
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				foreach (DataNode item6 in ribbonNodeList2)
				{
					foreach (DataNode childNode2 in item6.ChildNodes)
					{
						if (rrc.InitialTabId == childNode2.Attributes["Id"].Value && !IsTrimmed(childNode2, rrc))
						{
							RenderTabBody(childNode2, rrc, writer);
							flag2 = true;
							break;
						}
					}
				}
			}
			RenderCloseTag("div", writer);
		}
		RenderCloseTag("div", writer);
	}

	private static void RenderOpenAnchor(HtmlTextWriter writer, string onclick, string className, string id, string title, bool writeEndTag)
	{
		RenderOpenTag("a", className, id, endTag: false, writer);
		writer.WriteAttribute("href", "javascript:;");
		if (onclick == null)
		{
			onclick = "return false;";
		}
		writer.WriteAttribute("onclick", onclick);
		if (title != null)
		{
			writer.WriteAttribute("title", title);
		}
		if (writeEndTag)
		{
			RenderEndTag(writer);
		}
	}

	private static void RenderTabHead(DataNode xnTab, RibbonRenderContext rrc, int tabPos, int totalTabs, HtmlTextWriter writer)
	{
		RenderTabHead(xnTab, rrc, null, tabPos, totalTabs, null, writer);
	}

	private static void RenderTabHead(DataNode xnTab, RibbonRenderContext rrc, string additionalClass, int tabPos, int tabsTotal, string ctxTitle, HtmlTextWriter writer)
	{
		string value = xnTab.Attributes["Id"].Value;
		bool flag = value == rrc.InitialTabId;
		StringBuilder stringBuilder = new StringBuilder("ms-cui-tt");
		if (xnTab.Attributes["CssClass"] != null)
		{
			stringBuilder.Append(" ");
			stringBuilder.Append(xnTab.Attributes["CssClass"].Value);
		}
		if (flag)
		{
			stringBuilder.Append(" ms-cui-tt-s");
		}
		if (!string.IsNullOrEmpty(additionalClass))
		{
			stringBuilder.Append(" ");
			stringBuilder.Append(additionalClass);
		}
		RenderOpenTag("li", stringBuilder.ToString(), value + "-title", endTag: false, writer);
		writer.WriteAttribute("role", "tab");
		RenderEndTag(writer);
		string onclick = "return false;";
		string value2 = "return true;";
		if (rrc.Minimized)
		{
			onclick = "_ribbonStartInit('" + Utility.EcmaScriptStringLiteralEncode(value) + "',false, event);";
			value2 = "if(event != null && event.keyCode == 13){ if(typeof(_ribbon) != 'undefined') _ribbon.launchedByKeyboard = true; _ribbonStartInit('" + Utility.EcmaScriptStringLiteralEncode(value) + "',false, event);  }";
		}
		string title = (rrc.RibbonControl.AlwaysShowTabTitleTooltips ? xnTab.Attributes["Title"].Value : null);
		RenderOpenAnchor(writer, onclick, "ms-cui-tt-a", null, title, writeEndTag: false);
		writer.WriteAttribute("onkeydown", value2);
		RenderEndTag(writer);
		RenderOpenTag("span", "ms-cui-tt-span", null, writer);
		writer.WriteEncodedText(xnTab.Attributes["Title"].Value);
		RenderCloseTag("span", writer);
		if (AccessibilityStringsSet)
		{
			RenderOpenTag("span", "ms-cui-hidden", null, writer);
			if (ctxTitle != null)
			{
				writer.WriteEncodedText(string.Format(ctxTabText, ctxTitle, tabPos, tabsTotal));
			}
			else
			{
				writer.WriteEncodedText(string.Format(tabPositionText, tabPos, tabsTotal));
			}
			RenderCloseTag("span", writer);
		}
		RenderCloseTag("a", writer);
		RenderCloseTag("li", writer);
	}

	private static void RenderContextualGroup(DataNode xnCtxGroup, RibbonRenderContext rrc, HtmlTextWriter writer)
	{
		string colorNameForContextualTabColor = GetColorNameForContextualTabColor(xnCtxGroup.Attributes["Color"].Value);
		bool flag = false;
		int num = 0;
		foreach (DataNode childNode in xnCtxGroup.ChildNodes)
		{
			string value = childNode.Attributes["Id"].Value;
			if (rrc.AvailableTabIds.ContainsKey(value) && (bool)rrc.AvailableTabIds[value])
			{
				if (rrc.InitialTabId == value)
				{
					flag = true;
				}
				num++;
			}
		}
		string className = (flag ? ("ms-cui-cg ms-cui-cg-s ms-cui-cg-" + colorNameForContextualTabColor) : ("ms-cui-cg ms-cui-cg-" + colorNameForContextualTabColor));
		string value2 = xnCtxGroup.Attributes["Id"].Value;
		RenderOpenTag("li", className, value2, writer);
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection["class"] = "ms-cui-cg-i";
		if (!string.IsNullOrEmpty(value2))
		{
			nameValueCollection["id"] = value2 + "_upper";
		}
		if (!string.IsNullOrEmpty(xnCtxGroup.Attributes["Title"].Value))
		{
			nameValueCollection["title"] = xnCtxGroup.Attributes["Title"].Value;
		}
		RenderOpenTag("div", nameValueCollection, writer, endTag: true);
		RenderOpenTag("div", "ms-cui-cg-t", null, writer);
		RenderOpenTag("span", "ms-cui-cg-t-i", null, writer);
		writer.WriteEncodedText(xnCtxGroup.Attributes["Title"].Value);
		RenderCloseTag("span", writer);
		RenderCloseTag("div", writer);
		RenderCloseTag("div", writer);
		string text = "ms-cui-ct-ul";
		if (num == 1)
		{
			text += " ms-cui-oneCtxTab";
		}
		if (!string.IsNullOrEmpty(value2))
		{
			RenderOpenTag("ul", text, value2 + "_lower", writer);
		}
		else
		{
			RenderOpenTag("ul", text, null, writer);
		}
	}

	private static void RenderContextualGroupClose(HtmlTextWriter writer)
	{
		RenderCloseTag("ul", writer);
		RenderCloseTag("li", writer);
	}

	private static string GetColorNameForContextualTabColor(string color)
	{
		return color switch
		{
			"DarkBlue" => "db", 
			"LightBlue" => "lb", 
			"Teal" => "tl", 
			"Orange" => "or", 
			"Green" => "gr", 
			"Magenta" => "mg", 
			"Yellow" => "yl", 
			"Purple" => "pp", 
			_ => string.Empty, 
		};
	}

	private static void AppendQATIfPresent(HtmlTextWriter writer, RibbonRenderContext rrc)
	{
		if (rrc.QATXmlNode != null)
		{
			RenderQAT(rrc.QATXmlNode, rrc, writer);
		}
	}

	private static void AppendJewelIfPresent(HtmlTextWriter writer, RibbonRenderContext rrc)
	{
		if (rrc.JewelXmlNode != null)
		{
			RenderJewel(rrc.JewelXmlNode, rrc, writer);
		}
	}

	public static void RenderTabBody(DataNode xnTab, RibbonRenderContext rrc, HtmlTextWriter writer)
	{
		string text = "ms-cui-tabBody";
		DataNode parentNode = xnTab.ParentNode;
		if (parentNode.Name == "ContextualGroup")
		{
			string colorNameForContextualTabColor = GetColorNameForContextualTabColor(parentNode.Attributes["Color"].Value);
			if (!string.IsNullOrEmpty(colorNameForContextualTabColor))
			{
				text = text + " ms-cui-tabBody-" + colorNameForContextualTabColor;
			}
		}
		RenderOpenTag("ul", text, xnTab.Attributes["Id"].Value, endTag: false, writer);
		writer.WriteAttribute("role", "tabpanel");
		writer.WriteAttribute("aria-labelledby", xnTab.Attributes["Id"].Value + "-title");
		RenderEndTag(writer);
		DataNode firstChildWithName = GetFirstChildWithName(xnTab, "Groups");
		if (firstChildWithName != null)
		{
			foreach (DataNode childNode in firstChildWithName.ChildNodes)
			{
				if (!IsTrimmed(childNode, rrc) && !AllGroupsControlsTrimmed(childNode, rrc))
				{
					RenderGroup(childNode, rrc, writer);
				}
			}
		}
		RenderCloseTag("ul", writer);
	}

	public static void RenderGroup(DataNode xnGroup, RibbonRenderContext rrc, HtmlTextWriter writer)
	{
		Hashtable hashtable = new Hashtable();
		DataNode firstChildWithName = GetFirstChildWithName(xnGroup, "Controls");
		if (firstChildWithName == null || !firstChildWithName.HasChildNodes)
		{
			return;
		}
		string text = (string)rrc.GroupLayouts[xnGroup.Attributes["Id"].Value];
		string value = xnGroup.Attributes["Id"].Value;
		_ = xnGroup.Attributes["Title"].Value;
		RenderOpenTag("li", "ms-cui-group", value, writer);
		if (text == "Popup")
		{
			if (xnGroup.Attributes["Title"] != null)
			{
				_ = xnGroup.Attributes["Title"].Value;
			}
			RenderOpenTag("span", null, value + "-Popup", writer);
			_ = xnGroup.Attributes["Image32by32Popup"];
			_ = xnGroup.Attributes["Image32by32PopupClass"];
			if (xnGroup.Attributes["Image32by32Popup"] == null)
			{
				_ = rrc.RibbonXmlNode;
			}
			RenderStandardControlDOMElementCore(xnGroup, rrc, writer, "Large", value + "-PopupAnchor", GetAttributeOrNull(xnGroup, "Title"), null, null, null, GetAttributeOrNull(xnGroup, "Title"), arrow: true, groupPopup: true, "GroupPopout", "button");
			RenderCloseTag("span", writer);
		}
		else
		{
			RenderOpenTag("span", "ms-cui-groupContainer", null, writer);
			RenderOpenTag("span", "ms-cui-groupBody", null, writer);
			if (firstChildWithName != null)
			{
				foreach (DataNode childNode in firstChildWithName.ChildNodes)
				{
					if (ShouldRender(childNode, rrc))
					{
						string value2 = childNode.Attributes["TemplateAlias"].Value;
						object obj = hashtable[value2];
						if (obj == null)
						{
							hashtable[value2] = childNode;
							continue;
						}
						if (typeof(ArrayList) == obj.GetType())
						{
							((ArrayList)obj).Add(childNode);
							continue;
						}
						ArrayList arrayList = new ArrayList();
						arrayList.Add(obj);
						arrayList.Add(childNode);
						hashtable[value2] = arrayList;
					}
				}
				string value3 = xnGroup.Attributes["Template"].Value;
				DataNode dataNode = (DataNode)rrc.Templates[value3];
				DataNode dataNode2 = null;
				if (dataNode != null)
				{
					foreach (DataNode childNode2 in dataNode.ChildNodes)
					{
						if (childNode2.Attributes["Title"].Value == text)
						{
							dataNode2 = childNode2;
							break;
						}
					}
					if (dataNode2 != null)
					{
						RenderLayout(dataNode2, rrc, writer, value, hashtable);
					}
				}
			}
			RenderCloseTag("span", writer);
			RenderOpenTag("span", "ms-cui-groupTitle", null, endTag: false, writer);
			RenderEndTag(writer);
			writer.WriteEncodedText(xnGroup.Attributes["Title"].Value);
			RenderCloseTag("span", writer);
			RenderCloseTag("span", writer);
			RenderOpenTag("span", "ms-cui-groupSeparator", null, writer);
			RenderCloseTag("span", writer);
		}
		RenderCloseTag("li", writer);
	}

	internal static void RenderLayout(DataNode xnLayout, RibbonRenderContext rrc, HtmlTextWriter writer, string groupId, Hashtable controls)
	{
		string text = groupId + "-" + xnLayout.Attributes["Title"].Value;
		RenderOpenTag("span", "ms-cui-layout", text, writer);
		int num = 0;
		foreach (DataNode childNode in xnLayout.ChildNodes)
		{
			string sectionType = null;
			if (childNode.Attributes["Type"] != null)
			{
				sectionType = childNode.Attributes["Type"].Value;
			}
			if (childNode.Name == "Section")
			{
				RenderSection(childNode, rrc, writer, text + "-" + num.ToString(CultureInfo.InvariantCulture), controls, sectionType, null, null);
				num++;
			}
			else if (childNode.Name == "OverflowSection")
			{
				num = RenderOverflowSection(childNode, rrc, writer, text, num, controls);
			}
		}
		RenderCloseTag("span", writer);
	}

	internal static void RenderSection(DataNode xnSection, RibbonRenderContext rrc, HtmlTextWriter writer, string sectionId, Hashtable controls, string sectionType, string overflowSectionDisplayMode, ArrayList overflowSectionControls)
	{
		string attributeOrNull = GetAttributeOrNull(xnSection, "Alignment");
		if (xnSection != null && sectionType != "Divider")
		{
			string className = "ms-cui-section";
			if (attributeOrNull == "Middle")
			{
				className = "ms-cui-section-alignmiddle";
			}
			RenderOpenTag("span", className, sectionId, writer);
			int num = 0;
			foreach (DataNode childNode in xnSection.ChildNodes)
			{
				RenderRow(childNode, rrc, writer, sectionId + "-" + num.ToString(CultureInfo.InvariantCulture), controls, sectionType, attributeOrNull, null, null, null);
				num++;
			}
		}
		else if (sectionType == "Divider")
		{
			RenderOpenTag("span", "ms-cui-section-divider", sectionId, writer);
		}
		else
		{
			RenderOpenTag("span", "ms-cui-section", sectionId, writer);
			if (sectionType == "OneRow")
			{
				RenderRow(null, rrc, writer, sectionId + "-0", null, sectionType, attributeOrNull, null, overflowSectionControls, overflowSectionDisplayMode);
			}
			else
			{
				int num2 = 3;
				if (sectionId == "TwoRow" || sectionType == "TwoRow")
				{
					num2 = 2;
				}
				for (int i = 0; i < num2; i++)
				{
					if (i < overflowSectionControls.Count)
					{
						RenderRow(null, rrc, writer, sectionId + "-" + i.ToString(CultureInfo.InvariantCulture), null, sectionType, attributeOrNull, (DataNode)overflowSectionControls[i], null, overflowSectionDisplayMode);
					}
					else
					{
						RenderRow(null, rrc, writer, sectionId + "-" + i.ToString(CultureInfo.InvariantCulture), null, sectionType, attributeOrNull, null, null, null);
					}
				}
			}
		}
		RenderCloseTag("span", writer);
	}

	internal static int RenderOverflowSection(DataNode xnOverflowSection, RibbonRenderContext rrc, HtmlTextWriter writer, string layoutId, int firstSectionId, Hashtable controls)
	{
		string value = xnOverflowSection.Attributes["TemplateAlias"].Value;
		string value2 = xnOverflowSection.Attributes["Type"].Value;
		int num = 1;
		num = value2 switch
		{
			"OneRow" => 1, 
			"TwoRow" => 2, 
			"ThreeRow" => 3, 
			_ => throw new ArgumentException("An <OverflowSection> must have a Type attribute that is OneRow, TwoRow, or ThreeRow"), 
		};
		ArrayList arrayList = null;
		object obj = controls[value];
		if (obj != null)
		{
			if (obj.GetType() == typeof(ArrayList))
			{
				arrayList = (ArrayList)obj;
			}
			else
			{
				arrayList = new ArrayList();
				arrayList.Add(obj);
			}
			int num2 = firstSectionId;
			if (xnOverflowSection.Attributes["DividerBefore"] != null && xnOverflowSection.Attributes["DividerBefore"].Value.ToLower() == "True".ToLower())
			{
				num2++;
				RenderSection(null, rrc, writer, layoutId + "-" + num2.ToString(CultureInfo.InvariantCulture), null, "Divider", null, null);
			}
			ArrayList arrayList2 = new ArrayList();
			uint num3 = 0u;
			foreach (DataNode item in arrayList)
			{
				arrayList2.Add(item);
				if ((num != 1 && (num3 + 1) % num == 0) || num3 + 1 == arrayList.Count)
				{
					RenderSection(null, rrc, writer, layoutId + "-" + num2.ToString(CultureInfo.InvariantCulture), null, value2, xnOverflowSection.Attributes["DisplayMode"].Value, arrayList2);
					arrayList2.Clear();
					num2++;
				}
				num3++;
			}
			if (xnOverflowSection.Attributes["DividerAfter"] != null && xnOverflowSection.Attributes["DividerAfter"].Value.ToLower() == "True".ToLower())
			{
				num2++;
				RenderSection(null, rrc, writer, layoutId + "-" + num2.ToString(CultureInfo.InvariantCulture), null, "Divider", null, null);
			}
			return num2;
		}
		return firstSectionId;
	}

	internal static bool ShouldRender(DataNode xn, RibbonRenderContext rrc)
	{
		if (xn != null)
		{
			return !rrc.TrimmedIds.Contains(xn.Attributes["Id"].Value);
		}
		return false;
	}

	internal static void RenderRow(DataNode xnRow, RibbonRenderContext rrc, HtmlTextWriter writer, string rowId, Hashtable controls, string sectionType, string sectionAlignment, DataNode xnOverflowSectionControl, ArrayList overflowSectionControls, string overflowSectionDisplayMode)
	{
		string className = "ms-cui-row";
		if (sectionType == "OneRow")
		{
			className = "ms-cui-row-onerow";
		}
		else if (sectionType == "TwoRow")
		{
			className = "ms-cui-row-tworow";
		}
		RenderOpenTag("span", className, rowId, writer);
		if (xnRow != null)
		{
			int num = 0;
			foreach (DataNode childNode in xnRow.ChildNodes)
			{
				if (childNode.Name == "ControlRef")
				{
					RenderControlRef(childNode, rrc, writer, controls);
				}
				else if (childNode.Name == "Strip")
				{
					RenderStrip(childNode, rrc, writer, rowId + "-" + num.ToString(CultureInfo.InvariantCulture), controls);
				}
				else if (childNode.Name == "OverflowArea")
				{
					RenderOverflowArea(childNode, rrc, writer, controls);
				}
				num++;
			}
		}
		else if (overflowSectionControls != null)
		{
			foreach (DataNode overflowSectionControl in overflowSectionControls)
			{
				RenderControl(overflowSectionControl, rrc, writer, overflowSectionDisplayMode);
			}
		}
		else if (xnOverflowSectionControl != null)
		{
			RenderOpenTag("span", null, null, writer);
			RenderControl(xnOverflowSectionControl, rrc, writer, overflowSectionDisplayMode);
			RenderCloseTag("span", writer);
		}
		RenderCloseTag("span", writer);
	}

	internal static void RenderStrip(DataNode xnStrip, RibbonRenderContext rrc, HtmlTextWriter writer, string stripId, Hashtable controls)
	{
		RenderOpenTag("span", "ms-cui-strip", stripId, writer);
		foreach (DataNode childNode in xnStrip.ChildNodes)
		{
			if (childNode.Name == "ControlRef")
			{
				RenderControlRef(childNode, rrc, writer, controls);
			}
			else if (childNode.Name == "OverflowArea")
			{
				RenderOverflowArea(childNode, rrc, writer, controls);
			}
		}
		RenderCloseTag("span", writer);
	}

	internal static void RenderControlRef(DataNode xnControlRefs, RibbonRenderContext rrc, HtmlTextWriter writer, Hashtable controls)
	{
		string value = xnControlRefs.Attributes["TemplateAlias"].Value;
		string value2 = xnControlRefs.Attributes["DisplayMode"].Value;
		RenderControl((DataNode)controls[value], rrc, writer, value2);
	}

	internal static void RenderOverflowArea(DataNode xnOverflowArea, RibbonRenderContext rrc, HtmlTextWriter writer, Hashtable controls)
	{
		string value = xnOverflowArea.Attributes["TemplateAlias"].Value;
		string value2 = xnOverflowArea.Attributes["DisplayMode"].Value;
		object obj = controls[value];
		if (obj == null)
		{
			return;
		}
		if (obj.GetType() == typeof(ArrayList))
		{
			foreach (DataNode item in (ArrayList)obj)
			{
				RenderControl(item, rrc, writer, value2);
			}
			return;
		}
		RenderControl((DataNode)obj, rrc, writer, value2);
	}

	private static void RenderControl(DataNode xnControl, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode)
	{
		if (xnControl != null)
		{
			switch (xnControl.Name)
			{
			case "Button":
				RenderButton(xnControl, rrc, writer, displayMode);
				break;
			case "CheckBox":
				RenderCheckBox(xnControl, rrc, writer, displayMode);
				break;
			case "FlyoutAnchor":
				RenderFlyoutAnchor(xnControl, rrc, writer, displayMode);
				break;
			case "Label":
				RenderLabel(xnControl, rrc, writer, displayMode);
				break;
			case "TextBox":
				RenderTextBox(xnControl, rrc, writer, displayMode);
				break;
			case "ToggleButton":
				RenderToggleButton(xnControl, rrc, writer, displayMode);
				break;
			case "ComboBox":
				RenderComboBox(xnControl, rrc, writer, displayMode);
				break;
			case "DropDown":
				RenderDropDown(xnControl, rrc, writer, displayMode);
				break;
			case "GalleryButton":
				RenderGalleryButton(xnControl, rrc, writer, displayMode);
				break;
			case "SplitButton":
				RenderSplitButton(xnControl, rrc, writer, displayMode);
				break;
			case "Spinner":
				RenderSpinner(xnControl, rrc, writer, displayMode);
				break;
			case "MRUSplitButton":
				RenderMRUSplitButton(xnControl, rrc, writer, displayMode);
				break;
			case "ColorPicker":
			case "InsertTable":
				break;
			}
		}
	}

	private static void RenderStandardControlDOMElement(DataNode xnControl, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode, bool arrow, string controlType, string ariaRole)
	{
		RenderStandardControlDOMElementCore(xnControl, rrc, writer, displayMode, GetAttributeOrNull(xnControl, "Id"), GetAttributeOrNull(xnControl, "LabelText"), GetAttributeOrNull(xnControl, "LabelCss"), GetAttributeOrNull(xnControl, "Alt"), GetAttributeOrNull(xnControl, "Description"), GetAttributeOrNull(xnControl, "ToolTipTitle"), arrow, groupPopup: false, controlType, ariaRole);
	}

	private static void RenderStandardControlDOMElementCore(DataNode xnControl, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode, string id, string labelText, string labelCss, string alt, string description, string tooltipTitle, bool arrow, bool groupPopup, string controlType, string ariaRole)
	{
		bool flag = true;
		string text = "ms-cui-ctl";
		switch (displayMode)
		{
		case "Large":
			text = "ms-cui-ctl-large";
			if (groupPopup)
			{
				text += " ms-cui-ctl-large-groupPopup";
			}
			break;
		case "Medium":
			text = "ms-cui-ctl-medium";
			break;
		case "Thin":
			text = "ms-cui-ctl-thin";
			break;
		}
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection["class"] = text;
		nameValueCollection["id"] = id + "-" + displayMode;
		nameValueCollection["onclick"] = "return false;";
		nameValueCollection["href"] = "javascript:;";
		nameValueCollection["mscui:controltype"] = controlType;
		if (controlType == "FlyoutAnchor")
		{
			nameValueCollection["aria-haspopup"] = "true";
		}
		if (tooltipTitle != null)
		{
			nameValueCollection["aria-describedby"] = id + "_ToolTip";
		}
		else
		{
			flag = false;
			if (displayMode == "Small")
			{
				nameValueCollection["title"] = ((alt == null) ? labelText : alt);
			}
		}
		if (ariaRole != null)
		{
			nameValueCollection["role"] = ariaRole;
		}
		RenderOpenTag("a", nameValueCollection, writer, endTag: true);
		string imageAttribute = "Image16by16";
		string imageClassAttribute = "Image16by16Class";
		string containerCssClass = "ms-cui-img-16by16";
		string imageTop = "Image16by16Top";
		string imageLeft = "Image16by16Left";
		if (displayMode == "Large")
		{
			imageAttribute = "Image32by32";
			imageClassAttribute = "Image32by32Class";
			containerCssClass = "ms-cui-img-32by32";
			imageTop = "Image32by32Top";
			imageLeft = "Image32by32Left";
			RenderOpenTag("span", "ms-cui-ctl-largeIconContainer", null, writer);
		}
		else if (!(displayMode == "Thin"))
		{
			RenderOpenTag("span", "ms-cui-ctl-iconContainer", null, writer);
		}
		DataNode xnText = xnControl;
		if (groupPopup)
		{
			if (xnControl.Attributes["Image32by32Popup"] == null)
			{
				xnControl = rrc.RibbonXmlNode;
			}
			imageAttribute = ((xnControl.Attributes["Image32by32Popup"] != null) ? "Image32by32Popup" : "Image32by32GroupPopupDefault");
			imageClassAttribute = ((xnControl.Attributes["Image32by32PopupClass"] != null) ? "Image32by32PopupClass" : "Image32by32GroupPopupDefaultClass");
			imageTop = ((xnControl.Attributes["Image32by32PopupTop"] != null) ? "Image32by32PopupTop" : "Image32by32GroupPopupDefaultTop");
			imageLeft = ((xnControl.Attributes["Image32by32PopupLeft"] != null) ? "Image32by32PopupLeft" : "Image32by32GroupPopupDefaultLeft");
		}
		string text2 = null;
		string text3 = null;
		if (tooltipTitle == null)
		{
			text2 = "LabelText";
			text3 = "Alt";
			flag = false;
		}
		if (displayMode != "Thin")
		{
			RenderClusteredImage(xnControl, xnText, "span", imageAttribute, imageClassAttribute, imageTop, imageLeft, text3, text2, containerCssClass, null, blockDisplay: false, inlineBlock: true, writer);
			RenderCloseTag("span", writer);
		}
		if (displayMode != "Small" || arrow)
		{
			if (displayMode != "Thin")
			{
				string className = "ms-cui-ctl-largelabel";
				if (displayMode == "Medium")
				{
					className = "ms-cui-ctl-mediumlabel";
				}
				else if (displayMode == "Small")
				{
					className = "ms-cui-ctl-smalllabel";
				}
				RenderOpenTag("span", className, null, endTag: false, writer);
				if (!string.IsNullOrEmpty(labelCss))
				{
					writer.WriteAttribute("style", labelCss);
				}
				RenderEndTag(writer);
				if (displayMode != "Small")
				{
					string text4 = labelText;
					if (arrow)
					{
						text4 += " ";
					}
					writer.Write((displayMode == "Large") ? FixLargeControlText(labelText, arrow, rrc) : Utility.HtmlEncode(text4));
				}
				else
				{
					writer.Write(" ");
				}
			}
			if (arrow)
			{
				DataNode ribbonXmlNode = rrc.RibbonXmlNode;
				string imageAttribute2 = "ImageDownArrow";
				string imageClassAttribute2 = "ImageDownArrowClass";
				string imageTop2 = "ImageDownArrowTop";
				string imageLeft2 = "ImageDownArrowLeft";
				if (groupPopup)
				{
					imageAttribute2 = "ImageDownArrow";
					imageClassAttribute2 = "ImageDownArrowClass";
					ribbonXmlNode = rrc.RibbonXmlNode;
					imageTop2 = "ImageDownArrowTop";
					imageLeft2 = "ImageDownArrowLeft";
				}
				RenderClusteredImage(ribbonXmlNode, xnControl, "span", imageAttribute2, imageClassAttribute2, imageTop2, imageLeft2, text2, text3, "ms-cui-img-5by3", null, blockDisplay: false, inlineBlock: true, writer);
			}
			if (displayMode != "Thin")
			{
				RenderCloseTag("span", writer);
			}
		}
		if ((isCompatibilityMode && displayMode == "Small" && !arrow && flag) || (!isCompatibilityMode && (displayMode == "Small" || displayMode == "Thin") && flag))
		{
			RenderOpenTag("label", "ms-cui-hidden", null, endTag: true, writer);
			writer.Write(Utility.HtmlEncode(alt));
			RenderCloseTag("label", writer);
		}
		RenderCloseTag("a", writer);
	}

	private static void RenderTwoAnchorControlDOMElement(DataNode xnControl, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode, bool arrow, string controlType)
	{
		RenderTwoAnchorControlDOMElementCore(xnControl, rrc, writer, displayMode, GetAttributeOrNull(xnControl, "Id"), GetAttributeOrNull(xnControl, "LabelText"), GetAltOrLabel(xnControl), GetAttributeOrNull(xnControl, "ToolTipTitle"), arrow, controlType);
	}

	private static void RenderTwoAnchorControlDOMElementCore(DataNode xnControl, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode, string id, string labelText, string alt, string tooltipTitle, bool arrow, string controlType)
	{
		bool flag = true;
		string value = "ms-cui-ctl";
		string text = GetAttributeOrNull(xnControl, "MenuAlt");
		if (text == null)
		{
			text = alt;
		}
		if (displayMode == "Large")
		{
			value = "ms-cui-ctl-large";
		}
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection["class"] = value;
		nameValueCollection["id"] = id + "-" + displayMode;
		nameValueCollection["mscui:controltype"] = controlType;
		if (tooltipTitle != null)
		{
			nameValueCollection["aria-describedby"] = id + "_ToolTip";
		}
		else
		{
			flag = false;
			if (displayMode == "Small")
			{
				nameValueCollection["title"] = alt;
			}
		}
		RenderOpenTag("span", nameValueCollection, writer, endTag: true);
		nameValueCollection.Clear();
		nameValueCollection.Add("onclick", "return false;");
		nameValueCollection.Add("href", "javascript:;");
		nameValueCollection.Add("unselectable", "on");
		nameValueCollection.Add("class", "ms-cui-ctl-a1");
		nameValueCollection.Add("role", "button");
		RenderOpenTag("a", nameValueCollection, writer, endTag: true);
		RenderOpenTag("span", "ms-cui-ctl-a1Internal", null, writer);
		string imageAttribute = "Image16by16";
		string imageClassAttribute = "Image16by16Class";
		string containerCssClass = "ms-cui-img-16by16";
		string imageTop = "Image16by16Top";
		string imageLeft = "Image16by16Left";
		if (displayMode == "Large")
		{
			imageAttribute = "Image32by32";
			imageClassAttribute = "Image32by32Class";
			containerCssClass = "ms-cui-img-32by32";
			imageTop = "Image32by32Top";
			imageLeft = "Image32by32Left";
		}
		string altAttribute = null;
		string labelAttribute = null;
		if (tooltipTitle == null)
		{
			altAttribute = "LabelText";
			labelAttribute = "Alt";
		}
		RenderClusteredImage(xnControl, xnControl, "span", imageAttribute, imageClassAttribute, imageTop, imageLeft, altAttribute, labelAttribute, containerCssClass, null, blockDisplay: false, inlineBlock: true, writer);
		if (displayMode == "Medium")
		{
			nameValueCollection.Clear();
			nameValueCollection.Add("class", "ms-cui-ctl-mediumlabel");
			nameValueCollection.Add("unselectable", "on");
			RenderOpenTag("span", nameValueCollection, writer, endTag: true);
			writer.Write(Utility.HtmlEncode(labelText));
			RenderCloseTag("span", writer);
		}
		else if (flag)
		{
			RenderOpenTag("label", "ms-cui-hidden", null, endTag: true, writer);
			writer.Write(Utility.HtmlEncode(alt));
			RenderCloseTag("label", writer);
		}
		RenderCloseTag("span", writer);
		RenderCloseTag("a", writer);
		nameValueCollection.Clear();
		nameValueCollection.Add("onclick", "return false;");
		nameValueCollection.Add("href", "javascript:;");
		nameValueCollection.Add("unselectable", "on");
		nameValueCollection.Add("class", "ms-cui-ctl-a2");
		nameValueCollection.Add("aria-haspopup", "true");
		nameValueCollection.Add("role", "button");
		if (tooltipTitle == null && displayMode == "Small")
		{
			nameValueCollection.Add("title", text);
		}
		RenderOpenTag("a", nameValueCollection, writer, endTag: true);
		if (displayMode != "Small" || arrow)
		{
			if (displayMode != "Medium")
			{
				RenderOpenTag("span", (displayMode == "Large") ? "ms-cui-ctl-largelabel" : null, null, writer);
				if (displayMode != "Small")
				{
					writer.Write((displayMode == "Large") ? FixLargeControlText(labelText, arrow, rrc) : Utility.HtmlEncode(labelText));
				}
			}
			if (flag && displayMode != "Large")
			{
				RenderOpenTag("label", "ms-cui-hidden", null, endTag: true, writer);
				writer.Write(Utility.HtmlEncode(text));
				RenderCloseTag("label", writer);
			}
			if (arrow)
			{
				DataNode ribbonXmlNode = rrc.RibbonXmlNode;
				string imageAttribute2 = "ImageDownArrow";
				string imageClassAttribute2 = "ImageDownArrowClass";
				string imageTop2 = "ImageDownArrowTop";
				string imageLeft2 = "ImageDownArrowLeft";
				RenderClusteredImage(ribbonXmlNode, xnControl, "span", imageAttribute2, imageClassAttribute2, imageTop2, imageLeft2, altAttribute, labelAttribute, "ms-cui-img-5by3", null, blockDisplay: false, inlineBlock: true, writer);
			}
			if (displayMode != "Medium")
			{
				RenderCloseTag("span", writer);
			}
		}
		RenderCloseTag("a", writer);
		RenderCloseTag("span", writer);
	}

	private static void RenderButton(DataNode xnButton, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode)
	{
		_ = xnButton.Attributes["Id"].Value;
		GetAltOrLabel(xnButton);
		switch (displayMode)
		{
		case "Large":
			RenderStandardControlDOMElement(xnButton, rrc, writer, displayMode, arrow: false, "Button", "button");
			break;
		case "Medium":
			RenderStandardControlDOMElement(xnButton, rrc, writer, displayMode, arrow: false, "Button", "button");
			break;
		case "Small":
			RenderStandardControlDOMElement(xnButton, rrc, writer, displayMode, arrow: false, "Button", "button");
			break;
		}
	}

	private static void RenderCheckBox(DataNode xnCheckBox, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode)
	{
		string value = xnCheckBox.Attributes["Id"].Value;
		string altOrLabel = GetAltOrLabel(xnCheckBox);
		string text = "";
		string attributeOrNull = GetAttributeOrNull(xnCheckBox, "ToolTipTitle");
		if (xnCheckBox.Attributes["LabelText"] != null)
		{
			text = xnCheckBox.Attributes["LabelText"].Value;
		}
		NameValueCollection nameValueCollection = new NameValueCollection();
		switch (displayMode)
		{
		case "Medium":
			nameValueCollection.Add("class", "ms-cui-cbx");
			nameValueCollection.Add("id", value + "-Medium");
			nameValueCollection.Add("mscui:controltype", "CheckBox");
			RenderOpenTag("span", nameValueCollection, writer, endTag: true);
			RenderOpenTag("input", "ms-cui-cbx-input", value + "-Medium-checkbox", endTag: false, writer);
			writer.WriteAttribute("type", "checkbox");
			writer.WriteAttribute("role", "checkbox");
			if (attributeOrNull == null)
			{
				writer.WriteAttribute("title", altOrLabel);
			}
			else
			{
				writer.WriteAttribute("aria-describedby", value + "_ToolTip");
			}
			RenderEndTag(writer);
			if (!string.IsNullOrEmpty(text))
			{
				RenderOpenTag("label", null, null, endTag: false, writer);
				writer.WriteAttribute("for", value + "-Medium-checkbox");
				RenderEndTag(writer);
				writer.WriteEncodedText(text);
				RenderCloseTag("label", writer);
			}
			RenderCloseTag("span", writer);
			break;
		case "Small":
			nameValueCollection.Clear();
			nameValueCollection.Add("class", "ms-cui-cbx");
			nameValueCollection.Add("id", value + "-Small");
			nameValueCollection.Add("mscui:controltype", "CheckBox");
			RenderOpenTag("span", nameValueCollection, writer, endTag: true);
			RenderOpenTag("input", "ms-cui-cbx-input", value + "-Small-checkbox", endTag: false, writer);
			writer.WriteAttribute("type", "checkbox");
			writer.WriteAttribute("role", "checkbox");
			if (attributeOrNull == null)
			{
				writer.WriteAttribute("title", altOrLabel);
			}
			else
			{
				writer.WriteAttribute("aria-describedby", value + "_ToolTip");
			}
			RenderEndTag(writer);
			RenderCloseTag("span", writer);
			break;
		}
	}

	private static void RenderFlyoutAnchor(DataNode xnFlyoutAnchor, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode)
	{
		_ = xnFlyoutAnchor.Attributes["Id"].Value;
		if (xnFlyoutAnchor.Attributes["LabelText"] != null)
		{
			_ = xnFlyoutAnchor.Attributes["LabelText"].Value;
		}
		GetAltOrLabel(xnFlyoutAnchor);
		switch (displayMode)
		{
		case "Large":
			RenderStandardControlDOMElement(xnFlyoutAnchor, rrc, writer, displayMode, arrow: true, "FlyoutAnchor", "button");
			break;
		case "Medium":
			RenderStandardControlDOMElement(xnFlyoutAnchor, rrc, writer, displayMode, arrow: true, "FlyoutAnchor", "button");
			break;
		case "Small":
			RenderStandardControlDOMElement(xnFlyoutAnchor, rrc, writer, displayMode, arrow: true, "FlyoutAnchor", "button");
			break;
		case "Thin":
			RenderStandardControlDOMElement(xnFlyoutAnchor, rrc, writer, displayMode, arrow: true, "FlyoutAnchor", "button");
			break;
		}
	}

	private static void RenderLabel(DataNode xnLabel, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode)
	{
		string value = xnLabel.Attributes["Id"].Value;
		string text = "";
		if (xnLabel.Attributes["LabelText"] != null)
		{
			text = xnLabel.Attributes["LabelText"].Value;
		}
		string text2 = null;
		if (xnLabel.Attributes["ForId"] != null)
		{
			text2 = xnLabel.Attributes["ForId"].Value;
		}
		bool flag = xnLabel.Attributes["Image16by16"] != null;
		switch (displayMode)
		{
		case "Medium":
			if (text2 != null)
			{
				RenderOpenTag("label", "ms-cui-ctl-small ms-cui-fslb", value + "-Medium", endTag: false, writer);
				writer.WriteAttribute("for", text2, fEncode: true);
				writer.WriteAttribute("mscui:controltype", "Label");
				RenderEndTag(writer);
				if (flag)
				{
					RenderOpenTag("span", "ms-cui-ctl-iconContainer", null, writer);
					RenderClusteredImage(xnLabel, xnLabel, "span", "Image16by16", "Image16by16Class", "Image16by16Top", "Image16by16Left", null, null, RibbonRenderUtility.ImageSizeToClass[3], null, blockDisplay: false, inlineBlock: true, writer);
					RenderCloseTag("span", writer);
				}
				RenderOpenTag("span", null, null, writer);
				writer.WriteEncodedText(text);
				RenderCloseTag("span", writer);
				RenderCloseTag("label", writer);
			}
			else
			{
				RenderOpenTag("span", "ms-cui-ctl-small ms-cui-fslb", value + "-Medium", endTag: false, writer);
				writer.WriteAttribute("mscui:controltype", "Label");
				RenderEndTag(writer);
				if (flag)
				{
					RenderOpenTag("span", "ms-cui-ctl-iconContainer", null, writer);
					RenderClusteredImage(xnLabel, xnLabel, "span", "Image16by16", "Image16by16Class", "Image16by16Top", "Image16by16Left", null, null, RibbonRenderUtility.ImageSizeToClass[3], null, blockDisplay: false, inlineBlock: true, writer);
					RenderCloseTag("span", writer);
				}
				RenderOpenTag("span", null, null, writer);
				writer.WriteEncodedText(text);
				RenderCloseTag("span", writer);
				RenderCloseTag("span", writer);
			}
			break;
		case "Small":
			if (text2 != null)
			{
				RenderOpenTag("label", "ms-cui-ctl-small ms-cui-fslb", value + "-Small", endTag: false, writer);
				writer.WriteAttribute("for", text2, fEncode: true);
				writer.WriteAttribute("mscui:controltype", "Label");
				writer.WriteAttribute("title", GetAltOrLabel(xnLabel));
				RenderEndTag(writer);
				RenderOpenTag("span", "ms-cui-ctl-iconContainer", null, writer);
				RenderClusteredImage(xnLabel, xnLabel, "span", "Image16by16", "Image16by16Class", "Image16by16Top", "Image16by16Left", null, "LabelText", RibbonRenderUtility.ImageSizeToClass[3], null, blockDisplay: false, inlineBlock: true, writer);
				RenderCloseTag("span", writer);
				RenderCloseTag("label", writer);
			}
			else
			{
				RenderOpenTag("span", "ms-cui-ctl-small ms-cui-fslb", value + "-Small", endTag: false, writer);
				writer.WriteAttribute("mscui:controltype", "Label");
				writer.WriteAttribute("title", GetAltOrLabel(xnLabel));
				RenderEndTag(writer);
				RenderOpenTag("span", "ms-cui-ctl-iconContainer", null, writer);
				RenderClusteredImage(xnLabel, xnLabel, "span", "Image16by16", "Image16by16Class", "Image16by16Top", "Image16by16Left", null, "LabelText", RibbonRenderUtility.ImageSizeToClass[3], null, blockDisplay: false, inlineBlock: true, writer);
				RenderCloseTag("span", writer);
				RenderCloseTag("span", writer);
			}
			break;
		}
	}

	private static void RenderTextBox(DataNode xnTextBox, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode)
	{
		string value = xnTextBox.Attributes["Id"].Value;
		XmlAttribute xmlAttribute = xnTextBox.Attributes["ShowAsLabel"];
		bool flag = xmlAttribute != null && xmlAttribute.Value.ToUpperInvariant() == "TRUE";
		string text;
		if ((text = displayMode) == null || !(text == "Medium"))
		{
			return;
		}
		NameValueCollection nameValueCollection = new NameValueCollection();
		string value2 = (flag ? "ms-cui-tb ms-cui-tb-labelmode" : "ms-cui-tb");
		nameValueCollection.Add("class", value2);
		nameValueCollection.Add("id", value);
		nameValueCollection.Add("unselectable", "off");
		nameValueCollection.Add("type", "text");
		nameValueCollection.Add("role", "textbox");
		string text2 = GetImeString(xnTextBox);
		XmlAttribute xmlAttribute2 = xnTextBox.Attributes["Width"];
		if (xmlAttribute2 != null)
		{
			string value3 = xmlAttribute2.Value;
			text2 += $"width: {value3};";
		}
		if (!string.IsNullOrEmpty(text2))
		{
			nameValueCollection.Add("style", text2);
		}
		nameValueCollection.Add("mscui:controltype", "TextBox");
		RenderOpenTag("input", nameValueCollection, writer, endTag: false);
		if (!string.IsNullOrEmpty(RibbonRenderUtility.GetAttribute(xnTextBox, "MaxLength")))
		{
			try
			{
				writer.WriteAttribute("maxLength", Convert.ToInt32(RibbonRenderUtility.GetAttribute(xnTextBox, "MaxLength"), CultureInfo.InvariantCulture).ToString());
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
		}
		RenderEndTag(writer);
	}

	private static void RenderToggleButton(DataNode xnToggleButton, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode)
	{
		_ = xnToggleButton.Attributes["Id"].Value;
		GetAltOrLabel(xnToggleButton);
		new NameValueCollection();
		switch (displayMode)
		{
		case "Large":
			RenderStandardControlDOMElement(xnToggleButton, rrc, writer, displayMode, arrow: false, "ToggleButton", "button");
			break;
		case "Medium":
			RenderStandardControlDOMElement(xnToggleButton, rrc, writer, displayMode, arrow: false, "ToggleButton", "button");
			break;
		case "Small":
			RenderStandardControlDOMElement(xnToggleButton, rrc, writer, displayMode, arrow: false, "ToggleButton", "button");
			break;
		}
	}

	private static void RenderComboBox(DataNode xnComboBox, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode)
	{
		string value = xnComboBox.Attributes["Id"].Value;
		string altOrLabel = GetAltOrLabel(xnComboBox);
		string attributeOrNull = GetAttributeOrNull(xnComboBox, "ToolTipTitle");
		string text;
		if ((text = displayMode) != null && text == "Medium")
		{
			RenderOpenTag("span", "ms-cui-cb", value + "-Medium", endTag: false, writer);
			writer.WriteAttribute("mscui:controltype", "ComboBox");
			RenderEndTag(writer);
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection.Add("name", xnComboBox.Attributes["Command"].Value);
			nameValueCollection.Add("class", "ms-cui-cb-input");
			nameValueCollection.Add("type", "text");
			nameValueCollection.Add("id", value);
			string text2 = "width: " + xnComboBox.Attributes["Width"].Value;
			text2 = text2 + ";" + GetImeString(xnComboBox);
			nameValueCollection.Add("style", text2);
			nameValueCollection.Add("unselectable", "off");
			nameValueCollection.Add("aria-describedby", value + "_ToolTip");
			RenderOpenTag("input", nameValueCollection, writer, endTag: true);
			string labelAttribute = null;
			string altAttribute = null;
			if (attributeOrNull != null)
			{
				RenderOpenAnchor(writer, null, "ms-cui-dd-arrow-button", null, null, writeEndTag: false);
			}
			else
			{
				labelAttribute = "LabelText";
				altAttribute = "Alt";
				RenderOpenAnchor(writer, null, "ms-cui-dd-arrow-button", null, null, writeEndTag: false);
			}
			writer.WriteAttribute("aria-haspopup", "true");
			writer.WriteAttribute("aria-describedby", value + "_ToolTip", fEncode: true);
			writer.WriteAttribute("role", "button");
			writer.WriteAttribute("aria-label", altOrLabel);
			RenderEndTag(writer);
			DataNode ribbonXmlNode = rrc.RibbonXmlNode;
			string imageAttribute = "ImageDownArrow";
			string imageClassAttribute = "ImageDownArrowClass";
			string imageTop = "ImageDownArrowTop";
			string imageLeft = "ImageDownArrowLeft";
			RenderClusteredImage(ribbonXmlNode, xnComboBox, "span", imageAttribute, imageClassAttribute, imageTop, imageLeft, altAttribute, labelAttribute, "ms-cui-img-5by3", null, blockDisplay: false, inlineBlock: true, writer);
			RenderCloseTag("a", writer);
			RenderCloseTag("span", writer);
		}
	}

	private static void RenderDropDown(DataNode xnDropDown, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode)
	{
		string value = xnDropDown.Attributes["Id"].Value;
		string text = GetAltOrLabel(xnDropDown);
		string attributeOrNull = GetAttributeOrNull(xnDropDown, "ToolTipTitle");
		bool flag = true;
		string text2;
		if ((text2 = displayMode) == null || !(text2 == "Medium"))
		{
			return;
		}
		RenderOpenTag("span", "ms-cui-dd", value + "-Medium", endTag: false, writer);
		writer.WriteAttribute("mscui:controltype", "DropDown");
		RenderEndTag(writer);
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("class", "ms-cui-dd-text");
		nameValueCollection.Add("style", "width: " + xnDropDown.Attributes["Width"].Value);
		RenderOpenTag("span", nameValueCollection, writer, endTag: true);
		RenderCloseTag("span", writer);
		string labelAttribute = null;
		string altAttribute = null;
		if (attributeOrNull != null)
		{
			RenderOpenAnchor(writer, null, "ms-cui-dd-arrow-button", value, null, writeEndTag: false);
		}
		else
		{
			flag = false;
			labelAttribute = "LabelText";
			altAttribute = "Alt";
			RenderOpenAnchor(writer, null, "ms-cui-dd-arrow-button", value, null, writeEndTag: false);
		}
		writer.WriteAttribute("aria-haspopup", "true");
		writer.WriteAttribute("aria-describedby", value + "_ToolTip", fEncode: true);
		RenderEndTag(writer);
		DataNode ribbonXmlNode = rrc.RibbonXmlNode;
		string imageAttribute = "ImageDownArrow";
		string imageClassAttribute = "ImageDownArrowClass";
		string imageTop = "ImageDownArrowTop";
		string imageLeft = "ImageDownArrowLeft";
		RenderClusteredImage(ribbonXmlNode, xnDropDown, "span", imageAttribute, imageClassAttribute, imageTop, imageLeft, altAttribute, labelAttribute, "ms-cui-img-5by3", null, blockDisplay: false, inlineBlock: true, writer);
		if (flag)
		{
			RenderOpenTag("label", "ms-cui-hidden", null, endTag: true, writer);
			if (text == "" && attributeOrNull != null)
			{
				text = attributeOrNull;
			}
			writer.Write(Utility.HtmlEncode(text));
			RenderCloseTag("label", writer);
		}
		RenderCloseTag("a", writer);
		RenderCloseTag("span", writer);
	}

	private static void RenderGalleryButton(DataNode xnGalleryButton, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode)
	{
		string value = xnGalleryButton.Attributes["Id"].Value;
		string altOrLabel = GetAltOrLabel(xnGalleryButton);
		string value2 = xnGalleryButton.Attributes["ElementDimensions"].Value;
		string attributeOrNull = GetAttributeOrNull(xnGalleryButton, "ToolTipTitle");
		switch (displayMode)
		{
		case "Default":
		case "Large":
		case "Menu":
		{
			string attribute = RibbonRenderUtility.GetAttribute(xnGalleryButton, "InnerHTML");
			bool flag = !string.IsNullOrEmpty(attribute);
			RenderOpenTag(flag ? "div" : "span", "ms-cui-gallerybutton ms-cui-gallerybutton-" + value2, value + "-Large", endTag: false, writer);
			writer.WriteAttribute("mscui:controltype", "GalleryButton");
			RenderEndTag(writer);
			if (flag)
			{
				RenderOpenTag("div", "ms-cui-gallerybutton-a", null, endTag: false, writer);
				writer.AddAttribute("title", altOrLabel);
				writer.AddAttribute("tabindex", "0");
			}
			else
			{
				RenderOpenAnchor(writer, null, "ms-cui-gallerybutton-a", null, null, writeEndTag: false);
			}
			writer.WriteAttribute("role", "button");
			if (attributeOrNull != null)
			{
				writer.WriteAttribute("aria-describedby", value + "_ToolTip");
			}
			else
			{
				writer.WriteAttribute("title", altOrLabel);
			}
			RenderEndTag(writer);
			if (flag)
			{
				writer.WriteEncodedText(attribute);
			}
			else
			{
				string value3 = xnGalleryButton.Attributes["Image"].Value;
				if (string.IsNullOrEmpty(value3))
				{
					throw new Exception("InnerHTML or Image must be defined for this GalleryButton");
				}
				RibbonRenderUtility.ImgContainerSize imgContainerSize = RibbonRenderUtility.ImgContainerSize.Size32by32;
				switch ((RibbonRenderUtility.GalleryElementDimensions)Enum.Parse(typeof(RibbonRenderUtility.GalleryElementDimensions), value2, ignoreCase: true))
				{
				case RibbonRenderUtility.GalleryElementDimensions.Size16by16:
					imgContainerSize = RibbonRenderUtility.ImgContainerSize.Size16by16;
					break;
				case RibbonRenderUtility.GalleryElementDimensions.Size32by32:
					imgContainerSize = RibbonRenderUtility.ImgContainerSize.Size32by32;
					break;
				case RibbonRenderUtility.GalleryElementDimensions.Size48by48:
					imgContainerSize = RibbonRenderUtility.ImgContainerSize.Size48by48;
					break;
				case RibbonRenderUtility.GalleryElementDimensions.Size64by48:
					imgContainerSize = RibbonRenderUtility.ImgContainerSize.Size64by48;
					break;
				case RibbonRenderUtility.GalleryElementDimensions.Size72by96:
					imgContainerSize = RibbonRenderUtility.ImgContainerSize.Size72by96;
					break;
				case RibbonRenderUtility.GalleryElementDimensions.Size96by72:
					imgContainerSize = RibbonRenderUtility.ImgContainerSize.Size96by72;
					break;
				case RibbonRenderUtility.GalleryElementDimensions.Size96by96:
					imgContainerSize = RibbonRenderUtility.ImgContainerSize.Size96by96;
					break;
				}
				RenderClusteredImage(xnGalleryButton, xnGalleryButton, "span", "Image", "ImageClass", "ImageTop", "ImageLeft", "Alt", "LabelText", RibbonRenderUtility.ImageSizeToClass[(int)imgContainerSize], null, blockDisplay: false, inlineBlock: true, writer);
			}
			RenderCloseTag(flag ? "div" : "a", writer);
			RenderCloseTag(flag ? "div" : "span", writer);
			break;
		}
		}
	}

	private static void RenderSplitButton(DataNode xnSplitButton, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode)
	{
		_ = xnSplitButton.Attributes["Id"].Value;
		string altOrLabel = GetAltOrLabel(xnSplitButton);
		if (xnSplitButton.Attributes["MenuAlt"] != null)
		{
			_ = xnSplitButton.Attributes["MenuAlt"].Value;
		}
		switch (displayMode)
		{
		case "Large":
			RenderTwoAnchorControlDOMElement(xnSplitButton, rrc, writer, "Large", arrow: true, "SplitButton");
			break;
		case "Medium":
			RenderTwoAnchorControlDOMElement(xnSplitButton, rrc, writer, "Medium", arrow: true, "SplitButton");
			break;
		case "Small":
			RenderTwoAnchorControlDOMElement(xnSplitButton, rrc, writer, "Small", arrow: true, "SplitButton");
			break;
		}
	}

	private static void RenderMRUSplitButton(DataNode xnMRUSplitButton, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode)
	{
		string value = xnMRUSplitButton.Attributes["Id"].Value;
		string altOrLabel = GetAltOrLabel(xnMRUSplitButton);
		string text = "auto";
		DataNode ribbonXmlNode = rrc.RibbonXmlNode;
		string imageAttribute = "ImageDownArrow";
		string imageClassAttribute = "ImageDownArrowClass";
		string imageTop = "ImageDownArrowTop";
		string imageLeft = "ImageDownArrowLeft";
		switch (displayMode)
		{
		case "Large":
		{
			RenderOpenTag("span", "ms-cui-ctl-large", value + "-Large", endTag: false, writer);
			writer.WriteAttribute("mscui:controltype", "MRUSplitButton");
			RenderEndTag(writer);
			RenderOpenTag("span", "ms-cui-mrusb-selecteditem", null, writer);
			RenderOpenTag("span", "ms-cui-mrusb-selecteditem-filler-large", null, writer);
			writer.Write("&nbsp;");
			RenderCloseTag("span", writer);
			RenderCloseTag("span", writer);
			NameValueCollection nameValueCollection2 = new NameValueCollection();
			nameValueCollection2.Add("title", altOrLabel);
			nameValueCollection2.Add("class", "ms-cui-ctl-a2");
			nameValueCollection2.Add("aria-haspopup", "true");
			nameValueCollection2.Add("role", "button");
			nameValueCollection2.Add("onclick", "return false;");
			nameValueCollection2.Add("href", "javascript:;");
			RenderOpenTag("a", nameValueCollection2, writer, endTag: true);
			RenderClusteredImage(ribbonXmlNode, xnMRUSplitButton, "span", imageAttribute, imageClassAttribute, imageTop, imageLeft, "Alt", "LabelText", RibbonRenderUtility.ImageSizeToClass[1], null, blockDisplay: false, inlineBlock: true, writer);
			RenderCloseTag("a", writer);
			RenderCloseTag("span", writer);
			break;
		}
		case "Small":
		{
			text = RibbonRenderUtility.GetAttribute(xnMRUSplitButton, "Width");
			if (string.IsNullOrEmpty(text))
			{
				text = "auto";
			}
			RenderOpenTag("span", "ms-cui-ctl-medium", value + "-" + displayMode, endTag: false, writer);
			writer.WriteAttribute("mscui:controltype", "MRUSplitButton");
			RenderEndTag(writer);
			RenderOpenTag("span", "ms-cui-mrusb-selecteditem", null, writer);
			RenderOpenTag("span", "ms-cui-mrusb-selecteditem-filler-small", null, writer);
			writer.Write("&nbsp;");
			RenderCloseTag("span", writer);
			RenderCloseTag("span", writer);
			NameValueCollection nameValueCollection3 = new NameValueCollection();
			nameValueCollection3.Add("title", altOrLabel);
			nameValueCollection3.Add("aria-haspopup", "true");
			nameValueCollection3.Add("class", "ms-cui-ctl ms-cui-mrusb-arwbtn");
			RenderOpenTag("a", nameValueCollection3, writer, endTag: true);
			RenderClusteredImage(ribbonXmlNode, xnMRUSplitButton, "span", imageAttribute, imageClassAttribute, imageTop, imageLeft, "Alt", "LabelText", RibbonRenderUtility.ImageSizeToClass[1], null, blockDisplay: false, inlineBlock: true, writer);
			RenderCloseTag("a", writer);
			RenderCloseTag("span", writer);
			break;
		}
		case "Medium":
		{
			text = RibbonRenderUtility.GetAttribute(xnMRUSplitButton, "Width");
			if (string.IsNullOrEmpty(text))
			{
				text = "auto";
			}
			RenderOpenTag("span", "ms-cui-ctl-medium", value + "-" + displayMode, endTag: false, writer);
			writer.WriteAttribute("mscui:controltype", "MRUSplitButton");
			RenderEndTag(writer);
			RenderOpenTag("span", "ms-cui-mrusb-selecteditem", null, writer);
			RenderOpenTag("span", "ms-cui-mrusb-selecteditem-filler-medium", null, writer);
			writer.Write("&nbsp;");
			RenderCloseTag("span", writer);
			RenderCloseTag("span", writer);
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection.Add("title", altOrLabel);
			nameValueCollection.Add("aria-haspopup", "true");
			nameValueCollection.Add("class", "ms-cui-ctl");
			RenderOpenTag("a", nameValueCollection, writer, endTag: true);
			RenderClusteredImage(ribbonXmlNode, xnMRUSplitButton, "span", imageAttribute, imageClassAttribute, imageTop, imageLeft, "Alt", "LabelText", RibbonRenderUtility.ImageSizeToClass[1], null, blockDisplay: false, inlineBlock: true, writer);
			RenderCloseTag("a", writer);
			RenderCloseTag("span", writer);
			break;
		}
		}
	}

	private static void RenderSpinner(DataNode xnSpinner, RibbonRenderContext rrc, HtmlTextWriter writer, string displayMode)
	{
		string value = xnSpinner.Attributes["Id"].Value;
		GetAltOrLabel(xnSpinner);
		string text;
		if ((text = displayMode) == null || !(text == "Medium"))
		{
			return;
		}
		RenderOpenTag("span", "ms-cui-spn", value + "-Medium", endTag: false, writer);
		writer.WriteAttribute("mscui:controltype", "Spinner");
		RenderEndTag(writer);
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("unselectable", "off");
		nameValueCollection.Add("role", "textbox");
		nameValueCollection.Add("id", value);
		string imeString = GetImeString(xnSpinner);
		if (!string.IsNullOrEmpty(imeString))
		{
			nameValueCollection.Add("style", imeString);
		}
		string text2 = string.Empty;
		if (!string.IsNullOrEmpty(RibbonRenderUtility.GetAttribute(xnSpinner, "DefaultUnit")))
		{
			text2 = RibbonRenderUtility.GetAttribute(xnSpinner, "DefaultUnit");
			string xpath = "xpath = xpath.TrimStart('/');on:Unit[@Name='" + text2 + "']";
			DataNode dataNode = xnSpinner.SelectSingleNode(xpath);
			if (dataNode != null)
			{
				xpath = "descendant::ribbon:UnitAbbreviation";
				DataNode dataNode2 = xnSpinner.SelectSingleNode(xpath);
				if (dataNode2 != null)
				{
					text2 = RibbonRenderUtility.GetAttribute(dataNode2, "Value");
				}
			}
		}
		string empty = string.Empty;
		double num = 0.0;
		try
		{
			num = Convert.ToDouble(RibbonRenderUtility.GetAttribute(xnSpinner, "DefaultValue"), rrc.Culture);
		}
		catch (FormatException)
		{
		}
		catch (OverflowException)
		{
		}
		finally
		{
			string text3 = string.Empty;
			if (text2 == "%")
			{
				switch (rrc.Culture.NumberFormat.PercentPositivePattern)
				{
				case 0:
					text3 = num + " " + text2;
					break;
				case 1:
					text3 = num + text2;
					break;
				case 2:
					text3 = text2 + num;
					break;
				case 3:
					text3 = text2 + " " + num;
					break;
				}
			}
			else
			{
				text3 = num + " " + text2;
			}
			empty = text3;
		}
		nameValueCollection.Add("value", empty);
		nameValueCollection.Add("class", "ms-cui-spn-txtbx");
		RenderOpenTag("input", nameValueCollection, writer, endTag: true);
		RenderOpenTag("span", "ms-cui-spn-arwbx", null, writer);
		NameValueCollection nameValueCollection2 = new NameValueCollection();
		nameValueCollection2.Add("class", "ms-cui-spn-btnup");
		nameValueCollection2.Add("unselectable", "on");
		nameValueCollection2.Add("role", "spinbutton");
		if (xnSpinner.Attributes["AltUpArrow"] != null)
		{
			nameValueCollection2.Add("title", xnSpinner.Attributes["AltUpArrow"].Value);
		}
		RenderOpenTag("a", nameValueCollection2, writer, endTag: true);
		RenderClusteredImage(rrc.RibbonXmlNode, xnSpinner, "span", "ImageUpArrow", "ImageUpArrowClass", "ImageUpArrowTop", "ImageUpArrowLeft", "AltUpArrow", null, RibbonRenderUtility.ImageSizeToClass[1], "ms-cui-spn-imgcnt", blockDisplay: false, inlineBlock: true, writer);
		RenderCloseTag("a", writer);
		nameValueCollection2.Clear();
		nameValueCollection2.Add("class", "ms-cui-spn-btndown");
		nameValueCollection2.Add("unselectable", "on");
		nameValueCollection2.Add("role", "spinbutton");
		if (xnSpinner.Attributes["AltDownArrow"] != null)
		{
			nameValueCollection2.Add("title", xnSpinner.Attributes["AltDownArrow"].Value);
		}
		RenderOpenTag("a", nameValueCollection2, writer, endTag: true);
		RenderClusteredImage(rrc.RibbonXmlNode, xnSpinner, "span", "ImageDownArrow", "ImageDownArrowClass", "ImageDownArrowTop", "ImageDownArrowLeft", "AltDownArrow", null, RibbonRenderUtility.ImageSizeToClass[1], "ms-cui-spn-imgcnt", blockDisplay: false, inlineBlock: true, writer);
		RenderCloseTag("a", writer);
		RenderCloseTag("span", writer);
		RenderCloseTag("span", writer);
	}

	public static void RenderQAT(DataNode xnQAT, RibbonRenderContext rrc, HtmlTextWriter writer)
	{
		string text = "ms-cui-QAT ms-cui-disabled";
		XmlAttribute xmlAttribute = xnQAT.Attributes["TextDirection"];
		if (xmlAttribute != null && xmlAttribute.Value != null && xmlAttribute.Value.ToUpperInvariant() == "RTL")
		{
			text += " ms-cui-rtl";
		}
		string value = xnQAT.Attributes["Id"].Value;
		RenderOpenTag("span", text, value, writer);
		foreach (DataNode childNode in xnQAT.ChildNodes)
		{
			foreach (DataNode childNode2 in childNode.ChildNodes)
			{
				RenderControl(childNode2, rrc, writer, "Small");
			}
		}
		RenderCloseTag("span", writer);
	}

	public static void RenderJewel(DataNode xnJewel, RibbonRenderContext rrc, HtmlTextWriter writer)
	{
		string text = "ms-cui-jewel ms-cui-disabled";
		XmlAttribute xmlAttribute = xnJewel.Attributes["TextDirection"];
		if (xmlAttribute != null && xmlAttribute.Value != null && xmlAttribute.Value.ToUpperInvariant() == "RTL")
		{
			text += " ms-cui-rtl";
		}
		string value = xnJewel.Attributes["Id"].Value;
		RenderOpenTag("span", text, value, writer);
		RenderOpenTag("span", "ms-cui-jewel-jewelMenuLauncher", value + "-Default", writer);
		RenderOpenAnchor(writer, null, null, null, null, writeEndTag: true);
		bool flag = false;
		if (xnJewel.Attributes["LabelText"] != null)
		{
			flag = true;
		}
		if (flag)
		{
			CreateClusteredBackgroundImageContainer(xnJewel, "span", value + "-Default-left", "ImageLeftSide", "ImageLeftSideClass", "ImageLeftSideTop", "ImageLeftSideLeft", "Width", "Height", writer);
			RenderCloseTag("span", writer);
			CreateClusteredBackgroundImageContainer(xnJewel, "span", value + "-Default-middle", "Image", "ImageClass", "ImageTop", "ImageLeft", "Width", "Height", writer);
			StringBuilder stringBuilder = new StringBuilder(30);
			if (xnJewel.Attributes["Height"] != null)
			{
				int num = Convert.ToInt32(xnJewel.Attributes["Height"].Value);
				stringBuilder.Append("margin-top:");
				stringBuilder.Append((int)Math.Floor((double)(num - 14) / 2.0));
				stringBuilder.Append("px;");
			}
			if (xnJewel.Attributes["LabelCss"] != null)
			{
				stringBuilder.Append(xnJewel.Attributes["LabelCss"].Value);
			}
			RenderOpenTag("span", "ms-cui-jewel-label", null, stringBuilder.ToString(), endTag: true, writer);
			writer.WriteEncodedText(xnJewel.Attributes["LabelText"].Value);
			RenderCloseTag("span", writer);
			RenderCloseTag("span", writer);
			CreateClusteredBackgroundImageContainer(xnJewel, "span", value + "-Default-right", "ImageRightSide", "ImageRightSideClass", "ImageRightSideTop", "ImageRightSideLeft", "Width", "Height", writer);
			RenderCloseTag("span", writer);
		}
		else
		{
			RenderClusteredImage(xnJewel, xnJewel, "span", "Image", "ImageClass", "ImageTop", "ImageLeft", "Alt", null, RibbonRenderUtility.ImageSizeToClass[10], null, blockDisplay: false, inlineBlock: true, writer);
		}
		RenderCloseTag("a", writer);
		RenderCloseTag("span", writer);
		RenderCloseTag("span", writer);
	}

	private static void RenderClusteredImage(DataNode xnImage, DataNode xnText, string tagName, string imageAttribute, string imageClassAttribute, string imageTop, string imageLeft, string altAttribute, string labelAttribute, string containerCssClass, string additionalCSSClasses, bool blockDisplay, bool inlineBlock, HtmlTextWriter writer)
	{
		string text = null;
		if (!string.IsNullOrEmpty(imageClassAttribute) && xnImage.Attributes[imageClassAttribute] != null)
		{
			text = xnImage.Attributes[imageClassAttribute].Value;
		}
		string text2 = "";
		if (blockDisplay)
		{
			text2 += " ms-cui-block";
		}
		if (containerCssClass != null)
		{
			text2 = text2 + " " + containerCssClass;
		}
		text2 = ((!inlineBlock) ? (text2 + " ms-cui-img-container") : (text2 + " ms-cui-img-cont-float"));
		if (additionalCSSClasses != null)
		{
			text2 = text2 + " " + additionalCSSClasses;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(imageTop) && xnImage.Attributes[imageTop] != null)
		{
			stringBuilder.Append("top: ");
			stringBuilder.Append(xnImage.Attributes[imageTop].Value);
			stringBuilder.Append("px;");
		}
		if (!string.IsNullOrEmpty(imageLeft) && xnImage.Attributes[imageLeft] != null)
		{
			stringBuilder.Append("left: ");
			stringBuilder.Append(xnImage.Attributes[imageLeft].Value);
			stringBuilder.Append("px;");
		}
		RenderOpenTag(tagName, text2 + " ms-cui-imageDisabled", null, writer);
		if (text == null)
		{
			text = "";
		}
		RenderOpenTag("img", text, null, stringBuilder.ToString(), endTag: false, writer);
		if (!string.IsNullOrEmpty(imageAttribute) && xnImage.Attributes[imageAttribute] != null)
		{
			writer.WriteAttribute("src", xnImage.Attributes[imageAttribute].Value, fEncode: true);
		}
		if (altAttribute != null || labelAttribute != null)
		{
			if (altAttribute != null && xnText.Attributes[altAttribute] != null)
			{
				writer.WriteAttribute("alt", xnText.Attributes[altAttribute].Value, fEncode: true);
			}
			else if (labelAttribute != null && xnText.Attributes[labelAttribute] != null)
			{
				writer.WriteAttribute("alt", xnText.Attributes[labelAttribute].Value, fEncode: true);
			}
			else
			{
				writer.WriteAttribute("alt", string.Empty);
			}
		}
		RenderSelfClosingEndTag(writer);
		RenderCloseTag(tagName, writer);
	}

	internal static void CreateClusteredBackgroundImageContainer(DataNode xnContainer, string tagName, string id, string imageSourceAttribute, string imageClassAttribute, string imageTopAttribute, string imageLeftAttribute, string imageWidthAttribute, string imageHeightAttribute, HtmlTextWriter writer)
	{
		StringBuilder stringBuilder = new StringBuilder(100);
		if (!string.IsNullOrEmpty(imageSourceAttribute) && xnContainer.Attributes[imageSourceAttribute] != null)
		{
			stringBuilder.Append("background-image:url(");
			stringBuilder.Append(xnContainer.Attributes[imageSourceAttribute].Value);
			stringBuilder.Append(");");
		}
		if (!string.IsNullOrEmpty(imageLeftAttribute) && xnContainer.Attributes[imageLeftAttribute] != null && !string.IsNullOrEmpty(imageTopAttribute) && xnContainer.Attributes[imageTopAttribute] != null)
		{
			stringBuilder.Append("background-position:");
			stringBuilder.Append(xnContainer.Attributes[imageLeftAttribute].Value);
			stringBuilder.Append("px ");
			stringBuilder.Append(xnContainer.Attributes[imageTopAttribute].Value);
			stringBuilder.Append("px;");
		}
		if (!string.IsNullOrEmpty(imageWidthAttribute) && xnContainer.Attributes[imageWidthAttribute] != null)
		{
			stringBuilder.Append("width:");
			stringBuilder.Append(xnContainer.Attributes[imageWidthAttribute].Value);
			stringBuilder.Append("px;");
		}
		if (!string.IsNullOrEmpty(imageHeightAttribute) && xnContainer.Attributes[imageHeightAttribute] != null)
		{
			stringBuilder.Append("height:");
			stringBuilder.Append(xnContainer.Attributes[imageHeightAttribute].Value);
			stringBuilder.Append("px;");
		}
		stringBuilder.Append("display: inline-block");
		NameValueCollection nameValueCollection = new NameValueCollection(3);
		if (!string.IsNullOrEmpty(id))
		{
			nameValueCollection.Add("id", id);
		}
		nameValueCollection.Add("style", stringBuilder.ToString());
		if (!string.IsNullOrEmpty(imageClassAttribute) && xnContainer.Attributes[imageClassAttribute] != null)
		{
			nameValueCollection.Add("class", xnContainer.Attributes[imageClassAttribute].Value);
		}
		RenderOpenTag(tagName, nameValueCollection, writer, endTag: true);
	}

	private static string GetImeString(DataNode node)
	{
		XmlAttribute xmlAttribute = node.Attributes["ImeEnabled"];
		if (xmlAttribute == null)
		{
			return string.Empty;
		}
		string value = xmlAttribute.Value;
		if (!("ime-mode: " + value.ToUpperInvariant() == "TRUE"))
		{
			return "disabled";
		}
		return "auto";
	}

	private static string FixLargeControlText(string text, bool arrow, RibbonRenderContext rrc)
	{
		string text2 = "<br />";
		int num = text.LastIndexOf("\u200b\u200b");
		int num2 = text.LastIndexOf(' ');
		string text3;
		if (num != -1)
		{
			text3 = Utility.HtmlEncode(text.Substring(0, num)) + text2;
			if (num < text.Length)
			{
				text3 += Utility.HtmlEncode(text.Substring(num + 2));
			}
		}
		else if (num2 == -1)
		{
			text3 = ((num2 != -1 || !arrow) ? Utility.HtmlEncode(text) : (Utility.HtmlEncode(text) + text2));
		}
		else
		{
			text3 = Utility.HtmlEncode(text.Substring(0, num2)) + text2;
			if (num2 < text.Length)
			{
				text3 += Utility.HtmlEncode(text.Substring(num2 + 1));
			}
			if (arrow)
			{
				text3 += " ";
			}
		}
		return text3;
	}

	private static string GetAttributeOrNull(DataNode xnNode, string attributeName)
	{
		return xnNode?.Attributes[attributeName]?.Value;
	}

	private static string GetAltOrLabel(DataNode xn)
	{
		if (xn == null)
		{
			return "";
		}
		if (xn.Attributes["Alt"] != null)
		{
			return xn.Attributes["Alt"].Value;
		}
		if (xn.Attributes["LabelText"] != null)
		{
			return xn.Attributes["LabelText"].Value;
		}
		return "";
	}

	private static string GetPeripheralCssClassWithSpacingForLocation(RibbonRenderContext rrc, string location)
	{
		if (!rrc.RibbonControl.PeripheralContents.ContainsKey(location) || string.IsNullOrEmpty(rrc.RibbonControl.PeripheralContents[location].CssClass))
		{
			return string.Empty;
		}
		return " " + rrc.RibbonControl.PeripheralContents[location].CssClass;
	}
}
