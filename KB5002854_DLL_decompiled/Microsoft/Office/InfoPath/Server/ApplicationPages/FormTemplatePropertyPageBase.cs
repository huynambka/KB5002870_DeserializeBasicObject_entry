using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public abstract class FormTemplatePropertyPageBase : AdminPageBase
{
	private const string TemplateIdQueryParamName = "templateId";

	private const string SolutionStatus = "/_admin/SolutionStatus.aspx";

	private const string AdminKeysItemName = "ItemName";

	private const string AdminKeysLcid = "Lcid";

	private TextBox _textTemplateId;

	private Button _buttonOK;

	private CustomValidator _validatorSiteName;

	private Label _labelTemplateCaption;

	private Label _labelDescription;

	private Label _labelCategory;

	private Label _labelStatus;

	private Label _labelUrn;

	private Label _labelPageTitle;

	private Literal _literalBrowserTitle;

	private FormTemplate _template;

	protected TextBox TextTemplateId
	{
		get
		{
			return _textTemplateId;
		}
		set
		{
			_textTemplateId = value;
		}
	}

	protected Button ButtonOK
	{
		get
		{
			return _buttonOK;
		}
		set
		{
			_buttonOK = value;
		}
	}

	protected CustomValidator ValidatorSiteName
	{
		get
		{
			return _validatorSiteName;
		}
		set
		{
			_validatorSiteName = value;
		}
	}

	protected FormTemplate Template
	{
		get
		{
			if ((SPPersistedObject)(object)_template == (SPPersistedObject)null)
			{
				_template = LoadFormTemplate();
			}
			return _template;
		}
	}

	protected Label LabelTemplateCaption
	{
		get
		{
			return _labelTemplateCaption;
		}
		set
		{
			_labelTemplateCaption = value;
		}
	}

	protected Label LabelStatus
	{
		get
		{
			return _labelStatus;
		}
		set
		{
			_labelStatus = value;
		}
	}

	protected Label LabelUrn
	{
		get
		{
			return _labelUrn;
		}
		set
		{
			_labelUrn = value;
		}
	}

	protected Label LabelCategory
	{
		get
		{
			return _labelCategory;
		}
		set
		{
			_labelCategory = value;
		}
	}

	protected Label LabelDescription
	{
		get
		{
			return _labelDescription;
		}
		set
		{
			_labelDescription = value;
		}
	}

	protected Literal LiteralBrowserTitle
	{
		get
		{
			return _literalBrowserTitle;
		}
		set
		{
			_literalBrowserTitle = value;
		}
	}

	protected Label LabelPageTitle
	{
		get
		{
			return _labelPageTitle;
		}
		set
		{
			_labelPageTitle = value;
		}
	}

	protected void ValidatorSiteNameServerValidate(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMNullArgument));
		}
		if (!Uri.TryCreate(e.Value, UriKind.RelativeOrAbsolute, out var result) || !result.IsAbsoluteUri)
		{
			ValidatorSiteName.ErrorMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminPagesSiteUrlIsInvalid);
			e.IsValid = false;
		}
		else
		{
			e.IsValid = true;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		_template = null;
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		string text = ((Control)(object)this).Context.Request.QueryString["templateId"];
		if (string.IsNullOrEmpty(text))
		{
			throw new SPException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "templateId" }));
		}
		Guid guid;
		try
		{
			guid = new Guid(text);
		}
		catch (FormatException)
		{
			throw new SPException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "templateId" }));
		}
		FormsService local = FormsService.GetLocal();
		if (guid != Guid.Empty)
		{
			_template = local.FormTemplates.Item(guid);
		}
		if ((SPPersistedObject)(object)_template == (SPPersistedObject)null)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormTemplateNotFound), new object[1] { text }));
		}
		TextTemplateId.Text = ((SPPersistedObject)_template).Id.ToString();
		if (LabelPageTitle != null || LiteralBrowserTitle != null)
		{
			string text2 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(PageTitleFormatId()), new object[1] { Template.GetProperty("Caption") }));
			if (LabelPageTitle != null)
			{
				LabelPageTitle.Text = text2;
			}
			if (LiteralBrowserTitle != null)
			{
				LiteralBrowserTitle.Text = text2;
			}
		}
		if (_labelTemplateCaption != null)
		{
			_labelTemplateCaption.Text = SPHttpUtility.HtmlEncode(Template.GetProperty("Caption"));
		}
		if (_labelStatus != null)
		{
			_labelStatus.Text = SPHttpUtility.HtmlEncode(FormTemplatePropertiesPage.GetStatusString(Template));
		}
		if (_labelUrn != null)
		{
			_labelUrn.Text = SPHttpUtility.HtmlEncode(Template.FormId.ToString());
		}
		if (_labelDescription != null)
		{
			_labelDescription.Text = SPHttpUtility.HtmlEncode(Template.GetProperty("Description"));
		}
		if (_labelCategory != null)
		{
			_labelCategory.Text = SPHttpUtility.HtmlEncode(Template.GetProperty("Category"));
		}
	}

	protected abstract InfoPathResourceManager.Ids PageTitleFormatId();

	private FormTemplate LoadFormTemplate()
	{
		FormsService local = FormsService.GetLocal();
		Guid templateId = new Guid(TextTemplateId.Text);
		return local.FormTemplates.Item(templateId);
	}

	protected void ButtonOkClick(object sender, EventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		CommitData(sender, e);
		HandleFinish();
	}

	protected abstract void CommitData(object sender, EventArgs e);

	internal static string CreateLinkToSolutionStatus(SPSolution solution)
	{
		if ((SPPersistedObject)(object)solution == (SPPersistedObject)null)
		{
			return string.Empty;
		}
		SPSolutionLanguagePack val = ((SPPersistedObjectCollection<SPSolutionLanguagePack>)(object)solution.LanguagePacks)["0"];
		string url = AppendQueryStringParameterToUrl("/_admin/SolutionStatus.aspx", "ItemName", ((SPPersistedObject)val).Parent.Name);
		return SPHttpUtility.NoEncode(AppendQueryStringParameterToUrl(url, "Lcid", val.LocaleId.ToString(CultureInfo.InvariantCulture)));
	}

	private static string AppendQueryStringParameterToUrl(string url, string key, string value)
	{
		url = ((url.IndexOf('?') != -1) ? (url + "&") : (url + "?"));
		url = url + SPHttpUtility.UrlKeyValueEncode(key) + "=" + SPHttpUtility.UrlKeyValueEncode(value);
		return url;
	}
}
