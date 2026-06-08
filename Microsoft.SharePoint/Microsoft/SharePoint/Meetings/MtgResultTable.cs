using System;
using System.Collections;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E97 RID: 11927
	internal class MtgResultTable : SearchResultTable
	{
		// Token: 0x17009597 RID: 38295
		// (get) Token: 0x0601CDA8 RID: 118184 RVA: 0x009DAA1A File Offset: 0x009D8C1A
		public SPWeb ContextWeb
		{
			get
			{
				return SPControl.GetContextWeb(this.Context);
			}
		}

		// Token: 0x17009598 RID: 38296
		// (get) Token: 0x0601CDA9 RID: 118185 RVA: 0x009DAA27 File Offset: 0x009D8C27
		public override string Title
		{
			get
			{
				return WebPartPageResource.GetString("MtgAddToolPartTitle");
			}
		}

		// Token: 0x0601CDAA RID: 118186 RVA: 0x009DAA33 File Offset: 0x009D8C33
		public override int FindWebParts(string qryString, int maxResults, int startAt)
		{
			return 0;
		}

		// Token: 0x0601CDAB RID: 118187 RVA: 0x009DAA38 File Offset: 0x009D8C38
		public override int BrowseWebParts(int maxResults, int startAt)
		{
			ArrayList arrayList = new ArrayList();
			base.FirstResultIndex = startAt;
			base.Browse = true;
			SPListTemplateCollection listTemplates = this.ContextWeb.ListTemplates;
			for (int i = 0; i < listTemplates.Count; i++)
			{
				SPListTemplate splistTemplate = listTemplates[i];
				if (MtgUtility.IsListTemplateShownForInsert(splistTemplate.Type))
				{
					MtgResult mtgResult = new MtgResult(splistTemplate);
					mtgResult.Attributes["templateid"] = ((int)mtgResult.TemplateType).ToString();
					arrayList.Add(mtgResult);
				}
			}
			this.EnsureChildControls();
			base.SetResults((SearchResult[])arrayList.ToArray(typeof(SearchResult)));
			return arrayList.Count;
		}

		// Token: 0x0601CDAC RID: 118188 RVA: 0x009DAAE4 File Offset: 0x009D8CE4
		protected override SearchResult CreateResult(string str)
		{
			return new MtgResult(str);
		}

		// Token: 0x0601CDAD RID: 118189 RVA: 0x009DAAEC File Offset: 0x009D8CEC
		public override global::System.Web.UI.WebControls.WebParts.WebPart LoadWebPart(SearchResult result)
		{
			global::System.Web.UI.WebControls.WebParts.WebPart webPart2;
			try
			{
				MtgResult mtgResult = (MtgResult)result;
				SPListCollection lists = this.ContextWeb.Lists;
				string newListForTemplateAndPreferredName = MtgUtility.GetNewListForTemplateAndPreferredName(this.ContextWeb, mtgResult.IsUnique, mtgResult.TemplateType, mtgResult.Title);
				SPList splist = lists[newListForTemplateAndPreferredName];
				Microsoft.SharePoint.WebPartPages.WebPart webPart = SearchSTS.CreateWebPartFromList(splist, this.ContextWeb);
				webPart2 = webPart;
			}
			catch (Exception)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("MtgLoadWebpartError"));
			}
			return webPart2;
		}

		// Token: 0x0601CDAE RID: 118190 RVA: 0x009DAB6C File Offset: 0x009D8D6C
		protected override void CreateScript()
		{
			if (!SPWebPartManager.IsIE50UpRender(this.Context) && !SPWebPartManager.IsFF30UpRender(this.Context))
			{
				return;
			}
			string text = "";
			if (base.DisplayedResultCount > 0)
			{
				text = this.Rows[2].ClientID;
			}
			SPPageContentManager.RegisterHiddenField(this.Page, "MSOGallery_SelectedPart", SPHttpUtility.NoEncode(text));
			SPPageContentManager.RegisterHiddenField(this.Page, "MSOGallery_DropLocation", "");
			if (!SPPageContentManager.IsStartupScriptRegistered(this.Page, typeof(MtgResultTable), "MtgTlPart_MtgItemsSelectScript"))
			{
				ScriptBuilder scriptBuilder = new ScriptBuilder(false);
				scriptBuilder.AddStatement("var zoneChooserID = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ParentToolPane.ZoneChooserID) + "';");
				scriptBuilder.AddStatement("var dropd = document.getElementById(zoneChooserID);");
				scriptBuilder.AddStatement("if (document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value != ''){");
				scriptBuilder.AddStatement("document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value).childNodes[1].className = 'UserCellSelected';");
				scriptBuilder.AddStatement("document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value).childNodes[1].style.cursor= 'hand';");
				foreach (object obj in this.ParentToolPane.ButtonList)
				{
					Button button = (Button)obj;
					scriptBuilder.AddStatement("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(button.ClientID) + "').disabled = false;");
				}
				scriptBuilder.AddStatement("var obj = document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value);");
				scriptBuilder.AddStatement("if (obj.dzc!=null) dropd.disabled = true;");
				scriptBuilder.AddStatement("else dropd.disabled = false;}");
				scriptBuilder.AddStatement("else {dropd.disabled = true;");
				foreach (object obj2 in this.ParentToolPane.ButtonList)
				{
					Button button2 = (Button)obj2;
					scriptBuilder.AddStatement("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(button2.ClientID) + "').disabled = true;");
				}
				scriptBuilder.AddStatement("}");
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(MtgResultTable), "MtgTlPart_MtgItemsSelectScript", scriptBuilder.ScriptText);
			}
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(MtgResultTable), "MtgTlPart_MtgItemsResultScript"))
			{
				ScriptBuilder scriptBuilder2 = new ScriptBuilder(false);
				ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder2.AddFunction("MSOGallery_OnRowMouseDown");
				scriptFunction.AddParameter("e");
				scriptFunction.AddParameter("obj");
				scriptFunction.AddStatement("ev = (e)? e: window.event");
				scriptFunction.AddStatement("var dropd = document.all['" + this.ParentToolPane.ZoneChooserID + "'];");
				scriptFunction.AddStatement("if (document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value != '') {");
				scriptFunction.AddStatement("document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value).childNodes[1].className = 'UserCell';");
				scriptFunction.AddStatement("document.getElementById(document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value).childNodes[1].style.cursor = 'hand'; }");
				scriptFunction.AddStatement("else { dropd.disabled = false;");
				foreach (object obj3 in this.ParentToolPane.ButtonList)
				{
					Button button3 = (Button)obj3;
					scriptFunction.AddStatement("document.all['" + button3.UniqueID + "'].disabled = false;");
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
				scriptFunction2.AddStatement("document.getElementById('" + this.ParentToolPane.AddButtonID + "').click()}");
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
				scriptFunction3.AddStatement("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ParentToolPane.AddButtonID) + "').click()");
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(MtgResultTable), "MtgTlPart_MtgItemsResultScript", scriptBuilder2.ScriptText);
			}
		}
	}
}
