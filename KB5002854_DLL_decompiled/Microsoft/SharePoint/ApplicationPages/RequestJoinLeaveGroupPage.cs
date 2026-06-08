using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RequestJoinLeaveGroupPage : WebAdminPageBase
{
	protected Literal LiteralPageTitleJoin;

	protected Literal LiteralPageTitleLeave;

	protected Literal LiteralPageTitleInTitleAreaJoin;

	protected Literal LiteralPageTitleInTitleAreaLeave;

	protected Literal LiteralToJoinGroup;

	protected Literal LiteralToLeaveGroup;

	protected Label LabelGroupName;

	protected Label LabelGroupName2;

	protected Label LabelGroupDescription;

	protected Label LabelCurrentUser;

	protected PlaceHolder PanelPageWarning;

	protected Button BtnSubmit;

	protected TextBox TxtRequestMessage;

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

	protected bool IsJoinAction
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["IsJoinAction"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			((Control)(object)this).ViewState["IsJoinAction"] = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		base.OnLoad(e);
		if (!CurrentGroup.AllowRequestToJoinLeave)
		{
			throw new InvalidOperationException();
		}
		if (!SPUtility.IsEmailServerSet(((UnsecuredLayoutsPageBase)this).Web))
		{
			throw new SPException(SPResource.GetString("RequestJoinLeaveGroupEmailServerSettingsInvalid", new object[0]));
		}
		if (!((Page)(object)this).IsPostBack)
		{
			Control[] array = new Control[3] { LiteralPageTitleJoin, LiteralPageTitleInTitleAreaJoin, LiteralToJoinGroup };
			Control[] array2 = new Control[3] { LiteralPageTitleLeave, LiteralPageTitleInTitleAreaLeave, LiteralToLeaveGroup };
			SPUser currentUser = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser;
			bool flag = (IsJoinAction = !CurrentGroup.ExplicitlyContainsCurrentUser);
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
			LabelGroupDescription.Text = SPHttpUtility.NoEncode(((SPField)val).GetFieldValueAsHtml(obj));
			LabelCurrentUser.Text = SPHttpUtility.HtmlEncode(((SPPrincipal)currentUser).Name + " (" + ((SPPrincipal)currentUser).LoginName + ")");
			PanelPageWarning.Visible = string.IsNullOrEmpty(CurrentGroup.RequestToJoinLeaveEmailSetting);
			BtnSubmit.Enabled = !string.IsNullOrEmpty(CurrentGroup.RequestToJoinLeaveEmailSetting);
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(CurrentGroup.RequestToJoinLeaveEmailSetting))
		{
			throw new ArgumentException(SPResource.GetString("EmailNotSent", new object[0]));
		}
		SPUser currentUser = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser;
		string text;
		string text2;
		string text4;
		if (IsJoinAction)
		{
			text = SPResource.GetString("RequestJoinGroupEmailSubject", new object[0]);
			text2 = "RequestJoinGroupEmailBody";
			string text3 = SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "people.aspx?MembershipGroupId=" + ((SPMember)CurrentGroup).ID;
			text4 = SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "aclinv.aspx?GroupId=" + SPHttpUtility.UrlKeyValueEncode(((SPMember)CurrentGroup).ID.ToString(CultureInfo.InvariantCulture));
			text4 = text4 + "&" + SPHttpUtility.UrlKeyValueEncode("users", ((SPPrincipal)currentUser).LoginName);
			text4 = text4 + "&" + SPHttpUtility.UrlKeyValueEncode("Source", SPHttpUtility.UrlPathEncode(text3, false));
		}
		else
		{
			text = SPResource.GetString("RequestLeaveGroupEmailSubject", new object[0]);
			text2 = "RequestLeaveGroupEmailBody";
			text4 = SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "people.aspx?MembershipGroupId=" + ((SPMember)CurrentGroup).ID;
		}
		string text5 = SPResource.GetString(text2, new object[6]
		{
			SPHttpUtility.HtmlEncode(((SPPrincipal)currentUser).Name),
			SPHttpUtility.HtmlEncode(((SPPrincipal)currentUser).LoginName),
			SPHttpUtility.HtmlEncode(((SPPrincipal)CurrentGroup).Name),
			SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(text4, false)),
			SPHttpUtility.HtmlEncode(currentUser.Email),
			SPHttpUtility.HtmlEncode(TxtRequestMessage.Text)
		});
		if (!SPUtility.SendEmail(((UnsecuredLayoutsPageBase)this).Web, true, false, CurrentGroup.RequestToJoinLeaveEmailSetting, text, text5, true))
		{
			throw new SPException(SPResource.GetString("EmailNotSent", new object[0]));
		}
		string text6 = "people.aspx?MembershipGroupId" + ((SPMember)CurrentGroup).ID;
		SPUtility.Redirect(text6, (SPRedirectFlags)21, ((Control)(object)this).Context);
	}
}
