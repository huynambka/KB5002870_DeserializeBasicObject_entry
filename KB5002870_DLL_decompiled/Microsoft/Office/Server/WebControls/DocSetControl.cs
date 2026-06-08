using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DocSetControl : WebControl
{
	private SPListItem m_docSetItem;

	protected static Guid s_guidUseSPResourcePath = new Guid("{F21543BC-3B43-4D8A-A9F5-76AC31A37293}");

	private SPFolder m_docSetFolder;

	private SPFolder m_subFolder;

	private SPList m_docSetList;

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
					if (DocumentSetParentList != null && ViewState["DocSetID"] != null)
					{
						m_docSetItem = DocumentSetParentList.GetItemById((int)ViewState["DocSetID"]);
					}
					else
					{
						try
						{
							SPFolder val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocSetControl.DocumentSetItemKillSwitchId")) ? SPContext.Current.List.ParentWeb.GetFolder(HttpContext.Current.Request.QueryString["RootFolder"]) : SPContext.Current.List.ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(HttpContext.Current.Request.QueryString["RootFolder"])));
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
					ViewState["DocSetID"] = ((SPItem)m_docSetItem).ID;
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

	[SuppressPoundPercentUnsafeRef(new string[] { "1cb8dc53-eb83-4633-9407-6403ec8b74a7", "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	protected SPFolder DocumentSetSubFolder
	{
		get
		{
			if (m_subFolder == null && HttpContext.Current.Request.QueryString["RootFolder"] != null)
			{
				if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocSetControl.DocumentSetSubFolderKillSwitchId"))
				{
					m_subFolder = SPContext.Current.List.ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(HttpContext.Current.Request.QueryString["RootFolder"]));
				}
				else
				{
					m_subFolder = SPContext.Current.List.ParentWeb.GetFolder(HttpContext.Current.Request.QueryString["RootFolder"]);
				}
				if (m_subFolder.Item == null)
				{
					if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocSetControl.DocumentSetSubFolderKillSwitchId"))
					{
						SPUtility.Redirect(DocumentSetFolder.ServerRelativePath, (SPRedirectFlags)0, HttpContext.Current);
					}
					else
					{
						SPUtility.Redirect(DocumentSetFolder.ServerRelativeUrl, (SPRedirectFlags)0, HttpContext.Current);
					}
				}
			}
			return m_subFolder;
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
					if (ViewState["DocSetListID"] != null)
					{
						m_docSetList = SPContext.Current.Web.Lists[new Guid((string)ViewState["DocSetListID"])];
					}
				}
				else
				{
					ViewState["DocSetListID"] = m_docSetList.ID;
				}
			}
			return m_docSetList;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "db4f906d-926d-4e8c-b00d-a1f89ed68db5" })]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!Page.IsPostBack && SPContext.Current.List != null && !string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["ID"]))
		{
			SPListItem val = null;
			try
			{
				val = SPContext.Current.ListItem;
			}
			catch (SPException)
			{
			}
			if (val == null)
			{
				SPUtility.Redirect(SPContext.Current.List.DefaultViewUrl, (SPRedirectFlags)0, Context);
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (DocumentSetItem == null)
		{
			_ = DocumentSetParentList;
		}
	}
}
