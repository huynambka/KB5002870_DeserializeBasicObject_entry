using System;
using System.Collections.Specialized;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class EditCopyInformation : LayoutsPageBase
{
	protected TextBox TxtFolder;

	protected TextBox TxtFileName;

	protected RadioButton RadShouldUpdateYes;

	protected RadioButton RadShouldUpdateNo;

	private SPFile m_file;

	private SPWeb m_web;

	private SPCopyDestination m_dest;

	protected string Ext
	{
		get
		{
			if (NewCopy)
			{
				return Path.GetExtension(File.Name);
			}
			return Path.GetExtension(Dest.LeafName);
		}
	}

	protected string NameMinusExt
	{
		get
		{
			if (NewCopy)
			{
				return Path.GetFileNameWithoutExtension(File.Name);
			}
			return Path.GetFileNameWithoutExtension(Dest.LeafName);
		}
	}

	private SPCopyDestination Dest
	{
		get
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			if (m_dest == null)
			{
				foreach (SPCopyDestination item in (SPBaseCollection)File.Item.CopyDestinations)
				{
					SPCopyDestination val = item;
					if (val.Id == CopyId)
					{
						m_dest = val;
						break;
					}
				}
			}
			return m_dest;
		}
	}

	protected bool ShouldUpdate
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			if (Dest == null)
			{
				return false;
			}
			return (int)Dest.Type == 1;
		}
	}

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
				if (!SPKillSwitch.IsActivated(new Guid("75056220-0D0C-46D4-B725-C38589543C39"), "09/05/2016", "Use SPResourcePath KillSwitch"))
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

	protected string ManageSourcePage => SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "MngSourcePage");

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

	private bool Deleting
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["Deleting"];
			return text == "1";
		}
	}

	protected Guid CopyId
	{
		get
		{
			Guid? value = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "CopyId");
			if (!value.HasValue)
			{
				return Guid.Empty;
			}
			return value.Value;
		}
	}

	protected string DestinationUrl
	{
		get
		{
			string text = TxtFileName.Text;
			if (text.EndsWith(Ext))
			{
				text = text.Substring(0, text.Length - Ext.Length);
			}
			string text2 = TxtFolder.Text + "/" + text + Ext;
			return SPHttpUtility.UrlPathDecode(text2, false);
		}
	}

	protected bool NewCopy
	{
		get
		{
			_ = CopyId;
			return CopyId == Guid.Empty;
		}
	}

	protected void BtnEditCopyInfoOk_Click(object sender, EventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		SPUtility.EnsureAuthentication();
		if (!NewCopy)
		{
			foreach (SPCopyDestination item in (SPBaseCollection)File.Item.CopyDestinations)
			{
				SPCopyDestination val = item;
				if (val.Id == CopyId)
				{
					val.Url = DestinationUrl;
					val.Type = (SPCopyDestinationType)(RadShouldUpdateYes.Checked ? 1 : 2);
					break;
				}
			}
		}
		else
		{
			File.Item.CopyDestinations.Add(DestinationUrl, (SPCopyDestinationType)(RadShouldUpdateYes.Checked ? 1 : 2), "");
		}
		((SPItem)File.Item).Update();
		NavigateAway();
	}

	protected override void OnLoad(EventArgs args)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Invalid comparison between Unknown and I4
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Invalid comparison between Unknown and I4
		((LayoutsPageBase)this).OnLoad(args);
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)File.Item;
		if (((Page)this).IsPostBack)
		{
			if (Deleting)
			{
				File.Item.CopyDestinations.Remove(CopyId);
				((SPItem)File.Item).Update();
				NavigateAway();
			}
		}
		else if (NewCopy)
		{
			TxtFolder.Text = Web.Url;
			TxtFileName.Text = NameMinusExt;
			RadShouldUpdateYes.Checked = true;
			RadShouldUpdateNo.Checked = false;
		}
		else
		{
			TxtFolder.Text = Dest.FolderUrl;
			TxtFileName.Text = NameMinusExt;
			RadShouldUpdateYes.Checked = (int)Dest.Type == 1;
			RadShouldUpdateNo.Checked = (int)Dest.Type != 1;
		}
	}

	private void NavigateAway()
	{
		SPUtility.Redirect("managecopies.aspx?ItemUrl=" + SPHttpUtility.UrlKeyValueEncode(ItemUrl) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(ManageSourcePage), (SPRedirectFlags)21, ((Control)(object)this).Context);
	}
}
