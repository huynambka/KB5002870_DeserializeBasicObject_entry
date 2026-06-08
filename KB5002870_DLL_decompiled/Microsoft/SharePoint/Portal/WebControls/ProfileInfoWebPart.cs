using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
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
public sealed class ProfileInfoWebPart : WebPartLoc, IDesignTimeHtmlProvider
{
	private UserProfile m_userProfile;

	private PersonalSpaceMainHeading m_mainHeading;

	private ProfileDetailsViewer m_detailsViewer;

	private UserProfile Profile
	{
		get
		{
			return m_userProfile;
		}
		set
		{
			m_userProfile = value;
		}
	}

	protected override void CreateChildControls()
	{
		m_mainHeading = new PersonalSpaceMainHeading();
		m_mainHeading.TitleMode = false;
		m_mainHeading.Page = ((Control)(object)this).Page;
		((Control)(object)this).Controls.Add(m_mainHeading);
		m_detailsViewer = new ProfileDetailsViewer();
		m_detailsViewer.ID = "ProfileViewer";
		m_detailsViewer.Collapsible = true;
		m_detailsViewer.Collapsed = true;
		((Control)(object)this).Controls.Add(m_detailsViewer);
		base.CreateChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(object sender, EventArgs e)
	{
		((WebPart)this).OnPreRender(e);
		Profile = ProfilePropertyLoader.GetPageProfile(((Control)(object)this).Page);
		if (Profile == null)
		{
			((Control)(object)this).Visible = false;
		}
		else if (SPUtility.IsCompatibilityLevel15Up)
		{
			WebPartTitleTranslator.TranslateTitle((WebPart)(object)this);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter htw)
	{
		htw.WriteLine("<div class=\"ms-profile-profileInfo\" id=\"" + ((Control)(object)this).ClientID + "_ProfileInfo\">");
		RenderTopProperties(htw);
		RenderProfileProperties(htw);
		htw.WriteLine("</div>");
	}

	private void RenderTopProperties(HtmlTextWriter htw)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.Append(GetTopFieldHtml("Title", string.Empty));
		stringBuilder2.Append(GetTopFieldHtml("Department", string.Empty));
		if (stringBuilder2.Length > 0)
		{
			stringBuilder.Append("<div class=\"ms-profile-topPropertiesHeaders\">");
			stringBuilder.Append(stringBuilder2.ToString());
			stringBuilder.Append("</div>");
		}
		StringBuilder stringBuilder3 = new StringBuilder();
		checked
		{
			stringBuilder3.Append(GetTopFieldHtml("WorkEmail", SPUtility.GetLocalizedString("$Resources:spscore,ProfileProperties_Email;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
			stringBuilder3.Append(GetTopFieldHtml("WorkPhone", SPUtility.GetLocalizedString("$Resources:spscore,ProfileProperties_Phone;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
			stringBuilder3.Append(GetTopFieldHtml("Office", SPUtility.GetLocalizedString("$Resources:spscore,ProfileProperties_Office;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
			if (stringBuilder3.Length > 0)
			{
				stringBuilder.Append("<div class=\"ms-profile-topPropertiesTable ms-table ms-textSmall\">");
				stringBuilder.Append(stringBuilder3.ToString());
				stringBuilder.Append("</div>");
			}
			if (stringBuilder.Length > 0)
			{
				htw.WriteLine("<div class=\"ms-profile-topProperties\">");
				htw.WriteLine(stringBuilder);
				htw.WriteLine("</div>");
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	private string GetTopFieldHtml(string fieldName, string tableDisplayName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProfileValueCollectionBase profileValueCollection = Profile.GetProfileValueCollection(fieldName);
		if (profileValueCollection != null)
		{
			string text = profileValueCollection.Value as string;
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = "ProfileViewer_Value" + SPHttpUtility.HtmlEncode(fieldName);
				if (!string.IsNullOrEmpty(tableDisplayName))
				{
					stringBuilder.Append("<div class=\"ms-tableRow\">");
					stringBuilder.Append("<span class=\"ms-tableCell ms-soften ms-profile-topPropertiesPropertyName\">");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(tableDisplayName));
					stringBuilder.Append("</span>");
					stringBuilder.Append("<span class=\"ms-tableCell\" id=\"" + text2 + "\">");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(text));
					stringBuilder.Append("</span>");
					stringBuilder.Append("</div>");
				}
				else
				{
					stringBuilder.Append("<div class=\"ms-textLarge\" id=\"" + text2 + "\">");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(text));
					stringBuilder.Append("</div>");
				}
			}
		}
		return stringBuilder.ToString();
	}

	private void RenderProfileProperties(HtmlTextWriter htw)
	{
		htw.WriteLine("<div id=\"ProfileViewer_ValueProperties\">");
		m_detailsViewer.RenderControl(htw);
		htw.WriteLine("</div>");
	}
}
