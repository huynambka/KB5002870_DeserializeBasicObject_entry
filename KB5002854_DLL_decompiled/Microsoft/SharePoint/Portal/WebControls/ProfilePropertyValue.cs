using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("Text")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[ToolboxData("<{0}:ProfilePropertyValue runat=server></{0}:ProfilePropertyValue>")]
public class ProfilePropertyValue : Label, IDesignTimeHtmlProvider
{
	private string m_strPropName;

	private bool m_bFormatting = true;

	private bool m_bPrefixBrIfNotEmpty;

	private bool m_bTitleMode;

	private ProfileValueCollectionBase m_valueCollection;

	public bool ApplyFormatting
	{
		get
		{
			return m_bFormatting;
		}
		set
		{
			m_bFormatting = value;
		}
	}

	[Obsolete("This property has been deprecated and now obeys user privacy settings.")]
	public bool ShowPrivate
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public string PropertyName
	{
		get
		{
			return m_strPropName;
		}
		set
		{
			m_strPropName = value;
		}
	}

	public bool PrefixBrIfNotEmpty
	{
		get
		{
			return m_bPrefixBrIfNotEmpty;
		}
		set
		{
			m_bPrefixBrIfNotEmpty = value;
		}
	}

	public bool TitleMode
	{
		get
		{
			return m_bTitleMode;
		}
		set
		{
			m_bTitleMode = value;
		}
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		string text = ((PropertyName == null) ? string.Empty : PropertyName);
		return SPHttpUtility.HtmlEncode(text);
	}

	private static bool isPropertyUnsafeToDisplay(string propName)
	{
		string[] array = new string[10] { "SPS-DistinguishedName", "SPS-MasterAccountName", "SPS-ResourceAccountName", "msOnline-ObjectId", "SPS-TenantInstanceId", "SPS-RefreshToken", "DCId", "SPS-Section-CustomProperties", "SPS-ClaimProviderID", "SPS-ClaimProviderType" };
		return Array.FindIndex(array, (string x) => x == propName) > -1;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		try
		{
			ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(Page);
			if (profilePropertyLoader == null)
			{
				ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
				m_valueCollection = profileLoader.GetUserProfile()[m_strPropName];
			}
			else if (!profilePropertyLoader.IsError)
			{
				m_valueCollection = profilePropertyLoader.GetProfileValueCollection(m_strPropName);
			}
			if (m_valueCollection.ProfileSubtypeProperty.CoreProperty.IsTaxonomic)
			{
				profilePropertyLoader?.AddTaxonomyTermsToFetch(m_valueCollection);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5251464u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "User Profile loading error: {0}.", ex);
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.CurrentCulture, "ProfilePropertyValue.Render for {0}", new object[1] { PropertyName }));
		try
		{
			Privacy effectivePrivacy = AsSeenBy.GetEffectivePrivacy(Page);
			if (m_valueCollection == null || !m_valueCollection.PrivacyCheck(effectivePrivacy))
			{
				Text = string.Empty;
				return;
			}
			if (isPropertyUnsafeToDisplay(m_strPropName))
			{
				ULS.SendTraceTag(574226585u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Tried to render unsafe property {0}.", m_strPropName);
				Text = string.Empty;
				return;
			}
			try
			{
				ProfileSubtypeProperty profileSubtypeProperty = m_valueCollection.ProfileSubtypeProperty;
				ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(Page);
				object[] array = null;
				array = ((!m_valueCollection.ProfileSubtypeProperty.CoreProperty.IsTaxonomic || profilePropertyLoader == null) ? ProfilePropertyLoader.GetValueCollectionStringRepresentation(m_valueCollection) : profilePropertyLoader.GetTaxonomyTermValues(m_valueCollection));
				if (m_valueCollection.Count == 0)
				{
					if (m_strPropName.Equals("AboutMe", StringComparison.OrdinalIgnoreCase) && profilePropertyLoader.IsSelf)
					{
						string format = StringResourceManager.GetString((LocStringId)7904);
						string mySitePortalLayoutsUrl = UserProfileGlobal.GetMySitePortalLayoutsUrl(profilePropertyLoader.ProfileLoaded, "EditProfile.aspx");
						string text = string.Format(CultureInfo.CurrentUICulture, format, new object[1] { mySitePortalLayoutsUrl });
						Text = "<i>" + text + "</i>";
					}
					else
					{
						Text = string.Empty;
						Visible = false;
					}
					return;
				}
				Text = ((profilePropertyLoader == null) ? ProfilePropertyLoader.ApplyFormattingEx(ProfileLoader.GetProfileLoader().GetUserProfileManager(), null, new Property(profileSubtypeProperty), array, !m_bFormatting) : profilePropertyLoader.ApplyFormattingEx(new Property(profileSubtypeProperty), array, !m_bFormatting));
				if (Text == null)
				{
					Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2032));
				}
				if (m_bPrefixBrIfNotEmpty)
				{
					Text = "<br>" + Text;
				}
			}
			catch (PropertyIsPrivateException)
			{
				Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2033));
			}
			catch
			{
				Text = string.Empty;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (TitleMode)
		{
			writer.Write(Text);
		}
		else
		{
			base.Render(writer);
		}
	}
}
