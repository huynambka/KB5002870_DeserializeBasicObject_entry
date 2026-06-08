using System;
using System.Text;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class RestorePage : BackupAdminPageBase
{
	protected Button BtnOk;

	protected override bool AccessibleBySharePointAdminGroup => false;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Page.IsPostBack)
		{
			BtnOk.Text = SPResource.GetString("BackupUINext", new object[0]);
		}
	}

	protected void RestoreNow_Click(object sender, EventArgs e)
	{
		string text = SPRequestParameterUtility.GetValue<string>(base.Request, "backupselect", (SPRequestParameterSource)1);
		if (!string.IsNullOrEmpty(text) && text.IndexOf(",", StringComparison.OrdinalIgnoreCase) > -1)
		{
			text = text.Split(',')[0];
		}
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "restoremethod");
		string valueCheckType = SPRequestParameterUtility.GetValueCheckType<Guid>(base.Request, "guid");
		string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "dir");
		string value3 = SPRequestParameterUtility.GetValue<string>(base.Request, "prevlocation");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("&guid={0}", SPHttpUtility.UrlKeyValueEncode(valueCheckType));
		if (!string.IsNullOrEmpty(value))
		{
			stringBuilder.AppendFormat("&restoremethod={0}", SPHttpUtility.UrlKeyValueEncode(value));
		}
		stringBuilder.AppendFormat("&dir={0}", SPHttpUtility.UrlKeyValueEncode(value2));
		stringBuilder.AppendFormat("&prevlocation={0}", SPHttpUtility.UrlKeyValueEncode(value3));
		string text2;
		if (string.IsNullOrEmpty(text))
		{
			text2 = "/_admin/Restore.aspx?error=nobackupselect" + stringBuilder.ToString();
			SPUtility.Redirect(text2, (SPRedirectFlags)17, Context);
		}
		text2 = "/_admin/RestoreStep3.aspx?backupselect=" + SPHttpUtility.UrlKeyValueEncode(text) + stringBuilder.ToString();
		string value4 = SPRequestParameterUtility.GetValue(base.Request, "filter", new string[2] { "1", "2" }, StringComparison.Ordinal);
		if (value4 != null)
		{
			text2 = text2 + "&filter=" + value4;
		}
		string value5 = SPRequestParameterUtility.GetValue<string>(base.Request, "CO" + text, (SPRequestParameterSource)1);
		if (!string.IsNullOrEmpty(value5) && value5.Equals(XmlConvert.ToString(value: true)))
		{
			text2 += "&configuration=true";
		}
		if (SPRequestParameterUtility.QueryStringEquals(base.Request, "restore", "1", StringComparison.OrdinalIgnoreCase))
		{
			text2 += "&restore=1";
		}
		SPUtility.Redirect(text2, (SPRedirectFlags)17, Context);
	}

	protected void ChangeBackup_Click(object sender, EventArgs e)
	{
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "dir");
		string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "prevlocation");
		string text = value2 + "?dir=" + SPHttpUtility.UrlKeyValueEncode(value);
		string value3 = SPRequestParameterUtility.GetValue(base.Request, "filter", new string[2] { "1", "2" }, StringComparison.Ordinal);
		if (value3 != null)
		{
			text = text + "&filter=" + value3;
		}
		if (SPRequestParameterUtility.QueryStringEquals(base.Request, "restore", "1", StringComparison.OrdinalIgnoreCase))
		{
			text += "&restore=1";
		}
		SPUtility.Redirect(text, (SPRedirectFlags)17, Context);
	}
}
