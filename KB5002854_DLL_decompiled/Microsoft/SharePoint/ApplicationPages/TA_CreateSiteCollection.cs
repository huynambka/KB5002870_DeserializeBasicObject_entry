using System;
using System.Collections;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TA_CreateSiteCollection : TenantAdminPageBase
{
	protected TextBox TxtSiteName;

	protected PeopleEditor PickerOwner;

	protected TextBox TxtCreateSiteTitle;

	protected TextBox TxtCreateSiteDescription;

	protected DropDownList DdlLanguage;

	protected DropDownList DdlWildcardInclusion;

	protected Button BtnCreateSite;

	protected Button BtnCreateSiteTop;

	protected Label LabelCreateSiteMessage;

	protected Label LabelErrorMessage;

	protected Label LabelStorageQuota;

	protected Label LabelUserQuota;

	protected Label LabelAnonAllowed;

	protected HtmlInputHidden HidVirtualServerUrl;

	protected CheckBox ChkAddSelfAsOwner;

	protected Literal LiteralHiddenQuotaTemplates;

	protected RequiredFieldValidator ReqValSiteName;

	protected CustomValidator CusValSiteName;

	protected RequiredFieldValidator ValOwnerLogin;

	protected RequiredFieldValidator ValOwnerEmail;

	protected RequiredFieldValidator ValLanguage;

	protected CustomValidator CusValSecondOwner;

	protected ValidationSummary ValSummary;

	protected DelegateControl DelctlCreateSiteCollectionPanel;

	protected WebApplicationSelector Selector;

	protected TemplatePicker InputFormTemplatePickerControl;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Invalid comparison between Unknown and I4
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		SPWebApplication val = SPWebApplication.Lookup(new Uri(SPContext.Current.Site.Url));
		Button btnCreateSite = BtnCreateSite;
		bool enabled = (BtnCreateSiteTop.Enabled = (SPPersistedObject)(object)val != (SPPersistedObject)null);
		btnCreateSite.Enabled = enabled;
		LabelErrorMessage.Text = string.Empty;
		if (!((SPPersistedObject)(object)val != (SPPersistedObject)null) || ((Page)(object)this).IsPostBack)
		{
			return;
		}
		if (((SPPersistedObjectCollection<SPService>)(object)((SPPersistedObject)val).Farm.Services).GetValue<SPWebService>().CreateActiveDirectoryAccounts)
		{
			throw new SPException(SPResource.GetString("PageDisabledInADMode", new object[0]));
		}
		string text = SPAlternateUrl.Canonicalize(new Uri(SPContext.Current.Site.Url)).ToString();
		string text2 = ((Page)(object)this).Server.HtmlEncode(text.TrimEnd('/'));
		HidVirtualServerUrl.Value = text2;
		SPPrefixCollection val2 = ((!((UnsecuredLayoutsPageBase)this).Site.HostHeaderIsSiteName) ? val.Prefixes : SPWebService.ContentService.HostHeaderPrefixes);
		Hashtable hashtable = new Hashtable();
		foreach (SPPrefix item in (SPBaseCollection)val2)
		{
			SPPrefix val3 = item;
			string text3 = "/" + val3.Name;
			if ((int)val3.PrefixType == 1)
			{
				if (text3.Length > 1)
				{
					text3 += "/";
				}
				hashtable.Add(text3, "0:" + text3);
			}
			else
			{
				if ((int)val3.PrefixType != 0)
				{
					continue;
				}
				string text4 = text2 + text3;
				SPSite val4 = val.Sites[text4];
				try
				{
					if (val4 == null)
					{
						hashtable.Add(text3, "1:" + text3);
						continue;
					}
					SPSite.InvalidateCacheEntry(new Uri(val4.Url), val4.ID);
					SPSite val5 = val.Sites[text4];
					try
					{
						if (val5 == null)
						{
							hashtable.Add(text3, "1:" + text3);
						}
					}
					finally
					{
						((IDisposable)val5)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			}
		}
		if (hashtable.Count == 0)
		{
			throw new SPException(SPResource.GetString("NoInclusionDefinedForCreateSite", new object[0]));
		}
		DdlWildcardInclusion.DataSource = hashtable;
		DdlWildcardInclusion.DataTextField = "key";
		DdlWildcardInclusion.DataValueField = "value";
		DdlWildcardInclusion.DataBind();
		int num = -1;
		if (hashtable[string.Empty] != null)
		{
			int num2 = 0;
			foreach (ListItem item2 in DdlWildcardInclusion.Items)
			{
				if (item2.Text.Length == 0)
				{
					num = num2;
					break;
				}
				num2++;
			}
		}
		if (num != -1)
		{
			DdlWildcardInclusion.SelectedIndex = num;
		}
		InputFormTemplatePickerControl.CompatibilityRange = SPTenantAdmin.GetEffectiveCompatibilityRange(val, SPContext.Current.SiteSubscription);
	}

	public override void Validate(string validatorGroup)
	{
		if (DdlWildcardInclusion.SelectedItem.Value[0] == '0')
		{
			ReqValSiteName.Enabled = true;
			CusValSiteName.Enabled = true;
		}
		else
		{
			ReqValSiteName.Enabled = false;
			CusValSiteName.Enabled = false;
		}
		((Page)(object)this).Validate(validatorGroup);
	}

	protected void BtnCreateSite_Click(object sender, EventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Expected O, but got Unknown
		if (SPContext.Current.SiteSubscription == null)
		{
			throw new SPException("There is no site subscription for the current context.");
		}
		SPWebApplication val = SPWebApplication.Lookup(new Uri(SPContext.Current.Site.Url));
		if (!((Page)(object)this).IsValid || (SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			return;
		}
		Uri baseUri = SPAlternateUrl.Canonicalize(new Uri(((UnsecuredLayoutsPageBase)this).Web.Url));
		Uri uri = new Uri(baseUri, DdlWildcardInclusion.SelectedItem.Text);
		if (DdlWildcardInclusion.SelectedItem.Value[0] == '0')
		{
			uri = new Uri(uri, TxtSiteName.Text.Trim());
		}
		uint num = uint.Parse(InputFormTemplatePickerControl.SelectedWebLanguage);
		int num2 = int.Parse(InputFormTemplatePickerControl.SelectedSiteCompatibilityLevel, CultureInfo.InvariantCulture);
		PickerEntity val2 = (PickerEntity)((EntityEditor)PickerOwner).ResolvedEntities[0];
		string key = val2.Key;
		string displayText = val2.DisplayText;
		string text = (string)val2.EntityData[PeopleInfo.Email];
		string text2 = null;
		string text3 = null;
		string text4 = null;
		Guid guid = Guid.Empty;
		text2 = ((((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID != 1073741823) ? ((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).LoginName : ((!val.UseClaimsAuthentication) ? SPUtilityInternal.CurrentUserIdentity.Name : SPUtility.FormatAccountName(SPUtilityInternal.CurrentUserIdentity.Name)));
		if (string.Equals(displayText, text2, StringComparison.OrdinalIgnoreCase))
		{
			text2 = null;
		}
		else
		{
			text3 = ((SPPrincipal)SPContext.Current.Web.CurrentUser).Name;
			text4 = SPContext.Current.Web.CurrentUser.Email;
		}
		SPSite val3 = ((UnsecuredLayoutsPageBase)this).Web.Site.SelfServiceCreateSite(uri.ToString(), TxtCreateSiteTitle.Text.Trim(), TxtCreateSiteDescription.Text.Trim(), num, num2, (string)null, key, displayText, text, text2, text3, text4, (string)null, SPContext.Current.SiteSubscription);
		try
		{
			SPWeb rootWeb = val3.RootWeb;
			rootWeb.AllowUnsafeUpdates = true;
			if (!string.IsNullOrEmpty(InputFormTemplatePickerControl.SelectedWebTemplate) && InputFormTemplatePickerControl.SelectedWebTemplate.Length <= 127)
			{
				rootWeb.ApplyWebTemplate(InputFormTemplatePickerControl.SelectedWebTemplate);
			}
			guid = val3.ID;
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		if (!ChkAddSelfAsOwner.Checked && !string.IsNullOrEmpty(text2))
		{
			SPSite val4 = new SPSite(guid);
			try
			{
				val4.SecondaryContact = null;
				val4.RootWeb.Users.Remove(text2);
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
		string text5 = string.Format(CultureInfo.InvariantCulture, "siteid={0}", new object[1] { guid.ToString() });
		SPUtility.Redirect("TA_CreateSiteCollectionConfirmation.aspx", (SPRedirectFlags)21, HttpContext.Current, text5);
	}
}
