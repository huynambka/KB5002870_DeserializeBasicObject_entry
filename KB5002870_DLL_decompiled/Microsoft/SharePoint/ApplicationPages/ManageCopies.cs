using System;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageCopies : LayoutsPageBase
{
	private SPFile m_file;

	private SPWeb m_web;

	private string m_pageUrl;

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

	protected string ItemUrl
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ItemUrl");
			if (value == null)
			{
				throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "ItemUrl" }));
			}
			return value;
		}
	}

	protected string FullItemUrl => Web.Url + '/' + File.Url;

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

	protected SPFile File
	{
		get
		{
			if (m_file == null)
			{
				if (!SPKillSwitch.IsActivated(new Guid("E1E122F5-5478-487C-85CA-C05809F0E712"), "09/05/2016", "Use SPResourcePath KillSwitch"))
				{
					m_file = Web.GetFile(SPResourcePath.FromDecodedUrl(ItemUrl));
				}
				else
				{
					m_file = Web.GetFile(ItemUrl);
				}
			}
			return m_file;
		}
	}

	protected string PageUrl => m_pageUrl;

	public string OpenControl
	{
		get
		{
			SPListItem item = File.Item;
			if (item != null && item.DoesUserHavePermissionsForUI((SPBasePermissions)68719476736L))
			{
				string text = "";
				if (((SPItem)item)["HTML_x0020_File_x0020_Type"] != null)
				{
					text = ((SPItem)item)["HTML_x0020_File_x0020_Type"].ToString();
				}
				return SPUtility.MapToControl(Web, File.Url, text);
			}
			return "";
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)File.Item;
		m_pageUrl = SPAlternateUrl.ContextUri.ToString();
		int startIndex = m_pageUrl.IndexOf("managecopies.aspx?");
		string text = Web.ServerRelativeUrl;
		if (!text.EndsWith("/"))
		{
			text += "/";
		}
		m_pageUrl = text + SPUtility.ContextLayoutsFolder + "/" + m_pageUrl.Substring(startIndex);
	}

	protected string EscapeUrl(string url)
	{
		return ((Page)this).Server.UrlEncode(url);
	}

	protected string GetNameForId(int userId)
	{
		try
		{
			SPUser byID = Web.SiteUsers.GetByID(userId);
			return ((SPPrincipal)byID).Name;
		}
		catch (SPException)
		{
			return SPResource.GetString("CopyUserNotInWeb", new object[0]);
		}
	}
}
