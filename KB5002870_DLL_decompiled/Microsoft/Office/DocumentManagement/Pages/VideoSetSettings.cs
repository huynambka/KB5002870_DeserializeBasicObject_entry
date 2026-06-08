using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.VideoSets;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class VideoSetSettings : LayoutsPageBase
{
	private const string QueryStringKeyList = "List";

	private const string QueryStringKeyContentType = "ctype";

	private const string QueryStringKeySource = "Source";

	private const string EqualSign = "=";

	private const string AndSign = "&";

	private const string SettingsPage = "Settings.aspx";

	protected Label LabelTitle;

	protected CheckBox CheckBoxExtractPreview;

	protected RadioButton RadioButtonAllowExternalVideoYes;

	protected RadioButton RadioButtonAllowExternalVideoNo;

	protected RadioButton RadioButtonPushDownYes;

	protected InputFormSection PushDownSection;

	private SPWeb web;

	private SPList list;

	private SPContentType ctype;

	private VideoSetTemplate videosetTemplate;

	public override string PageToRedirectOnCancel
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ManageContentType.aspx?");
			AppendQueryString(stringBuilder, "ctype", ((object)ctype.Id/*cast due to .constrained prefix*/).ToString(), needAndSign: false);
			if (list != null)
			{
				AppendQueryString(stringBuilder, "List", list.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture), needAndSign: true);
			}
			return stringBuilder.ToString();
		}
	}

	private string PageToRedirectOnOK
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(((UnsecuredLayoutsPageBase)this).PageToRedirectOnCancel);
			string value = ((Page)this).Request.QueryString["Source"];
			if (!string.IsNullOrEmpty(value))
			{
				AppendQueryString(stringBuilder, "Source", value, needAndSign: true);
			}
			return stringBuilder.ToString();
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		web = SPControl.GetContextWeb(((Control)(object)this).Context);
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)4096);
		string text = ((Page)this).Request.QueryString["List"];
		if (!string.IsNullOrEmpty(text))
		{
			list = web.Lists[new Guid(text)];
		}
		string text2 = ((Page)this).Request.QueryString["ctype"];
		if (string.IsNullOrEmpty(text2))
		{
			throw new ArgumentNullException("ctype");
		}
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(text2);
		if (list == null)
		{
			((SPSecurableObject)web).CheckPermissions((SPBasePermissions)2048);
			ctype = web.ContentTypes[val];
		}
		else
		{
			((SPSecurableObject)list).CheckPermissions((SPBasePermissions)2048);
			ctype = list.ContentTypes[val];
		}
		string format = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.VideoSetSettings_Title, CultureInfo.CurrentUICulture);
		LabelTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, format, new object[1] { ctype.Name }));
		((Control)(object)PushDownSection).Visible = list == null;
		videosetTemplate = new VideoSetTemplate(ctype);
		RadioButtonAllowExternalVideoYes.Checked = videosetTemplate.AllowExternalVideo;
		RadioButtonAllowExternalVideoNo.Checked = !videosetTemplate.AllowExternalVideo;
		CheckBoxExtractPreview.Checked = videosetTemplate.AllowExtractPreview;
	}

	protected void BtnOK_Click(object o, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
		}
		if (((Page)this).IsValid)
		{
			bool flag = false;
			flag |= videosetTemplate.AllowExternalVideo ^ RadioButtonAllowExternalVideoYes.Checked;
			flag |= videosetTemplate.AllowExtractPreview ^ CheckBoxExtractPreview.Checked;
			bool flag2 = RadioButtonPushDownYes.Checked & (list == null);
			if (flag || flag2)
			{
				videosetTemplate.AllowExternalVideo = RadioButtonAllowExternalVideoYes.Checked;
				videosetTemplate.AllowExtractPreview = CheckBoxExtractPreview.Checked;
				videosetTemplate.Save();
				videosetTemplate.Update(flag2);
			}
			if (SPUtility.RedirectValidate(PageToRedirectOnOK, ((Control)(object)this).Context))
			{
				SPUtility.Redirect(PageToRedirectOnOK, (SPRedirectFlags)21, ((Control)(object)this).Context);
			}
			else
			{
				SPUtility.Redirect("Settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
			}
		}
	}

	private static void AppendQueryString(StringBuilder sb, string key, string value, bool needAndSign)
	{
		if (needAndSign)
		{
			sb.Append("&");
		}
		sb.Append(key);
		sb.Append("=");
		sb.Append(SPHttpUtility.UrlKeyValueEncode(value));
	}
}
