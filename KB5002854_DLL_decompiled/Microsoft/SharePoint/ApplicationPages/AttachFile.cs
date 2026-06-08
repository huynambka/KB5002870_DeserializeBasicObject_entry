using System;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AttachFile : LayoutsPageBase
{
	protected Label InputFileLabel;

	protected HtmlInputFile InputFile;

	protected Label ErrorLabel;

	protected Button btnOk;

	private SPWeb m_web;

	private string m_strSource;

	protected SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				m_web = SPControl.GetContextWeb(((Control)(object)this).Context);
			}
			return m_web;
		}
	}

	protected string SourcePage
	{
		get
		{
			if (m_strSource == null)
			{
				m_strSource = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
				if (m_strSource == null || !SPUtility.RedirectValidate(m_strSource, HttpContext.Current))
				{
					m_strSource = Web.ServerRelativeUrl;
				}
			}
			return m_strSource;
		}
	}

	protected string ItemId
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ItemId");
			if (value == null)
			{
				throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "ItemId" }));
			}
			return value;
		}
	}

	protected string ListId
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ListId");
			if (value == null)
			{
				throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "ListId" }));
			}
			return value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected void btnOk_Click(object sender, EventArgs e)
	{
		//IL_0154: Expected O, but got Unknown
		HttpPostedFile postedFile = InputFile.PostedFile;
		if (postedFile == null)
		{
			ErrorLabel.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("upload_document_file_missing", new object[0]);
			return;
		}
		string text = postedFile.FileName;
		int num = text.LastIndexOf('\\');
		if (num >= 0)
		{
			text = text.Substring(num + 1);
		}
		if (!SPUrlUtility.IsLegalFileName(text) || postedFile.ContentLength <= 0)
		{
			ErrorLabel.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("upload_document_file_invalid", new object[0]);
			return;
		}
		SPList val = null;
		try
		{
			val = Web.Lists[new Guid(ListId)];
		}
		catch (ArgumentException)
		{
			ErrorLabel.Text = SPResource.GetString("ListGone", new object[0]);
			return;
		}
		SPListItem itemById = val.GetItemById(Convert.ToInt32(ItemId));
		string text2 = SPHttpUtility.HtmlEncode(text);
		string text3 = val.RootFolder.ServerRelativeUrl + '/' + text2;
		if (text3.Length > SPGlobal.MAX_FULL_URL_LENGTH)
		{
			ErrorLabel.Text = SPResource.GetString("AttachmentUrlTooLong", new object[0]);
			return;
		}
		bool flag = false;
		try
		{
			byte[] array = new byte[postedFile.ContentLength];
			Stream inputStream = postedFile.InputStream;
			inputStream.Read(array, 0, array.Length);
			itemById.Attachments.AddNow(text, array);
			flag = true;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			if (!string.IsNullOrEmpty(((Exception)(object)ex3).Message))
			{
				ErrorLabel.Text = ((Exception)(object)ex3).Message;
				return;
			}
		}
		if (!flag)
		{
			ErrorLabel.Text = SPResource.GetString("CouldNotUploadFile", new object[1] { postedFile.FileName });
		}
		else if (SPContext.Current != null && SPContext.Current.IsPopUI)
		{
			((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(SourcePage, (SPRedirectFlags)16, ((Control)(object)this).Context);
		}
	}
}
