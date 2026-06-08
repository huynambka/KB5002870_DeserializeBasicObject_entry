using System;
using System.Collections;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings;

internal class MtgResultTable : SearchResultTable
{
	public SPWeb ContextWeb => SPControl.GetContextWeb(Context);

	public override string Title => WebPartPageResource.GetString("MtgAddToolPartTitle");

	public override int FindWebParts(string qryString, int maxResults, int startAt)
	{
		return 0;
	}

	public override int BrowseWebParts(int maxResults, int startAt)
	{
		ArrayList arrayList = new ArrayList();
		base.FirstResultIndex = startAt;
		base.Browse = true;
		SPListTemplateCollection listTemplates = ContextWeb.ListTemplates;
		for (int i = 0; i < listTemplates.Count; i++)
		{
			SPListTemplate sPListTemplate = listTemplates[i];
			if (MtgUtility.IsListTemplateShownForInsert(sPListTemplate.Type))
			{
				MtgResult mtgResult = new MtgResult(sPListTemplate);
				mtgResult.Attributes["templateid"] = ((int)mtgResult.TemplateType).ToString();
				arrayList.Add(mtgResult);
			}
		}
		EnsureChildControls();
		SetResults((SearchResult[])arrayList.ToArray(typeof(SearchResult)));
		return arrayList.Count;
	}

	protected override SearchResult CreateResult(string str)
	{
		return new MtgResult(str);
	}

