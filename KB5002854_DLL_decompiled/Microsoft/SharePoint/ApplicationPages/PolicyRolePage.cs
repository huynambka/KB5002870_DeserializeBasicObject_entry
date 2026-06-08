using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PolicyRolePage : DialogAdminPageBase
{
	protected Literal litPageTitle;

	protected Literal litTitleInTitleArea;

	protected HtmlInputHidden hdnRoleId;

	protected HyperLink linkMngPolicyRoles;

	protected TextBox txtName;

	protected TextBox txtDescription;

	protected bool m_AddOperation;

	protected CPerms m_cpd;

	protected CPerms m_cpg;

	protected Button btnSave;

	protected WebApplicationSelector Selector;

	protected SPWebApplication m_Application;

	protected InputFormCheckBox chkSiteAdmin;

	protected InputFormCheckBox chkSiteAuditor;

	private string CleanRedir => "/_admin/policyroles.aspx";

	protected new SPWebApplication Application
	{
		get
		{
			if ((SPPersistedObject)null == (SPPersistedObject)(object)m_Application)
			{
				m_Application = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
			}
			return m_Application;
		}
	}

	public override string PageToRedirectOnCancel => Selector.AppendWebApplicationIdToUrl(CleanRedir);

	protected override void OnLoad(EventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		base.OnLoad(e);
		m_AddOperation = !(this is PolicyRoleEditPage);
		linkMngPolicyRoles.NavigateUrl = CleanRedir;
		m_cpd = new CPerms();
		m_cpg = new CPerms();
		m_cpg.ShowSscRight = true;
		m_cpd.ShowSscRight = true;
		InitPage();
	}

	protected virtual void InitPage()
	{
		string text = SPHttpUtility.HtmlEncode(GetResource("policyrole_PageTitle"));
		litPageTitle.Text = text;
		litTitleInTitleArea.Text = text;
	}

	protected void RightsDependencyScript(bool invert)
	{
		m_cpg.RightsPairDependencyScript(invert, Page);
	}

	protected void OnContextChange(object sender, EventArgs e)
	{
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		ulong num = 0uL;
		ulong num2 = 0uL;
		try
		{
			num = SPUtility.ConvertInt32PairToULong(SPRequestParameterUtility.GetValueCheckType<int>(base.Request, "rightsmaskgH32", (SPRequestParameterSource)1), SPRequestParameterUtility.GetValueCheckType<int>(base.Request, "rightsmaskg", (SPRequestParameterSource)1));
			num2 = SPUtility.ConvertInt32PairToULong(SPRequestParameterUtility.GetValueCheckType<int>(base.Request, "rightsmaskdH32", (SPRequestParameterSource)1), SPRequestParameterUtility.GetValueCheckType<int>(base.Request, "rightsmaskd", (SPRequestParameterSource)1));
		}
		catch
		{
			throw new InvalidOperationException();
		}
		SPPolicyRole val = null;
		Application.m_bDisablePolicyLogging = true;
		if (m_AddOperation)
		{
			val = Application.PolicyRoles.Add(txtName.Text, txtDescription.Text, (SPBasePermissions)num, (SPBasePermissions)num2);
		}
		else
		{
			Guid guid;
			try
			{
				guid = new Guid(hdnRoleId.Value);
			}
			catch
			{
				throw new InvalidOperationException();
			}
			val = Application.PolicyRoles.GetById(guid);
			if (val == null)
			{
				throw new InvalidOperationException();
			}
			val.Name = txtName.Text;
			val.Description = txtDescription.Text;
			val.GrantRightsMask = (SPBasePermissions)num;
			val.DenyRightsMask = (SPBasePermissions)num2;
		}
		val.IsSiteAdmin = ((CheckBox)(object)chkSiteAdmin).Checked;
		val.IsSiteAuditor = ((CheckBox)(object)chkSiteAuditor).Checked;
		Application.m_bDisablePolicyLogging = false;
		if (m_AddOperation)
		{
			Application.PolicyRoles.EventLogAdd(val, (PolicyChangeType)0);
		}
		else
		{
			Application.PolicyRoles.EventLogAdd(val, (PolicyChangeType)2);
		}
		((SPPersistedObject)Application).Update();
		SPUtility.Redirect(Selector.AppendWebApplicationIdToUrl(CleanRedir), (SPRedirectFlags)1, Context);
	}
}
