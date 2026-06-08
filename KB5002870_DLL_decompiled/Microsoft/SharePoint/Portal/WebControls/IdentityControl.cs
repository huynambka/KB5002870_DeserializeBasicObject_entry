using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class IdentityControl : WebControl
{
	private UserProfile m_ownerProfile;

	private StatusNotesControl m_notes;

	private bool m_fIsVisible;

	public UserProfile Profile
	{
		get
		{
			if (m_ownerProfile == null)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				m_ownerProfile = GetOwnerProfile(Page, contextWeb);
			}
			return m_ownerProfile;
		}
	}

	private bool IsVisible
	{
		get
		{
			return m_fIsVisible;
		}
		set
		{
			m_fIsVisible = value;
		}
	}

	public IdentityControl()
	{
		IsVisible = ShowIdentityPiece();
	}

	protected override void CreateChildControls()
	{
		if (IsVisible)
		{
			m_notes = new StatusNotesControl(this);
			m_notes.DisplayBigNote = false;
			Controls.Add(m_notes);
		}
		base.CreateChildControls();
	}

	protected override void OnInit(EventArgs e)
	{
		if (IsVisible)
		{
			EnsureChildControls();
		}
		base.OnInit(e);
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (IsVisible && Profile != null)
		{
			output.Write("<div>");
			m_notes.RenderControl(output);
			output.Write("</div>");
			string text = (string)Profile["PictureURL"].Value;
			if (string.IsNullOrEmpty(text))
			{
				text = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, UserProfileGlobal.PROFILEIMAGE_DEFAULT_MEDIUM);
			}
			output.Write("<div class=\"ms-identitypieceimage ms-mediumthumbnailimage ms-profilepicture\">");
			output.Write("<a tabindex=\"1\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(m_ownerProfile.PublicUrl.ToString()) + "\">");
			output.Write("<img id=\"IdentityPieceImage\" src=\"" + text + "\"/></a> </div>");
			output.Write("<div class=\"ms-identitypiecename\">");
			output.Write("<SPAN style=\"vertical-align:middle;\">");
			AdminUIGlobal.RenderIMPawn(output, "user_" + ClientID, (string)Profile["WorkEmail"].Value, (string)Profile["SPS-SipAddress"].Value, fShowOfflinePawn: true);
			output.Write("</SPAN>");
			string strPropVal = (string)Profile["PreferredName"].Value;
			output.Write("<span style=\"margin-left:5px;\">");
			output.Write("<a tabindex=\"1\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(m_ownerProfile.PublicUrl.ToString()) + "\">");
			output.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringUtils.CropLongString(strPropVal, 15)));
			output.Write("</a></span></div>");
			output.Write("<div class=\"ms-identitypiecetitle\">");
			string text2 = (string)m_ownerProfile["Title"].Value;
			output.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text2));
			output.Write("</div>");
			output.Write("<div class=\"ms-identitypiecedept\">");
			string text3 = (string)Profile["Department"].Value;
			output.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text3));
			output.Write("</div>");
		}
	}

	internal static UserProfile GetOwnerProfile(Page page, SPWeb web)
	{
		UserProfile userProfile = null;
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(page);
		if (profilePropertyLoader != null)
		{
			userProfile = profilePropertyLoader.ProfileLoaded;
		}
		if (profilePropertyLoader == null || userProfile == null)
		{
			if (page is IPersonalPage)
			{
				userProfile = (page as IPersonalPage).Profile;
			}
			else
			{
				try
				{
					userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4235988u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "User Profile loading error: {0}.", ex);
					return null;
				}
				bool flag = web.WebTemplate.Equals("SPSMSITEHOST", StringComparison.OrdinalIgnoreCase);
				string ownerAccountName = PersonalSpaceRedirect.GetOwnerAccountName(web);
				if (!flag && !ownerAccountName.Equals((string)userProfile["AccountName"].Value, StringComparison.OrdinalIgnoreCase))
				{
					UserProfile userProfile2 = null;
					UserProfileManager userProfileManager = ProfileLoader.GetProfileLoader().GetUserProfileManager();
					try
					{
						userProfile2 = userProfileManager.GetUserProfile(ownerAccountName);
					}
					catch (UserNotFoundException)
					{
					}
					if (userProfile2 != null)
					{
						userProfile = userProfile2;
					}
				}
			}
		}
		return userProfile;
	}

	private bool ShowIdentityPiece()
	{
		if (!UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
		{
			return false;
		}
		string rawUrl = HttpContext.Current.Request.RawUrl;
		bool flag = rawUrl.IndexOf("Person.aspx", StringComparison.OrdinalIgnoreCase) < 0 && rawUrl.IndexOf("MySite.aspx", StringComparison.OrdinalIgnoreCase) < 0;
		bool flag2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "IsDlg") != null;
		if (flag)
		{
			return !flag2;
		}
		return false;
	}
}
