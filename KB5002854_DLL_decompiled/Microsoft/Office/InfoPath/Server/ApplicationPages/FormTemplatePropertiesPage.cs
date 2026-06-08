using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class FormTemplatePropertiesPage : FormTemplatePropertyPageBase
{
	private Label _labelTemplateId;

	private Label _labelFileName;

	private Label _labelVersion;

	private Label _labelDateModified;

	private Label _labelDateCreated;

	private Label _labelLocale;

	private Label _labelFeatureTitle;

	private Label _labelTrustLevel;

	private Label _labelIsSigned;

	private Label _labelHasCode;

	private Label _labelWorkflowEnabled;

	private TextBox _textCategory;

	private TextBox _textDescription;

	private HyperLink _linkStateInformation;

	protected override string HelpOverrideKey => "IFSFormTemplatePropertiesHelp";

	public HyperLink LinkStateInformation
	{
		get
		{
			return _linkStateInformation;
		}
		set
		{
			_linkStateInformation = value;
		}
	}

	protected Label LabelTemplateId
	{
		get
		{
			return _labelTemplateId;
		}
		set
		{
			_labelTemplateId = value;
		}
	}

	protected Label LabelTemplateFileName
	{
		get
		{
			return _labelFileName;
		}
		set
		{
			_labelFileName = value;
		}
	}

	protected Label LabelVersion
	{
		get
		{
			return _labelVersion;
		}
		set
		{
			_labelVersion = value;
		}
	}

	protected Label LabelModifiedDate
	{
		get
		{
			return _labelDateModified;
		}
		set
		{
			_labelDateModified = value;
		}
	}

	protected Label LabelCreationDate
	{
		get
		{
			return _labelDateCreated;
		}
		set
		{
			_labelDateCreated = value;
		}
	}

	protected Label LabelLocale
	{
		get
		{
			return _labelLocale;
		}
		set
		{
			_labelLocale = value;
		}
	}

	protected Label LabelFeatureTitle
	{
		get
		{
			return _labelFeatureTitle;
		}
		set
		{
			_labelFeatureTitle = value;
		}
	}

	protected Label LabelTrustLevel
	{
		get
		{
			return _labelTrustLevel;
		}
		set
		{
			_labelTrustLevel = value;
		}
	}

	protected Label LabelIsSigned
	{
		get
		{
			return _labelIsSigned;
		}
		set
		{
			_labelIsSigned = value;
		}
	}

	protected Label LabelHasCode
	{
		get
		{
			return _labelHasCode;
		}
		set
		{
			_labelHasCode = value;
		}
	}

	protected Label LabelTemplateDateCreated
	{
		get
		{
			return _labelDateCreated;
		}
		set
		{
			_labelDateCreated = value;
		}
	}

	protected Label LabelTemplateDateModified
	{
		get
		{
			return _labelDateModified;
		}
		set
		{
			_labelDateModified = value;
		}
	}

	protected Label LabelWorkflowEnabled
	{
		get
		{
			return _labelWorkflowEnabled;
		}
		set
		{
			_labelWorkflowEnabled = value;
		}
	}

	protected TextBox TextCategory
	{
		get
		{
			return _textCategory;
		}
		set
		{
			_textCategory = value;
		}
	}

	protected TextBox TextDescription
	{
		get
		{
			return _textDescription;
		}
		set
		{
			_textDescription = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		FormTemplate template = base.Template;
		if (!((SPPersistedObject)(object)template != (SPPersistedObject)null))
		{
			return;
		}
		_labelTemplateId.Text = SPHttpUtility.HtmlEncode(base.TextTemplateId.Text);
		_labelFileName.Text = SPHttpUtility.HtmlEncode(template.OriginalFileName);
		_labelVersion.Text = SPHttpUtility.HtmlEncode(template.GetLatestInstalledVersionName());
		_labelLocale.Text = SPHttpUtility.HtmlEncode(template.GetProperty("Locale"));
		if (template.FeatureId != Guid.Empty)
		{
			SPPersistedObject obj = SPFarm.Local.GetObject(template.FeatureId);
			SPFeatureDefinition val = (SPFeatureDefinition)(object)((obj is SPFeatureDefinition) ? obj : null);
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				_labelFeatureTitle.Text = SPHttpUtility.HtmlEncode(val.GetTitle(CultureInfo.CurrentUICulture));
			}
		}
		if (template.FormTemplateStatus == FormTemplate.FormTemplateState.UploadFailed)
		{
			SPSolution sPSolution = FormTemplateCollection.GetSPSolution(template);
			string text = FormTemplatePropertyPageBase.CreateLinkToSolutionStatus(sPSolution);
			if (!string.IsNullOrEmpty(text))
			{
				base.LabelStatus.Visible = false;
				LinkStateInformation.Text = SPHttpUtility.HtmlEncode(base.LabelStatus.Text);
				LinkStateInformation.NavigateUrl = text;
				LinkStateInformation.Visible = true;
			}
		}
		_labelTrustLevel.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(string.Equals(template.GetProperty("IsFullTrust"), "yes", StringComparison.Ordinal) ? InfoPathResourceManager.Ids.AdminPageFormPropertiesTrustLevelFull : InfoPathResourceManager.Ids.AdminPageFormPropertiesTrustLevelDomain));
		string text2 = SPHttpUtility.HtmlEncode(template.GetProperty("ClrVersion"));
		_labelHasCode.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString((string.IsNullOrEmpty(text2) || string.Equals(text2, "0", StringComparison.Ordinal)) ? InfoPathResourceManager.Ids.AdminPagePropertyValueNo : InfoPathResourceManager.Ids.AdminPagePropertyValueYes));
		_labelIsSigned.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(string.Equals(template.GetProperty("IsSigned"), "yes", StringComparison.Ordinal) ? InfoPathResourceManager.Ids.AdminPagePropertyValueYes : InfoPathResourceManager.Ids.AdminPagePropertyValueNo));
		_labelDateModified.Text = SPHttpUtility.HtmlEncode(SPUtility.FormatDate(base.Web, template.ModifiedTimeUtc, (SPDateFormat)0));
		_labelDateCreated.Text = SPHttpUtility.HtmlEncode(SPUtility.FormatDate(base.Web, template.CreatedTimeUtc, (SPDateFormat)0));
		_textDescription.Text = SPHttpUtility.NoEncode(template.GetProperty("Description"));
		_textCategory.Text = SPHttpUtility.NoEncode(template.GetProperty("Category"));
		_labelWorkflowEnabled.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(template.WorkflowEnabled ? InfoPathResourceManager.Ids.AdminPagePropertyValueYes : InfoPathResourceManager.Ids.AdminPagePropertyValueNo));
	}

	protected override InfoPathResourceManager.Ids PageTitleFormatId()
	{
		return InfoPathResourceManager.Ids.AdminPageFormPropertiesTitleFormat;
	}

	protected override void CommitData(object sender, EventArgs e)
	{
		FormTemplate template = base.Template;
		if ((SPPersistedObject)(object)template != (SPPersistedObject)null && !string.Equals(template.Category, TextCategory.Text, StringComparison.Ordinal))
		{
			template.Category = TextCategory.Text;
			((SPPersistedObject)template).Update();
		}
	}

	internal static string GetStatusString(FormTemplate template)
	{
		InfoPathResourceManager.Ids eid = InfoPathResourceManager.Ids.AdminPageStatusNormal;
		switch (template.FormTemplateStatus)
		{
		case FormTemplate.FormTemplateState.Upgrading:
			eid = InfoPathResourceManager.Ids.AdminPageStatusUpgrading;
			break;
		case FormTemplate.FormTemplateState.Uploading:
			eid = InfoPathResourceManager.Ids.AdminPageStatusInstalling;
			break;
		case FormTemplate.FormTemplateState.Removing:
			eid = InfoPathResourceManager.Ids.AdminPageStatusDeleting;
			break;
		case FormTemplate.FormTemplateState.Error:
			eid = InfoPathResourceManager.Ids.AdminPageStatusConversionFailed;
			break;
		case FormTemplate.FormTemplateState.Quiescing:
			eid = InfoPathResourceManager.Ids.AdminPageStatusQuiescing;
			break;
		case FormTemplate.FormTemplateState.Quiesced:
			eid = InfoPathResourceManager.Ids.AdminPageStatusQuiesced;
			break;
		case FormTemplate.FormTemplateState.PendingConversion:
			eid = InfoPathResourceManager.Ids.AdminPageStatusConversionPending;
			break;
		case FormTemplate.FormTemplateState.Converting:
			eid = InfoPathResourceManager.Ids.AdminPageStatusConversionInProgress;
			break;
		case FormTemplate.FormTemplateState.UploadFailed:
			eid = InfoPathResourceManager.Ids.AdminPageStatusInstallFailed;
			break;
		}
		return InfoPathResourceManager.GetString(eid);
	}
}
