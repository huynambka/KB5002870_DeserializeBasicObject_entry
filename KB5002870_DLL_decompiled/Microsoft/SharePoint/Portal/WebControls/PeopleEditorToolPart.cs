using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PeopleEditorToolPart : ToolPart
{
	private PeopleEditor m_peopleEditor;

	public override void ApplyChanges()
	{
		((Control)(object)this).EnsureChildControls();
		if (((ToolPart)this).ParentToolPane.SelectedWebPart is ContactFieldControl contactFieldControl)
		{
			((EntityEditor)m_peopleEditor).Validate();
			ArrayList accounts = m_peopleEditor.Accounts;
			if (accounts != null && accounts.Count > 0)
			{
				EnsurePrincipal((string)accounts[0]);
				contactFieldControl.ContactLoginName = (string)accounts[0];
			}
			else
			{
				contactFieldControl.Contact = -1;
				contactFieldControl.ContactLoginName = null;
			}
		}
		((ToolPart)this).ApplyChanges();
	}

	protected void EnsurePrincipal(string name)
	{
		//IL_0026: Expected O, but got Unknown
		//IL_0065: Expected O, but got Unknown
		//IL_017a: Expected O, but got Unknown
		if (string.IsNullOrEmpty(name))
		{
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		SPPrincipal val = null;
		try
		{
			val = (SPPrincipal)(object)contextWeb.SiteUsers[name];
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929593970u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "ContactFieldControl.EnsurePrincipal: Selected principal '{0}' was not found in the user collection: '{1}'.", name, ex2);
		}
		if (val == null)
		{
			try
			{
				val = (SPPrincipal)(object)contextWeb.SiteGroups[name];
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				ULS.SendTraceTag(929593971u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "ContactFieldControl.EnsurePrincipal: Selected principal '{0}' was not found in the groups collection: '{1}'.", name, ex4);
			}
		}
		if (val != null)
		{
			return;
		}
		try
		{
			UserProfile userProfile = null;
			if (SPServiceContext.Current != (SPServiceContext)null && UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
			{
				try
				{
					UserProfileManager userProfileManager = ProfileLoader.GetProfileLoader().GetUserProfileManager();
					userProfile = ((!userProfileManager.UserExists(name)) ? userProfileManager.CreateUserProfile(name) : userProfileManager.GetUserProfile(name));
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
			if (userProfile != null)
			{
				contextWeb.SiteUsers.Add((string)userProfile["AccountName"].Value, (string)userProfile["WorkEmail"].Value, (string)userProfile["PreferredName"].Value, (string)null);
			}
			else
			{
				contextWeb.SiteUsers.Add(name, (string)null, (string)null, (string)null);
			}
		}
		catch (UserProfileException ex6)
		{
			ULS.SendTraceTag(929593972u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ContactFieldControl.EnsurePrincipal: Selected principal '{0}' user profile error retrieving or creating user profile: '{1}'.", name, ex6);
		}
		catch (SPException ex7)
		{
			SPException ex8 = ex7;
			ULS.SendTraceTag(929593973u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ContactFieldControl.EnsurePrincipal: Selected principal '{0}' user profile error retrieving or creating SharePoint user: '{1}'.", name, ex8);
		}
	}

	protected override void CreateChildControls()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		((Part)(object)this).Title = StringResourceManager.GetString((LocStringId)7214);
		((Control)(object)this).Controls.Add(new LiteralControl("<div class='UserSectionHead'>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6599)) + "<br></div>"));
		m_peopleEditor = new PeopleEditor();
		((Control)(object)m_peopleEditor).ID = "peopleEditor";
		((WebControl)(object)m_peopleEditor).Width = Unit.Pixel(230);
		((EntityEditor)m_peopleEditor).MultiSelect = false;
		m_peopleEditor.SelectionSet = "User,SPGroup";
		((EntityEditorWithPicker)m_peopleEditor).PlaceButtonsUnderEntityEditor = true;
		((Control)(object)this).Controls.Add((Control)(object)m_peopleEditor);
		((Control)this).CreateChildControls();
	}

	protected override void OnPreRender(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		if (((Control)(object)this).ViewState["__PeopleEditorToolPart_Initialized"] != null)
		{
			return;
		}
		if (((ToolPart)this).ParentToolPane.SelectedWebPart is ContactFieldControl contactFieldControl)
		{
			SPListItem listItemForOneContact = ContactFieldControl.GetListItemForOneContact(contactFieldControl.Contact, contactFieldControl.ContactLoginName, null);
			if (listItemForOneContact != null)
			{
				m_peopleEditor.CommaSeparatedAccounts = (string)((SPItem)listItemForOneContact)["Name"];
			}
		}
		((Control)(object)this).ViewState["__PeopleEditorToolPart_Initialized"] = true;
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		((Control)(object)this).EnsureChildControls();
		((ToolPart)this).RenderToolPart(output);
	}
}
