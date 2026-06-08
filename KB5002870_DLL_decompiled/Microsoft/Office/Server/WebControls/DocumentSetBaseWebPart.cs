using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DocumentSetBaseWebPart : WebPart
{
	protected static Guid s_guidUseSPResourcePath = new Guid("{3263C2EA-0A8A-42CE-8742-07139D80BB87}");

	private SPListItem m_docSetItem;

	protected SPFolder m_docSetFolder;

	protected SPList m_docSetList;

	[SuppressPoundPercentUnsafeRef(new string[] { "1cb8dc53-eb83-4633-9407-6403ec8b74a7" })]
	protected SPListItem DocumentSetItem
	{
		get
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			if (m_docSetItem == null)
			{
				if (SPContext.Current != null && SPContext.Current.ListItem != null)
				{
					SPContentTypeId contentTypeId = SPContext.Current.ListItem.ContentTypeId;
					if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.DocumentSet))
					{
						m_docSetItem = SPContext.Current.ListItem;
					}
				}
				if (m_docSetItem == null)
				{
					if (DocumentSetParentList != null && ((Control)(object)this).ViewState["DocSetID"] != null)
					{
						m_docSetItem = DocumentSetParentList.GetItemById((int)((Control)(object)this).ViewState["DocSetID"]);
					}
					else
					{
						try
						{
							SPFolder val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSetBaseWebPart.DocumentSetItemKillSwitchId")) ? SPContext.Current.List.ParentWeb.GetFolder(HttpContext.Current.Request.QueryString["RootFolder"]) : SPContext.Current.List.ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(HttpContext.Current.Request.QueryString["RootFolder"])));
							m_docSetItem = DocumentSet.FindParentDocumentSet(val.Item)?.Item;
						}
						catch (NullReferenceException)
						{
						}
						catch (ArgumentNullException)
						{
						}
					}
				}
				else
				{
					((Control)(object)this).ViewState["DocSetID"] = ((SPItem)m_docSetItem).ID;
				}
			}
			return m_docSetItem;
		}
	}

	protected SPFolder DocumentSetFolder
	{
		get
		{
			if (m_docSetFolder == null && DocumentSetItem != null)
			{
				m_docSetFolder = DocumentSetItem.Folder;
			}
			return m_docSetFolder;
		}
	}

	protected SPList DocumentSetParentList
	{
		get
		{
			if (m_docSetList == null)
			{
				m_docSetList = SPContext.Current.List;
				if (m_docSetList == null)
				{
					if (((Control)(object)this).ViewState["DocSetListID"] != null)
					{
						m_docSetList = SPContext.Current.Web.Lists[new Guid((string)((Control)(object)this).ViewState["DocSetListID"])];
					}
				}
				else
				{
					((Control)(object)this).ViewState["DocSetListID"] = m_docSetList.ID;
				}
			}
			return m_docSetList;
		}
	}

	public DocumentSetBaseWebPart()
	{
		((WebPart)this).UseDefaultStyles = false;
	}
}
