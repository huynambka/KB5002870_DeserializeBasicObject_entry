using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

public class CreateListPickerPage : RteDialogPageBase
{
	private class ListTemplateInfo
	{
		public bool Custom;

		public SPListTemplate ListTemplate;
	}

	protected TextBox ListNameText;

	protected Literal CreateListPanel;

	protected Label CreateListPickerErrorMessage;

	protected Button btnOk;

	protected HiddenField SelectedListTemplate;

	protected HiddenField SelectedListTemplateCustom;

	private string listTemplateTypeParamName = "lt";

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired | 0x800);

	protected override void OnLoad(EventArgs e)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between I4 and Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between I4 and Unknown
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected I4, but got Unknown
		base.OnLoad(e);
		List<ListTemplateInfo> list = new List<ListTemplateInfo>();
		SPListTemplateCollection listTemplates = ((UnsecuredLayoutsPageBase)this).Web.ListTemplates;
		SPListTemplateCollection customListTemplates = ((UnsecuredLayoutsPageBase)this).Web.Site.GetCustomListTemplates(((UnsecuredLayoutsPageBase)this).Web);
		foreach (SPListTemplate item in (SPBaseCollection)listTemplates)
		{
			SPListTemplate val = item;
			if (!IsTemplateExcluded(val) && 4 != (int)val.BaseType)
			{
				list.Add(new ListTemplateInfo
				{
					Custom = false,
					ListTemplate = val
				});
			}
		}
		foreach (SPListTemplate item2 in (SPBaseCollection)customListTemplates)
		{
			SPListTemplate val2 = item2;
			if (!IsTemplateExcluded(val2) && 4 != (int)val2.BaseType)
			{
				list.Add(new ListTemplateInfo
				{
					Custom = true,
					ListTemplate = val2
				});
			}
		}
		int listTemplate = SPRequestParameterUtility.TryGetValue<int?>(((Page)(object)this).Request, listTemplateTypeParamName) ?? (-1);
		ListTemplateInfo listTemplateInfo = null;
		if (listTemplate > 0)
		{
			listTemplateInfo = list.Find((ListTemplateInfo lt) => (int)lt.ListTemplate.Type == listTemplate);
		}
		if (listTemplateInfo != null)
		{
			SelectedListTemplate.Value = listTemplateInfo.ListTemplate.Name;
			SelectedListTemplateCustom.Value = listTemplateInfo.Custom.ToString();
			return;
		}
		List<ListTemplateInfo> list2 = new List<ListTemplateInfo>();
		List<ListTemplateInfo> list3 = new List<ListTemplateInfo>();
		List<ListTemplateInfo> list4 = new List<ListTemplateInfo>();
		List<ListTemplateInfo> list5 = new List<ListTemplateInfo>();
		foreach (ListTemplateInfo item3 in list)
		{
			SPListCategoryType categoryType = item3.ListTemplate.CategoryType;
			switch (categoryType - 1)
			{
			case 0:
				list2.Add(item3);
				break;
			case 1:
				list3.Add(item3);
				break;
			case 2:
				list4.Add(item3);
				break;
			case 3:
				list5.Add(item3);
				break;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<div class=\"s4-ql\"><div class=\"menu vertical menu-vertical\">");
		if (list2.Count > 0)
		{
			CreateListForCategory(((UnsecuredLayoutsPageBase)this).GetResourceString("createlsts_L_categoryLibraries_Text", new object[0]), list2, stringBuilder);
		}
		if (list3.Count > 0)
		{
			CreateListForCategory(((UnsecuredLayoutsPageBase)this).GetResourceString("createlsts_L_categoryCommunications_Text", new object[0]), list3, stringBuilder);
		}
		if (list4.Count > 0)
		{
			CreateListForCategory(((UnsecuredLayoutsPageBase)this).GetResourceString("createlsts_L_categoryTracking_Text", new object[0]), list4, stringBuilder);
		}
		if (list5.Count > 0)
		{
			CreateListForCategory(((UnsecuredLayoutsPageBase)this).GetResourceString("createlsts_L_categoryCustomLists_Text", new object[0]), list5, stringBuilder);
		}
		stringBuilder.Append("</div></div>");
		CreateListPanel.Text = SPHttpUtility.NoEncode(stringBuilder.ToString());
	}

	private void CreateListForCategory(string categoryName, List<ListTemplateInfo> categoryItems, StringBuilder listSelector)
	{
		if (string.IsNullOrEmpty(categoryName) || categoryItems == null || categoryItems.Count <= 0)
		{
			return;
		}
		listSelector.Append("<div style=\"width: 170px; padding-right: 10px; float:left\">");
		listSelector.Append("<ul class=\"root static\"><li class=\"static\"><ul class=\"static\">");
		listSelector.Append("<a class=\"static menu-item\" style=\"padding: 11px 11px 11px 14px; cursor: default;\" href=\"javascript:\" onclick=\"return false;\">");
		listSelector.Append(SPHttpUtility.HtmlEncode(categoryName));
		listSelector.Append("</a>");
		listSelector.Append("<ul class=\"static\">");
		foreach (ListTemplateInfo categoryItem in categoryItems)
		{
			SPListTemplate listTemplate = categoryItem.ListTemplate;
			string text = categoryItem.Custom.ToString();
			listSelector.Append("<li class=\"static\" onclick=\"CreateListSelectTemplate(this, '");
			listSelector.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(listTemplate.Name));
			listSelector.Append("','");
			listSelector.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
			listSelector.Append("');return false;\">");
			listSelector.Append("<a style=\"width: 100%; padding-left: 14px;\" class=\"static menu-item\" href=\"javascript:\" onclick=\"CreateListSelectTemplate(this.parentNode, '");
			listSelector.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(listTemplate.Name));
			listSelector.Append("','");
			listSelector.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
			listSelector.Append("');return false;\">");
			listSelector.Append("<span class=\"additional-background\">");
			listSelector.Append("<span class=\"menu-item-text\">");
			listSelector.Append(SPHttpUtility.HtmlEncode(listTemplate.Name));
			listSelector.Append("</span></span></a></li>");
		}
		listSelector.Append("</ul></li></ul></div>");
	}

	protected void btnOk_Click(object sender, EventArgs e)
	{
		//IL_01a7: Expected O, but got Unknown
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		SPListTemplate val = null;
		string value = SelectedListTemplate.Value;
		bool flag = 0 == string.Compare(SelectedListTemplateCustom.Value, bool.TrueString, StringComparison.OrdinalIgnoreCase);
		if (string.IsNullOrEmpty(value))
		{
			CreateListPickerErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateListMustSelectListType", new object[0]));
			return;
		}
		val = ((!flag) ? ((UnsecuredLayoutsPageBase)this).Web.ListTemplates[value] : ((UnsecuredLayoutsPageBase)this).Site.GetCustomListTemplates(((UnsecuredLayoutsPageBase)this).Web)[value]);
		if (val == null)
		{
			CreateListPickerErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateListMustSelectListType", new object[0]));
			return;
		}
		if (string.IsNullOrEmpty(ListNameText.Text.Trim()))
		{
			CreateListPickerErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateListMustEnterListName", new object[0]));
			return;
		}
		string text = ListNameText.Text.Trim();
		try
		{
			Guid guid = ((UnsecuredLayoutsPageBase)this).Web.Lists.Add(text, string.Empty, val);
			SPList val2 = ((UnsecuredLayoutsPageBase)this).Web.Lists[guid];
			string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(WebPartAdder.GetWebPartGalleryItemIdForList(val2));
			string text3 = ((!base.UseDivDialog) ? ("\r\n                                window.returnValue = '" + text2 + "';\r\n                                window.close();") : ("\r\n                                var dlg = window.top.g_childDialog;\r\n                                if (dlg)\r\n                                {\r\n                                    dlg.set_returnValue('" + text2 + "');\r\n                                    dlg.close(1);\r\n                                }"));
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ReturnValuesToCaller", text3);
		}
		catch (ArgumentException)
		{
			CreateListPickerErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateListErrorCreatingList", new object[0]));
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			string text4 = (string.IsNullOrEmpty(((Exception)(object)ex3).Message) ? SPResource.GetString("CreateListErrorCreatingList", new object[0]) : ((Exception)(object)ex3).Message);
			CreateListPickerErrorMessage.Text = SPHttpUtility.HtmlEncode(text4);
		}
	}

	private static bool IsTemplateExcluded(SPListTemplate t)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		if (t.Name != null && !t.Hidden && !t.Unique)
		{
			if (t.FeatureId == SPExternalList.s_guidTemplateFeatureId)
			{
				return (int)t.Type == 600;
			}
			return false;
		}
		return true;
	}
}
