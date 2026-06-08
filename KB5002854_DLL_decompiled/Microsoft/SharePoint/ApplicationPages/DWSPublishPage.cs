using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class DWSPublishPage : DWSBasePage
{
	protected Label lblPublishBackDescription;

	protected Label lblPublishBackCurrentDoc;

	protected Label lblPublishBackSourceDoc;

	protected Label lblPublishBackConfirmation;

	protected Button PublishBack;

	private void Page_Load(object sender, EventArgs e)
	{
		if (!((Page)(object)this).IsPostBack)
		{
			EnsureInfo();
			EnsureSourceInfo();
			lblPublishBackCurrentDoc.Text = "";
			lblPublishBackSourceDoc.Text = "";
			lblPublishBackConfirmation.Text = "";
			if (SourceWeb == null)
			{
				lblPublishBackDescription.Text = string.Format(SPHttpUtility.HtmlEncode(SPResource.GetString("PublishNoLocation", new object[0])), strLink);
				PublishBack.Enabled = false;
				return;
			}
			if (SourceDoclib == null)
			{
				lblPublishBackDescription.Text = string.Format(SPHttpUtility.HtmlEncode(SPResource.GetString("PublishNoLongerExists", new object[0])), strSrcLink);
				PublishBack.Enabled = false;
				return;
			}
			lblPublishBackDescription.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("PublishDescription", new object[0]));
			lblPublishBackCurrentDoc.Text = string.Format(SPHttpUtility.HtmlEncode(SPResource.GetString("PublishCurrentDoc", new object[0])), strLink);
			lblPublishBackSourceDoc.Text = string.Format(SPHttpUtility.HtmlEncode(SPResource.GetString("PublishSourceDoc", new object[0])), strSrcLink);
			lblPublishBackConfirmation.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("PublishConfirmation", new object[0]));
		}
	}

	public void Ok_Click(object sender, EventArgs e)
	{
		DoPublishBack();
	}

	private void DoPublishBack()
	{
		EnsureInfo();
		EnsureSourceInfo();
		byte[] array = File.OpenBinary();
		string text = null;
		string text2 = null;
		if (SourceFile == null)
		{
			if (strSourceFileName.StartsWith(SourceWeb.ServerRelativeUrl))
			{
				strSourceFileName = strSourceFileName.Substring(SourceWeb.ServerRelativeUrl.Length);
			}
			if (strSourceFileName.StartsWith("/"))
			{
				strSourceFileName = strSourceFileName.Substring(1);
			}
			try
			{
				SourceFile = SourceWeb.Files.Add(strSourceFileName, array);
				SourceDocItem = SourceFile.Item;
				SourceDoclib = SourceDocItem.ParentList;
			}
			catch
			{
			}
		}
		else
		{
			SPFieldCollection fields = SourceDoclib.Fields;
			object[] array2 = new object[((SPBaseCollection)fields).Count];
			for (int i = 0; i < ((SPBaseCollection)fields).Count; i++)
			{
				if (fields[i].ReadOnlyField || fields[i].Hidden || fields[i].FromBaseType)
				{
					array2[i] = null;
				}
				else
				{
					array2[i] = ((SPItem)SourceDocItem)[fields[i].InternalName];
				}
			}
			text = (string)((SPItem)SourceDocItem)["_SourceUrl"];
			text2 = (string)((SPItem)SourceDocItem)["_SharedFileIndex"];
			SourceFile.SaveBinary(array);
			if (!SPKillSwitch.IsActivated(new Guid("E59CA833-7D1A-4EA2-8B6F-6AF7DFAB0573"), "09/05/2016", "Use SPResourcePath KillSwitch"))
			{
				SourceFile = SourceWeb.GetFile(SPResourcePath.FromDecodedUrl(SourceFile.ServerRelativeUrl));
			}
			else
			{
				SourceFile = SourceWeb.GetFile(SourceFile.ServerRelativeUrl);
			}
			SourceDocItem = SourceFile.Item;
			for (int i = 0; i < ((SPBaseCollection)fields).Count; i++)
			{
				if (array2[i] != null)
				{
					((SPItem)SourceDocItem)[fields[i].InternalName] = array2[i];
				}
			}
		}
		CopyWebParts(File, SourceFile, SourceWeb);
		if (text == null || text == "")
		{
			text = " ";
		}
		if (text2 == null || text2 == "")
		{
			text2 = " ";
		}
		((SPItem)SourceDocItem)["_SourceUrl"] = text;
		((SPItem)SourceDocItem)["_SharedFileIndex"] = text2;
		SourceDocItem.SystemUpdate();
		string text3 = SourceWeb.Url + "/" + SourceFile.Url;
		SPUtility.TransferToSuccessPage(SPResource.GetString("PublishSuccess", new object[0]), (string)null, text3, text3);
	}
}
