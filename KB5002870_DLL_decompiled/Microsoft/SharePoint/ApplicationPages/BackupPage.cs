using System;
using System.Text;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class BackupPage : BackupAdminPageBase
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

	protected void BackupNow_Click(object sender, EventArgs e)
	{
		string text = SPRequestParameterUtility.GetValue<string>(base.Request, "backupselect", (SPRequestParameterSource)1);
		if (!string.IsNullOrEmpty(text) && text.IndexOf(",") > -1)
		{
			text = text.Split(',')[0];
		}
		if (string.IsNullOrEmpty(text))
		{
			SPUtility.Redirect("/_admin/Backup.aspx?error=nobackupselect", (SPRedirectFlags)17, Context);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "dir");
		string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "backuptype");
		if (!string.IsNullOrEmpty(value2))
		{
			stringBuilder.AppendFormat("&backuptype={0}", SPHttpUtility.UrlKeyValueEncode(value2));
		}
		if (!string.IsNullOrEmpty(value))
		{
			stringBuilder.AppendFormat("&dir={0}", SPHttpUtility.UrlKeyValueEncode(value));
		}
		string value3 = SPRequestParameterUtility.GetValue<string>(base.Request, "CO" + text, (SPRequestParameterSource)1);
		if (!string.IsNullOrEmpty(value3) && value3.Equals(XmlConvert.ToString(value: true)))
		{
			stringBuilder.AppendFormat("&configuration=true");
		}
		string text2 = "/_admin/StartBackup.aspx?backupselect=" + SPHttpUtility.UrlKeyValueEncode(text) + SPHttpUtility.NoEncode((object)stringBuilder);
		SPUtility.Redirect(text2, (SPRedirectFlags)17, Context);
	}
}
