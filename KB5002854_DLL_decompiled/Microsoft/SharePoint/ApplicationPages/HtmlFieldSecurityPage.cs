using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class HtmlFieldSecurityPage : WebAdminPageBase
{
	protected RadioButton rdBtnNoIframes;

	protected RadioButton rdBtnAllIframes;

	protected RadioButton rdBtnAllowedIframes;

	protected TextBox txtDomain;

	protected ListBox lstDomains;

	protected Button btnOk;

	protected Button btnCancel;

	protected InputFormCustomValidator invalidDomainValidator;

	protected EncodedLiteral htmlFieldSecurityDescription1;

	protected EncodedLiteral htmlFieldSecurityDescription2;

	protected EncodedLiteral htmlFieldSecurityDescription3;

	protected override bool RequireSiteAdministrator => true;

	protected string HiddenFieldId => ((Control)(object)this).ClientID + "options";

	protected override void OnLoad(EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Site.RootWeb).CheckPermissions((SPBasePermissions)1073741824);
		string hiddenFieldId = HiddenFieldId;
		string text;
		if (!((Page)(object)this).IsPostBack)
		{
			ScriptSafeExternalEmbedding allowExternalEmbedding = ((UnsecuredLayoutsPageBase)this).Site.AllowExternalEmbedding;
			rdBtnAllIframes.Checked = (int)allowExternalEmbedding == 2;
			rdBtnNoIframes.Checked = (int)allowExternalEmbedding == 0;
			rdBtnAllowedIframes.Checked = (int)allowExternalEmbedding == 1;
			text = string.Empty;
			SPScriptSafeDomainsCollection customScriptSafeDomains = ((UnsecuredLayoutsPageBase)this).Site.CustomScriptSafeDomains;
			foreach (string item in (SPBaseCollection)customScriptSafeDomains)
			{
				lstDomains.Items.Add(new ListItem(item, item));
				text = text + HttpUtility.UrlEncode(item) + ";";
			}
		}
		else
		{
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
			}
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, hiddenFieldId, (SPRequestParameterSource)1);
			lstDomains.Items.Clear();
			if (!string.IsNullOrEmpty(value))
			{
				string[] array = value.Split(';');
				foreach (string str in array)
				{
					string text3 = HttpUtility.UrlDecode(str).Trim();
					if (!string.IsNullOrEmpty(text3))
					{
						lstDomains.Items.Add(new ListItem(text3, text3));
					}
				}
			}
			text = value;
		}
		if (((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Site.RootWeb).DoesUserHavePermissions((SPBasePermissions)262144))
		{
			((Literal)(object)htmlFieldSecurityDescription1).Text = SPResource.GetString(CultureInfo.CurrentCulture, "HtmlFieldSecurityIframeOptionsDesc", new object[0]);
			((Literal)(object)htmlFieldSecurityDescription2).Text = SPResource.GetString(CultureInfo.CurrentCulture, "HtmlFieldSecurityIframeOptionsDesc2", new object[0]);
			((Literal)(object)htmlFieldSecurityDescription3).Text = SPResource.GetString(CultureInfo.CurrentCulture, "HtmlFieldSecurityIframeOptionsDesc3", new object[0]);
		}
		else
		{
			((Literal)(object)htmlFieldSecurityDescription1).Text = SPResource.GetString(CultureInfo.CurrentCulture, "HtmlFieldSecurityIframeOptionsDescNoscript", new object[0]);
			((Literal)(object)htmlFieldSecurityDescription2).Text = SPResource.GetString(CultureInfo.CurrentCulture, "HtmlFieldSecurityIframeOptionsDesc2", new object[0]);
			((Literal)(object)htmlFieldSecurityDescription3).Text = SPResource.GetString(CultureInfo.CurrentCulture, "HtmlFieldSecurityIframeOptionsDesc3Noscript", new object[0]);
		}
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, hiddenFieldId, text);
	}

	public void BtnOk_Click(object sender, EventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
		try
		{
			if (rdBtnAllIframes.Checked)
			{
				((UnsecuredLayoutsPageBase)this).Site.AllowExternalEmbedding = (ScriptSafeExternalEmbedding)2;
			}
			else if (rdBtnAllowedIframes.Checked)
			{
				((UnsecuredLayoutsPageBase)this).Site.AllowExternalEmbedding = (ScriptSafeExternalEmbedding)1;
			}
			else
			{
				((UnsecuredLayoutsPageBase)this).Site.AllowExternalEmbedding = (ScriptSafeExternalEmbedding)0;
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string item in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Site.ScriptSafeDomains)
			{
				hashSet.Add(item);
			}
			foreach (ListItem item2 in lstDomains.Items)
			{
				string value = item2.Value;
				if (hashSet.Contains(value))
				{
					hashSet.Remove(value);
				}
				else
				{
					((UnsecuredLayoutsPageBase)this).Site.ScriptSafeDomains.Add(value);
				}
			}
			foreach (string item3 in hashSet)
			{
				((UnsecuredLayoutsPageBase)this).Site.ScriptSafeDomains.Remove(item3);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	public void BtnCancel_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected void ValidateDomains(object source, ServerValidateEventArgs args)
	{
		args.IsValid = true;
		foreach (ListItem item in lstDomains.Items)
		{
			try
			{
				SPUtility.ValidateHostName(item.Value);
			}
			catch (SPException)
			{
				args.IsValid = false;
				((BaseValidator)(object)invalidDomainValidator).ErrorMessage = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidDomainUI", new object[0]), new object[1] { item.Value });
			}
		}
	}
}
