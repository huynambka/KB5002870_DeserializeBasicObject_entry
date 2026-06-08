using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.InformationPolicy.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class PolicyUI : LayoutsPageBase
{
	protected Label lbListName;

	protected InputFormControl idInputFormControl;

	protected Literal LiteralBlockUpdates;

	protected Literal LiteralReadOnlyCT;

	protected Literal LiteralBuiltInCT;

	protected GroupedDropDownList Selector;

	protected RadioButton RadPolicyNone;

	protected RadioButton RadPolicyLocal;

	protected RadioButton RadPolicyCatalog;

	protected HtmlSelect GlobalPolicyList;

	protected Button btnOK;

	private SPList list;

	private SPSite site;

	private SPContentType ctype;

	private Policy policy;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		site = contextWeb.Site;
		string text = ((Page)this).Request.QueryString["List"];
		string text2 = ((Page)this).Request.QueryString["ctype"];
		try
		{
			list = (string.IsNullOrEmpty(text) ? null : contextWeb.Lists[new Guid(text)]);
			if (list != null)
			{
				((SPSecurableObject)list).CheckPermissions((SPBasePermissions)2048);
			}
			else
			{
				((SPSecurableObject)contextWeb).CheckPermissions((SPBasePermissions)1073741824);
			}
		}
		catch (FormatException ex)
		{
			list = null;
			ULS.SendTraceTag(963983672u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy Settings: Guid '{0}' is invalid: {1}", text, ex.Message);
		}
		catch (ArgumentException ex2)
		{
			list = null;
			ULS.SendTraceTag(963983673u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy Settings: List with Guid '{0}' not found: {1}", text, ex2.Message);
		}
		ExtractContentType(text2, text);
		if (ctype == null)
		{
			throw new InvalidOperationException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policy_nocontenttype"));
		}
		PolicyCatalog policyCatalog = new PolicyCatalog(site);
		PolicyCollection policyList = policyCatalog.PolicyList;
		bool flag = ctype.Id == SPBuiltInContentTypeId.Document || ctype.Id == SPBuiltInContentTypeId.Item;
		if (flag || ((policyList == null || policyList.Count <= 0) && !Policy.InheritsPolicy(ctype)))
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			stringBuilder.Append("policyconfig.aspx?ctype=");
			stringBuilder.Append(text2);
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append("&list=");
				stringBuilder.Append(text);
			}
			string text3 = ((Page)this).Request.QueryString["Source"];
			if (!string.IsNullOrEmpty(text3))
			{
				stringBuilder.Append("&Source=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text3));
			}
			SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
		policy = Policy.GetPolicy(ctype);
		if (!((Page)this).IsPostBack)
		{
			InitializePageControls(policyList, flag);
		}
	}

	public void OKBtn_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "ErrorSecurityValidationFailed"));
		}
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		if (RadPolicyNone.Enabled && RadPolicyNone.Checked)
		{
			if (this.policy != null)
			{
				Policy.DeletePolicy(ctype);
			}
		}
		else if (RadPolicyCatalog.Enabled && RadPolicyCatalog.Checked)
		{
			PolicyCatalog policyCatalog = new PolicyCatalog(site);
			PolicyCollection policyList = policyCatalog.PolicyList;
			Policy policy = policyList[Selector.Value];
			if (this.policy == null)
			{
				Policy.CreatePolicy(ctype, policy);
			}
			else if (this.policy.IsLocal || this.policy.Id != policy.Id)
			{
				Policy.DeletePolicy(ctype);
				Policy.CreatePolicy(ctype, policy);
			}
		}
		else if (RadPolicyLocal.Enabled && RadPolicyLocal.Checked)
		{
			if (this.policy != null && !this.policy.IsLocal)
			{
				Policy.DeletePolicy(ctype);
			}
			string text = "policyconfig.aspx?" + ((list == null) ? "" : ("List=" + list.ID.ToString("B") + "&")) + "ctype=" + ((object)ctype.Id/*cast due to .constrained prefix*/).ToString();
			string text2 = ((Page)this).Request.QueryString["Source"];
			if (!string.IsNullOrEmpty(text2))
			{
				text = text + "&Source=" + SPHttpUtility.UrlKeyValueEncode(text2);
			}
			SPUtility.Redirect(text, (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
		if (((Page)this).Request.QueryString["ctype"] == null)
		{
			SPUtility.Redirect("listedit.aspx?List=" + list.ID.ToString("B"), (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
		else
		{
			SPUtility.Redirect("ManageContentType.aspx?" + ((list == null) ? "" : ("List=" + list.ID.ToString("B") + "&")) + "ctype=" + ((object)ctype.Id/*cast due to .constrained prefix*/).ToString(), (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
	}

	private void ExtractContentType(string strCTId, string strListGuid)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = SPContext.Current.Web;
		SPContentTypeId empty = SPContentTypeId.Empty;
		if (!string.IsNullOrEmpty(strCTId))
		{
			((SPContentTypeId)(ref empty))._002Ector(strCTId);
		}
		if (list == null)
		{
			ctype = ((empty == SPContentTypeId.Empty) ? null : web.ContentTypes[empty]);
			return;
		}
		ctype = ((empty == SPContentTypeId.Empty) ? null : list.ContentTypes[empty]);
		if (ctype == null && list.ContentTypesEnabled)
		{
			string text = "policycts.aspx?List=" + strListGuid;
			string text2 = ((Page)this).Request.QueryString["Source"];
			if (!string.IsNullOrEmpty(text2))
			{
				text = text + "&Source=" + SPHttpUtility.UrlKeyValueEncode(text2);
			}
			SPUtility.Redirect(text, (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
		else if (ctype == null)
		{
			IList<SPContentType> contentTypeOrder = list.RootFolder.ContentTypeOrder;
			if (contentTypeOrder.Count == 0)
			{
				throw new InvalidOperationException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policy_nocontenttype"));
			}
			ctype = contentTypeOrder[0];
		}
	}

	private void InitializePageControls(PolicyCollection policyList, bool disableGlobalPolicies)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (ctype == null)
		{
			return;
		}
		LiteralBlockUpdates.Visible = false;
		SPContentType val = Policy.FindPolicyParent(ctype);
		if (!((object)ctype.Id/*cast due to .constrained prefix*/).Equals((object)val.Id))
		{
			string text = SPUrlUtility.CombineUrl(val.ParentWeb.ServerRelativeUrl, SPUtility.GetLayoutsFolder(val.ParentWeb)) + "/policy.aspx?ctype=" + val.Id;
			if (val.ParentList != null)
			{
				text = text + "&list=" + val.ParentList.ID;
			}
			idInputFormControl.LabelText = "";
			LiteralBlockUpdates.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentUICulture, SPHttpUtility.NoEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policy_blockupdates")), new object[1] { text }));
			LiteralBlockUpdates.Visible = true;
			RadPolicyNone.Enabled = false;
			RadPolicyLocal.Enabled = false;
			RadPolicyCatalog.Enabled = false;
			GlobalPolicyList.Disabled = true;
			btnOK.Enabled = false;
		}
		LiteralReadOnlyCT.Visible = false;
		if (ctype.ReadOnly || ctype.Sealed || (list != null && !list.AllowContentTypes))
		{
			idInputFormControl.LabelText = "";
			if (!LiteralBlockUpdates.Visible)
			{
				LiteralReadOnlyCT.Visible = true;
			}
			RadPolicyNone.Enabled = false;
			RadPolicyLocal.Enabled = false;
			RadPolicyCatalog.Enabled = false;
			GlobalPolicyList.Disabled = true;
			btnOK.Enabled = false;
		}
		if (disableGlobalPolicies)
		{
			GlobalPolicyList.Disabled = true;
		}
		LiteralBuiltInCT.Visible = false;
		if (!Policy.CanHavePolicy(ctype))
		{
			idInputFormControl.LabelText = "";
			LiteralBuiltInCT.Visible = true;
			RadPolicyNone.Enabled = false;
			RadPolicyLocal.Enabled = false;
			RadPolicyCatalog.Enabled = false;
			GlobalPolicyList.Disabled = true;
			btnOK.Enabled = false;
		}
		string format = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policy_title2");
		string text2 = SPHttpUtility.HtmlEncode(ctype.Name);
		lbListName.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, format, new object[1] { text2 }));
		if (policyList == null || policyList.Count == 0)
		{
			RadPolicyCatalog.Enabled = false;
			GlobalPolicyList.Disabled = true;
		}
		else
		{
			foreach (Policy policy in policyList)
			{
				Selector.AddChoice(policy.Id, policy.Name, string.IsNullOrEmpty(policy.Description) ? ((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policy_none")) : policy.Description, "PolicyTemplates");
			}
		}
		if (this.policy == null || this.policy.Items == null || this.policy.Items.Count <= 0)
		{
			RadPolicyNone.Checked = true;
			return;
		}
		if (this.policy.IsLocal)
		{
			RadPolicyLocal.Checked = true;
			return;
		}
		RadPolicyCatalog.Checked = true;
		Selector.Value = this.policy.Id;
	}
}
