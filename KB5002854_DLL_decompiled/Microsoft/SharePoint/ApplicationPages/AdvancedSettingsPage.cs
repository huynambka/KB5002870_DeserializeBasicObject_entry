using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AdvancedSettingsPage : ListPageBase
{
	protected InputFormSection ContentTypeSection;

	protected RadioButton RadEnableContentTypesYes;

	protected RadioButton RadEnableContentTypesNo;

	protected InputFormSection TasksIssuesEmailSettingsSection;

	protected RadioButton RadEnableAssigntoEmailYes;

	protected RadioButton RadEnableAssigntoEmailNo;

	protected InputFormSection SendToSection;

	protected TextBox TxtSendToLocationName;

	protected TextBox TxtSendToLocationUrl;

	protected InputFormSection OpenDocumentSection;

	protected RadioButton RadDefaultItemOpenPreferClient;

	protected RadioButton RadDefaultItemOpenBrowser;

	protected RadioButton RadDefaultItemOpenServerSetting;

	protected InputFormSection FolderCreationSection;

	protected RadioButton RadEnableFoldersYes;

	protected RadioButton RadEnableFoldersNo;

	protected InputFormSection AllowCrawlSection;

	protected RadioButton RadAllowCrawlYes;

	protected RadioButton RadAllowCrawlNo;

	protected InputFormSection AllowNonDefaultCrawlViewSection;

	protected RadioButton RadAllowNonDefaultCrawlViewYes;

	protected RadioButton RadAllowNonDefaultCrawlViewNo;

	protected InputFormSection ReindexListSection;

	protected HtmlInputButton ReindexListButton;

	protected InputFormSection AllowSyncSection;

	protected RadioButton RadAllowSyncYes;

	protected RadioButton RadAllowSyncNo;

	protected InputFormSection AttachmentsSection;

	protected InputFormSection AttachmentLibrarySection;

	protected RadioButton RadAttachmentLibraryYes;

	protected RadioButton RadAttachmentLibraryNo;

	protected InputFormSection GlobalMeetingsDataListSection;

	protected InputFormSection AllowGridEditingSection;

	protected RadioButton RadAllowGridYes;

	protected RadioButton RadAllowGridNo;

	protected InputFormSection DocumentTemplateSection;

	protected TextBox TxtListDocumentTemplate;

	protected EditDocumentLink linkDoc;

	protected PlaceHolder ItemLevelSecurityPanel;

	protected InputFormSection ItemLevelSecuritySection;

	protected RadioButton RadReadSecurityAll;

	protected RadioButton RadReadSecurityOwn;

	protected RadioButton RadWriteSecurityAll;

	protected RadioButton RadWriteSecurityOwn;

	protected RadioButton RadWriteSecurityNone;

	protected PlaceHolder PanelAttachments;

	protected RadioButton RadAttachmentsEnabled;

	protected RadioButton RadAttachmentsDisabled;

	protected CheckBox ChkAttachmentsAddToDefaultView;

	protected PlaceHolder PanelGlobalMettingsDataList;

	protected RadioButton RadGlobalMtgDataListYes;

	protected RadioButton RadGlobalMtgDataListNo;

	protected InputFormSection DialogForFormsPagesSection;

	protected RadioButton RadDialogForFormsPagesYes;

	protected RadioButton RadDialogForFormsPagesNo;

	protected InputFormSection ManagedIndexesSection;

	protected RadioButton RadManagedIndexesYes;

	protected RadioButton RadManagedIndexesNo;

	protected InputFormSection ListExperienceSection;

	protected RadioButton RadDisplayOnAutoExperience;

	protected RadioButton RadDisplayOnNewExperience;

	protected RadioButton RadDisplayOnClassicExperience;

	protected InputFormSection EventHandlerSection;

	protected TextBox TxtEventHandlerAssemblyName;

	protected TextBox TxtEventHandlerClassName;

	protected TextBox TxtEventHandlerProperties;

	protected Button BtnSaveAdvancedSettings;

	private static Guid ListCanRenderNewExperienceKillSwitch = new Guid("9C89FF75-FD5D-41CA-BD75-06C0312A9E6B");

	protected bool IsSurvey => (int)base.List.BaseType == 4;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	private bool ListExperiencePrecheck()
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext) && SPUtility.IsCompatibilityLevel15Up)
		{
			if (SPKillSwitch.IsActivated(ListCanRenderNewExperienceKillSwitch, "03/25/2018", "Allow Any list to be turned into modern."))
			{
				return base.List.CanRenderNewExperience;
			}
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		((UnsecuredLayoutsPageBase)this).AllowDeferRenderModuleLink = true;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Invalid comparison between Unknown and I4
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Invalid comparison between Unknown and I4
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Invalid comparison between Unknown and I4
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Invalid comparison between Unknown and I4
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Invalid comparison between Unknown and I4
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Invalid comparison between Unknown and I4
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Invalid comparison between Unknown and I4
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Invalid comparison between Unknown and I4
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Invalid comparison between Unknown and I4
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Invalid comparison between Unknown and I4
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Invalid comparison between Unknown and I4
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Invalid comparison between Unknown and I4
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Invalid comparison between Unknown and I4
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Invalid comparison between Unknown and I4
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Invalid comparison between Unknown and I4
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Invalid comparison between I4 and Unknown
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Invalid comparison between I4 and Unknown
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Invalid comparison between Unknown and I4
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Invalid comparison between Unknown and I4
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d2: Invalid comparison between Unknown and I4
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		//IL_0807: Invalid comparison between Unknown and I4
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e1: Expected O, but got Unknown
		//IL_0809: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Invalid comparison between Unknown and I4
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0811: Invalid comparison between Unknown and I4
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0883: Invalid comparison between Unknown and I4
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		//IL_0917: Invalid comparison between Unknown and I4
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_091b: Invalid comparison between Unknown and I4
		//IL_091d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0923: Invalid comparison between Unknown and I4
		//IL_0925: Unknown result type (might be due to invalid IL or missing references)
		//IL_092b: Invalid comparison between Unknown and I4
		//IL_092d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0933: Invalid comparison between Unknown and I4
		//IL_09f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Invalid comparison between Unknown and I4
		//IL_0935: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Invalid comparison between Unknown and I4
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aee: Invalid comparison between Unknown and I4
		//IL_0b01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b07: Invalid comparison between Unknown and I4
		//IL_0b1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b20: Invalid comparison between Unknown and I4
		//IL_0b51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b52: Invalid comparison between I4 and Unknown
		//IL_0b74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7f: Invalid comparison between Unknown and I4
		//IL_0b81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b85: Invalid comparison between Unknown and I4
		//IL_0be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bee: Expected O, but got Unknown
		base.OnLoad(e);
		((Control)(object)this).Page.SetFocus(RadEnableContentTypesYes);
		TxtEventHandlerAssemblyName.MaxLength = 255;
		TxtEventHandlerClassName.MaxLength = 255;
		TxtEventHandlerProperties.MaxLength = 255;
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		SPBaseType baseType = base.List.BaseType;
		SPListTemplateType baseTemplate = base.List.BaseTemplate;
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "NewPageFilename");
		bool flag = value != null && value != "";
		ContentTypeSection.UseFieldset = true;
		((Control)(object)ContentTypeSection).Visible = base.List.AllowContentTypes && (int)base.List.BaseTemplate != 112 && (int)base.List.BaseTemplate != 119;
		RadEnableContentTypesYes.Checked = base.List.AllowContentTypes && base.List.ContentTypesEnabled;
		RadEnableContentTypesNo.Checked = !RadEnableContentTypesYes.Checked;
		if (AttachmentsSection != null)
		{
			AttachmentsSection.UseFieldset = true;
		}
		if (GlobalMeetingsDataListSection != null)
		{
			GlobalMeetingsDataListSection.UseFieldset = true;
		}
		ItemLevelSecuritySection.UseFieldset = true;
		ItemLevelSecurityPanel.Visible = (int)baseType != 1 && (int)baseType != 5 && !base.List.HasExternalDataSource && ((SPSecurableObject)base.List.ParentWeb).DoesUserHavePermissions((SPBasePermissions)256);
		if (ItemLevelSecurityPanel.Visible && IsSurvey)
		{
			RadReadSecurityAll.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("lstsetng_readacc_allsurveys", new object[0]));
			RadReadSecurityOwn.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("lstsetng_readacc_ownsurveys", new object[0]));
			RadWriteSecurityAll.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("lstsetng_writeacc_allsurveys", new object[0]));
			RadWriteSecurityOwn.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("lstsetng_writeacc_ownsurveys", new object[0]));
		}
		((Control)(object)SendToSection).Visible = (int)baseType == 1;
		if (((Control)(object)SendToSection).Visible)
		{
			TxtSendToLocationName.Text = base.List.SendToLocationName;
			TxtSendToLocationUrl.Text = base.List.SendToLocationUrl;
		}
		TasksIssuesEmailSettingsSection.UseFieldset = true;
		((Control)(object)TasksIssuesEmailSettingsSection).Visible = (((int)baseType == 0 && ((int)baseTemplate == 107 || (int)baseTemplate == 150 || (int)baseTemplate == 171)) || (int)baseType == 5) && !flag && SPUtility.IsEmailServerSet(((UnsecuredLayoutsPageBase)this).Web);
		if (((Control)(object)TasksIssuesEmailSettingsSection).Visible)
		{
			RadEnableAssigntoEmailYes.Checked = base.List.EnableAssignToEmail;
			RadEnableAssigntoEmailNo.Checked = !base.List.EnableAssignToEmail;
		}
		OpenDocumentSection.UseFieldset = true;
		((Control)(object)OpenDocumentSection).Visible = (int)baseType == 1 && (int)baseTemplate != 109 && (int)baseTemplate != 119;
		if (((Control)(object)OpenDocumentSection).Visible)
		{
			if (!base.List.ParentWeb.Site.BrowserDocumentsEnabled)
			{
				RadDefaultItemOpenServerSetting.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("lstsetng_defaultitemopen_serverclient", new object[0]));
			}
			if (base.List.DefaultItemOpenUseListSetting)
			{
				RadDefaultItemOpenPreferClient.Checked = (int)base.List.DefaultItemOpen == 0;
				RadDefaultItemOpenBrowser.Checked = (int)base.List.DefaultItemOpen == 1;
				RadDefaultItemOpenServerSetting.Checked = false;
			}
			else
			{
				RadDefaultItemOpenServerSetting.Checked = true;
				RadDefaultItemOpenBrowser.Checked = false;
				RadDefaultItemOpenPreferClient.Checked = false;
			}
		}
		FolderCreationSection.UseFieldset = true;
		((Control)(object)FolderCreationSection).Visible = (base.List.EnableFolderCreation || base.List.ServerTemplateCanCreateFolders) && (int)baseTemplate != 112;
		if (((Control)(object)FolderCreationSection).Visible)
		{
			RadEnableFoldersYes.Checked = base.List.EnableFolderCreation;
			RadEnableFoldersNo.Checked = !base.List.EnableFolderCreation;
		}
		AllowCrawlSection.UseFieldset = true;
		((Control)(object)AllowCrawlSection).Visible = !base.List.HasExternalDataSource;
		if (((Control)(object)AllowCrawlSection).Visible)
		{
			RadAllowCrawlYes.Checked = !base.List.NoCrawl;
			RadAllowCrawlNo.Checked = base.List.NoCrawl;
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			if (((Control)(object)AllowCrawlSection).Visible && base.List.NoCrawl)
			{
				SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(AdvancedSettingsPage), "SetReindexButtonStatus", " _disableReindexButton();");
			}
			if ((int)baseType == 1)
			{
				ReindexListSection.Title = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("libsetng_reindex_title", new object[0]));
				ReindexListButton.Value = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("libsetng_reindex_btext", new object[0]));
			}
		}
		if (AllowNonDefaultCrawlViewSection != null)
		{
			if (base.List.ParentWeb.Site.ContentDatabase.SupportsAllListsFlags2)
			{
				AllowNonDefaultCrawlViewSection.UseFieldset = true;
				((Control)(object)AllowNonDefaultCrawlViewSection).Visible = !base.List.HasExternalDataSource;
				if (((Control)(object)AllowNonDefaultCrawlViewSection).Visible)
				{
					RadAllowNonDefaultCrawlViewYes.Checked = base.List.CrawlNonDefaultViews;
					RadAllowNonDefaultCrawlViewNo.Checked = !base.List.CrawlNonDefaultViews;
				}
			}
			else
			{
				((Control)(object)AllowNonDefaultCrawlViewSection).Visible = false;
			}
		}
		AllowSyncSection.UseFieldset = true;
		((Control)(object)AllowSyncSection).Visible = !base.List.HasExternalDataSource;
		if (((Control)(object)AllowSyncSection).Visible)
		{
			if (((UnsecuredLayoutsPageBase)this).Web.SiteSubscriptionSettingsCache.ExcludeOfflineClient)
			{
				RadioButton radAllowSyncYes = RadAllowSyncYes;
				bool enabled = (RadAllowSyncNo.Enabled = false);
				radAllowSyncYes.Enabled = enabled;
				RadAllowSyncYes.Checked = false;
				RadAllowSyncNo.Checked = true;
			}
			else
			{
				RadAllowSyncYes.Checked = !base.List.ExcludeFromOfflineClient;
				RadAllowSyncNo.Checked = base.List.ExcludeFromOfflineClient;
			}
		}
		if (AttachmentLibrarySection != null)
		{
			AttachmentLibrarySection.UseFieldset = true;
		}
		if (1 == (int)base.List.BaseType && 119 != (int)base.List.BaseTemplate && base.List is SPDocumentLibrary && ((UnsecuredLayoutsPageBase)this).Web.UIVersion >= 4)
		{
			InputFormSection attachmentLibrarySection = AttachmentLibrarySection;
			SPList list = base.List;
			((Control)(object)attachmentLibrarySection).Visible = !((SPDocumentLibrary)((list is SPDocumentLibrary) ? list : null)).IsCatalog;
		}
		else
		{
			((Control)(object)AttachmentLibrarySection).Visible = false;
		}
		if (((Control)(object)AttachmentLibrarySection).Visible)
		{
			RadAttachmentLibraryYes.Checked = base.List.IsSiteAssetsLibrary;
			RadAttachmentLibraryNo.Checked = !base.List.IsSiteAssetsLibrary;
		}
		if (AllowGridEditingSection != null)
		{
			AllowGridEditingSection.UseFieldset = true;
		}
		if ((int)base.List.BaseType == 4 || ((int)base.List.BaseType == 0 && (int)base.List.BaseTemplate == 108) || base.List.HasExternalDataSource)
		{
			((Control)(object)AllowGridEditingSection).Visible = false;
		}
		else
		{
			((Control)(object)AllowGridEditingSection).Visible = true;
		}
		if (((Control)(object)AllowGridEditingSection).Visible)
		{
			RadAllowGridYes.Checked = !base.List.DisableGridEditing;
			RadAllowGridNo.Checked = base.List.DisableGridEditing;
		}
		bool flag3 = false;
		string text = null;
		if ((int)base.List.BaseType == 1)
		{
			SPDocumentLibrary val = (SPDocumentLibrary)base.List;
			text = val.DocumentTemplateUrl;
			flag3 = val.IsCatalog;
		}
		DocumentTemplateSection.UseFieldset = true;
		((Control)(object)DocumentTemplateSection).Visible = (int)baseType == 1 && (int)baseTemplate != 109 && (int)baseTemplate != 119 && !flag3 && !flag;
		if (((Control)(object)DocumentTemplateSection).Visible)
		{
			TxtListDocumentTemplate.Text = text;
			linkDoc.DocumentUrl = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + text;
			linkDoc.IsXmlForm = text.EndsWith(".xsn") || (int)base.List.BaseTemplate == 115;
			if (base.List.DoesUserHavePermissionsForUI((SPBasePermissions)68719476736L))
			{
				linkDoc.DocumentUrl = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + text;
				((Control)(object)linkDoc).Visible = true;
			}
			else
			{
				((Control)(object)linkDoc).Visible = false;
			}
		}
		else
		{
			((Control)(object)linkDoc).Visible = false;
		}
		if (!base.List.DoesUserHavePermissionsForUI((SPBasePermissions)68719476736L))
		{
			((Control)(object)linkDoc).Visible = false;
		}
		PanelAttachments.Visible = (int)baseType != 1 && (int)baseType != 4 && (int)baseTemplate != 210 && (int)baseTemplate != 301 && (int)baseTemplate != 302 && (int)baseTemplate != 303 && !base.List.HasExternalDataSource;
		if (PanelAttachments.Visible)
		{
			RadAttachmentsEnabled.Checked = base.List.EnableAttachments;
			RadAttachmentsDisabled.Checked = !base.List.EnableAttachments;
		}
		PanelGlobalMettingsDataList.Visible = ((UnsecuredLayoutsPageBase)this).Web.WebTemplate == "MPS";
		if (PanelGlobalMettingsDataList.Visible)
		{
			if (!base.List.MultipleDataList)
			{
				RadGlobalMtgDataListYes.Checked = true;
				RadGlobalMtgDataListNo.Checked = false;
				RadGlobalMtgDataListNo.Enabled = false;
			}
			else
			{
				if ((int)base.List.BaseTemplate == 202)
				{
					RadGlobalMtgDataListYes.Enabled = false;
				}
				RadGlobalMtgDataListNo.Checked = true;
				RadGlobalMtgDataListYes.Checked = false;
			}
		}
		DialogForFormsPagesSection.UseFieldset = true;
		((Control)(object)DialogForFormsPagesSection).Visible = true;
		if (((Control)(object)DialogForFormsPagesSection).Visible)
		{
			RadDialogForFormsPagesYes.Checked = !base.List.NavigateForFormsPages;
			RadDialogForFormsPagesNo.Checked = base.List.NavigateForFormsPages;
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			ManagedIndexesSection.UseFieldset = true;
			((Control)(object)ManagedIndexesSection).Visible = true;
			if (((Control)(object)ManagedIndexesSection).Visible)
			{
				RadManagedIndexesYes.Checked = base.List.EnableManagedIndexes;
				RadManagedIndexesNo.Checked = !base.List.EnableManagedIndexes;
			}
		}
		if (ListExperiencePrecheck())
		{
			RadDisplayOnAutoExperience.Checked = (int)base.List.ListExperienceOptions == 0;
			RadDisplayOnNewExperience.Checked = (int)base.List.ListExperienceOptions == 1;
			RadDisplayOnClassicExperience.Checked = (int)base.List.ListExperienceOptions == 2;
		}
		else if (ListExperienceSection != null)
		{
			((Control)(object)ListExperienceSection).Visible = false;
		}
		bool eventHandlersEnabled = ((UnsecuredLayoutsPageBase)this).Web.EventHandlersEnabled;
		((Control)(object)EventHandlerSection).Visible = 1 == (int)baseType && eventHandlersEnabled;
		if (!((Control)(object)EventHandlerSection).Visible)
		{
			return;
		}
		SPListTemplateType baseTemplate2 = base.List.BaseTemplate;
		if ((int)baseTemplate2 != 109)
		{
			if ((int)baseTemplate2 == 115)
			{
				EventHandlerSection.Description = ((UnsecuredLayoutsPageBase)this).GetResourceString("advsetng_FormLibEventSettingsExplanation", new object[0]);
			}
			else
			{
				EventHandlerSection.Description = ((UnsecuredLayoutsPageBase)this).GetResourceString("advsetng_DocLibEventSettingsExplanation", new object[0]);
			}
		}
		else
		{
			EventHandlerSection.Description = ((UnsecuredLayoutsPageBase)this).GetResourceString("advsetng_PicLibEventSettingsExplanation", new object[0]);
		}
		SPDocumentLibrary val2 = (SPDocumentLibrary)base.List;
		TxtEventHandlerAssemblyName.Text = ((SPList)val2).EventSinkAssembly;
		TxtEventHandlerClassName.Text = ((SPList)val2).EventSinkClass;
		TxtEventHandlerProperties.Text = ((SPList)val2).EventSinkData;
		TxtEventHandlerAssemblyName.Enabled = eventHandlersEnabled;
		TxtEventHandlerClassName.Enabled = eventHandlersEnabled;
		TxtEventHandlerProperties.Enabled = eventHandlersEnabled;
	}

	protected void BtnSaveAdvancedSettings_Click(object sender, EventArgs e)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected O, but got Unknown
		bool flag = false;
		if (base.List.AllowContentTypes)
		{
			base.List.ContentTypesEnabled = RadEnableContentTypesYes.Checked;
		}
		if (ItemLevelSecurityPanel.Visible)
		{
			int num = 1;
			if (RadReadSecurityOwn.Checked)
			{
				num = 2;
			}
			if (num == 2 && UserRoles.CheckIfListHasUniqueFields(base.List))
			{
				throw new SPException(((UnsecuredLayoutsPageBase)this).GetResourceString("advsetng_CannotSetItemLevelPermissionsOnListWithUniqueColumns", new object[0]));
			}
			int writeSecurity = 1;
			if (RadWriteSecurityOwn.Checked)
			{
				writeSecurity = 2;
			}
			else if (RadWriteSecurityNone.Checked)
			{
				writeSecurity = 4;
			}
			base.List.ReadSecurity = num;
			base.List.WriteSecurity = writeSecurity;
		}
		SendToSection.UseFieldset = true;
		if (((Control)(object)SendToSection).Visible)
		{
			base.List.SendToLocationName = TxtSendToLocationName.Text;
			base.List.SendToLocationUrl = TxtSendToLocationUrl.Text;
		}
		if (((Control)(object)TasksIssuesEmailSettingsSection).Visible)
		{
			base.List.EnableAssignToEmail = RadEnableAssigntoEmailYes.Checked;
		}
		if (RadDefaultItemOpenPreferClient.Checked)
		{
			base.List.DefaultItemOpen = (DefaultItemOpen)0;
		}
		else if (RadDefaultItemOpenBrowser.Checked)
		{
			base.List.DefaultItemOpen = (DefaultItemOpen)1;
		}
		else if (RadDefaultItemOpenServerSetting.Checked)
		{
			base.List.DefaultItemOpen = (DefaultItemOpen)0;
			base.List.DefaultItemOpenUseListSetting = false;
		}
		if (((Control)(object)FolderCreationSection).Visible)
		{
			base.List.EnableFolderCreation = RadEnableFoldersYes.Checked;
		}
		if (((Control)(object)AllowCrawlSection).Visible)
		{
			base.List.NoCrawl = !RadAllowCrawlYes.Checked;
		}
		if (SPUtility.IsCompatibilityLevel15Up && ((Control)(object)AllowNonDefaultCrawlViewSection).Visible)
		{
			base.List.CrawlNonDefaultViews = RadAllowNonDefaultCrawlViewYes.Checked;
		}
		if (((Control)(object)AllowSyncSection).Visible && !((UnsecuredLayoutsPageBase)this).Web.SiteSubscriptionSettingsCache.ExcludeOfflineClient && RadAllowSyncYes.Enabled)
		{
			base.List.ExcludeFromOfflineClient = !RadAllowSyncYes.Checked;
		}
		if (((Control)(object)AllowGridEditingSection).Visible)
		{
			base.List.DisableGridEditing = !RadAllowGridYes.Checked;
		}
		if (((Control)(object)DocumentTemplateSection).Visible)
		{
			SPDocumentLibrary val = (SPDocumentLibrary)base.List;
			val.DocumentTemplateUrl = TxtListDocumentTemplate.Text;
		}
		if (PanelAttachments.Visible)
		{
			bool enableAttachments = base.List.EnableAttachments;
			base.List.EnableAttachments = RadAttachmentsEnabled.Checked;
			if (!enableAttachments && RadAttachmentsEnabled.Checked)
			{
				flag = ChkAttachmentsAddToDefaultView.Checked;
			}
		}
		if (PanelGlobalMettingsDataList.Visible)
		{
			base.List.MultipleDataList = !RadGlobalMtgDataListYes.Checked;
		}
		if (((Control)(object)AttachmentLibrarySection).Visible)
		{
			base.List.IsSiteAssetsLibrary = RadAttachmentLibraryYes.Checked;
		}
		if (((Control)(object)DialogForFormsPagesSection).Visible)
		{
			base.List.NavigateForFormsPages = RadDialogForFormsPagesNo.Checked;
		}
		if (SPUtility.IsCompatibilityLevel15Up && ((Control)(object)ManagedIndexesSection).Visible)
		{
			base.List.EnableManagedIndexes = RadManagedIndexesYes.Checked;
		}
		if (ListExperiencePrecheck())
		{
			if (RadDisplayOnAutoExperience.Checked)
			{
				base.List.ListExperienceOptions = (SPListExperience)0;
			}
			else if (RadDisplayOnNewExperience.Checked)
			{
				base.List.ListExperienceOptions = (SPListExperience)1;
			}
			else if (RadDisplayOnClassicExperience.Checked)
			{
				base.List.ListExperienceOptions = (SPListExperience)2;
			}
		}
		if (((Control)(object)EventHandlerSection).Visible && ((UnsecuredLayoutsPageBase)this).Web.EventHandlersEnabled)
		{
			base.List.EventSinkAssembly = TxtEventHandlerAssemblyName.Text.Trim();
			base.List.EventSinkClass = TxtEventHandlerClassName.Text.Trim();
			base.List.EventSinkData = TxtEventHandlerProperties.Text.Trim();
		}
		base.List.Update();
		if (flag)
		{
			SPView defaultView = base.List.DefaultView;
			SPViewFieldCollection viewFields = defaultView.ViewFields;
			if (!viewFields.Exists("Attachments"))
			{
				viewFields.Add("Attachments");
				defaultView.Update();
			}
		}
		SPUtility.Redirect(base.ListEditPageLayoutsRelativeUrl, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
