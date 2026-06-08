using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class JoinLeaveGroupConfirmPage : WebAdminPageBase
{
	protected Literal LiteralPageTitleJoin;

	protected Literal LiteralPageTitleLeave;

	protected Literal LiteralPageTitleInTitleAreaJoin;

	protected Literal LiteralPageTitleInTitleAreaLeave;

	protected Literal LiteralEmailArchiveOnOtherWeb;

	protected Literal LiteralEmailArchiveNone;

	protected Literal LiteralWelcomeToGroup;

	protected Literal LiteralRemovedFromGroup;

	protected Literal LiteralEmailGroupEmailNone;

	protected Label LabelGroupName;

	protected Label LabelGroupName2;

	protected Label LabelGroupDescription;

	protected HyperLink LnkGroupEmail;

	protected HyperLink LnkEmailArchive;

	protected PlaceHolder PanelGroupEmailSettings;

	private SPGroup m_currentGroup;

	private SPGroup CurrentGroup
	{
		get
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			if (m_currentGroup == null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Group");
				if (string.IsNullOrEmpty(value))
				{
					throw new SPException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "Group" }));
				}
				m_currentGroup = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups[value];
			}
			return m_currentGroup;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		base.OnLoad(e);
		if (!CurrentGroup.AutoAcceptRequestToJoinLeave)
		{
			throw new InvalidOperationException();
		}
		Control[] array = new Control[3] { LiteralPageTitleJoin, LiteralPageTitleInTitleAreaJoin, LiteralWelcomeToGroup };
		Control[] array2 = new Control[3] { LiteralPageTitleLeave, LiteralPageTitleInTitleAreaLeave, LiteralRemovedFromGroup };
		bool flag = SPRequestParameterUtility.QueryStringEquals(((Page)(object)this).Request, "Action", "Join", StringComparison.Ordinal);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Visible = flag;
		}
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j].Visible = !flag;
		}
		Label labelGroupName = LabelGroupName;
		string text = (LabelGroupName2.Text = SPHttpUtility.HtmlEncode(((SPPrincipal)CurrentGroup).Name));
		labelGroupName.Text = text;
		SPFieldMultiLineText val = (SPFieldMultiLineText)((UnsecuredLayoutsPageBase)this).Web.SiteUserInfoList.Fields[SPBuiltInFieldId.Notes];
		object obj = ((SPItem)((UnsecuredLayoutsPageBase)this).Web.SiteUserInfoList.GetItemByIdSelectedFields(((SPMember)CurrentGroup).ID, new string[1] { ((SPField)val).InternalName }))[((SPField)val).InternalName];
		LabelGroupDescription.Text = ((SPField)val).GetFieldValueAsHtml(obj);
		SPIncomingEmailService value = ((SPPersistedObjectCollection<SPService>)(object)((SPPersistedObject)((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication).Farm.Services).GetValue<SPIncomingEmailService>();
		bool flag2 = value.UseDirectoryManagementService && value.DistributionGroupsEnabled;
		PanelGroupEmailSettings.Visible = flag2;
		if (flag2)
		{
			if (!string.IsNullOrEmpty(CurrentGroup.DistributionGroupAlias) && !string.IsNullOrEmpty(value.ServerDisplayAddress))
			{
				string text3 = CurrentGroup.DistributionGroupAlias + "@" + value.ServerDisplayAddress;
				LnkGroupEmail.Visible = true;
				LiteralEmailGroupEmailNone.Visible = false;
				LnkGroupEmail.Text = SPHttpUtility.HtmlEncode(text3);
				LnkGroupEmail.NavigateUrl = "mailto:" + SPHttpUtility.UrlPathEncode(text3, false);
			}
			else
			{
				LnkGroupEmail.Visible = false;
				LiteralEmailGroupEmailNone.Visible = true;
			}
		}
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect("people.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context);
	}
}
