using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ApplicationPages;

public class AddWrkflPage : WrkAssocPage
{
	protected string StringGuidAssoc;

	protected SPWorkflowTemplateCollection WorkflowTemplates;

	protected SPWorkflowAssociation Template;

	protected string StrTaskListDefault;

	protected string StrHistoryListDefault;

	protected bool m_bFixedTaskListNew;

	protected bool m_bFixedHistoryListNew;

	protected bool BaseAllowsManual;

	protected int ManualPermManageListRequired;

	protected string StrCancelOnClick;

	protected string StrManageListDesc;

	protected bool m_bContentTypePushDown;

	protected string ReturnUrl;

	protected string ReturnUrlDisplayText;

	protected Literal litPageDesc;

	protected Literal litWorkflowDesc;

	protected Literal litNameDesc;

	protected Literal litNameBoxLabel;

	protected Literal litTaskListDesc;

	protected Literal litTaskListLabel;

	protected Literal litTaskListDescriptionLabel;

	protected Literal litHistoryListDesc;

	protected Literal litHistoryListLabel;

	protected Literal litHistoryListDescriptionLabel;

	protected Literal litPushDownDesc;

	protected Literal litPushDownQuestion;

	protected ButtonSection btnsNextCancel;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected I4, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected I4, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Invalid comparison between Unknown and I8
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Invalid comparison between Unknown and I8
		string strName = "AddWrkfl_PermManageList";
		base.OnLoad(e);
		SPWorkflowManager workflowManager = SPControl.GetContextSite(((Control)(object)this).Context).WorkflowManager;
		List<string> list = new List<string>();
		list.Add("General");
		if (m_ct != null)
		{
			list.Add("ContentType");
			list.Add("ContentType;" + m_ct.Id);
			SPContentTypeId id = m_ct.Id;
			SPContentTypeId parent = ((SPContentTypeId)(ref id)).Parent;
			while (((SPContentTypeId)(ref parent)).Length > 0)
			{
				SPContentType val = ((UnsecuredLayoutsPageBase)this).Web.AvailableContentTypes[parent];
				if (val != null)
				{
					list.Add("ContentType;" + parent);
				}
				parent = ((SPContentTypeId)(ref parent)).Parent;
			}
			ReturnUrl = "ManageContentType.aspx" + m_strQueryParams;
			ReturnUrlDisplayText = SPHttpUtility.HtmlEncode(m_ct.Name);
		}
		else if (List != null)
		{
			list.Add("List");
			list.Add("List;" + List.TemplateFeatureId);
			list.Add("List;" + (int)List.BaseTemplate);
			list.Add(string.Concat("List;", List.TemplateFeatureId, ";", (int)List.BaseTemplate));
			ReturnUrl = List.DefaultViewUrl;
			ReturnUrlDisplayText = SPHttpUtility.HtmlEncode(List.Title);
		}
		else
		{
			list.Add("Site");
			list.Add("Site;" + ((UnsecuredLayoutsPageBase)this).Web.WebTemplate);
			strName = "AddWrkfl_PermManageSite";
			ReturnUrl = ((UnsecuredLayoutsPageBase)this).Web.DefaultUrl;
			ReturnUrlDisplayText = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).Web.Title);
		}
		string text = string.Join(";#", list.ToArray());
		foreach (string item in list)
		{
			object obj = text;
			text = string.Concat(obj, ";#", item, ";Language:", ((UnsecuredLayoutsPageBase)this).Web.Language);
		}
		WorkflowTemplates = workflowManager.GetWorkflowTemplatesByCategory(((UnsecuredLayoutsPageBase)this).Web, text.ToString());
		StringGuidAssoc = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "TemplateID");
		if (string.IsNullOrEmpty(StringGuidAssoc) && (WorkflowTemplates == null || ((SPBaseCollection)WorkflowTemplates).Count <= 0))
		{
			throw new SPException(GetLocString("AddWrkfl_NoTemplatesError"));
		}
		litPageDesc.Text = SPHttpUtility.HtmlEncode(StrPageDesc());
		litWorkflowDesc.Text = SPHttpUtility.HtmlEncode(StrWorkflowDesc());
		litNameDesc.Text = SPHttpUtility.NoEncode(StrNameDesc());
		litNameBoxLabel.Text = SPHttpUtility.HtmlEncode(GetLocString("AddWrkfl_NameBoxLabel"));
		StrManageListDesc = SPHttpUtility.HtmlEncode(GetLocString(strName));
		if (m_bContentTypeTemplate)
		{
			litTaskListDesc.Text = SPHttpUtility.HtmlEncode(GetLocString("AddWrkfl_TaskListDescCTT"));
			litTaskListLabel.Text = SPHttpUtility.HtmlEncode(GetLocString("AddWrkfl_TaskListLabelCTT"));
			litTaskListDescriptionLabel.Text = "";
			litHistoryListDesc.Text = SPHttpUtility.HtmlEncode(GetLocString("AddWrkfl_HistoryListDescCTT"));
			litHistoryListLabel.Text = SPHttpUtility.HtmlEncode(GetLocString("AddWrkfl_HistoryListLabelCTT"));
			litHistoryListDescriptionLabel.Text = "";
			if (StringGuidAssoc == null)
			{
				litPushDownDesc.Text = SPHttpUtility.HtmlEncode(GetLocString("AddWrkfl_UpdateListsDesc"));
				litPushDownQuestion.Text = SPHttpUtility.HtmlEncode(GetLocString("AddWrkfl_AddToAllContentTypes"));
			}
			else
			{
				litPushDownDesc.Text = SPHttpUtility.HtmlEncode(GetLocString("ctypedit_pushdown_description"));
				litPushDownQuestion.Text = SPHttpUtility.HtmlEncode(GetLocString("AddWrkfl_ChangeInAllContentTypes"));
			}
		}
		else
		{
			litTaskListDesc.Text = SPHttpUtility.HtmlEncode(GetLocString("AddWrkfl_TaskListDesc"));
			litTaskListLabel.Text = SPHttpUtility.HtmlEncode(GetLocString("AddWrkfl_TaskListLabel"));
			litTaskListDescriptionLabel.Text = SPHttpUtility.HtmlEncode(GetLocString("AddWrkfl_DescriptionLabel"));
			litHistoryListDesc.Text = SPHttpUtility.HtmlEncode(GetLocString("AddWrkfl_HistoryListDesc"));
			litHistoryListLabel.Text = SPHttpUtility.HtmlEncode(GetLocString("AddWrkfl_HistoryListLabel"));
			litHistoryListDescriptionLabel.Text = SPHttpUtility.HtmlEncode(GetLocString("AddWrkfl_DescriptionLabel"));
		}
		string text2 = SPResource.GetString("DefaultWorkflowTaskListName", new object[0]);
		string text3 = SPResource.GetString("DefaultWorkflowHistoryListName", new object[0]);
		if (!m_bContentTypeTemplate)
		{
			SPList listByName = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetListByName(text2, false);
			m_bFixedTaskListNew = listByName == null;
			listByName = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetListByName(text3, false);
			m_bFixedHistoryListNew = listByName == null;
		}
		if (StringGuidAssoc == null)
		{
			if (m_bContentTypeTemplate)
			{
				StrTaskListDefault = text2;
				StrHistoryListDefault = text3;
				m_bContentTypePushDown = false;
			}
			else
			{
				SPList listByName2 = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetListByName(text2, false);
				if (listByName2 != null)
				{
					StrTaskListDefault = listByName2.ID.ToString();
				}
				listByName2 = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetListByName(text3, false);
				if (listByName2 != null)
				{
					StrHistoryListDefault = listByName2.ID.ToString();
				}
			}
		}
		else
		{
			if (m_ct != null)
			{
				Template = m_ct.WorkflowAssociations[new Guid(StringGuidAssoc)];
			}
			else if (List != null)
			{
				Template = List.WorkflowAssociations[new Guid(StringGuidAssoc)];
			}
			else
			{
				Template = ((UnsecuredLayoutsPageBase)this).Web.WorkflowAssociations[new Guid(StringGuidAssoc)];
			}
			if (WorkflowTemplates[Template.BaseId] == null)
			{
				WorkflowTemplates.Add(Template.BaseTemplate);
			}
			if (m_bContentTypeTemplate)
			{
				StrTaskListDefault = Template.TaskListTitle;
				StrHistoryListDefault = Template.HistoryListTitle;
				m_bContentTypePushDown = Template.ContentTypePushDown;
			}
			else
			{
				SPList listById = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetListById(Template.TaskListId, false);
				if (listById != null)
				{
					StrTaskListDefault = Template.TaskListId.ToString();
				}
				listById = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetListById(Template.HistoryListId, false);
				if (listById != null)
				{
					StrHistoryListDefault = Template.HistoryListId.ToString();
				}
			}
			BaseAllowsManual = Template.BaseTemplate.AllowManual;
			SPBasePermissions val2 = (SPBasePermissions)2048;
			if (List == null)
			{
				val2 = (SPBasePermissions)1073741824;
			}
			ManualPermManageListRequired = (((long)(Template.BaseTemplate.PermissionsManual & val2) != 0) ? (-1) : (((long)(Template.PermissionsManual & val2) != 0) ? 1 : 0));
		}
		btnsNextCancel.ShowStandardCancelButton = false;
		StrCancelOnClick = "window.location=\"WrkSetng.aspx" + m_strQueryParams + "\"";
	}

	private string StrPageDesc()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected I4, but got Unknown
		if (StringGuidAssoc == null)
		{
			if (m_ct != null)
			{
				return GetLocString("AddWrkfl_PageDescAddContentType");
			}
			if (List != null)
			{
				SPBaseType baseType = List.BaseType;
				return (baseType - 1) switch
				{
					0 => GetLocString("AddWrkfl_PageDescAddDocLib"), 
					2 => GetLocString("AddWrkfl_PageDescAddDiscBoard"), 
					3 => GetLocString("AddWrkfl_PageDescAddSurvey"), 
					_ => GetLocString("AddWrkfl_PageDescAddList"), 
				};
			}
			return GetLocString("AddWrkfl_PageDescAddSite");
		}
		return GetLocString("AddWrkfl_PageDescChange");
	}

	private string StrWorkflowDesc()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected I4, but got Unknown
		string text;
		if (m_ct != null)
		{
			text = GetLocString("AddWrkfl_WorkflowDescS1ContentType");
		}
		else if (List != null)
		{
			SPBaseType baseType = List.BaseType;
			text = (baseType - 1) switch
			{
				0 => GetLocString("AddWrkfl_WorkflowDescS1DocLib"), 
				2 => GetLocString("AddWrkfl_WorkflowDescS1DiscBoard"), 
				3 => GetLocString("AddWrkfl_WorkflowDescS1Survey"), 
				_ => GetLocString("AddWrkfl_WorkflowDescS1List"), 
			};
		}
		else
		{
			text = GetLocString("AddWrkfl_WorkflowDescS1Site");
		}
		return text + " " + GetLocString("AddWrkfl_WorkflowDescS2");
	}

	private string StrNameDesc()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected I4, but got Unknown
		string text = GetLocString("AddWrkfl_NameDescS1") + " ";
		if (m_ct != null)
		{
			text += GetLocString("AddWrkfl_NameDescS2ContentType");
		}
		else if (List != null)
		{
			SPBaseType baseType = List.BaseType;
			text = (baseType - 1) switch
			{
				0 => text + GetLocString("AddWrkfl_NameDescS2DocLib"), 
				2 => text + GetLocString("AddWrkfl_NameDescS2DiscBoard"), 
				3 => text + GetLocString("AddWrkfl_NameDescS2Survey"), 
				_ => text + GetLocString("AddWrkfl_NameDescS2List"), 
			};
		}
		else
		{
			text += GetLocString("AddWrkfl_NameDescS2Site");
		}
		return SPHttpUtility.HtmlEncode(text);
	}
}
