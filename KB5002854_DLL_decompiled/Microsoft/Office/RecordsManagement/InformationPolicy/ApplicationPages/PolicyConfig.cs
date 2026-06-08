using System;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.InformationPolicy.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class PolicyConfig : LayoutsPageBase
{
	private const SPRedirectFlags DefaultRedirectFlags = (SPRedirectFlags)21;

	protected TextBox tbxName;

	protected TextBox tbxDesc;

	protected TextBox tbxStatement;

	protected Repeater rptrFeatures;

	protected Button btnExport;

	protected Button btnDelete;

	private SPSite site;

	protected SPList list;

	protected SPContentType ctype;

	private Policy policy;

	private DataTable dt;

	protected CustomValidator PolicyValidator;

	protected override void OnInit(EventArgs e)
	{
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		site = contextWeb.Site;
		string text = ((Page)this).Request.QueryString["List"];
		string text2 = ((Page)this).Request.QueryString["id"];
		string text3 = ((Page)this).Request.QueryString["ctype"];
		dt = new DataTable();
		dt.Locale = CultureInfo.InvariantCulture;
		dt.Columns.Add(new DataColumn("Name", typeof(string)));
		dt.Columns.Add(new DataColumn("FeatureId", typeof(string)));
		dt.Columns.Add(new DataColumn("Description", typeof(string)));
		PolicyCatalog policyCatalog = new PolicyCatalog(site);
		PolicyFeatureCollection featureList = PolicyCatalog.FeatureList;
		if (!string.IsNullOrEmpty(text3))
		{
			if (!string.IsNullOrEmpty(text))
			{
				list = contextWeb.Lists[new Guid(text)];
			}
			SPContentTypeId val = default(SPContentTypeId);
			((SPContentTypeId)(ref val))._002Ector(text3);
			if (list == null)
			{
				((SPSecurableObject)contextWeb).CheckPermissions((SPBasePermissions)1073741824);
				ctype = contextWeb.ContentTypes[val];
			}
			else
			{
				((SPSecurableObject)list).CheckPermissions((SPBasePermissions)2048);
				ctype = list.ContentTypes[val];
			}
			policy = Policy.GetPolicy(ctype);
			btnExport.Visible = false;
		}
		else
		{
			if (!contextWeb.Site.RootWeb.CurrentUser.IsSiteAdmin)
			{
				SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
			}
			if (!string.IsNullOrEmpty(text2))
			{
				policy = policyCatalog.PolicyList[text2];
			}
		}
		if (policy == null)
		{
			btnExport.Visible = false;
			btnDelete.Visible = false;
		}
		if (!((Page)this).IsPostBack)
		{
			if (ctype == null)
			{
				tbxName.Text = ((policy == null) ? null : policy.Name);
			}
			else
			{
				tbxName.Text = ctype.Name;
				tbxName.Enabled = false;
			}
			tbxDesc.Text = ((policy != null) ? policy.Description : "");
			tbxStatement.Text = ((policy != null) ? policy.Statement : "");
		}
		for (int i = 0; i < featureList.Count; i++)
		{
			PolicyFeature policyFeature = featureList[i];
			PolicyItem policyItem = ((policy != null) ? policy.Items[policyFeature.Id] : null);
			if (policyFeature.State == PolicyFeatureState.Visible || policyItem != null)
			{
				DataRow dataRow = dt.NewRow();
				dataRow["Name"] = policyFeature.Name;
				dataRow["FeatureId"] = policyFeature.Id;
				dataRow["Description"] = (string.IsNullOrEmpty(policyFeature.ConfigPageInstructions) ? policyFeature.Description : policyFeature.ConfigPageInstructions);
				dt.Rows.Add(dataRow);
			}
		}
		rptrFeatures.DataSource = dt;
		rptrFeatures.DataBind();
		foreach (RepeaterItem item in rptrFeatures.Items)
		{
			PlaceHolder placeHolder = (PlaceHolder)FindControlDeep(item, "PlaceholderCtrl");
			CheckBox checkBox = (CheckBox)FindControlDeep(item, "chkPolicyFeatureOn");
			string id = (string)dt.Rows[item.ItemIndex]["FeatureId"];
			PolicyFeature policyFeature2 = featureList[id];
			PolicyItem policyItem2 = ((policy != null) ? policy.Items[policyFeature2.Id] : null);
			string format = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policyedit_enablefeature");
			string text4 = SPHttpUtility.HtmlEncode(policyFeature2.Name);
			format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text4 });
			checkBox.Text = SPHttpUtility.NoEncode(format);
			if (!((Page)this).IsPostBack)
			{
				checkBox.Checked = policyItem2 != null;
			}
			if (policyFeature2.ConfigPage != null)
			{
				CustomSettingsControl customSettingsControl = (CustomSettingsControl)((TemplateControl)this).LoadControl(policyFeature2.ConfigPage);
				placeHolder.Controls.Add(customSettingsControl);
				customSettingsControl.List = list;
				customSettingsControl.ContentType = ctype;
				try
				{
					if (!((Page)this).IsPostBack)
					{
						customSettingsControl.Visible = checkBox.Checked;
						customSettingsControl.CustomData = (checkBox.Checked ? policyItem2.CustomData : "");
					}
				}
				catch (Exception ex)
				{
					if (ex is NullReferenceException || ex is SEHException)
					{
						throw;
					}
				}
			}
			else
			{
				placeHolder.Visible = false;
			}
		}
		_ = ((Page)this).IsPostBack;
	}

	private string GetRedirectUrl()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		string text = ((ctype == null) ? "policylist.aspx" : ((list == null || list.ContentTypesEnabled) ? ("ManageContentType.aspx?" + ((list == null) ? "" : ("List=" + list.ID.ToString("B") + "&")) + "ctype=" + ((object)ctype.Id/*cast due to .constrained prefix*/).ToString()) : ("listedit.aspx?List=" + list.ID.ToString("B"))));
		string text2 = ((Page)this).Request.QueryString["Source"];
		if (!string.IsNullOrEmpty(text2))
		{
			text = text + "&Source=" + SPHttpUtility.UrlKeyValueEncode(text2);
		}
		return text;
	}

	private void Redirect()
	{
		SPUtility.Redirect(GetRedirectUrl(), (SPRedirectFlags)21, ((Control)(object)this).Context);
	}

	private int CountEnabledPolicyItems()
	{
		int num = 0;
		foreach (RepeaterItem item in rptrFeatures.Items)
		{
			CheckBox checkBox = (CheckBox)FindControlDeep(item, "chkPolicyFeatureOn");
			if (checkBox.Checked)
			{
				num++;
			}
		}
		return num;
	}

	private void SavePolicy()
	{
		ULS.SendTraceTag(20046428u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "PolicyConfig.SavePolicy called for site {0}", (site != null) ? site.Url : string.Empty);
		PolicyCatalog policyCatalog = new PolicyCatalog(site);
		if (policy == null)
		{
			if (ctype != null)
			{
				Policy.CreatePolicy(ctype, null);
				policy = Policy.GetPolicy(ctype);
			}
			else
			{
				string text = Guid.NewGuid().ToString();
				string xmlManifest = "<p:Policy xmlns:p='office.server.policy' local='false' id='" + text + "'><p:Name>" + string.Empty + "</p:Name><p:Description>" + string.Empty + "</p:Description><p:Statement>" + string.Empty + "</p:Statement></p:Policy>";
				PolicyCollection.Add(site, xmlManifest);
				policyCatalog = new PolicyCatalog(site);
				policy = policyCatalog.PolicyList[text];
			}
		}
		if (policy.Name != tbxName.Text || policy.Description != tbxDesc.Text || policy.Statement != tbxStatement.Text)
		{
			policy.Name = tbxName.Text;
			policy.Description = tbxDesc.Text;
			policy.Statement = tbxStatement.Text;
			policy.Update();
		}
		PolicyFeatureCollection featureList = PolicyCatalog.FeatureList;
		foreach (RepeaterItem item in rptrFeatures.Items)
		{
			PlaceHolder placeHolder = (PlaceHolder)FindControlDeep(item, "PlaceholderCtrl");
			CustomSettingsControl customSettingsControl = null;
			if (placeHolder.Controls.Count > 0)
			{
				customSettingsControl = (CustomSettingsControl)placeHolder.Controls[0];
			}
			CheckBox checkBox = (CheckBox)FindControlDeep(item, "chkPolicyFeatureOn");
			string id = (string)dt.Rows[item.ItemIndex]["FeatureId"];
			PolicyFeature policyFeature = featureList[id];
			PolicyItem policyItem = policy.Items[policyFeature.Id];
			if (checkBox.Checked)
			{
				if (policyItem == null)
				{
					policy.Items.Add(policyFeature.Id, customSettingsControl?.CustomData);
				}
				else if (customSettingsControl != null && policyItem.CustomData != customSettingsControl.CustomData)
				{
					policyItem.CustomData = customSettingsControl.CustomData;
					policyItem.Update();
				}
			}
			else if (policyItem != null)
			{
				policy.Items.Delete(policyFeature.Id);
			}
		}
	}

	protected void PolicyValidation(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (string.IsNullOrEmpty(tbxName.Text))
		{
			PolicyValidator.ErrorMessage = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "contenttypepolicynameerror");
			args.IsValid = false;
		}
	}

	protected void OnOffChanged(object sender, EventArgs e)
	{
		CheckBox checkBox = (CheckBox)sender;
		RepeaterItem ctrl = (RepeaterItem)checkBox.BindingContainer;
		PlaceHolder placeHolder = (PlaceHolder)FindControlDeep(ctrl, "PlaceholderCtrl");
		if (placeHolder.Controls.Count > 0)
		{
			CustomSettingsControl customSettingsControl = (CustomSettingsControl)placeHolder.Controls[0];
			if (checkBox.Checked)
			{
				customSettingsControl.Visible = true;
			}
			else
			{
				customSettingsControl.Visible = false;
			}
		}
	}

	public void ExportBtn_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "ErrorSecurityValidationFailed"));
		}
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.Begin();
			SavePolicy();
			val.End("exportpolicy.aspx?id=" + policy.Id.ToString(), (SPRedirectFlags)21, ((Control)(object)this).Context, (string)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void DeleteBtn_Click(object sender, EventArgs e)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "ErrorSecurityValidationFailed"));
		}
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.Begin();
			if (ctype != null)
			{
				Policy.DeletePolicy(ctype);
			}
			else
			{
				PolicyCollection.Delete(site, policy.Id);
			}
			val.End(GetRedirectUrl(), (SPRedirectFlags)21, ((Control)(object)this).Context, (string)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void SaveBtn_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "ErrorSecurityValidationFailed"));
		}
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.Begin();
			if (ctype == null || CountEnabledPolicyItems() > 0)
			{
				SavePolicy();
			}
			else if (policy != null)
			{
				Policy.DeletePolicy(ctype);
			}
			val.End(GetRedirectUrl(), (SPRedirectFlags)21, ((Control)(object)this).Context, (string)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void CancelBtn_Click(object sender, EventArgs e)
	{
		Redirect();
	}

	public Control FindControlDeep(Control ctrl, string id)
	{
		if (ctrl == null)
		{
			throw new ArgumentNullException("ctrl");
		}
		foreach (Control control3 in ctrl.Controls)
		{
			if (control3.ID == id)
			{
				return control3;
			}
			Control control2 = FindControlDeep(control3, id);
			if (control2 != null)
			{
				return control2;
			}
		}
		return null;
	}
}
