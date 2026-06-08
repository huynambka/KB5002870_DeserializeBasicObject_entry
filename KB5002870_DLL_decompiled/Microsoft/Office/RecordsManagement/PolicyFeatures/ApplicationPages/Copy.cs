using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

public class Copy : LayoutsPageBase
{
	protected TextBox TxtFolder;

	protected TextBox TxtFileName;

	protected CheckBox ChkAlertMe;

	protected RadioButton RadShouldUpdateYes;

	protected RadioButton RadShouldUpdateNo;

	private string m_strSourceUrl;

	private string m_strSource;

	private SPWeb m_spWeb;

	private SPFile m_spFile;

	private SPList m_spList;

	private bool m_fSetList;

	protected Literal PageTitleLabel1;

	private static readonly Guid decodeUrlKillSwitch = new Guid("A294113B-AE42-4840-A35E-77B74AB77A63");

	protected SPWeb Web
	{
		get
		{
			if (m_spWeb == null)
			{
				m_spWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
			}
			return m_spWeb;
		}
	}

	protected SPFile File
	{
		get
		{
			if (m_spFile == null)
			{
				if (!SPKillSwitch.IsActivated(decodeUrlKillSwitch, "10/17/2016", "use decodedUrl for copy.aspx"))
				{
					m_spFile = Web.GetFile(SPResourcePath.FromDecodedUrl(SourceUrl));
				}
				else
				{
					m_spFile = Web.GetFile(SourceUrl);
				}
			}
			return m_spFile;
		}
	}

	private SPList List
	{
		get
		{
			if (!m_fSetList)
			{
				if (File.InDocumentLibrary)
				{
					Guid containingDocumentLibrary = File.ParentFolder.ContainingDocumentLibrary;
					m_spList = Web.Lists[containingDocumentLibrary];
				}
				m_fSetList = true;
			}
			return m_spList;
		}
	}

	protected string SourcePage
	{
		get
		{
			if (m_strSource == null)
			{
				m_strSource = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
				if (m_strSource == null)
				{
					m_strSource = Web.Url;
				}
			}
			return m_strSource;
		}
	}

	protected string FolderUrl
	{
		get
		{
			if (m_strSource == null)
			{
				m_strSource = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "FldUrl");
				if (m_strSource == null)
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

	protected string FileExt => Path.GetExtension(File.Name);

	protected string FileNameMinusExt => Path.GetFileNameWithoutExtension(File.Name);

	protected string DestinationUrl
	{
		get
		{
			string text = TxtFileName.Text;
			if (text.EndsWith(FileExt))
			{
				text = text.Substring(0, text.Length - FileExt.Length);
			}
			string text2 = TxtFolder.Text + "/" + text + FileExt;
			return SPHttpUtility.UrlPathDecode(text2, false);
		}
	}

	private bool DoCopy
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["DoCopy"];
			return text == "1";
		}
	}

	public string OpenControl
	{
		get
		{
			SPListItem item = File.Item;
			if (item != null && ((SPSecurableObject)item).DoesUserHavePermissions((SPBasePermissions)68719476736L))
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

	private string DestUrls
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			return nameValueCollection["DestUrls"];
		}
	}

	protected bool HasEditPermsOnItem => ((SPSecurableObject)File.Item).DoesUserHavePermissions((SPBasePermissions)4);

	protected bool CheckedOutToLocal => (int)File.CheckOutType == 1;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SetControlDefaults();
	}

	protected virtual void SetControlDefaults()
	{
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)File.Item;
		if (!((Page)this).IsPostBack)
		{
			TxtFolder.Text = FolderUrl;
			TxtFileName.Text = FileNameMinusExt;
			RadShouldUpdateNo.Checked = true;
			RadShouldUpdateYes.Checked = false;
			ChkAlertMe.Checked = false;
		}
	}

	protected void BtnCopyOk_Click(object sender, EventArgs e)
	{
		SPUtility.EnsureAuthentication();
		SPListItem item = File.Item;
		if (HasEditPermsOnItem)
		{
			try
			{
				item.CopyDestinations.Add(DestinationUrl, (SPCopyDestinationType)(RadShouldUpdateYes.Checked ? 1 : 2), "");
				item.UpdateOverwriteVersion();
			}
			catch (SPException)
			{
			}
		}
		if (ChkAlertMe.Checked)
		{
			SPAlert val = Web.CurrentUser.Alerts.Add();
			val.AlertType = (SPAlertType)1;
			val.Item = File.Item;
			val.EventType = (SPEventType)2;
			val.Title = List.Title + ": ";
			val.Title += FileNameMinusExt;
			val.AlertFrequency = (SPAlertFrequency)0;
			val.AlertTemplate = List.AlertTemplate;
			val.Update();
		}
		if (DoCopy)
		{
			string text = ((Web.ServerRelativeUrl == "/") ? "" : Web.ServerRelativeUrl);
			text = text + "/" + SPUtility.GetLayoutsFolder(Web) + "/copyresults.aspx?";
			text += SPHttpUtility.UrlKeyValueEncode("Source", SourcePage);
			text += "&";
			text += SPHttpUtility.UrlKeyValueEncode("SourceUrl", SourceUrl);
			text += "&";
			text += SPHttpUtility.UrlKeyValueEncode("DestUrls", DestUrls);
			SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
		else if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			((Control)(object)this).Page.Response.Clear();
			((Control)(object)this).Page.Response.Write(string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\">window.frameElement.commonModalDialogClose(1, null);</script>"));
			((Control)(object)this).Page.Response.End();
		}
		else
		{
			SPUtility.Redirect(Web.Url, (SPRedirectFlags)16, ((Control)(object)this).Context);
		}
	}
}
