using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ManageSubTypes : ProfileAdminPage
{
	private const string js_ConfirmDeleteRule = "ConfirmDeleteRule";

	protected InputFormTextBox txtboxName;

	protected InputFormTextBox txtboxDisplayName;

	protected CheckBoxList removeSubTypesList;

	protected StringValue PageDescription;

	protected InputFormButton btnCreate;

	protected InputFormButton btnRemove;

	private ICollection m_SubtypeCollection;

	private ProfileType m_propProfileType;

	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		btnCreate.Click += ButtonCreate_Click;
		btnRemove.Click += ButtonRemove_Click;
		SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "__ConfirmUserAction__", strConfirmDel());
		btnRemove.Attributes.Add("onclick", "javascript: return " + SPHttpUtility.NoEncode("ConfirmDeleteRule") + "();");
		m_propProfileType = ProfileType.User;
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileType");
		if (value == "Organization")
		{
			m_propProfileType = ProfileType.Organization;
			PageTitle1.LocId = (LocStringId)3842;
			PageHeader1.LocId = (LocStringId)3842;
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			_FillPageData();
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	private void ButtonCreate_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		string text = SPHttpUtility.UrlKeyValueEncode(txtboxName.Text.Trim());
		string displayName = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(txtboxDisplayName.Text.Trim());
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		ProfileSubtypeManager profileSubtypeManager = ProfileSubtypeManager.Get(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
		if (profileSubtypeManager != null && text.Length > 0)
		{
			profileSubtypeManager.CreateSubtype(text, displayName, m_propProfileType);
			_FillPageData();
		}
	}

	private void ButtonRemove_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		ProfileSubtypeManager profileSubtypeManager = ProfileSubtypeManager.Get(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
		if (profileSubtypeManager == null)
		{
			return;
		}
		for (int i = 0; i < removeSubTypesList.Items.Count; i = checked(i + 1))
		{
			if (removeSubTypesList.Items[i].Selected)
			{
				profileSubtypeManager.DeleteSubtype(removeSubTypesList.Items[i].Value);
			}
		}
		_FillPageData();
	}

	private void _FillPageData()
	{
		txtboxName.Text = string.Empty;
		txtboxDisplayName.Text = string.Empty;
		_FillSubtypeCollection();
		_AddSubtypesCheckBoxList();
	}

	private void _FillSubtypeCollection()
	{
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		ProfileSubtypeManager profileSubtypeManager = ProfileSubtypeManager.Get(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
		if (profileSubtypeManager != null)
		{
			m_SubtypeCollection = profileSubtypeManager.GetSubtypesForProfileType(m_propProfileType);
		}
	}

	private void _AddSubtypesCheckBoxList()
	{
		removeSubTypesList.Items.Clear();
		if (m_SubtypeCollection == null)
		{
			_FillSubtypeCollection();
		}
		_AddSubtypesCheckBoxListFromCollection(m_SubtypeCollection);
	}

	private void _AddSubtypesCheckBoxListFromCollection(ICollection collProfileType)
	{
		if (collProfileType == null)
		{
			return;
		}
		foreach (ProfileSubtype item in collProfileType)
		{
			ListItem listItem = new ListItem(item.DisplayName, item.Name);
			listItem.Selected = false;
			removeSubTypesList.Items.Add(listItem);
		}
	}

	private string strConfirmDel()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n                    function ConfirmDeleteRule()\r\n                    {\r\n                        var chkControlId = '" + removeSubTypesList.ClientID + "'\r\n                        var checkboxes = document.getElementById(chkControlId).getElementsByTagName('input');\r\n                        count=0;\r\n                        for(i=0; i<checkboxes.length; i++)\r\n                        {        \r\n                            if(checkboxes[i].checked)\r\n                            {\r\n                                count++;\r\n                            }                        \r\n                        }\r\n                        switch(count)\r\n                        {\r\n                            case 0:\r\n                                return false;\r\n                            case 1:\r\n                                return confirm('" + StringResourceManager.GetString((LocStringId)7843) + "');\r\n                            default:\r\n                                return confirm('" + StringResourceManager.GetString((LocStringId)7844) + "');\r\n                        }\r\n                    }\r\n            ");
		return stringBuilder.ToString();
	}
}
