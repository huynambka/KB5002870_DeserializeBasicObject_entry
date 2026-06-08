using System;
using System.Collections;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class CopyResults : LayoutsPageBase
{
	protected class CopyServer
	{
		public string Url;

		public ArrayList Attempts;

		public bool Finished;

		public CopyServer(string url)
		{
			Url = url;
			Attempts = new ArrayList();
		}
	}

	protected class CopyAttempt
	{
		public string Url;

		public string ErrorMessage;

		public bool Finished;
	}

	protected const int TP_E_COPY_TARGET_INVALID = -2130575221;

	protected internal const int TP_E_COPY_TARGET_MWS = -2130575198;

	protected const int TP_E_COPY_SOURCE_INVALID = -2130575220;

	protected const int TP_E_INVALIDURLVALUE = -2130575328;

	protected const int TP_E_COPY_DESTINATION_CHECKED_OUT = -2130575216;

	protected ToolBarButton done;

	protected ToolBarButton space;

	private string m_strSourceUrl;

	private string m_strSource;

	private SPWeb m_web;

	private SPFile m_file;

	private string m_pageDescription;

	private ArrayList m_servers;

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

	protected SPFile File
	{
		get
		{
			if (m_file == null)
			{
				if (!SPKillSwitch.IsActivated(new Guid("8268C6A3-503E-4F3F-B1C2-ED29D5F7E1E1"), "09/05/2016", "Use SPResourcePath KillSwitch"))
				{
					m_file = Web.GetFile(SPResourcePath.FromDecodedUrl(SourceUrl));
				}
				else
				{
					m_file = Web.GetFile(SourceUrl);
				}
			}
			return m_file;
		}
	}

	protected string FullItemUrl => Web.Url + "/" + File.Url;

	protected string SourcePage
	{
		get
		{
			if (m_strSource == null)
			{
				m_strSource = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
				if (m_strSource == null || !SPUtility.RedirectValidate(m_strSource, HttpContext.Current))
				{
					m_strSource = Web.Url;
				}
			}
			return m_strSource;
		}
	}

	protected string SourceUrl
	{
		get
		{
			if (m_strSourceUrl == null)
			{
				m_strSourceUrl = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SourceUrl");
				if (m_strSourceUrl == null)
				{
					throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "SourceUrl" }));
				}
			}
			return m_strSourceUrl;
		}
	}

	protected string FullSourceUrl => Web.Url + '/' + File.Url;

	protected ArrayList CopyServers => m_servers;

	protected string PageDescription => m_pageDescription;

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

	protected string RemoveDashesFromGuid(Guid id)
	{
		string[] array = id.ToString().Split('-');
		string text = "";
		for (int i = 0; i < array.Length; i++)
		{
			text += array[i];
		}
		return text;
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)File.Item;
		Hashtable hashtable = new Hashtable();
		m_servers = new ArrayList();
		NameValueCollection nameValueCollection = ((Page)this).Request.Params;
		string text = nameValueCollection["DestUrls"];
		string[] array = text.Split('|');
		string[] array2 = array;
		foreach (string url in array2)
		{
			string serverUrlPart = GetServerUrlPart(url);
			CopyServer copyServer = (CopyServer)hashtable[serverUrlPart];
			if (copyServer == null)
			{
				hashtable[serverUrlPart] = new CopyServer(serverUrlPart);
				copyServer = (CopyServer)hashtable[serverUrlPart];
				m_servers.Add(copyServer);
			}
			CopyAttempt copyAttempt = new CopyAttempt();
			copyAttempt.Url = url;
			copyServer.Attempts.Add(copyAttempt);
		}
		((Control)(object)done).Visible = ((Page)this).IsPostBack;
		((Control)(object)space).Visible = !((Page)this).IsPostBack;
		if (((Page)this).IsPostBack)
		{
			m_pageDescription = SPResource.GetString("CopyResultsPageDescription2", new object[0]);
			return;
		}
		m_pageDescription = SPResource.GetString("CopyResultsPageDescription1", new object[1] { FullItemUrl });
	}

	protected void BtnCopyOk_Click(object sender, EventArgs e)
	{
		//IL_00cb: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		SPUtility.EnsureAuthentication();
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		Web.AllowUnsafeUpdates = true;
		foreach (CopyServer server in m_servers)
		{
			server.Finished = true;
			foreach (CopyAttempt attempt in server.Attempts)
			{
				try
				{
					SPException ex = new SPException(SPResource.GetString("CopyDestinationInvalid", new object[0]), -2130575221);
					try
					{
						if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, attempt.Url))
						{
							throw ex;
						}
					}
					catch (NullReferenceException)
					{
						throw ex;
					}
					File.Item.CopyTo(attempt.Url);
				}
				catch (SPException ex3)
				{
					SPException ex4 = ex3;
					attempt.Finished = false;
					server.Finished = false;
					if (ex4.ErrorCode == -2130575220)
					{
						attempt.ErrorMessage = SPResource.GetString("CopyResultsSourceInvalid", new object[0]);
					}
					else if (ex4.ErrorCode == -2130575221)
					{
						attempt.ErrorMessage = SPResource.GetString("CopyResultsDestinationInvalid", new object[0]);
					}
					else if (ex4.ErrorCode == -2130575198)
					{
						attempt.ErrorMessage = SPResource.GetString("CopyResultsDestinationMWS", new object[0]);
					}
					else if (ex4.ErrorCode == -2130575328)
					{
						attempt.ErrorMessage = SPResource.GetString("CopyResultsUrlInvalid", new object[0]);
					}
					else if (ex4.ErrorCode == -2130575216)
					{
						attempt.ErrorMessage = SPResource.GetString("CopyResultsDestinationCheckedOut", new object[0]);
					}
					else if (ex4.ErrorCode == -2130575162 || ex4.ErrorCode == -2130575163 || ex4.ErrorCode == -2130575161)
					{
						attempt.ErrorMessage = SPResource.GetString("ListDataValidationFailedDocumentCheckedOut", new object[0]);
					}
					else
					{
						attempt.ErrorMessage = SPResource.GetString(((Exception)(object)ex4).Message, new object[0]);
					}
					continue;
				}
				catch (Exception ex5)
				{
					attempt.ErrorMessage = ex5.Message;
					continue;
				}
				attempt.Finished = true;
				attempt.ErrorMessage = SPResource.GetString("CopyResultsSuccess", new object[0]);
			}
		}
	}

	private string GetServerUrlPart(string url)
	{
		Regex regex = new Regex("^(?<1>http(s){0,1}://[^/]*)");
		Match match = regex.Match(url);
		return match.Groups[1].ToString();
	}

	protected string GetNonServerUrlPartAndCrumbs(string url)
	{
		Regex regex = new Regex("^http(s){0,1}://[^/]*(?<1>/(.)*)$");
		Match match = regex.Match(url);
		return "..." + match.Groups[1].ToString();
	}
}
