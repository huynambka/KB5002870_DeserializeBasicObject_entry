using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Portal.SiteDirectory;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class LinkPicker : Control, INamingContainer
{
	private const string SelectBoxSize = "8";

	private const string SelectedLinksHiddenTextID = "__Links_SelectedList";

	private const string EmptyTextLength = "68";

	private string m_ctrlPaging = "";

	private StringBuilder objArrays;

	private StringBuilder objArraySelected;

	private Hashtable SelectedLinksHashTable;

	private Hashtable NonSelectedLinksHashTable;

	private Scope ScopeObject;

	private bool IsEnabled;

	private Hashtable SelectedLinks
	{
		get
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Invalid comparison between Unknown and I4
			if (SelectedLinksHashTable == null)
			{
				SelectedLinksHashTable = new Hashtable();
				if (Enabled && ScopeObject != null)
				{
					foreach (ScopeRule rule in ScopeObject.Rules)
					{
						ScopeRule val = rule;
						if ((int)val.RuleType == 1)
						{
							UrlScopeRule val2 = (UrlScopeRule)(object)((val is UrlScopeRule) ? val : null);
							string key = val2.MatchingString.ToLowerInvariant();
							SelectedLinksHashTable.Add(key, ((ScopeRule)val2).ID);
						}
					}
				}
			}
			return SelectedLinksHashTable;
		}
		set
		{
			SelectedLinksHashTable = value;
		}
	}

	private Hashtable NonSelectedLinks
	{
		get
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Invalid comparison between Unknown and I4
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected O, but got Unknown
			if (NonSelectedLinksHashTable == null)
			{
				NonSelectedLinksHashTable = new Hashtable();
				if (Enabled)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
					if (contextWeb != null)
					{
						foreach (SPList item in (SPBaseCollection)contextWeb.Lists)
						{
							SPList val = item;
							if ((int)val.BaseTemplate != 103 || val.ItemCount <= 0)
							{
								continue;
							}
							SPListItemCollection items = val.Items;
							foreach (SPListItem item2 in (SPBaseCollection)items)
							{
								SPListItem val2 = item2;
								string text = (string)((SPItem)val2)["URL"];
								if (!string.IsNullOrEmpty(text))
								{
									text = SiteDirectoryUtil.SplitLinksContentTypeUrl(text);
									if (!string.IsNullOrEmpty(text) && !SelectedLinks.ContainsKey(text) && !NonSelectedLinksHashTable.ContainsKey(text))
									{
										NonSelectedLinksHashTable.Add(text, "");
									}
								}
							}
						}
					}
				}
			}
			return NonSelectedLinksHashTable;
		}
	}

	public bool Enabled
	{
		get
		{
			return IsEnabled;
		}
		set
		{
			IsEnabled = value;
		}
	}

	private void GetStartingHTML(HtmlTextWriter output)
	{
		output.Write("<table id='AutoNumber1' class='ms-authoringcontrols' cellSpacing='0' cellPadding='0' width='100%' border='0'");
		if (!Enabled)
		{
			output.Write("disabled");
		}
		output.Write(">");
		output.Write("<tr>");
		output.Write("<td style=\"white-space: nowrap\">");
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6326), (TextWriter)output);
		output.Write("</td>");
		output.Write("<td width=10>&nbsp;</td>");
		output.Write("</tr>");
		output.Write("<tr><td>");
		output.Write("<table width='100%'><tr><td width='100%'");
		if (!Enabled)
		{
			output.Write("disabled");
		}
		output.Write(">");
		output.Write("<SPAN dir=\"ltr\">");
		output.Write("<INPUT id='AddUrl' name='TextToAdd' maxlength=2047 style='WIDTH: 100%' type='text' accesskey='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1781), output);
		output.Write("' title='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)6327), output);
		output.Write("' value='");
		output.Write((SPRequestParameterUtility.GetValue<string>(Page.Request, "TextToAdd", (SPRequestParameterSource)1) != null) ? HttpEncodingUtility.HtmlAttributeEncode(SPRequestParameterUtility.GetValue<string>(Page.Request, "TextToAdd", (SPRequestParameterSource)1)) : string.Empty);
		output.Write("'>");
		output.Write("</SPAN>");
		output.Write("</td><td>");
		output.Write("<INPUT TYPE=button NAME=addLink onclick='xAdd(TextToAdd, LinkPicker_SelectedList)' VALUE='    ");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)6328), output);
		output.Write("    '>");
		output.Write("</td></tr></table>");
		output.Write("</td></tr>");
		output.Write("<tr height=10><td></td></tr>");
		output.Write("<tr><td>");
		output.Write("<table id='Picker' class='ms-authoringcontrols' cellSpacing='0' cellPadding='0' width='100%' border='0'");
		if (!Enabled)
		{
			output.Write("disabled");
		}
		output.Write(">");
		output.Write("<tr><td><label for=\"LinkPicker_MainList\">");
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6329), (TextWriter)output);
		output.Write("</label> ");
		output.Write(m_ctrlPaging);
		output.Write("</td>");
		output.Write("<td width=8>&nbsp;</td>");
		output.Write("<td></td>");
		output.Write("<td width=8>&nbsp;</td>");
		output.Write("<td><label for=\"LinkPicker_SelectedList\">");
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6330), (TextWriter)output);
		output.Write("</label></td>");
		output.Write("</tr>");
		output.Write("<tr height=2><td></td></tr>");
		output.Write("<tr><td valign='top'>");
		output.Write("<div id=\"divLinkPicker_MainList\" style=\"OVERFLOW: auto;WIDTH: 304px;HEIGHT: 126px;\" >");
		output.Write("<select multiple size='");
		output.Write("8");
		output.Write("' title='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)6329), output);
		output.Write("' name='LinkPicker_MainList' id='LinkPicker_MainList' ondblclick='xMove(LinkPicker_MainList, LinkPicker_SelectedList);'>");
	}

	private void GetMiddleHTML(HtmlTextWriter output)
	{
		output.Write("</select>");
		output.Write("</div>");
		output.Write("</td>");
		output.Write("<td>&nbsp;&nbsp;&nbsp;&nbsp;</td>");
		output.Write("<td valign='top'>");
		output.Write("<input class='ms-buttonheightwidth'  id='LinkPicker_AddButton' WIDTH='50%' onclick='xMove(LinkPicker_MainList, LinkPicker_SelectedList);' type='button' value='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)6331), output);
		output.Write("' name='LinkPicker_AddButton'>");
		output.Write("<P>");
		output.Write("<input class='ms-buttonheightwidth' id='LinkPicker_RemoveButton' WIDTH='50%' onclick='xMove(LinkPicker_SelectedList, LinkPicker_MainList);' type='button' value='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)6332), output);
		output.Write("' name='LinkPicker_RemoveButton'>");
		output.Write("</td>");
		output.Write("<td>&nbsp;&nbsp;&nbsp;&nbsp;</td>");
		output.Write("<td valign='top'>");
		output.Write("<div id=\"divLinkPicker_MainList\" style=\"OVERFLOW: auto;WIDTH: 304px;HEIGHT: 126px;\" >");
		output.Write("<select title='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)6330), output);
		output.Write("' multiple size='");
		output.Write("8");
		output.Write("' name='LinkPicker_SelectedList' id='LinkPicker_SelectedList' ondblclick='xMove(LinkPicker_SelectedList, LinkPicker_MainList);'>");
	}

	private void GetEndingHTML(HtmlTextWriter output)
	{
		output.WriteLine("</SELECT>\r\n                              </div>\r\n\t\t\t\t\t\t\t</td>\r\n\t\t\t\t\t\t</tr>\r\n\t\t\t\t\t\t</table>\r\n\t\t\t\t\t</td></tr>\r\n\t\t\t\t\t<tr height=20><td></td></tr>\r\n\t\t\t\t\t</table>");
		output.Write("<input type=hidden id='");
		output.Write("__Links_SelectedList");
		output.Write("' name='");
		output.Write("__Links_SelectedList");
		output.WriteLine("' value='' />");
	}

	private void GetScriptHTML(HtmlTextWriter output)
	{
		output.Write("<script language='Javascript'>");
		output.Write(objArrays);
		output.WriteLine();
		output.Write("var arrSel = new Array();\n");
		output.Write(objArraySelected);
		output.WriteLine();
		output.WriteLine("window.onload=OnPageLoad;");
		output.WriteLine("function OnPageLoad() {");
		if (SPRequestParameterUtility.GetValue<string>(Page.Request, "__Links_SelectedList", (SPRequestParameterSource)1) == null)
		{
			output.WriteLine("\r\n\t\t\t\t\tif (parent.window.dialogArguments != null) {\r\n\t\t\t\t\t\tdocument.getElementById('__Links_SelectedList').value = parent.window.dialogArguments.value;\r\n\t\t\t\t\t\tsetTimeout('document.forms[0].submit()',10);\r\n\t\t\t\t\t}\r\n\t\t\t\t\telse {");
		}
		output.WriteLine("\r\n\t\t\t\t\tvar test = '';\r\n\t\t\t\t\tif (test.localeCompare) {\r\n\t\t\t\t\t\tarrMain.sort(localecompare);\r\n\t\t\t\t\t\tarrSel.sort(localecompare);\r\n\t\t\t\t\t}\r\n\t\t\t\t\telse {\r\n\t\t\t\t\t\tarrMain.sort(stringcompare);\r\n\t\t\t\t\t\tarrSel.sort(stringcompare);\r\n\t\t\t\t\t}\r\n                    var mainList = document.getElementById('LinkPicker_MainList');\r\n                    var selectedList = document.getElementById('LinkPicker_SelectedList');\r\n\r\n\t\t\t\t\txFillData(arrMain, mainList);\r\n\t\t\t\t\txFillData(arrSel, selectedList);\r\n                    if (!browseris.ie)\r\n                    {\r\n                        mainList.style.minWidth = \"304px\";\r\n                        selectedList.style.minWidth = \"304px\";\r\n                    }\r\n                    else\r\n                    {\r\n                        if(mainList.length == 0)\r\n                        {\r\n\t\t\t\t            AddEmptyText(mainList);\r\n                        }\r\n                        if(selectedList.length == 0)\r\n                        {\r\n\t\t\t\t            AddEmptyText(selectedList);\r\n                        }\r\n                    }               \r\n\t\t\t\t\txRecomputeSelected();\r\n                    SPHtmlSelect_Adjust(mainList);\r\n                    SPHtmlSelect_Adjust(selectedList);\r\n\t\t\t\t}");
		if (SPRequestParameterUtility.GetValue<string>(Page.Request, "__Links_SelectedList", (SPRequestParameterSource)1) == null)
		{
			output.WriteLine("}");
		}
		output.Write("\r\n\r\n                function AddEmptyText(List)\r\n                {\r\n                    var sText = '';\r\n                    var minWidth = 68;\r\n                    for (i=0; i < 68 ; i++)\r\n\t\t            {\r\n                        sText = sText + '\\u00A0';\r\n\t\t            }\r\n                    var opt = new Option();\r\n                    opt.text = sText;\r\n                    opt.value = \"EmptyText\";\r\n                    List[0] = opt;\r\n                }\r\n                function SPHtmlSelect_Adjust(oSelect)\r\n                {\r\n\t                var oDiv = oSelect.parentNode;\r\n\t                if (oDiv.tagName != \"DIV\")\r\n\t\t                return;\r\n                \t\r\n\t                if (oSelect.options.length < 8)\r\n\t\t                oSelect.size = 8;\r\n\t                else\r\n\t\t                oSelect.size = oSelect.options.length;\r\n\r\n\t                if (oSelect.selectedIndex < 0)\r\n\t\t                return;\r\n\r\n\t                var pos = Math.round((oSelect.selectedIndex * oDiv.scrollHeight / oSelect.size));\r\n\t                if (pos < oDiv.scrollTop)\r\n\t                {\r\n\t\t                oDiv.scrollTop = pos;\r\n\t                }\r\n\t                else if (pos > Math.round(oDiv.scrollTop + oDiv.clientHeight - (oDiv.scrollHeight / oSelect.size)))\r\n\t                {\r\n\t\t                oDiv.scrollTop = Math.round(pos - oDiv.clientHeight + (oDiv.scrollHeight / oSelect.size));\r\n\t                }\r\n                }\r\n                function xMove(Source, Target) {\r\n\t                while (Source.selectedIndex != -1) {\r\n\t\t                var index = Source.selectedIndex;\r\n\t\t                var oldoption = Source.options[index]; \r\n\t\t                var newoption = new Option(oldoption.text, oldoption.value); \r\n\t\t                if (oldoption.text.toLocaleLowerCase) \r\n\t\t\t                sText = oldoption.text.toLocaleLowerCase();\r\n\t\t                else\r\n\t\t\t                sText = oldoption.text.toLowerCase();\r\n\r\n\t\t                iPos = xBinarySearch(sText, sText.length, Target, 0, Target.length - 1 );\t\r\n\t\t                iPos = xGetPosition(sText, Target, iPos);\r\n\r\n                        var emptyTextLen;\r\n                        if(Target.length == 1)\r\n                        {\r\n                            if(Target.options[0].value == 'EmptyText') \r\n                            {\r\n                                emptyTextLen = Target.options[0].text.length;\r\n                                Target.remove(0);\r\n                            }\r\n                        }\r\n\t\t                // add to bottom\r\n\t\t                Target.options[Target.length] = newoption;\r\n\t\t                Source.options[index] = null;\r\n                        if(Source.length == 0)\r\n                        {\r\n                            AddEmptyText(Source);\r\n                        }\r\n\t\t\r\n\t\t                // shift if necessary\r\n\t\t                if ((iPos < Target.length) && (iPos >= 0)) {\r\n\t\t\t                Target.insertBefore(newoption, Target.options[iPos]);\r\n\t\t                }\r\n\t                }\r\n                    SPHtmlSelect_Adjust(document.getElementById('LinkPicker_MainList'));\r\n                    SPHtmlSelect_Adjust(document.getElementById('LinkPicker_SelectedList'));\r\n\r\n\t                xRecomputeSelected();\r\n            }\r\n\r\n            // locale sensitive comparison\r\n            function localecompare(a, b) {\r\n\t            return a.toLocaleLowerCase().localeCompare(b.toLocaleLowerCase());\r\n            }\r\n\r\n            // much slower standard comparison for IE 5.0 support\r\n            function stringcompare(a, b) {\r\n\t            var strA = a.toLowerCase();\r\n\t            var strB = b.toLowerCase();\r\n\t            if ( strA < strB ) return -1;\r\n\t            if ( strA > strB ) return 1;\r\n\t            return 0;\r\n            }\r\n\r\n            // Sort a given list of audiences (array)\r\n            function xSort(List) {\r\n\t            xQuickSort(List, 0, List.length - 1);\r\n            }\r\n\r\n            // Sets the hidden field with the current list of selected audience guids\r\n            function xRecomputeSelected() {\r\n\t            var strLinksList = '';\r\n\t            var optionlist = document.getElementById('LinkPicker_SelectedList').options;\r\n\r\n\t            for (i = 0; i < optionlist.length; i++) {\r\n\t\t            if(i > 0) {\r\n\t\t\t            strLinksList += ','; \r\n\t\t            }\r\n            ");
		output.Write("strLinksList += \"'\" + optionlist[i].value + \"'\";");
		output.Write("    \r\n                }\r\n\t            document.getElementById('__Links_SelectedList').value = strLinksList;\r\n             }\r\n\r\n        // Performs a rough binary search, but does not give an exact match.\r\n        function xBinarySearch(sText, iTextLen, List, iL, iR)\r\n        {\r\n\t        if (iL > iR)\r\n\t\t        return iL; // -1;\r\n\r\n\t        iM = Math.floor((iL + iR) / 2);\r\n    \r\n\t        sItem = List.options[iM].text.substr(0,iTextLen);\r\n\t        if (sItem.toLocaleLowerCase)\r\n\t\t        sItem.toLocaleLowerCase();\r\n\t        else\r\n\t\t        sItem.toLowerCase();\r\n\r\n\t        if (sText == sItem)\r\n\t\t        return iM;\r\n\t        if (iL == iR)\r\n\t\t        return iL; // -1;\r\n\t        if (sText < sItem)\r\n\t\t        return xBinarySearch(sText, iTextLen, List, iL, iM-1);\r\n\t        else\r\n\t\t        return xBinarySearch(sText, iTextLen, List, iM+1, iR);\r\n        }\r\n\r\n        // Return the value of the current item iPos in the list\r\n        function xCurrValue(List, iPos, len) {\r\n\t        opt = List.options[iPos];\r\n\t        if (opt == null)\r\n\t\t        return '';\r\n\t        else if (opt.text.toLocaleLowerCase)\r\n\t\t        return opt.text.substr(0,len).toLocaleLowerCase();\r\n\t        else\r\n\t\t        return opt.text.substr(0,len).toLowerCase();\r\n        }\r\n        // Get the exact position of the item we want to highlight.\r\n        function xGetPosition(sText, List, iPos)\r\n        {\r\n            if (sText == null) \r\n                return iPos;\r\n\r\n            if (sText.toLocaleLowerCase) {\r\n\t\t        sText = sText.toLocaleLowerCase();\r\n\r\n\t\t        while (sText.localeCompare(xCurrValue(List,iPos,sText.length)) > 0) {  // try going down\r\n\t\t\t       if (iPos >= List.length-1) {\r\n\t\t\t\t      return List.length;\r\n\t\t\t       }\r\n\t\t\t       iPos++;\r\n\t\t        }\r\n\t\r\n\t\t        moved = false;\r\n\t\t        while (sText.localeCompare(xCurrValue(List,iPos,sText.length)) < 0) {  // try going up\r\n\t\t\t       if (iPos == 0) {\r\n    \t\t\t       return iPos;\r\n\t    \t\t   }\r\n\t\t    \t   moved = true;\r\n\t\t\t       iPos--;\r\n\t\t        }\r\n\r\n\t\t        while (sText.localeCompare(xCurrValue(List,iPos,sText.length)) == 0) {  // try going up\r\n\t\t\t       if (iPos == 0) {\r\n\t\t\t\t       return iPos;\r\n\t\t\t       }\r\n\t\t\t       moved = true;\r\n\t\t\t       iPos--;\r\n\t\t        }\r\n\r\n\t\t        if (moved) \r\n\t\t\t       iPos++;\r\n\t       }\r\n\t       else { // non-locale sensitive version, kept separate for perf (don't want the overhead of wrapping the comparison op)\r\n\t\t        sText = sText.toLowerCase();\r\n\r\n\t\t        while (sText > xCurrValue(List,iPos,sText.length)) {  // try going down\r\n\t\t\t       if (iPos >= List.length-1) {\r\n\t\t\t           return List.length;\r\n\t\t\t       }\r\n\t\t\t       iPos++;\r\n\t\t        }\r\n\t\r\n\t\t        moved = false;\r\n\t\t        while (sText < xCurrValue(List,iPos,sText.length)) {  // try going up\r\n\t\t\t       if (iPos == 0) {\r\n\t\t\t           return iPos;\r\n\t\t\t       }\r\n\t\t\t       moved = true;\r\n\t\t\t       iPos--;\r\n\t\t       }\r\n\r\n               while (sText == xCurrValue(List,iPos,sText.length)) {  // try going up\r\n\t\t\t       if (iPos == 0) {\r\n\t\t\t           return iPos;\r\n\t\t\t        }\r\n\t\t\t        moved = true;\r\n\t\t\t        iPos--;\r\n\t\t        }\r\n\r\n\t\t        if (moved) iPos++;\r\n\t       }\r\n\r\n\t       return iPos;\r\n        }\r\n\r\n        // fill select boxes from global arrays\r\n        function xFillData(arrInput, ddl) {\r\n            var i;\r\n            var sText;\r\n\t        for (i = 0; i < arrInput.length; i++) {\r\n                var opt = new Option();\r\n                sText = AppendSpacesToText(arrInput[i]);\r\n                opt.text = sText;\r\n\t\t        opt.value = arrInput[i];\r\n\t\t        ddl[i] = opt;\r\n\t        }\r\n         }\r\n         function AppendSpacesToText(sText)\r\n         {\r\n            var sTextLen;\r\n            var emptyTextLen = 68;\r\n            sTextLen = sText.length;\r\n            if(sTextLen < emptyTextLen)\r\n            {\r\n                var diff = emptyTextLen - sTextLen;\r\n                diff = diff - 4;\r\n                var i;\r\n                for (i=0; i < diff ; i++)\r\n                {\r\n                    sText = sText + '\\u00A0';\r\n                }\r\n            }\r\n            return sText;\r\n         }\r\n         function xAdd(Text, List) {\r\n\t        while (Text.value.charAt(0)==' ') {\r\n\t\t        Text.value = Text.value.substring(1,Text.value.length);\r\n\t        }\r\n\r\n\t        if (Text.value == '') {\r\n\t\t        List.selectedIndex = -1;\r\n\t\t        List.selectedIndex = 0;\r\n\t\t        return;\r\n\t        }\r\n            if (Text.value.charAt(Text.value.length -1) != '/') {\r\n                alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)6334)) + "');\r\n                return;\r\n            }\r\n\r\n\t        if (Text.value.toLocaleLowerCase)\r\n\t\t        sText = Text.value.toLocaleLowerCase();\r\n\t        else\r\n\t\t        sText = Text.value.toLowerCase();\r\n\r\n            var emptyTextLen;\r\n            var sTextLen = sText.length;\r\n            var i;\r\n            if(List.length == 1)\r\n            {\r\n                if(List.options[0].value == 'EmptyText') \r\n                {\r\n                    emptyTextLen = List.options[0].text.length;\r\n                    List.remove(0);\r\n                    if(sTextLen < emptyTextLen)\r\n                    {\r\n                        sText = AppendSpacesToText(sText);\r\n                    }\r\n                }\r\n            }\r\n            var opt = new Option();\r\n\t        opt.text = sText;\r\n\t        opt.value = sText;\r\n            List.options[List.length] = opt;\r\n            Text.value = '';\r\n\r\n            SPHtmlSelect_Adjust(document.getElementById('LinkPicker_MainList'));\r\n            SPHtmlSelect_Adjust(document.getElementById('LinkPicker_SelectedList'));\r\n\r\n            xRecomputeSelected();\r\n        }\r\n         ");
		output.Write("\r\n\t\t\t\tfunction xEnterKey(netscapeevent) {\r\n\t\t\t\t\tvar objEvent = (netscapeevent) ? netscapeevent : event;\r\n\t\t\t\t\tvar objChar = (objEvent.which) ? objEvent.which : objEvent.keyCode;\r\n\t\t\t\t\tif (objChar == 13) { \r\n\t\t\t\t\t\tobjSubmit = document.getElementById('addLink');\r\n\t\t\t\t\t\tif (objSubmit != null)\r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\tobjSubmit.click();\r\n\t\t\t\t\t\t\treturn false;\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t} \r\n\t\t\t\t}\r\n\t\t\t\tdocument.getElementById('TextToAdd').onkeypress = xEnterKey;\r\n\t\t\t");
		output.WriteLine("</script>");
	}

	private void GenerateGlobalLists()
	{
		checked
		{
			objArrays = new StringBuilder(NonSelectedLinks.Count * 120);
			objArraySelected = new StringBuilder(SelectedLinks.Count * 75);
			objArrays.Append("var arrMain = new Array();\n");
			int num = 0;
			foreach (object key in SelectedLinks.Keys)
			{
				if (key is string text)
				{
					string value = SPHttpUtility.EcmaScriptStringLiteralEncode(text);
					objArraySelected.Append("arrSel[");
					objArraySelected.Append(num++);
					objArraySelected.Append("] = '");
					objArraySelected.Append(value);
					objArraySelected.Append("';\n");
				}
			}
			num = 0;
			foreach (object key2 in NonSelectedLinks.Keys)
			{
				if (key2 is string text2)
				{
					string value2 = SPHttpUtility.EcmaScriptStringLiteralEncode(text2);
					objArrays.Append("arrMain[");
					objArrays.Append(num++);
					objArrays.Append("] = '");
					objArrays.Append(value2);
					objArrays.Append("';\n");
				}
			}
			string text3 = "";
			if (SPRequestParameterUtility.GetValue<string>(Page.Request, "TextToAdd", (SPRequestParameterSource)1) != null)
			{
				text3 = SPRequestParameterUtility.GetValue<string>(Page.Request, "TextToAdd", (SPRequestParameterSource)1);
				ViewState["TextToAdd"] = text3;
			}
		}
	}

	public LinkPicker()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Enabled = false;
		if (!UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)3575));
		}
		base.Load += OnLoad;
	}

	public void Initialize(Scope SearchScope)
	{
		if (SearchScope == null)
		{
			throw new ArgumentNullException("SearchScope");
		}
		ScopeObject = SearchScope;
	}

	private string TrimSingleQuotes(string input)
	{
		return input.Trim('\'');
	}

	public void Save()
	{
		if (SPRequestParameterUtility.GetValue<string>(Page.Request, "__Links_SelectedList", (SPRequestParameterSource)1) == null)
		{
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "__Links_SelectedList", (SPRequestParameterSource)1);
		Hashtable hashtable = new Hashtable();
		if (!string.IsNullOrEmpty(value) && !string.Equals(value, "'EmptyText'", StringComparison.OrdinalIgnoreCase))
		{
			string[] array = value.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				string text2 = text.Trim();
				string text3 = TrimSingleQuotes(text2.ToLowerInvariant());
				if (SelectedLinks.ContainsKey(text3))
				{
					hashtable.Add(text3, SelectedLinks[text3]);
				}
				else if (!hashtable.ContainsKey(text3))
				{
					UrlScopeRule val = ScopeObject.Rules.CreateUrlRule((ScopeRuleFilterBehavior)0, (UrlScopeRuleType)0, text3);
					hashtable.Add(text3, ((ScopeRule)val).ID);
				}
			}
			foreach (string key3 in SelectedLinks.Keys)
			{
				if (!hashtable.ContainsKey(key3))
				{
					ScopeRule val2 = ScopeObject.Rules[(int)SelectedLinks[key3]];
					val2.Delete();
				}
			}
			SelectedLinks = hashtable;
			return;
		}
		foreach (string key4 in SelectedLinks.Keys)
		{
			ScopeRule val3 = ScopeObject.Rules[(int)SelectedLinks[key4]];
			val3.Delete();
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (Visible)
		{
			GetStartingHTML(output);
			GetMiddleHTML(output);
			GetEndingHTML(output);
			GetScriptHTML(output);
		}
	}

	protected void OnLoad(object sender, EventArgs rgea)
	{
		if (Visible)
		{
			GenerateGlobalLists();
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		SetFocus("AddUrl");
	}

	private void SetFocus(string strCtrlID)
	{
		string text = "\nobj=document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(strCtrlID) + "');\nif (obj!=null) obj.focus();";
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "SetMyFocus", text);
	}
}
