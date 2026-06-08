using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ServiceApplicationDeletePage : GlobalAdminPageBase
{
	private const string ApplicationDeletedResult = "app";

	private const string ProxyDeletedResult = "proxy";

	protected Literal pageTitle;

	protected Literal itemListText;

	protected Literal itemList;

	protected Literal warningText;

	protected CheckBox deleteDataCheckBox;

	protected CheckBox deleteCloudSSACheckBox;

	protected Literal descriptionText;

	protected Button okButton;

	private SPPersistedObject m_TargetObject;

	protected override void OnInit(EventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((DialogMaster)Page.Master).OkButton.Click += OkButton_Click;
		deleteDataCheckBox.Focus();
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		deleteCloudSSACheckBox.Visible = false;
		warningText.Visible = false;
		switch (base.Request["result"])
		{
		case "app":
			SuccessPopupPage.Transfer(Context, AdminUtil.GetResource("ServiceApplicationDelete_Title_Text"), AdminUtil.GetResource("ServiceApplicationDelete_Subtitle_Text"), AdminUtil.GetResource("ServiceApplicationDelete_Success_Text"));
			break;
		case "proxy":
			SuccessPopupPage.Transfer(Context, AdminUtil.GetResource("ServiceApplicationProxyDelete_Title_Text"), AdminUtil.GetResource("ServiceApplicationProxyDelete_Subtitle_Text"), AdminUtil.GetResource("ServiceApplicationProxyDelete_Success_Text"));
			break;
		default:
			SPUtility.TransferToErrorPage("Error!");
			break;
		case null:
			break;
		}
		Guid guid = new Guid(base.Request["id"]);
		m_TargetObject = SPFarm.Local.GetObject(guid);
		if (m_TargetObject is SPServiceApplication)
		{
			pageTitle.Text = AdminUtil.GetResource("ServiceApplicationDelete_Title_Text");
			itemListText.Text = AdminUtil.GetResource("ServiceApplicationDelete_ItemList_Text");
			deleteDataCheckBox.Text = AdminUtil.GetResource("ServiceApplicationDelete_CheckBox_Text");
			descriptionText.Text = AdminUtil.GetResource("ServiceApplicationDelete_Description_Text");
			SPPersistedObject targetObject = m_TargetObject;
			SearchServiceApplication val = (SearchServiceApplication)(object)((targetObject is SearchServiceApplication) ? targetObject : null);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)val && val.CloudIndex)
			{
				deleteCloudSSACheckBox.Visible = true;
				deleteCloudSSACheckBox.Text = AdminUtil.GetResource("ServiceApplicationDelete_CloudSSACheckBox_Text");
			}
		}
		else
		{
			if (!(m_TargetObject is SPServiceApplicationProxy))
			{
				throw new InvalidOperationException("Object not found.");
			}
			pageTitle.Text = AdminUtil.GetResource("ServiceApplicationProxyDelete_Title_Text");
			itemListText.Text = AdminUtil.GetResource("ServiceApplicationProxyDelete_ItemList_Text");
			deleteDataCheckBox.Text = AdminUtil.GetResource("ServiceApplicationProxyDelete_CheckBox_Text");
			descriptionText.Text = AdminUtil.GetResource("ServiceApplicationProxyDelete_Description_Text");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<ul>");
		stringBuilder.Append(" <li>");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(m_TargetObject.DisplayName));
		stringBuilder.AppendLine("</li>");
		stringBuilder.AppendLine("</ul>");
		itemList.Text = stringBuilder.ToString();
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		bool flag = deleteDataCheckBox.Checked;
		warningText.Visible = false;
		if (deleteCloudSSACheckBox.Visible && !deleteCloudSSACheckBox.Checked)
		{
			warningText.Text = AdminUtil.GetResource("ServiceApplicationProxyDelete_WanrningCloudSSACheckBox_Text");
			warningText.Visible = true;
			deleteCloudSSACheckBox.Focus();
			return;
		}
		SPLongOperation val = new SPLongOperation((Page)this);
		try
		{
			val.Begin();
			SPPersistedObject targetObject = m_TargetObject;
			SPServiceApplication val2 = (SPServiceApplication)(object)((targetObject is SPServiceApplication) ? targetObject : null);
			string text;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)val2)
			{
				SPFarm localOrThrow = SPFarm.LocalOrThrow;
				foreach (SPServiceProxy item in (SPPersistedObjectCollection<SPServiceProxy>)(object)localOrThrow.ServiceProxies)
				{
					foreach (SPServiceApplicationProxy item2 in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)item.ApplicationProxies)
					{
						if (val2.IsConnected(item2))
						{
							item2.Unprovision(flag);
							((SPPersistedObject)item2).Delete();
						}
					}
				}
				val2.Unprovision(flag);
				((SPPersistedObject)val2).Delete();
				text = "app";
			}
			else
			{
				SPPersistedObject targetObject2 = m_TargetObject;
				SPServiceApplicationProxy val3 = (SPServiceApplicationProxy)(object)((targetObject2 is SPServiceApplicationProxy) ? targetObject2 : null);
				if (!((SPPersistedObject)null != (SPPersistedObject)(object)val3))
				{
					throw new InvalidOperationException();
				}
				val3.Unprovision(flag);
				((SPPersistedObject)val3).Delete();
				text = "proxy";
			}
			val.End("/_admin/ServiceApplicationDelete.aspx", (SPRedirectFlags)17, Context, "result=" + text);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
