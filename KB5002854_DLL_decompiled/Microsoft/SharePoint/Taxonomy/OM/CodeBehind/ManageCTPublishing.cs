using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy.OM.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ManageCTPublishing : LayoutsPageBase
{
	private const string confirmSetScriptKey = "ConfirmSet";

	protected InputFormSection actionSection;

	protected RadioButton publishButton;

	protected RadioButton unpublishButton;

	protected RadioButton republishButton;

	protected Literal titleAreaTitle;

	protected Literal labelLastDate;

	protected Button okButton;

	private string currentRedirectUrl;

	private ContentTypePublisher publisher;

	private SPContentType contentType;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)262144;

	protected string CurrentRedirectUrl
	{
		get
		{
			if (string.IsNullOrEmpty(currentRedirectUrl))
			{
				currentRedirectUrl = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
			}
			return currentRedirectUrl;
		}
	}

	private ContentTypePublisher Publisher
	{
		get
		{
			if (publisher == null)
			{
				publisher = new ContentTypePublisher(((UnsecuredLayoutsPageBase)this).Site);
			}
			return publisher;
		}
	}

	private SPContentType CurrentContentType
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			if (contentType == null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ctype");
				SPContentTypeId val = default(SPContentTypeId);
				((SPContentTypeId)(ref val))._002Ector(value);
				contentType = ((UnsecuredLayoutsPageBase)this).Web.ContentTypes[val];
			}
			return contentType;
		}
	}

	protected ManageCTPublishing()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		titleAreaTitle.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("ManageCTPublishPageTitle", CurrentContentType.Name));
		bool flag = ContentTypePublisher.GetAndValidateContentTypeWithDependents(CurrentContentType) == null;
		if (flag)
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ManageCTPublishing), "CTPublishWarning", GetLocalTermSetWarningScript());
		}
		if (Publisher.IsPublished(CurrentContentType))
		{
			unpublishButton.Enabled = true;
			unpublishButton.Checked = false;
			republishButton.Enabled = !flag;
			republishButton.Checked = !flag;
			publishButton.Enabled = false;
			publishButton.Checked = false;
		}
		else
		{
			unpublishButton.Enabled = false;
			unpublishButton.Checked = false;
			republishButton.Enabled = false;
			republishButton.Checked = false;
			publishButton.Enabled = !flag;
			publishButton.Checked = !flag;
		}
		DateTime lastPublishedDate = Publisher.GetLastPublishedDate(CurrentContentType);
		string text = string.Empty;
		if (lastPublishedDate > DateTime.MinValue)
		{
			text = lastPublishedDate.ToString(CultureInfo.CurrentUICulture);
		}
		labelLastDate.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("ManageCTPublishPageLabelLastDate", text));
		if (ContentTypePublisher.IsDocumentSetContentType(CurrentContentType))
		{
			if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, "ConfirmSet"))
			{
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "ConfirmSet", GenerateConfirmScript());
			}
			okButton.OnClientClick = "return ConfirmContentTypeSet();";
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		SPUtility.ValidateFormDigest();
		try
		{
			if (publishButton.Checked && publishButton.Enabled)
			{
				Publisher.Publish(CurrentContentType);
			}
			else if (republishButton.Checked && republishButton.Enabled)
			{
				Publisher.Publish(CurrentContentType);
			}
			else if (unpublishButton.Checked && unpublishButton.Enabled)
			{
				Publisher.Unpublish(CurrentContentType);
			}
			if (string.IsNullOrEmpty(CurrentRedirectUrl))
			{
				SPUtility.Redirect("ManageContentType.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context, "ctype=" + SPHttpUtility.UrlKeyValueEncode(((object)CurrentContentType.Id/*cast due to .constrained prefix*/).ToString()));
			}
			else
			{
				SPUtility.Redirect(CurrentRedirectUrl, (SPRedirectFlags)0, ((Control)(object)this).Context);
			}
		}
		catch (ContentTypeSyndicationException ex)
		{
			ULS.SendTraceTag(1718235764u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "A user failed to publish or unpublish a content type {0}", ex.ToString());
			throw new SPException(ex.Message);
		}
	}

	private static string GetLocalTermSetWarningScript()
	{
		return "\r\n        _spBodyOnLoadFunctionNames.push('ErrorCTContainsLocalTermSet');\r\n        function ErrorCTContainsLocalTermSet()\r\n        {\r\n            alert('" + SPEncode.HtmlEncode(SPEncode.ScriptEncode(Resources.GetFormattedString("ContentTypeContainsLocalTermSets"))) + "');\r\n        }\r\n    ";
	}

	private string GenerateConfirmScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n        function ConfirmContentTypeSet() {\r\n            if(document.getElementById(\"");
		stringBuilder.Append(unpublishButton.ClientID);
		stringBuilder.Append("\").checked) \r\n                return confirm(\"");
		stringBuilder.Append(Resources.GetString("ConfirmUnpublishingContentTypeSet"));
		stringBuilder.Append("\"); \r\n            else\r\n                return confirm(\"");
		stringBuilder.Append(Resources.GetString("ConfirmPublishingContentTypeSet"));
		stringBuilder.Append("\"); \r\n        } \r\n        ");
		return stringBuilder.ToString();
	}
}
