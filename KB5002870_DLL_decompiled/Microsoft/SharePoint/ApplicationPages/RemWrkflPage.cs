using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ApplicationPages;

public class RemWrkflPage : WrkAssocPage
{
	protected SPWorkflowAssociation[] m_rgwa;

	protected string ReturnUrl;

	protected string ReturnUrlDisplayText;

	protected Literal litWorkflowsDesc;

	protected Label lblPageDescription;

	public override string PageToRedirectOnCancel => "WrkSetng.aspx" + m_strQueryParams;

	protected override void OnLoad(EventArgs ea)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		string text = "RemWrkfl_PageDescription";
		base.OnLoad(ea);
		SPWorkflowAssociationCollection workflowAssociations;
		if (m_ct != null)
		{
			ReturnUrl = "ManageContentType.aspx" + m_strQueryParams;
			ReturnUrlDisplayText = SPHttpUtility.HtmlEncode(m_ct.Name);
			workflowAssociations = m_ct.WorkflowAssociations;
		}
		else if (List != null)
		{
			ReturnUrl = List.DefaultViewUrl;
			ReturnUrlDisplayText = SPHttpUtility.HtmlEncode(List.Title);
			workflowAssociations = List.WorkflowAssociations;
		}
		else
		{
			ReturnUrl = ((UnsecuredLayoutsPageBase)this).Web.DefaultUrl;
			ReturnUrlDisplayText = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).Web.Title);
			workflowAssociations = ((UnsecuredLayoutsPageBase)this).Web.WorkflowAssociations;
			text = "RemWrkfl_PageDescriptionSite";
		}
		if (workflowAssociations == null || ((SPBaseCollection)workflowAssociations).Count <= 0)
		{
			throw new SPException(GetLocString("RemWrkfl_NoAssociationsError"));
		}
		m_rgwa = (SPWorkflowAssociation[])(object)new SPWorkflowAssociation[((SPBaseCollection)workflowAssociations).Count];
		((ICollection)workflowAssociations).CopyTo((Array)m_rgwa, 0);
		Array.Sort(m_rgwa, (IComparer)workflowAssociations[0]);
		litWorkflowsDesc.Text = SPHttpUtility.HtmlEncode(StrWorkflowsDesc());
		lblPageDescription.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString(text, new object[0]));
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		bool flag = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "PushDown", (SPRequestParameterSource)1) == "true";
		SPWorkflowAssociation[] array = (SPWorkflowAssociation[])(object)new SPWorkflowAssociation[m_rgwa.Length];
		SPWorkflowAssociation[] array2 = (SPWorkflowAssociation[])(object)new SPWorkflowAssociation[m_rgwa.Length];
		SPWorkflowAssociation[] rgwa = m_rgwa;
		foreach (SPWorkflowAssociation val in rgwa)
		{
			switch (SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Association" + num3, (SPRequestParameterSource)1))
			{
			case "ALLOW":
				if (!val.Enabled)
				{
					val.Enabled = true;
					array[num++] = val;
				}
				break;
			case "NONEW":
				if (val.Enabled)
				{
					val.Enabled = false;
					array[num++] = val;
				}
				break;
			case "REMOVE":
				array2[num2++] = val;
				break;
			}
			num3++;
		}
		if (m_ct != null)
		{
			for (num3 = 0; num3 < num2; num3++)
			{
				m_ct.WorkflowAssociations.Remove(array2[num3].Id);
			}
			for (num3 = 0; num3 < num; num3++)
			{
				m_ct.WorkflowAssociations.Update(array[num3]);
			}
			if ((num2 > 0 || num > 0) && flag)
			{
				m_ct.UpdateWorkflowAssociationsOnChildren(false);
			}
		}
		else if (List != null)
		{
			for (num3 = 0; num3 < num2; num3++)
			{
				List.WorkflowAssociations.Remove(array2[num3].Id);
			}
			for (num3 = 0; num3 < num; num3++)
			{
				List.WorkflowAssociations.Update(array[num3]);
			}
		}
		else
		{
			for (num3 = 0; num3 < num2; num3++)
			{
				((UnsecuredLayoutsPageBase)this).Web.WorkflowAssociations.Remove(array2[num3].Id);
			}
			for (num3 = 0; num3 < num; num3++)
			{
				((UnsecuredLayoutsPageBase)this).Web.WorkflowAssociations.Update(array[num3]);
			}
		}
		string url = CUtil.StrGetRelativeUrl((Page)(object)this, "WrkSetng.aspx", null) + m_strQueryParams;
		((Page)(object)this).Response.Redirect(url);
	}

	private string StrWorkflowsDesc()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected I4, but got Unknown
		string text;
		if (m_ct != null)
		{
			text = GetLocString("RemWrkfl_WorkflowsDescS1ContentType");
		}
		else if (List != null)
		{
			SPBaseType baseType = List.BaseType;
			text = (baseType - 1) switch
			{
				0 => GetLocString("RemWrkfl_WorkflowsDescS1DocLib"), 
				2 => GetLocString("RemWrkfl_WorkflowsDescS1DiscBoard"), 
				3 => GetLocString("RemWrkfl_WorkflowsDescS1Survey"), 
				_ => GetLocString("RemWrkfl_WorkflowsDescS1List"), 
			};
		}
		else
		{
			text = GetLocString("RemWrkfl_WorkflowsDescS1Site");
		}
		return text + " " + GetLocString("RemWrkfl_WorkflowsDescS2");
	}
}
