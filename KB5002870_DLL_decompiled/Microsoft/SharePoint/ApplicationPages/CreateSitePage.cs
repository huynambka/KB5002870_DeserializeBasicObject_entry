using System;
using System.Collections;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class CreateSitePage : DialogAdminPageBase
{
	protected TextBox TxtSiteName;

	protected PeopleEditor PickerOwner;

	protected PeopleEditor PickerOwner2;

	protected TextBox TxtCreateSiteTitle;

	protected TextBox TxtCreateSiteDescription;

	protected DropDownList DdlLanguage;

	protected DropDownList DdlQuotaTemplate;

	protected DropDownList DdlWildcardInclusion;

	protected Button BtnCreateSite;

	protected Button BtnCreateSiteTop;

	protected Button BtnSkipSite;

	protected Button BtnSkipSiteTop;

	protected Label LabelCreateSiteMessage;

	protected Label LabelErrorMessage;

	protected Label LabelStorageQuota;

	protected Label LabelUserQuota;

	protected Label LabelAnonAllowed;

	protected HtmlInputHidden HidVirtualServerUrl;

	protected HyperLink LinkManagePrefix;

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

	protected InputFormSection idWebApplicationSelectorSection;

	protected InputFormSection idPrimaryAdministratorSection;

	protected InputFormSection idSecondaryAdministratorSection;

	protected InputFormSection idQuotaSection;

	private bool bFarmConfigWizardMode;

	private SPWebApplication fcwWebApp;

	protected string HideLeftNavString = "";

	private static readonly Guid ODBDefaultToCloudKillSwitch = new Guid("ab0762ab-67ba-42ae-840a-2eb5f200a210");

	protected override void OnLoad(EventArgs e)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (!SPKillSwitch.IsActivated(ODBDefaultToCloudKillSwitch, "2/12/2018", "SOX_DefaultToCloud"))
		{
			InputFormTemplatePickerControl.OnedriveDefaultToCloudEnabled = CentralAdminCommon.OneDriveDefaultToCloudEnabled();
		}
		if (((SPPersistedObjectCollection<SPService>)(object)SPFarm.LocalOrThrow.Services).GetValue<SPWebService>().CreateActiveDirectoryAccounts)
		{
			throw new SPException(SPResource.GetString("PageDisabledInADMode", new object[0]));
		}
		SPScenarioContext context = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentCulture);
		if (context != null)
		{
			bFarmConfigWizardMode = context.ScenarioId.Equals("adminconfig");
			BtnSkipSite.CausesValidation = false;
			BtnSkipSiteTop.CausesValidation = false;
		}
		else
		{
			BtnSkipSite.Visible = false;
			BtnSkipSiteTop.Visible = false;
		}
		if (!bFarmConfigWizardMode)
		{
			return;
		}
		SPWebService contentService = SPWebService.ContentService;
		if ((SPPersistedObject)(object)contentService != (SPPersistedObject)null)
		{
			foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)contentService.WebApplications)
			{
				Uri responseUri = item.GetResponseUri((SPUrlZone)0);
				if (responseUri != null && responseUri.Port == 80)
				{
					fcwWebApp = item;
					break;
				}
			}
		}
		if ((SPPersistedObject)(object)fcwWebApp == (SPPersistedObject)null)
		{
			throw new SPException(SPResource.GetString("NoWebAppOnPort80", new object[0]));
		}
		BtnCreateSiteTop.Enabled = true;
		BtnCreateSite.Enabled = true;
		((Control)(object)idWebApplicationSelectorSection).Visible = false;
		((Control)(object)idPrimaryAdministratorSection).Visible = false;
		((Control)(object)idSecondaryAdministratorSection).Visible = false;
		((Control)(object)idQuotaSection).Visible = false;
		HideLeftNavString = "<style>*#s4-leftpanel{display:none;}</style>";
		Control master = Page.Master;
		Control control = master.FindControl("PlaceHolderPageTitleInTitleArea");
		if (control.Controls.Count > 1 && control.Controls[1] is Literal)
		{
			Literal literal = control.Controls[1] as Literal;
			literal.Text = context.ScenarioTitle;
		}
	}

	public void OnContextChange(object sender, EventArgs e)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Invalid comparison between Unknown and I4
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Expected O, but got Unknown
		SPWebApplication val = null;
		Button btnCreateSite = BtnCreateSite;
		bool enabled = (BtnCreateSiteTop.Enabled = (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null);
		btnCreateSite.Enabled = enabled;
		LabelErrorMessage.Text = string.Empty;
		string text = "scprefix.aspx";
		if ((SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null)
		{
			val = (bFarmConfigWizardMode ? fcwWebApp : ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem);
			LinkManagePrefix.Attributes["onclick"] = "javascript:GoToPageRelative('" + SPHttpUtility.NoEncode(Selector.AppendWebApplicationIdToUrl(text)) + "');";
			SPPrefixCollection prefixes = val.Prefixes;
			Hashtable hashtable = new Hashtable();
			foreach (SPPrefix item in (SPBaseCollection)prefixes)
			{
				SPPrefix val2 = item;
				string text2 = "/" + val2.Name;
				if ((int)val2.PrefixType == 1)
				{
					if (text2.Length > 1)
					{
						text2 += "/";
					}
					hashtable.Add(text2, "0:" + text2);
				}
				else
				{
					if ((int)val2.PrefixType != 0)
					{
						continue;
					}
					SPSite val3 = val.Sites[text2];
					try
					{
						if (val3 == null)
						{
							hashtable.Add(text2, "1:" + text2);
							continue;
						}
						SPSite.InvalidateCacheEntry(new Uri(val3.Url), val3.ID);
						SPSite val4 = val.Sites[text2];
						try
						{
							if (val4 == null)
							{
								hashtable.Add(text2, "1:" + text2);
							}
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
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
			if (hashtable["/"] != null)
			{
				int num2 = 0;
				foreach (ListItem item2 in DdlWildcardInclusion.Items)
				{
					if (string.Compare(item2.Text, "/", StringComparison.OrdinalIgnoreCase) == 0)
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
			InputFormTemplatePickerControl.CompatibilityRange = val.CompatibilityRange;
			if (bFarmConfigWizardMode)
			{
				SPSite contextSite = SPControl.GetContextSite(Context);
				string text3 = fcwWebApp.GetResponseUri(contextSite.Zone).ToString();
				HidVirtualServerUrl.Value = base.Server.HtmlEncode(text3.TrimEnd('/'));
			}
			else
			{
				HidVirtualServerUrl.Value = base.Server.HtmlEncode(((ContextSelector<SPWebApplication>)(object)Selector).CurrentName.TrimEnd('/'));
			}
			if (bFarmConfigWizardMode)
			{
				return;
			}
			string text4 = SPResource.GetString("NoQuota", new object[0]);
			DdlQuotaTemplate.Items.Clear();
			int selectedIndex = 0;
			int num3 = 1;
			string text5 = SPResource.GetString("NotApplicable", new object[0]);
			string text6 = SPResource.GetString("MegaBytes", new object[0]);
			string defaultQuotaTemplate = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.DefaultQuotaTemplate;
			DdlQuotaTemplate.Items.Add(new ListItem(SPHttpUtility.NoEncode(SPResource.GetString("NoQuota", new object[0])), SPHttpUtility.NoEncode(text4)));
			string text7 = "<input type=\"hidden\" id=\"HidQTMaxStorage" + SPHttpUtility.HtmlEncode(text4) + "\" value=\"\">";
			text7 = text7 + "<input type=\"hidden\" id=\"HidQTMaxUsers" + SPHttpUtility.HtmlEncode(text4) + "\" value=\"\">";
			PickerOwner.WebApplicationId = ((SPPersistedObject)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem).Id;
			PickerOwner2.WebApplicationId = ((SPPersistedObject)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem).Id;
			foreach (SPQuotaTemplate item3 in (SPBaseCollection)base.GlobalAdmin.Config.QuotaTemplates)
			{
				SPQuotaTemplate val5 = item3;
				DdlQuotaTemplate.Items.Add(new ListItem(SPHttpUtility.NoEncode(val5.Name), SPHttpUtility.NoEncode(val5.Name)));
				if (defaultQuotaTemplate == val5.Name)
				{
					selectedIndex = num3;
				}
				num3++;
				string text8 = ((((SPQuota)val5).StorageMaximumLevel == 0) ? text5 : (((SPQuota)val5).StorageMaximumLevel / 1048576 + text6));
				string text9 = ((((SPQuota)val5).InvitedUserMaximumLevel == 0) ? text5 : ((SPQuota)val5).InvitedUserMaximumLevel.ToString());
				text4 = val5.Name;
				string text10 = text7;
				text7 = text10 + "<input type=\"hidden\" id=\"HidQTMaxStorage" + SPHttpUtility.HtmlEncode(text4) + "\" value=\"" + SPHttpUtility.HtmlEncode(text8);
				string text11 = text7;
				text7 = text11 + "\"><input type=\"hidden\" id=\"HidQTMaxUsers" + SPHttpUtility.HtmlEncode(text4) + "\" value=\"" + SPHttpUtility.HtmlEncode(text9);
				text7 += "\">";
			}
			LiteralHiddenQuotaTemplates.Text = SPHttpUtility.NoEncode(text7);
			DdlQuotaTemplate.SelectedIndex = selectedIndex;
		}
		else
		{
			LinkManagePrefix.Attributes["onclick"] = "javascript:GoToPage(" + text + "');";
		}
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
		base.Validate(validatorGroup);
	}

	protected void BtnSkipSite_Click(object sender, EventArgs e)
	{
		SPAdminConfigUtil.TransitionToNextPage((Page)this, true);
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		SPScenarioContext val = null;
		try
		{
			val = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentCulture);
		}
		catch (SPException)
		{
		}
		if (val != null)
		{
			val.TransitionToCancelPage(true);
		}
		else
		{
			SPUtility.Redirect("/applications.aspx", (SPRedirectFlags)0, Context);
		}
	}

	protected void BtnCreateSite_Click(object sender, EventArgs e)
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected O, but got Unknown
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Expected O, but got Unknown
		SPScenarioContext context = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentCulture);
		if (context != null)
		{
			bFarmConfigWizardMode = context.ScenarioId.Equals("adminconfig");
		}
		if (!base.IsValid || (!bFarmConfigWizardMode && (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem == (SPPersistedObject)null))
		{
			return;
		}
		string text = DdlWildcardInclusion.SelectedItem.Text;
		if (DdlWildcardInclusion.SelectedItem.Value[0] == '0')
		{
			text += TxtSiteName.Text.Trim();
		}
		uint num = uint.Parse(InputFormTemplatePickerControl.SelectedWebLanguage);
		int num2 = int.Parse(InputFormTemplatePickerControl.SelectedSiteCompatibilityLevel, CultureInfo.InvariantCulture);
		string text2 = null;
		string text3 = null;
		string text4 = null;
		string text5 = null;
		string text6 = null;
		string text7 = null;
		if (bFarmConfigWizardMode)
		{
			text2 = ((((SPMember)SPContext.Current.Web.CurrentUser).ID != 1073741823) ? ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName : SPUtilityInternal.CurrentUserIdentity.Name);
			text3 = ((SPPrincipal)SPContext.Current.Web.CurrentUser).Name;
			text4 = SPContext.Current.Web.CurrentUser.Email;
		}
		else
		{
			PickerEntity val = (PickerEntity)((EntityEditor)PickerOwner).ResolvedEntities[0];
			text2 = val.Key;
			text3 = val.DisplayText;
			text4 = (string)val.EntityData[PeopleInfo.Email];
			if (((EntityEditor)PickerOwner2).ResolvedEntities.Count != 0)
			{
				val = (PickerEntity)((EntityEditor)PickerOwner2).ResolvedEntities[0];
				text5 = val.Key;
				text6 = val.DisplayText;
				text7 = (string)val.EntityData[PeopleInfo.Email];
			}
		}
		SPWebApplication val2 = (bFarmConfigWizardMode ? fcwWebApp : ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem);
		SPSite val3 = val2.Sites.Add(text, TxtCreateSiteTitle.Text.Trim(), (TxtCreateSiteDescription.Text == null) ? null : TxtCreateSiteDescription.Text.Trim(), num, num2, (string)null, text2, text3, text4, text5, text6, text7);
		try
		{
			SPSite contextSite = SPControl.GetContextSite(Context);
			SPSite val4 = new SPSite(val3.ID, contextSite.SystemAccount.UserToken);
			try
			{
				SPSiteAdministration val5 = new SPSiteAdministration(val4);
				try
				{
					if (!bFarmConfigWizardMode)
					{
						val5.Quota = (SPQuota)(object)((DdlQuotaTemplate.SelectedIndex == 0) ? null : base.GlobalAdmin.Config.QuotaTemplates[DdlQuotaTemplate.SelectedItem.Text]);
					}
					string text8 = "";
					if (bFarmConfigWizardMode)
					{
						SPAdminConfigData configData = SPAdminConfigUtil.GetConfigData((Page)this);
						configData.SiteName = val3.RootWeb.Title;
						configData.SiteURL = val3.RootWeb.Url;
						((SPPersistedObject)configData).Update();
						text8 = SPAdminConfigUtil.TransitionToNextPage((Page)this, false);
					}
					else
					{
						text8 = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/SiteCreated.aspx", "SiteId", val3.ID.ToString());
						text8 = AppendSourceToUrl(text8);
						if (base.IsPopUI)
						{
							text8 = SPUtility.AppendDialogToUrl(text8);
						}
					}
					string text9 = null;
					if (InputFormTemplatePickerControl.SelectedWebTemplate != null && InputFormTemplatePickerControl.SelectedWebTemplate.Length <= 127)
					{
						text9 = InputFormTemplatePickerControl.SelectedWebTemplate;
					}
					DelctlCreateSiteCollectionPanel.UseAdminMode = true;
					DelctlCreateSiteCollectionPanel.CallFormSaveForChildren((object)val4);
					TemplatePickerUtil.ApplyWebTemplateAndRedirect(val5, text9, text8, true, (Page)this, true);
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
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}
}