	public override System.Web.UI.WebControls.WebParts.WebPart LoadWebPart(SearchResult result)
	{
		try
		{
			Microsoft.SharePoint.WebPartPages.WebPart webPart = null;
			MtgResult mtgResult = (MtgResult)result;
			SPListCollection lists = ContextWeb.Lists;
			string newListForTemplateAndPreferredName = MtgUtility.GetNewListForTemplateAndPreferredName(ContextWeb, mtgResult.IsUnique, mtgResult.TemplateType, mtgResult.Title);
			SPList list = lists[newListForTemplateAndPreferredName];
			return SearchSTS.CreateWebPartFromList(list, ContextWeb);
		}
		catch (Exception)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("MtgLoadWebpartError"));
		}
	}

	protected override void CreateScript()
	{
		if (!SPWebPartManager.IsIE50UpRender(Context) && !SPWebPartManager.IsFF30UpRender(Context))
		{
			return;
		}
		string valueToEncode = "";
		if (base.DisplayedResultCount > 0)
		{
			valueToEncode = Rows[2].ClientID;
		}
		SPPageContentManager.RegisterHiddenField(Page, "MSOGallery_SelectedPart", SPHttpUtility.NoEncode(valueToEncode));
		SPPageContentManager.RegisterHiddenField(Page, "MSOGallery_DropLocation", "");
		if (!SPPageContentManager.IsStartupScriptRegistered(Page, typeof(MtgResultTable), "MtgTlPart_MtgItemsSelectScript"))
		{
			ScriptBuilder scriptBuilder = new ScriptBuilder(includeScriptTags: false);
			scriptBuilder.AddStatement("var zoneChooserID = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ParentToolPane.ZoneChooserID) + "';");
			scriptBuilder.AddStatement("var dropd = document.getElementById(zoneChooserID);");
			scriptBuilder.AddStatement("if (document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value != ''){");
			scriptBuilder.AddStatement("document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value).childNodes[1].className = 'UserCellSelected';");
			scriptBuilder.AddStatement("document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value).childNodes[1].style.cursor= 'hand';");
			foreach (Button button4 in ParentToolPane.ButtonList)
			{
				scriptBuilder.AddStatement("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(button4.ClientID) + "').disabled = false;");
			}
			scriptBuilder.AddStatement("var obj = document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value);");
			scriptBuilder.AddStatement("if (obj.dzc!=null) dropd.disabled = true;");
			scriptBuilder.AddStatement("else dropd.disabled = false;}");
			scriptBuilder.AddStatement("else {dropd.disabled = true;");
			foreach (Button button5 in ParentToolPane.ButtonList)
			{
				scriptBuilder.AddStatement("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(button5.ClientID) + "').disabled = true;");
			}
			scriptBuilder.AddStatement("}");
			SPPageContentManager.RegisterStartupScript(Page, typeof(MtgResultTable), "MtgTlPart_MtgItemsSelectScript", scriptBuilder.ScriptText);
		}
		if (SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(MtgResultTable), "MtgTlPart_MtgItemsResultScript"))
		{
			return;
		}
		ScriptBuilder scriptBuilder2 = new ScriptBuilder(includeScriptTags: false);
		ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder2.AddFunction("MSOGallery_OnRowMouseDown");
		scriptFunction.AddParameter("e");
		scriptFunction.AddParameter("obj");
		scriptFunction.AddStatement("ev = (e)? e: window.event");
		scriptFunction.AddStatement("var dropd = document.all['" + ParentToolPane.ZoneChooserID + "'];");
		scriptFunction.AddStatement("if (document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value != '') {");
		scriptFunction.AddStatement("document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value).childNodes[1].className = 'UserCell';");
		scriptFunction.AddStatement("document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value).childNodes[1].style.cursor = 'hand'; }");
		scriptFunction.AddStatement("else { dropd.disabled = false;");
		foreach (Button button6 in ParentToolPane.ButtonList)
		{
			scriptFunction.AddStatement("document.all['" + button6.UniqueID + "'].disabled = false;");
		}
		scriptFunction.AddStatement("} document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value = obj.id;");
		scriptFunction.AddStatement("obj.children[1].className ='UserCellSelected';");
		scriptFunction.AddStatement("obj.children[1].style.cursor ='hand';");
		scriptFunction.AddStatement("if (obj.dzc!=null) dropd.disabled = true;");
		scriptFunction.AddStatement("else dropd.disabled = false;");
		scriptFunction.AddStatement("if (obj.zoneid != null && MSOLayout_iBar.style.display != 'inline')");
		scriptFunction.AddStatement("for (i=0; i<dropd.options.length; i++) {");
		scriptFunction.AddStatement("if (dropd.options[i].value == obj.zoneid)");
		scriptFunction.AddStatement("dropd.options[i].selected = true; }");
		ScriptBuilder.ScriptFunction scriptFunction2 = scriptBuilder2.AddFunction("MSOGallery_OnResultKeyDown");
		scriptFunction2.AddParameter("ev");
		scriptFunction2.AddParameter("obj");
		scriptFunction.AddStatement("ev = (e)? e: window.event");
		scriptFunction2.AddStatement("var rowObj = obj.parentElement.parentElement;");
		scriptFunction2.AddStatement("if (ev.keyCode == 32) {");
		scriptFunction2.AddStatement("MSOGallery_OnRowMouseDown(ev, rowObj);");
		scriptFunction2.AddStatement("ev.cancelBubble = true; }");
		scriptFunction2.AddStatement("else if (ev.keyCode == 13) {");
		scriptFunction2.AddStatement("MSOGallery_OnRowMouseDown(rowObj);");
		scriptFunction2.AddStatement("document.getElementById('" + ParentToolPane.AddButtonID + "').click()}");
		ScriptBuilder.ScriptFunction scriptFunction3 = scriptBuilder2.AddFunction("MSOGallery_OnDragEnd");
		scriptFunction3.AddParameter("obj");
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			scriptFunction3.AddStatement("if (MSOLayout_iBar.getAttribute('goodDrop') != 'true') {MSOLayout_iBar.style.display = 'none'; return;}");
			scriptFunction3.AddStatement("document.forms[MSOWebPartPageFormName].MSOGallery_DropLocation.value = MSOLayout_cellToDrop;");
		}
		else
		{
			scriptFunction3.AddStatement("if (MSOLayout_iBar.goodDrop != 'true') {MSOLayout_iBar.style.display = 'none'; return;}");
			scriptFunction3.AddStatement("document.forms[MSOWebPartPageFormName].MSOGallery_DropLocation.value = MSOLayout_cellToDrop +','+MSOLayout_rowToDrop;");
		}
		scriptFunction3.AddStatement("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ParentToolPane.AddButtonID) + "').click()");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(MtgResultTable), "MtgTlPart_MtgItemsResultScript", scriptBuilder2.ScriptText);
	}
}
