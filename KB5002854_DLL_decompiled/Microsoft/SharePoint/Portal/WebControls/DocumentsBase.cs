using System;
using System.Collections;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class DocumentsBase : QueryResultBase
{
	protected string m_strMoreUrl;

	protected UserProfile m_objProfile;

	protected Hashtable m_htDocItems;

	protected string UserAccountName
	{
		get
		{
			EnsureUserProfile();
			if (m_objProfile == null)
			{
				return string.Empty;
			}
			return (string)m_objProfile["AccountName"].Value;
		}
	}

	protected string UserPreferredName
	{
		get
		{
			EnsureUserProfile();
			if (m_objProfile == null)
			{
				return string.Empty;
			}
			return (string)m_objProfile["PreferredName"].Value;
		}
	}

	public DocumentsBase()
	{
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		((QueryResultBase)this).RemoveDuplicateUrls = true;
		((QueryResultBase)this).DesignTimeUseNoResults = false;
		((QueryResultBase)this).HasOwnQueryContext = true;
		((DataResultBase)this).SupportSortBy = false;
		((DataResultBase)this).SupportRowSeparator = false;
		((DataResultBase)this).RowNumberForEachItem = 1;
		((DataResultBase)this).OpenNewWindowForMatchingItems = false;
		((DataResultBase)this).SpacingStyleSheetID = 43;
		((DataResultBase)this).LocIdForNoResults = (LocStringId)4482;
		((DataResultBase)this).ShouldEncodeUrlBasePath = true;
		((DataResultBase)this).FixLayout = true;
		((QueryResultBase)this).OnInit(sender, e);
	}

	internal override string RealizeQueryString(string strQuery)
	{
		if (!UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
		{
			return string.Empty;
		}
		if (UserPreferredName.Length == 0)
		{
			return string.Empty;
		}
		m_strMoreUrl = ResourceFilePath.LayoutsPageUrlWithSubWeb("MyDocuments.aspx") + "?accountname=" + SPHttpUtility.UrlKeyValueEncode(UserAccountName);
		((WebPart)(object)this).TitleUrl = m_strMoreUrl;
		StringBuilder stringBuilder = new StringBuilder("", 256);
		string value = UserPreferredName.Replace("'", "''");
		string value2 = UserAccountName.Replace("'", "''");
		stringBuilder.Append("SELECT path, doctitle, write, contentclass, sitename ");
		stringBuilder.Append("FROM scope() WHERE ");
		stringBuilder.Append("(docauthor = '");
		stringBuilder.Append(value);
		stringBuilder.Append("' OR docauthor = '");
		stringBuilder.Append(value2);
		stringBuilder.Append("')");
		stringBuilder.Append(" AND ");
		stringBuilder.Append("isdocument");
		stringBuilder.Append(" = 1");
		stringBuilder.Append(" order by write desc");
		return stringBuilder.ToString();
	}

	private void EnsureUserProfile()
	{
		if (m_objProfile != null)
		{
			return;
		}
		try
		{
			UserProfile userProfile = null;
			if (((Control)(object)this).Page is IPersonalPage)
			{
				if (!((IPersonalPage)((Control)(object)this).Page).IsPersonal)
				{
					if (((IPersonalPage)((Control)(object)this).Page).IsProfileError)
					{
						((Control)(object)this).Visible = false;
					}
					else
					{
						userProfile = ((IPersonalPage)((Control)(object)this).Page).Profile;
					}
				}
				else
				{
					userProfile = ((IPersonalPage)((Control)(object)this).Page).MyProfile;
				}
			}
			else
			{
				userProfile = PersonalSpaceGlobal2.GetUserProfileNotPersonalPage(((Control)(object)this).Page);
			}
			if (userProfile != null)
			{
				m_objProfile = userProfile;
			}
		}
		catch (UserProfileException ex)
		{
			ULS.SendTraceTag(929593721u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "My Site Documents Web Part: Error loading user profile for web part: {0}.", ex);
			((Control)(object)this).Visible = false;
		}
	}
}
