using System;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class AutomaticSiteDocumentsSelector : SiteDocumentSelector
{
	internal AutomaticSiteDocumentsSelector(SiteDocumentsAddControl adder, Control siteDocInfo, Control frame, SiteDocuments siteDocsContainer, IPersonalPage objPage)
		: base(adder, siteDocInfo, frame, siteDocsContainer, objPage)
	{
	}

	protected override void GenerateClientScriptToRenderTab(string toolbarID)
	{
		StringBuilder stringBuilder = new StringBuilder(2048);
		stringBuilder.Append("var " + base.ClientTabListName + " = new SiteDocumentTabList();");
		if (m_siteDocsContainer.ShowMemberships && m_objPersonalPage.PersonalWeb != null)
		{
			stringBuilder.Append(base.ClientTabListName + ".add('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(TabType.NonEditable.ToString()));
			stringBuilder.Append("','");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)1735)));
			stringBuilder.Append("','");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(GetNavigateUrl(new Uri(m_objPersonalPage.PersonalSiteUrl))));
			stringBuilder.Append("','");
			stringBuilder.Append(string.Empty);
			stringBuilder.AppendLine("');");
		}
		foreach (SerializableTab item in m_lstHarvested)
		{
			stringBuilder.Append(base.ClientTabListName + ".add('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(TabType.NonEditable.ToString()));
			stringBuilder.Append("','");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(item.Pair.Text));
			stringBuilder.Append("','");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(GetNavigateUrl(item.Pair.uri)));
			stringBuilder.Append("',null);");
		}
		stringBuilder.AppendLine(base.ClientTabListName + ".setTabListVarName(\"" + base.ClientTabListName + "\");");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SiteDocumentSelector), "TabDisplayScript_" + ClientID, stringBuilder.ToString());
		string text = base.ClientTabListName + ".display('" + base.SelectItemScriptName + "', '" + toolbarID + "', false, null);";
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "DisplayTablist_" + ClientID, text);
	}
}
