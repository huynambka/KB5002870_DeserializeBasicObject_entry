using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.SocialData;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SocialDataFrameManager : WebControl, INamingContainer
{
	private const string c_tagPanelId = "TagFrame";

	private const string c_commentPanelId = "CommentFrame";

	private SocialItemKind? m_currentKind = null;

	private SocialItemType? m_availableItemType = null;

	private bool? m_isMetadataServiceAvailable = null;

	private SocialItemKind CurrentKind
	{
		get
		{
			if (!m_currentKind.HasValue)
			{
				m_currentKind = SocialItemKind.Tag;
				try
				{
					m_currentKind = SPRequestParameterUtility.GetValue<SocialItemKind>(Page.Request, "mode");
				}
				catch (ArgumentNullException)
				{
				}
				catch (ArgumentException)
				{
				}
				if ((AvailableItemType & SocialItemType.Tag) == 0)
				{
					m_currentKind = SocialItemKind.Note;
				}
			}
			return m_currentKind.Value;
		}
	}

	private SocialItemType AvailableItemType
	{
		get
		{
			if (!m_availableItemType.HasValue)
			{
				m_availableItemType = SocialDataGlobal.GetAvailableSocialItemType(Context);
			}
			return m_availableItemType.Value;
		}
	}

	private bool IsMetadataServiceAvailable
	{
		get
		{
			if (!m_isMetadataServiceAvailable.HasValue)
			{
				MetadataServiceHandler handler = MetadataServiceHandler.GetHandler(HttpContext.Current);
				m_isMetadataServiceAvailable = handler.IsAvailable;
			}
			return m_isMetadataServiceAvailable.Value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Panel panel = new Panel();
		panel.CssClass = "ms-socialDataRibbonContents";
		if (IsMetadataServiceAvailable)
		{
			panel.Controls.Add(CreateTagControl(AvailableItemType, CurrentKind));
		}
		panel.Controls.Add(CreateCommentControl(AvailableItemType, CurrentKind, Page));
		Controls.Add(panel);
	}

	private static Control CreateTagControl(SocialItemType availableType, SocialItemKind kind)
	{
		if ((availableType & SocialItemType.Tag) == 0)
		{
			return new Panel();
		}
		SocialTagsControl socialTagsControl = new SocialTagsControl();
		socialTagsControl.InitScriptOnStartup = true;
		socialTagsControl.WorkWithTab = true;
		Panel panel = new Panel();
		panel.ID = "TagFrame";
		panel.Controls.Add(socialTagsControl);
		if (kind != SocialItemKind.Tag)
		{
			socialTagsControl.InitScriptOnStartup = false;
			panel.Style[HtmlTextWriterStyle.Display] = "none";
		}
		return panel;
	}

	private static Control CreateCommentControl(SocialItemType availableType, SocialItemKind kind, Page page)
	{
		if ((availableType & SocialItemType.NoteBoard) == 0)
		{
			return new Panel();
		}
		SocialCommentControl socialCommentControl = new SocialCommentControl();
		socialCommentControl.InitScriptOnStartup = true;
		socialCommentControl.WorkWithTab = true;
		socialCommentControl.ContentCss = "socialcomment-contents-TRC";
		SocialListItemHandler socialListItemHandler = new SocialListItemHandler(page);
		if (socialListItemHandler.IsItemAvailable)
		{
			socialCommentControl.CommentTitle = socialListItemHandler.ItemName;
		}
		else
		{
			socialCommentControl.CommentTitle = SPRequestParameterUtility.GetValue<string>(page.Request, "Title");
		}
		Panel panel = new Panel();
		panel.ID = "CommentFrame";
		panel.Controls.Add(socialCommentControl);
		if (kind != SocialItemKind.Note)
		{
			socialCommentControl.InitScriptOnStartup = false;
			panel.Style[HtmlTextWriterStyle.Display] = "none";
		}
		return panel;
	}
}
