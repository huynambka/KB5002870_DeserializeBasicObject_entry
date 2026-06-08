using System;
using System.Collections;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ApplicationPages;

public class WrkSetngPage : WrkAssocPage
{
	protected const int cchHyperlinkMax = 120;

	protected string ReturnUrl;

	protected string ReturnUrlDisplayText;

	protected SPWorkflowAssociation[] m_rgwa;

	protected string StrAddWrkflUrlBase;

	protected Literal litPageDesc;

	protected Literal litSectionDesc;

	protected HtmlGenericControl divAdd;

	protected HyperLink hlAdd;

	protected HyperLink hlRemove;

	protected LinkButton lbUpdate;

	protected override void OnLoad(EventArgs ea)
	{
		base.OnLoad(ea);
		SPWorkflowAssociationCollection workflowAssociations;
		if (m_ct != null)
		{
			ReturnUrl = "ManageContentType.aspx" + m_strQueryParams;
			ReturnUrlDisplayText = m_ct.Name;
			workflowAssociations = m_ct.WorkflowAssociations;
		}
		else if (List != null)
		{
			ReturnUrl = List.DefaultViewUrl;
			ReturnUrlDisplayText = List.Title;
			workflowAssociations = List.WorkflowAssociations;
		}
		else
		{
			ReturnUrl = ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl;
			ReturnUrlDisplayText = ((UnsecuredLayoutsPageBase)this).Web.Title;
			workflowAssociations = ((UnsecuredLayoutsPageBase)this).Web.WorkflowAssociations;
		}
		StrAddWrkflUrlBase = "AddWrkfl.aspx" + m_strQueryParams;
		hlRemove.NavigateUrl = "RemWrkfl.aspx" + m_strQueryParams;
		workflowAssociations.UpdateAssociationsToLatestVersion();
		m_rgwa = (SPWorkflowAssociation[])(object)new SPWorkflowAssociation[((SPBaseCollection)workflowAssociations).Count];
		if (((SPBaseCollection)workflowAssociations).Count > 0)
		{
			((ICollection)workflowAssociations).CopyTo((Array)m_rgwa, 0);
			Array.Sort(m_rgwa, (IComparer)workflowAssociations[0]);
		}
		hlAdd.NavigateUrl = StrAddWrkflUrlBase;
		litPageDesc.Text = SPHttpUtility.HtmlEncode(StrPageDesc());
		litSectionDesc.Text = SPHttpUtility.HtmlEncode(StrSectionDesc());
		HtmlGenericControl htmlGenericControl = divAdd;
		bool visible = (hlAdd.Visible = AllowAddWorkflowLink());
		htmlGenericControl.Visible = visible;
		hlAdd.Text = SPHttpUtility.HtmlEncode(GetLocString("WrkSetng_Add"));
		hlRemove.Text = SPHttpUtility.HtmlEncode(GetLocString("WrkSetng_Remove"));
		lbUpdate.Text = SPHttpUtility.HtmlEncode(GetLocString("WrkSetng_Update"));
	}

	protected void OnClick_Update(object sender, EventArgs e)
	{
		m_ct.UpdateWorkflowAssociationsOnChildren();
	}

	protected bool AllowAddWorkflowLink()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected I4, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected I4, but got Unknown
		StringBuilder stringBuilder = new StringBuilder("General;#");
		if (m_ct != null)
		{
			stringBuilder.Append("ContentType;#");
			stringBuilder.Append(string.Concat("ContentType;", m_ct.Id, ";#"));
		}
		else if (List != null)
		{
			stringBuilder.Append("List;#");
			stringBuilder.Append(string.Concat("List;", List.TemplateFeatureId, ";#"));
			stringBuilder.Append("List;" + (int)List.BaseTemplate + ";#");
			stringBuilder.Append(string.Concat("List;", List.TemplateFeatureId, ";", (int)List.BaseTemplate, ";#"));
		}
		else
		{
			stringBuilder.Append("Site;#");
			stringBuilder.Append("Site;" + ((UnsecuredLayoutsPageBase)this).Web.WebTemplate + ";#");
		}
		return ((SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.Site.WorkflowManager.GetWorkflowTemplatesByCategory(((UnsecuredLayoutsPageBase)this).Web, stringBuilder.ToString())).Count > 0;
	}

	private string StrPageDesc()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected I4, but got Unknown
		string text;
		if (m_ct != null)
		{
			text = GetLocString("WrkSetng_PageDescS1ContentType");
		}
		else if (List != null)
		{
			SPBaseType baseType = List.BaseType;
			text = (baseType - 1) switch
			{
				0 => GetLocString("WrkSetng_PageDescS1DocLib"), 
				2 => GetLocString("WrkSetng_PageDescS1DiscBoard"), 
				3 => GetLocString("WrkSetng_PageDescS1Survey"), 
				_ => GetLocString("WrkSetng_PageDescS1List"), 
			};
		}
		else
		{
			text = GetLocString("WrkSetng_PageDescS1Web");
		}
		return text + " " + GetLocString("WrkSetng_PageDescS2");
	}

	private string StrSectionDesc()
	{
		if (m_rgwa.Length > 0)
		{
			return null;
		}
		if (m_ct != null)
		{
			return GetLocString("WrkSetng_SectionDescContentTypeNone");
		}
		if (List != null)
		{
			return GetLocString("WrkSetng_SectionDescListNone");
		}
		return GetLocString("WrkSetng_SectionDescWebNone");
	}

	protected void AddLink(object sender, AddLinkEventArgs e)
	{
		if (!m_bContentTypeTemplate)
		{
			HyperLink link = e.Link;
			if (link != null && List != null)
			{
				link.NavigateUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(link.NavigateUrl, "List", List.ID.ToString("B").ToUpper());
			}
		}
	}

	protected string WorkflowDisplayName(SPWorkflowAssociation wa)
	{
		return ((UnsecuredLayoutsPageBase)this).GetResourceString("WorkflowAssociationDisplayFormat", new object[1] { wa.Name });
	}

	protected string WriteHyperlink(SPWorkflowAssociation wa)
	{
		string text = "";
		string text2 = WorkflowDisplayName(wa);
		if (text2.Length > 120)
		{
			text2 = text2.Substring(0, 117) + "...";
		}
		text += "<a href=";
		if (wa.IsDeclarative && wa.MetaData["RulesOnly"] != null && (bool)wa.MetaData["RulesOnly"])
		{
			text += "'javascript:alert(\"";
			text += (string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", "WrkSetng_DeclarativeFlowNeverEditable");
			text += "\")'";
		}
		else if (wa.IsDeclarative && (wa.MetaData["Visibility"] == null || (wa.MetaData["Visibility"].ToString() != "Public" && wa.MetaData["Visibility"].ToString() != "RootPublic")))
		{
			text += "'javascript:alert(\"";
			text += (string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", "WrkSetng_DeclarativeFlowNotEditable");
			text += "\")'";
		}
		else
		{
			text += StrAddWrkflUrlBase;
			text = ((!string.IsNullOrEmpty(m_strQueryParams)) ? (text + "&") : (text + "?"));
			text = text + "TemplateID=" + SPHttpUtility.UrlKeyValueEncode(wa.Id.ToString("B").ToUpper());
		}
		text += ">";
		text += SPHttpUtility.HtmlEncode(text2);
		return text + "</a>";
	}
}
