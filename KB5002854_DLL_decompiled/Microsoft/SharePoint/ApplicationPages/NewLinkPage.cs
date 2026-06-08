using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class NewLinkPage : LayoutsPageBase
{
	protected TextBox UrlInput;

	protected HyperLink TitleLabel;

	protected TextBox NameInput;

	public SPDocumentLibrary doclib;

	private string m_folderUrl;

	private SPFolder m_folder;

	private SPList m_list;

	private string CurrentFolderServerRelativeUrl
	{
		get
		{
			if (m_folderUrl == null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "RootFolder");
				if (!string.IsNullOrEmpty(value))
				{
					m_folderUrl = value;
				}
				else
				{
					m_folderUrl = CurrentList.RootFolderUrl;
				}
			}
			return m_folderUrl;
		}
	}

	private SPFolder CurrentFolder
	{
		get
		{
			if (m_folder == null)
			{
				if (!SPKillSwitch.IsActivated(new Guid("C4872F8F-B869-4C34-B50F-3213CE1C79DA"), "09/05/2016", "Use SPResourcePath KillSwitch"))
				{
					m_folder = ((UnsecuredLayoutsPageBase)this).Web.GetFolder(SPResourcePath.FromDecodedUrl(CurrentFolderServerRelativeUrl));
				}
				else
				{
					m_folder = ((UnsecuredLayoutsPageBase)this).Web.GetFolder(CurrentFolderServerRelativeUrl);
				}
			}
			return m_folder;
		}
	}

	private SPList CurrentList
	{
		get
		{
			if (m_list == null)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
				Guid value = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List").Value;
				m_list = contextWeb.Lists[value];
			}
			return m_list;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		ListPageBase.ThrowIfNoListQueryString();
		SPList list = contextWeb.Lists.GetList(SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List").Value, true);
		doclib = (SPDocumentLibrary)list;
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			TitleLabel.Text = SPHttpUtility.HtmlEncode(list.Title);
			TitleLabel.NavigateUrl = SPHttpUtility.UrlPathEncode(list.DefaultViewUrl, true);
		}
	}

	private int numFields_NoTitle(SPContentType type)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		int num = 0;
		foreach (SPField item in (SPBaseCollection)type.Fields)
		{
			SPField val = item;
			if (!val.Hidden && !val.ReadOnlyField && val.Title != "Title" && val.Title != "Content Type")
			{
				num++;
			}
		}
		return num;
	}

	public void onOK(object sender, EventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Invalid comparison between Unknown and I4
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ContentTypeID"));
		SPContentType val2 = CurrentList.ContentTypes[val];
		string path = UrlInput.Text.Trim();
		string text = Path.GetExtension(path).TrimStart(".".ToCharArray());
		SPFolder currentFolder = CurrentFolder;
		SPFileCollection files = currentFolder.Files;
		string text2 = currentFolder.Url + "/" + NameInput.Text + ".aspx";
		string text3 = "<%@ Assembly Name='{0}' %>\r\n                <%@ Register TagPrefix='SharePoint' Namespace='Microsoft.SharePoint.WebControls' Assembly='Microsoft.SharePoint' %>\r\n                <%@ Import Namespace='System.IO' %>\r\n                <%@ Import Namespace='Microsoft.SharePoint' %>\r\n                <%@ Import Namespace='Microsoft.SharePoint.Utilities' %>\r\n                <%@ Import Namespace='Microsoft.SharePoint.WebControls' %>\r\n                <html>\r\n                <head> <meta name='progid' content='SharePoint.Link' /> </head>\r\n                <body>\r\n                <form id='Form1' runat='server'>\r\n                <SharePoint:UrlRedirector id='Redirector1' runat='server' />\r\n                </form>\r\n                </body>\r\n                </html>";
		StringBuilder stringBuilder = new StringBuilder(text3.Length + 400);
		stringBuilder.AppendFormat(text3, typeof(SPDocumentLibrary).Assembly.FullName);
		Hashtable hashtable = new Hashtable();
		hashtable["ContentTypeId"] = ((object)val2.Id/*cast due to .constrained prefix*/).ToString();
		SPFile val3 = files.Add(text2, (Stream)new MemoryStream(new UTF8Encoding().GetBytes(stringBuilder.ToString())), hashtable, false, false);
		SPListItem item = val3.Item;
		((SPItem)item)["URL"] = UrlInput.Text + ", ";
		item.AddIconAndOverlay(string.Empty, text, "linkoverlay.gif");
		item.UpdateOverwriteVersion();
		if (numFields_NoTitle(val2) > 2)
		{
			string text4 = "?Mode=Upload&CheckInComment=&ID=" + ((SPItem)item).ID + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source")) + "&RootFolder=" + SPHttpUtility.UrlKeyValueEncode(currentFolder.ServerRelativeUrl);
			SPUtility.Redirect(CurrentList.Forms[(PAGETYPE)6].ServerRelativeUrl + text4, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
		else
		{
			if ((int)val3.CheckOutType != 2)
			{
				val3.CheckIn("");
			}
			if (SPContext.Current != null && SPContext.Current.IsPopUI)
			{
				((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
				((Control)(object)this).Context.Response.Flush();
				((Control)(object)this).Context.Response.End();
			}
			else
			{
				SPUtility.Redirect("", (SPRedirectFlags)16, ((Control)(object)this).Context);
			}
		}
	}
}
