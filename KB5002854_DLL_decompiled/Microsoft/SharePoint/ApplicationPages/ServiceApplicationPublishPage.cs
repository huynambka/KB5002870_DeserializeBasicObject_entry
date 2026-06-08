using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ServiceApplicationPublishPage : GlobalAdminPageBase
{
	protected InputFormControl connectionTypeInputForm;

	protected DropDownList connectionTypeSelector;

	protected CheckBox publishCheckBox;

	protected Label publishedUrlLabel;

	protected TextBox publishDescriptionTextBox;

	protected TextBox helpUrlTextBox;

	protected InputFormSection connectionTypeSection;

	protected InputFormSection publishServiceApplicationSection;

	protected InputFormSection trustedFarmsSection;

	protected InputFormSection infoLinkSection;

	protected InputFormSection descriptionSection;

	protected InputFormCustomValidator UrlValidator;

	private ISharedServiceApplication m_ServiceApplication;

	protected virtual void ValidateUrl(object sender, ServerValidateEventArgs e)
	{
		string text = helpUrlTextBox.Text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			e.IsValid = true;
			return;
		}
		bool flag = false;
		string errorMessage = string.Empty;
		if (Uri.TryCreate(text, UriKind.Absolute, out var result))
		{
			flag = true;
		}
		else
		{
			text = "http://" + text;
			if (Uri.TryCreate(text, UriKind.Absolute, out result))
			{
				flag = true;
			}
			else
			{
				errorMessage = SPResource.GetString("ServiceApplicationPublish_InvalidUrl", new object[0]);
			}
		}
		if (flag)
		{
			helpUrlTextBox.Text = result.AbsoluteUri;
		}
		e.IsValid = flag;
		((BaseValidator)(object)UrlValidator).ErrorMessage = errorMessage;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		base.OnInit(e);
		((DialogMaster)Page.Master).OkButton.Click += OkButton_Click;
		connectionTypeSelector.Focus();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		Guid guid = new Guid(base.Request["id"]);
		ref ISharedServiceApplication serviceApplication = ref m_ServiceApplication;
		SPPersistedObject obj = SPFarm.Local.GetObject(guid);
		serviceApplication = (ISharedServiceApplication)(object)((obj is ISharedServiceApplication) ? obj : null);
		if (m_ServiceApplication == null)
		{
			throw new InvalidOperationException("Shared service application not found.");
		}
		bool shared = m_ServiceApplication.Shared;
		bool flag = true;
		try
		{
			m_ServiceApplication.Shared = true;
		}
		catch (NotImplementedException)
		{
			flag = false;
		}
		finally
		{
			if (flag)
			{
				m_ServiceApplication.Shared = shared;
			}
		}
		if (!flag)
		{
			((Control)(object)publishServiceApplicationSection).Visible = false;
			((Control)(object)trustedFarmsSection).Visible = false;
			((Control)(object)infoLinkSection).Visible = false;
			((Control)(object)descriptionSection).Visible = false;
		}
		if (!base.IsPostBack)
		{
			if (m_ServiceApplication is SPIisWebServiceApplication)
			{
				PopulateEndpointList();
			}
			else
			{
				((Control)(object)connectionTypeInputForm).Visible = false;
			}
			publishCheckBox.Checked = m_ServiceApplication.Shared;
			publishedUrlLabel.Text = ((m_ServiceApplication.Uri == null) ? string.Empty : m_ServiceApplication.Uri.ToString());
			publishDescriptionTextBox.Text = m_ServiceApplication.Comments;
			string text = string.Empty;
			if (null != m_ServiceApplication.TermsOfServiceUri)
			{
				text = m_ServiceApplication.TermsOfServiceUri.ToString();
			}
			helpUrlTextBox.Text = text;
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (base.IsValid)
		{
			if (m_ServiceApplication is SPIisWebServiceApplication && ((Control)(object)connectionTypeInputForm).Visible)
			{
				SetSelectedEndpoint();
			}
			if (m_ServiceApplication.Shared != publishCheckBox.Checked)
			{
				m_ServiceApplication.Shared = publishCheckBox.Checked;
			}
			m_ServiceApplication.Comments = publishDescriptionTextBox.Text;
			Uri termsOfServiceUri = null;
			if (!string.IsNullOrEmpty(helpUrlTextBox.Text.Trim()))
			{
				termsOfServiceUri = new Uri(helpUrlTextBox.Text);
			}
			m_ServiceApplication.TermsOfServiceUri = termsOfServiceUri;
			((SPPersistedObject)m_ServiceApplication).Update();
			CommitPopup(this);
		}
	}

	private void PopulateEndpointList()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		SortedList<string, ListItem> sortedList = new SortedList<string, ListItem>(StringComparer.OrdinalIgnoreCase);
		foreach (SPIisWebServiceEndpoint endpoint in m_ServiceApplication.Endpoints)
		{
			SPIisWebServiceEndpoint val = endpoint;
			string text = ((SPPersistedObject)val).DisplayName;
			if (string.IsNullOrEmpty(text))
			{
				text = AdminUtil.GetResource("ServiceApplicationPublish_DefaultEndpoint_Text");
			}
			ListItem value = new ListItem(text, ((SPPersistedObject)val).Name);
			sortedList.Add(text, value);
		}
		ListItemCollection items = connectionTypeSelector.Items;
		foreach (KeyValuePair<string, ListItem> item in sortedList)
		{
			items.Add(item.Value);
		}
		if (items.Count > 0)
		{
			connectionTypeSelector.SelectedIndex = 0;
			SPIisWebServiceEndpoint val2 = (SPIisWebServiceEndpoint)m_ServiceApplication.DefaultEndpoint;
			if (!((SPPersistedObject)null != (SPPersistedObject)(object)val2))
			{
				return;
			}
			for (int i = 0; i < items.Count; i++)
			{
				if (string.Equals(items[i].Value, ((SPPersistedObject)val2).Name, StringComparison.OrdinalIgnoreCase))
				{
					connectionTypeSelector.SelectedIndex = i;
					break;
				}
			}
		}
		else
		{
			((Control)(object)connectionTypeInputForm).Visible = false;
		}
	}

	private void SetSelectedEndpoint()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		ListItem selectedItem = connectionTypeSelector.SelectedItem;
		if (selectedItem != null)
		{
			string value = selectedItem.Value;
			SPIisWebServiceApplication val = (SPIisWebServiceApplication)m_ServiceApplication;
			SPIisWebServiceEndpointCollection val2 = new SPIisWebServiceEndpointCollection(val);
			SPIisWebServiceEndpoint value2 = ((SPPersistedObjectCollection<SPIisWebServiceEndpoint>)(object)val2).GetValue<SPIisWebServiceEndpoint>(value);
			if ((SPPersistedObject)null == (SPPersistedObject)(object)value2)
			{
				throw new InvalidOperationException();
			}
			val.DefaultEndpoint = value2;
		}
	}

	private static void CommitPopup(Page page)
	{
		if (page == null)
		{
			throw new ArgumentNullException("page");
		}
		page.Response.Clear();
		page.Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
		page.Response.End();
	}
}
