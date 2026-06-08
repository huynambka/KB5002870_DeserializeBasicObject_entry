using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ListItemPropertyImage : PropertyImage, IDesignTimeHtmlProvider
{
	private string m_strColumnName;

	private SPListItem m_listItem;

	public SPListItem ListItem
	{
		get
		{
			return m_listItem;
		}
		set
		{
			m_listItem = value;
		}
	}

	public string ColumnName
	{
		get
		{
			return m_strColumnName;
		}
		set
		{
			m_strColumnName = value;
		}
	}

	public ListItemPropertyImage()
	{
		base.RenderWrapTable = true;
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return GetDesignTimeHtml();
	}

	protected virtual string GetDesignTimeHtml()
	{
		return SPHttpUtility.HtmlEncode((m_strColumnName == null) ? string.Empty : m_strColumnName);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (base.PictureUrl == null && (m_listItem == null || string.IsNullOrEmpty(m_strColumnName)))
		{
			string text = null;
			try
			{
				string text2 = ((SPItem)m_listItem)[m_strColumnName] as string;
				if (!string.IsNullOrEmpty(text2))
				{
					text = PersonalSpaceGlobal.SplitUrlProperty(text2)[1];
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(929640545u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ListItemPropertyImage: Error loading column '{0}' for list item 'ID={1}', exception: {2}.", m_strColumnName, ((SPItem)m_listItem).ID, ex);
			}
			if (!string.IsNullOrEmpty(text))
			{
				base.PictureUrl = new Uri(text);
			}
		}
		base.OnPreRender(e);
	}
}
