using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DocSetHome : LayoutsPageBase
{
	protected Label lbDocSetName;

	protected PlaceHolder ListFormWebPartPlaceHolder;

	protected PlaceHolder ListViewWebPartPlaceHolder;

	private SPWeb m_web;

	private SPList m_list;

	private SPListItem m_item;

	private static Guid s_guidUseSPResourcePath = new Guid("{51F6653E-7670-48DC-96C7-41AE66156DAA}");

	protected override bool AllowAnonymousAccess => true;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		m_web = SPControl.GetContextWeb(((Control)(object)this).Context);
		string text = null;
		string text2 = ((((Page)this).Request.QueryString.GetValues("Id") != null) ? ((Page)this).Request.QueryString.GetValues("Id")[0] : null);
		SPFolder val = null;
		DocumentSet documentSet = null;
		if (!string.IsNullOrEmpty(text2))
		{
			val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocSetHome.OnLoadKillSwitchId")) ? m_web.GetFolder(text2) : m_web.GetFolder(SPResourcePath.FromDecodedUrl(text2)));
			m_item = val.Item;
			if (m_item == null)
			{
				EnsureUserHasPermission(m_web, text2);
			}
			m_list = m_item.ParentList;
		}
		else
		{
			m_list = m_web.Lists.GetList(new Guid(((Page)this).Request.QueryString.GetValues("List")[0]), true);
			m_item = m_list.GetItemById(Convert.ToInt32(((Page)this).Request.QueryString.GetValues("ItemId")[0], CultureInfo.InvariantCulture));
			val = m_item.Folder;
		}
		if (val != null && val.Exists && m_item != null)
		{
			documentSet = DocumentSet.GetDocumentSet(val, m_item);
			text = documentSet.WelcomePageUrl;
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocSetHome.OnLoadKillSwitch"))
			{
				SPUtility.Redirect(text, (SPRedirectFlags)64, ((Control)(object)this).Context);
			}
			else
			{
				SPUtility.Redirect(text, (SPRedirectFlags)0, ((Control)(object)this).Context);
			}
		}
	}

	private void EnsureUserHasPermission(SPWeb web, string url)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		SPUser user = SPContext.Current.Web.CurrentUser;
		bool hasRights = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			SPSite val = new SPSite(web.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(web.ID);
				try
				{
					SPFolder folder = val2.GetFolder(url);
					SPListItem val3 = null;
					if (folder != null && folder.Exists)
					{
						val3 = folder.Item;
					}
					SPBasePermissions rightsRequired = ((LayoutsPageBase)this).RightsRequired;
					hasRights = val3 == null || val3.DoesUserHavePermissions(user, rightsRequired);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		if (!hasRights)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}
}
