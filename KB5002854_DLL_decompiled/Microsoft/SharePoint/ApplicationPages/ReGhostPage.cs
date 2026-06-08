using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ReGhostPage : LayoutsPageBase
{
	protected TextBox TxtUrl;

	protected RadioButton ResetOnePage;

	protected RadioButton ResetAllPages;

	protected CustomValidator ValidTxtUrl;

	protected Button BtnReset;

	private bool m_permCheckOnItem;

	private SPFile m_file;

	private SPFile File
	{
		get
		{
			if (m_file == null)
			{
				try
				{
					if (!SPKillSwitch.IsActivated(new Guid("EF15B1F7-87C1-403D-9109-2C6B0DAF746A"), "09/05/2016", "Use SPResourcePath KillSwitch"))
					{
						m_file = ((UnsecuredLayoutsPageBase)this).Web.GetFile(SPResourcePath.FromDecodedUrl(TxtUrl.Text));
					}
					else
					{
						m_file = ((UnsecuredLayoutsPageBase)this).Web.GetFile(TxtUrl.Text);
					}
				}
				catch
				{
				}
			}
			return m_file;
		}
	}

	protected override SPBasePermissions RightsRequired
	{
		get
		{
			if (!m_permCheckOnItem)
			{
				return (SPBasePermissions)1073741824;
			}
			return (SPBasePermissions)4;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).RequiresHighReliability = true;
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Page)this).IsPostBack)
		{
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Url")))
			{
				TxtUrl.Text = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Url");
				ResetOnePage.Checked = true;
				ResetAllPages.Checked = false;
			}
			BtnReset.Enabled = !((UnsecuredLayoutsPageBase)this).Site.ReadOnly;
		}
		if (!ResetOnePage.Checked || string.IsNullOrEmpty(TxtUrl.Text))
		{
			return;
		}
		SPFile file = File;
		if (file != null && file.Exists)
		{
			try
			{
				SPListItem item = file.Item;
				((LayoutsPageBase)this).PageTargetSecurableObject = (SPSecurableObject)(object)item;
				m_permCheckOnItem = true;
			}
			catch (SPException)
			{
			}
		}
	}

	public override void Validate()
	{
		ValidTxtUrl.Enabled = ResetOnePage.Checked;
		((Page)this).Validate();
	}

	protected void FileUrlValidation(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = File != null && File.Exists;
	}

	protected void BtnResetClicked(object sender, EventArgs e)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		if (((Page)this).IsValid)
		{
			if (ResetOnePage.Checked)
			{
				File.RevertContentStream();
				SPUtility.Redirect("settings.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context);
				return;
			}
			SPLongOperation val = new SPLongOperation((Page)(object)this);
			val.Begin();
			((UnsecuredLayoutsPageBase)this).Web.RevertAllDocumentContentStreams();
			val.End("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context, (string)null);
		}
	}
}
