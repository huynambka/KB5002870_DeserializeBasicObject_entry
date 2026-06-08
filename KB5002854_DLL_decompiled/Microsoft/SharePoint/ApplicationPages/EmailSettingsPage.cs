using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class EmailSettingsPage : LayoutsPageBase
{
	private const string MKEY_EmailUseSecurity = "vti_emailusesecurity";

	private const string MKEY_EmailSaveAttachments = "vti_emailsaveattachments";

	private const string MKEY_EmailAttachmentFolders = "vti_emailattachmentfolders";

	private const string MKEY_EmailOverwrite = "vti_emailoverwrite";

	private const string MKEY_EmailSaveOriginal = "vti_emailsaveoriginal";

	private const string MKEY_EmailAutoApprove = "vti_emailautoapprove";

	private const string MKEY_EmailSaveMeetings = "vti_emailsavemeetings";

	private const string s_SenderFolders = "sender";

	private const string s_SubjectFolders = "subject";

	private const string s_RootFolder = "root";

	protected TextBox TxtAlias;

	protected RadioButton EnabledTrue;

	protected RadioButton EnabledFalse;

	protected RadioButton UseSecurityTrue;

	protected RadioButton UseSecurityFalse;

	protected RadioButton SaveAttachmentsTrue;

	protected RadioButton SaveAttachmentsFalse;

	protected RadioButton SaveOriginalTrue;

	protected RadioButton SaveOriginalFalse;

	protected RadioButton AttachmentFoldersNone;

	protected RadioButton AttachmentFoldersSender;

	protected RadioButton AttachmentFoldersSubject;

	protected RadioButton OverwriteTrue;

	protected RadioButton OverwriteFalse;

	protected RadioButton AutoApproveTrue;

	protected RadioButton AutoApproveFalse;

	protected RadioButton MeetingsTrue;

	protected RadioButton MeetingsFalse;

	private SPFolder m_RootFolder;

	protected SPList m_List;

	private SPWeb m_Web;

	protected SPIncomingEmailService m_EmailService;

	protected SPBaseType iBaseType => m_List.BaseType;

	protected SPListTemplateType iServerTemplate => m_List.BaseTemplate;

	protected bool ShowDLWarning
	{
		get
		{
			if (!string.IsNullOrEmpty(m_List.EmailAlias) && m_EmailService.UseDirectoryManagementService)
			{
				return m_EmailService.DistributionGroupsEnabled;
			}
			return false;
		}
	}

	protected string ExistingEmailAlias
	{
		get
		{
			if (string.IsNullOrEmpty(m_List.EmailAlias))
			{
				return string.Empty;
			}
			return SPHttpUtility.EcmaScriptStringLiteralEncode(m_List.EmailAlias);
		}
	}

	protected string ExistingEmailAliasPrefix
	{
		get
		{
			string existingEmailAlias = ExistingEmailAlias;
			string aliasPrefix = m_EmailService.AliasPrefix;
			if (string.IsNullOrEmpty(aliasPrefix))
			{
				return null;
			}
			if (string.IsNullOrEmpty(existingEmailAlias) || BeginsWithButNotEqualTo(existingEmailAlias, aliasPrefix))
			{
				return aliasPrefix;
			}
			return null;
		}
	}

	protected bool ShowSaveAttachments
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between I4 and Unknown
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Invalid comparison between I4 and Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Invalid comparison between I4 and Unknown
			if (!HasExternalHandler)
			{
				if (104 != (int)m_List.BaseTemplate && 108 != (int)m_List.BaseTemplate)
				{
					return 106 == (int)m_List.BaseTemplate;
				}
				return true;
			}
			return false;
		}
	}

	protected bool ShowSaveOriginalAndMeetings
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between I4 and Unknown
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Invalid comparison between I4 and Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Invalid comparison between I4 and Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Invalid comparison between I4 and Unknown
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Invalid comparison between I4 and Unknown
			if (!HasExternalHandler)
			{
				if (108 != (int)m_List.BaseTemplate && 101 != (int)m_List.BaseTemplate && 109 != (int)m_List.BaseTemplate && 115 != (int)m_List.BaseTemplate)
				{
					return 104 == (int)m_List.BaseTemplate;
				}
				return true;
			}
			return false;
		}
	}

	protected bool ShowAttachmentFolders
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between I4 and Unknown
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Invalid comparison between I4 and Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Invalid comparison between I4 and Unknown
			if (!HasExternalHandler)
			{
				if (101 != (int)m_List.BaseTemplate && 109 != (int)m_List.BaseTemplate)
				{
					return 115 == (int)m_List.BaseTemplate;
				}
				return true;
			}
			return false;
		}
	}

	protected bool ShowSecurity => !HasExternalHandler;

	protected bool ShowAutoApprove
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between I4 and Unknown
			if (!HasExternalHandler)
			{
				return 301 == (int)m_List.BaseTemplate;
			}
			return false;
		}
	}

	protected bool HasExternalHandler
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Invalid comparison between Unknown and I4
			bool result = false;
			foreach (SPEventReceiverDefinition item in (SPBaseCollection)m_List.EventReceivers)
			{
				SPEventReceiverDefinition val = item;
				if ((int)val.Type == 20000)
				{
					result = true;
				}
			}
			return result;
		}
	}

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	protected override void OnLoad(EventArgs args)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(args);
		m_Web = SPControl.GetContextWeb(((Control)(object)this).Context);
		Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)this).Request, "List");
		if (!guid.HasValue)
		{
			throw new SPException(SPResource.GetString("ListGone", new object[0]));
		}
		m_List = m_Web.Lists[guid.Value];
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_List;
		m_RootFolder = m_List.RootFolder;
		m_EmailService = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPIncomingEmailService>("");
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		EnabledTrue.ToolTip = SPUtility.FormatStringWithListType((string)((TemplateControl)this).GetGlobalResourceObject("wss", "emailsettings_EnabledTrue_title"), m_List);
		EnabledFalse.ToolTip = SPUtility.FormatStringWithListType((string)((TemplateControl)this).GetGlobalResourceObject("wss", "emailsettings_EnabledFalse_title"), m_List);
		UseSecurityTrue.ToolTip = SPUtility.FormatStringWithListType((string)((TemplateControl)this).GetGlobalResourceObject("wss", "emailsettings_UseSecurityTrue_title"), m_List);
		UseSecurityTrue.Text = SPUtility.FormatStringWithListType((string)((TemplateControl)this).GetGlobalResourceObject("wss", "emailsettings_UseSecurityTrue_title"), m_List);
		string userEnteredAliasFromCompleteAlias = GetUserEnteredAliasFromCompleteAlias(m_List.EmailAlias);
		if (userEnteredAliasFromCompleteAlias == null || userEnteredAliasFromCompleteAlias.Length == 0)
		{
			EnabledFalse.Checked = true;
		}
		else
		{
			EnabledTrue.Checked = true;
			TxtAlias.Text = userEnteredAliasFromCompleteAlias;
		}
		SetRadioButtonsFromProperty("vti_emailusesecurity", defaultValue: true, UseSecurityTrue, UseSecurityFalse);
		if (ShowSaveAttachments)
		{
			SetRadioButtonsFromProperty("vti_emailsaveattachments", defaultValue: true, SaveAttachmentsTrue, SaveAttachmentsFalse);
		}
		if (ShowSaveOriginalAndMeetings)
		{
			SetRadioButtonsFromProperty("vti_emailsaveoriginal", defaultValue: false, SaveOriginalTrue, SaveOriginalFalse);
			SetRadioButtonsFromProperty("vti_emailsavemeetings", defaultValue: false, MeetingsTrue, MeetingsFalse);
		}
		if (ShowAttachmentFolders)
		{
			SetRadioButtonsFromProperty("vti_emailoverwrite", defaultValue: false, OverwriteTrue, OverwriteFalse);
			switch (m_List.RootFolder.Properties["vti_emailattachmentfolders"] as string)
			{
			case "sender":
				AttachmentFoldersSender.Checked = true;
				break;
			case "subject":
				AttachmentFoldersSubject.Checked = true;
				break;
			default:
				AttachmentFoldersNone.Checked = true;
				break;
			}
		}
		if (ShowAutoApprove)
		{
			SetRadioButtonsFromProperty("vti_emailautoapprove", defaultValue: false, AutoApproveTrue, AutoApproveFalse);
		}
	}

	private void SetRadioButtonsFromProperty(string propertyName, bool defaultValue, RadioButton trueButton, RadioButton falseButton)
	{
		bool flag = defaultValue;
		object obj = m_RootFolder.Properties[propertyName];
		if (obj is int)
		{
			flag = 1 == (int)obj;
		}
		if (flag)
		{
			trueButton.Checked = true;
		}
		else
		{
			falseButton.Checked = true;
		}
	}

	protected void SubmitButton_Click(object sender, EventArgs args)
	{
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (EnabledTrue.Checked)
		{
			if (TxtAlias.Text == null || TxtAlias.Text.Length == 0)
			{
				throw new SPException(SPResource.GetString("MissingEmailAlias", new object[0]));
			}
			m_List.EmailAlias = GetCompleteAliasFromUserEnteredAlias(TxtAlias.Text);
			m_RootFolder.Properties["vti_emailusesecurity"] = (UseSecurityTrue.Checked ? 1 : 0);
			if (ShowSaveAttachments)
			{
				m_RootFolder.Properties["vti_emailsaveattachments"] = (SaveAttachmentsTrue.Checked ? 1 : 0);
			}
			if (ShowSaveOriginalAndMeetings)
			{
				m_RootFolder.Properties["vti_emailsavemeetings"] = (MeetingsTrue.Checked ? 1 : 0);
				m_RootFolder.Properties["vti_emailsaveoriginal"] = (SaveOriginalTrue.Checked ? 1 : 0);
			}
			if (ShowAttachmentFolders)
			{
				m_RootFolder.Properties["vti_emailoverwrite"] = (OverwriteTrue.Checked ? 1 : 0);
				if (AttachmentFoldersSender.Checked)
				{
					m_RootFolder.Properties["vti_emailattachmentfolders"] = "sender";
				}
				else if (AttachmentFoldersSubject.Checked)
				{
					m_RootFolder.Properties["vti_emailattachmentfolders"] = "subject";
				}
				else
				{
					m_RootFolder.Properties["vti_emailattachmentfolders"] = "root";
				}
			}
			if (ShowAutoApprove)
			{
				m_RootFolder.Properties["vti_emailautoapprove"] = (AutoApproveTrue.Checked ? 1 : 0);
			}
		}
		else if (EnabledFalse.Checked)
		{
			m_List.EmailAlias = null;
		}
		m_RootFolder.Update();
		m_List.ResetContentTypes();
		m_List.Update();
		string text = (((int)m_List.BaseType == 4) ? "survedit" : "listedit");
		SPUtility.Redirect(text + ".aspx?List=" + m_List.ID.ToString(), (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	private string GetCompleteAliasFromUserEnteredAlias(string strUserEnteredAlias)
	{
		string aliasPrefix = m_EmailService.AliasPrefix;
		string emailAlias = m_List.EmailAlias;
		if (!string.IsNullOrEmpty(emailAlias) && !string.IsNullOrEmpty(aliasPrefix) && !BeginsWithButNotEqualTo(emailAlias, aliasPrefix))
		{
			return strUserEnteredAlias;
		}
		return aliasPrefix + strUserEnteredAlias;
	}

	private string GetUserEnteredAliasFromCompleteAlias(string strCompleteAlias)
	{
		string aliasPrefix = m_EmailService.AliasPrefix;
		if (string.IsNullOrEmpty(aliasPrefix) || string.IsNullOrEmpty(strCompleteAlias))
		{
			return strCompleteAlias;
		}
		if (BeginsWithButNotEqualTo(strCompleteAlias, aliasPrefix))
		{
			return strCompleteAlias.Substring(aliasPrefix.Length);
		}
		return strCompleteAlias;
	}

	private bool BeginsWithButNotEqualTo(string strCompleteAlias, string strPrefix)
	{
		bool result = false;
		if (strCompleteAlias.StartsWith(strPrefix, StringComparison.Ordinal) && strCompleteAlias.Length > strPrefix.Length)
		{
			result = true;
		}
		return result;
	}
}
