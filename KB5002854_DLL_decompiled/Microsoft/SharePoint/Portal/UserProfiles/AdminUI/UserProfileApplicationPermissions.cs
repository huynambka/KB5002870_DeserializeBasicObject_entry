using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

public class UserProfileApplicationPermissions : ProfileAdminPage
{
	private const string GrantedAccessKey = "Set-SPProfileServiceApplicationSecurity-UserACL";

	protected AclEditor userProfileServiceApplicationAclEditor;

	protected override void OnInit(EventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Click += OkButton_Click;
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Enabled = true;
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if ((SPPersistedObject)(object)ProfileAdminPage.CurrentApplicationProxy == (SPPersistedObject)null)
		{
			throw new ArgumentOutOfRangeException("No UserProfileApplicationProxy.");
		}
		if (userProfileServiceApplicationAclEditor == null)
		{
			throw new ArgumentOutOfRangeException("No userProfileServiceApplicationAclEditor.");
		}
		string text = StringResourceManager.GetString((LocStringId)7896);
		string text2 = StringResourceManager.GetString((LocStringId)7895);
		string text3 = StringResourceManager.GetString((LocStringId)7906);
		string text4 = StringResourceManager.GetString((LocStringId)7898);
		SPAcl<UserProfileApplicationUserRights> userAcl = ProfileAdminPage.CurrentApplicationProxy.GetUserAcl(ProfileAdminPage.CurrentPartitionId);
		SPAclSecurity<UserProfileApplicationUserRights> objectSecurity = new SPAclSecurity<UserProfileApplicationUserRights>(new SPNamedAclRights<UserProfileApplicationUserRights>[4]
		{
			new SPNamedAclRights<UserProfileApplicationUserRights>(text, UserProfileApplicationUserRights.CreatePersonalSite | UserProfileApplicationUserRights.UseMicrobloggingAndFollowing),
			new SPNamedAclRights<UserProfileApplicationUserRights>(text2, UserProfileApplicationUserRights.UsePersonalFeatures),
			new SPNamedAclRights<UserProfileApplicationUserRights>(text3, UserProfileApplicationUserRights.UseSocialFeatures),
			new SPNamedAclRights<UserProfileApplicationUserRights>(text4, UserProfileApplicationUserRights.BlockDefaultDocLibAccess)
		}, userAcl);
		userProfileServiceApplicationAclEditor.ObjectSecurity = (SPObjectSecurity)(object)objectSecurity;
		userProfileServiceApplicationAclEditor.PeoplePicker.ForceClaims = true;
		userProfileServiceApplicationAclEditor.PeoplePicker.SelectionSet = "User,SecGroup";
		Control master = ((Control)(object)this).Page.Master;
		Control control = master.FindControl("PlaceHolderDialogHeaderPageTitle");
		Control control2 = master.FindControl("PlaceHolderDialogHeaderSection");
		Control control3 = control2.FindControl("PlaceHolderDialogDescription");
		if (control != null && control.Controls.Count > 1 && control.Controls[1] is Literal && control.Controls[1] is Literal literal)
		{
			literal.Text = SPEncode.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)7892), new object[1] { ((SPPersistedObject)ProfileAdminPage.CurrentApplicationProxy).DisplayName }));
		}
		if (control3 != null && control3.Controls.Count > 1 && control3.Controls[1] is Literal && control3.Controls[1] is Literal literal2)
		{
			literal2.Text = SPEncode.HtmlEncode(StringResourceManager.GetString((LocStringId)7893));
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		if (userProfileServiceApplicationAclEditor == null)
		{
			throw new ArgumentOutOfRangeException("No userProfileServiceApplicationAclEditor.");
		}
		SPUtility.ValidateFormDigest();
		userProfileServiceApplicationAclEditor.Update();
		try
		{
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Expected O, but got Unknown
				string mySitePortalUrl = ProfileAdminPage.CurrentApplicationProxy.GetMySitePortalUrl((SPUrlZone)0, SPServiceContext.Current);
				SPSite val2 = new SPSite(mySitePortalUrl);
				try
				{
					if (!((StringDictionary)(object)val2.RootWeb.Properties).ContainsKey("Set-SPProfileServiceApplicationSecurity-UserACL"))
					{
						((StringDictionary)(object)val2.RootWeb.Properties)["Set-SPProfileServiceApplicationSecurity-UserACL"] = DateTime.UtcNow.ToString();
						val2.RootWeb.Properties.Update();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5309534u, ULSCat.msoulscat_SPS_Administration, ULSTraceLevel.Medium, "UserProfileApplicationPermissions.OkButton_Click: Exception setting Set-SPProfileServiceApplicationSecurity-UserACL: {0}.", ex);
		}
		SPAclSecurity<UserProfileApplicationUserRights> val = (SPAclSecurity<UserProfileApplicationUserRights>)(object)userProfileServiceApplicationAclEditor.ObjectSecurity;
		if (val != null)
		{
			SPAcl<UserProfileApplicationUserRights> acl = val.ToAcl();
			ProfileAdminPage.CurrentApplicationProxy.SetUserAcl(ProfileAdminPage.CurrentPartitionId, acl);
			((Control)(object)this).Page.Response.Clear();
			((Control)(object)this).Page.Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
			((Control)(object)this).Page.Response.End();
		}
	}
}
