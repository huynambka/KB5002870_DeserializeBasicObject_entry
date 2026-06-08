using System;
using System.Collections.Specialized;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class UpdateCopies : LayoutsPageBase
{
	private string m_strSourceUrl;

	private string m_strSource;

	private SPWeb m_web;

	private SPFile m_file;

	protected Button BtnCopyOk;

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
				if (!SPKillSwitch.IsActivated(new Guid("8F8439D5-3CC4-438E-BAC3-BAF689FD8E20"), "09/05/2016", "Use SPResourcePath KillSwitch"))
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

	protected int CopiesToUpdateCount
	{
		get
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Invalid comparison between I4 and Unknown
			int num = 0;
			foreach (SPCopyDestination item in (SPBaseCollection)File.Item.CopyDestinations)
			{
				SPCopyDestination val = item;
				if (1 == (int)val.Type)
				{
					num++;
				}
			}
			return num;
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

	private bool DoCopy
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["DoCopy"];
			return text == "1";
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

	protected string FullSourceUrl => Web.Url + '/' + File.Url;

	protected bool CheckedOutToLocal => (int)File.CheckOutType == 1;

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
		if (!((Page)this).IsPostBack && CopiesToUpdateCount == 0)
		{
			BtnCopyOk.Enabled = false;
		}
	}

	protected void BtnCopyOk_Click(object sender, EventArgs e)
	{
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
			((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(Web.ServerRelativeUrl, (SPRedirectFlags)16, ((Control)(object)this).Context);
		}
	}
}
