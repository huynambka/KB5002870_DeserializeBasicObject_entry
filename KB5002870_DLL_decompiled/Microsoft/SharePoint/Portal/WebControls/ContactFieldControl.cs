using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:contactfieldcontrol")]
public class ContactFieldControl : CacheableWebPart
{
	internal const string WssLoginNameFieldInternalName = "Name";

	private bool m_bShouldHide;

	private bool m_bIsDisplayPicture = true;

	private bool m_bIsDisplayJobTitle = true;

	private int m_contactId = -1;

	private string m_contactLoginName;

	private string m_strLabelText;

	private PictureDirection m_dirPicture = PictureDirection.Left;

	[DefaultValue(PictureDirection.Left)]
	[Resources("WebPart_ContactField_PicturePosition", "", "")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public PictureDirection PicturePosition
	{
		get
		{
			return m_dirPicture;
		}
		set
		{
			m_dirPicture = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(-1)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int Contact
	{
		get
		{
			return m_contactId;
		}
		set
		{
			m_contactId = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(null)]
	[Resources("WebPart_ContactField_Account", "", "")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ContactLoginName
	{
		get
		{
			return m_contactLoginName;
		}
		set
		{
			m_contactLoginName = value;
		}
	}

	[DefaultValue(true)]
	[Resources("WebPart_ContactField_Picture", "", "")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool IsDisplayPicture
	{
		get
		{
			return m_bIsDisplayPicture;
		}
		set
		{
			m_bIsDisplayPicture = value;
		}
	}

	[DefaultValue(true)]
	[Resources("WebPart_ContactField_DisplayTitle", "", "")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool IsDisplayJobTitle
	{
		get
		{
			return m_bIsDisplayJobTitle;
		}
		set
		{
			m_bIsDisplayJobTitle = value;
		}
	}

	[DefaultValue("")]
	[Multilingual]
	[Resources("WebPart_ContactField_LabelText", "", "")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string LabelText
	{
		get
		{
			return m_strLabelText;
		}
		set
		{
			m_strLabelText = value;
		}
	}

	protected bool IsEditMode => false;

	public ContactFieldControl()
	{
		base.RenderDesignTimeAsNormal = true;
		base.CacheTimeout = 600;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[3]
		{
			new PeopleEditorToolPart(),
			(ToolPart)new CustomPropertyToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	internal static SPListItem GetListItemForOneContact(int userId, string userLogin, ContactFieldControl webpart)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		if (string.IsNullOrEmpty(userLogin) && userId < 0)
		{
			return null;
		}
		try
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			SPList siteUserInfoList = contextWeb.SiteUserInfoList;
			if (siteUserInfoList == null)
			{
				return null;
			}
			if (!string.IsNullOrEmpty(userLogin) && contextWeb.Site.WebApplication.UseClaimsAuthentication && !SPClaimProviderManager.IsEncodedClaim(userLogin))
			{
				SPClaim val = SPActiveDirectoryClaimProvider.CreateUserClaim(userLogin);
				if (val != null)
				{
					userLogin = val.ToEncodedString();
				}
			}
			SPQuery val2 = new SPQuery();
			val2.ViewFields = "<FieldRef Name=\"ID\" /><FieldRef Name=\"Name\" /><FieldRef Name=\"Title\" /><FieldRef Name=\"JobTitle\" /><FieldRef Name=\"EMail\" /><FieldRef Name=\"SipAddress\" /><FieldRef Name=\"Picture\" />";
			val2.RowLimit = 1u;
			if (userId < 0)
			{
				userId = ((SPMember)contextWeb.SiteUsers[userLogin]).ID;
			}
			val2.Query = "<Where><Eq><FieldRef Name='ID'/><Value Type='Number'>" + userId.ToString(CultureInfo.InvariantCulture) + "</Value></Eq></Where>";
			SPListItemCollection items = siteUserInfoList.GetItems(val2);
			if (((SPBaseCollection)items).Count == 0)
			{
				return null;
			}
			return items[0];
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929593974u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ContactFieldControl.GetListItemForOneContact: Error loading user from user info list (ID='{0}'): '{1}'.", userId.ToString(CultureInfo.InvariantCulture), ex);
			return null;
		}
	}

	private static string GetStringSharePointUserInfoListFieldValueFromPropertyName(SPListItem itm, string strProfilePropName)
	{
		SPField fieldFromUserInfoList = UserSynchronizer.GetFieldFromUserInfoList(itm.ParentList, strProfilePropName);
		if (fieldFromUserInfoList == null)
		{
			return null;
		}
		return ((SPItem)itm)[fieldFromUserInfoList.InternalName] as string;
	}

	protected override void OnPreRender(object sender, EventArgs a)
	{
		ScriptLink.Register(((Control)(object)this).Page, "portal.js", false);
		if (base.CachedOutputIsAvailable)
		{
			return;
		}
		string sipAddress = null;
		string text = null;
		string text2 = null;
		string text3 = null;
		string value = null;
		SPListItem listItemForOneContact = GetListItemForOneContact(m_contactId, m_contactLoginName, this);
		if (listItemForOneContact == null)
		{
			try
			{
				bool flag = false;
				if (SPContext.Current.ListItem != null)
				{
					PublishingPage publishingPage = PublishingPage.GetPublishingPage(SPContext.Current.ListItem);
					if (publishingPage.Contact != null)
					{
						listItemForOneContact = GetListItemForOneContact(((SPMember)publishingPage.Contact).ID, ((SPPrincipal)publishingPage.Contact).LoginName, this);
						flag = true;
					}
					else if (!string.IsNullOrEmpty(publishingPage.LocalContactName))
					{
						text2 = ((!string.IsNullOrEmpty(publishingPage.LocalContactName)) ? publishingPage.LocalContactName : null);
						text = ((!string.IsNullOrEmpty(publishingPage.LocalContactEmail)) ? publishingPage.LocalContactEmail : null);
						text3 = ((!string.IsNullOrEmpty(publishingPage.LocalContactImage)) ? publishingPage.LocalContactImage : null);
						sipAddress = text;
						flag = true;
					}
				}
				if (!flag)
				{
					m_bShouldHide = true;
					return;
				}
			}
			catch
			{
				m_bShouldHide = true;
				return;
			}
		}
		if (listItemForOneContact != null)
		{
			text2 = GetStringSharePointUserInfoListFieldValueFromPropertyName(listItemForOneContact, "PreferredName");
			text = GetStringSharePointUserInfoListFieldValueFromPropertyName(listItemForOneContact, "WorkEmail");
			sipAddress = GetStringSharePointUserInfoListFieldValueFromPropertyName(listItemForOneContact, "SPS-SipAddress");
			text3 = GetStringSharePointUserInfoListFieldValueFromPropertyName(listItemForOneContact, "PictureURL");
			if (!string.IsNullOrEmpty(text3))
			{
				text3 = PersonalSpaceGlobal.SplitUrlProperty(text3)[1];
			}
			value = GetStringSharePointUserInfoListFieldValueFromPropertyName(listItemForOneContact, "Title");
		}
		Table table = new Table();
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		TableCell tableCell2 = new TableCell();
		TableCell tableCell3 = new TableCell();
		tableCell.VerticalAlign = VerticalAlign.Top;
		tableCell2.VerticalAlign = VerticalAlign.Top;
		tableCell3.VerticalAlign = VerticalAlign.Top;
		table.Width = new Unit(100.0, UnitType.Percentage);
		tableCell3.Width = new Unit(100.0, UnitType.Percentage);
		if (PicturePosition == PictureDirection.Left)
		{
			tableRow.Cells.Add(tableCell);
			tableRow.Cells.Add(tableCell2);
			tableRow.Cells.Add(tableCell3);
		}
		else
		{
			tableRow.Cells.Add(tableCell2);
			tableRow.Cells.Add(tableCell3);
			tableRow.Cells.Add(tableCell);
		}
		table.Rows.Add(tableRow);
		((Control)(object)this).Controls.Add(table);
		tableCell3.CssClass = "ms-vb";
		if (!string.IsNullOrEmpty(m_strLabelText))
		{
			tableCell3.Controls.Add(new LiteralControl("<div class='ms-descriptiontext'>" + SPHttpUtility.HtmlEncode(m_strLabelText) + "</div>"));
		}
		tableCell3.Controls.Add(new LiteralControl("<div class='ms-vb'>"));
		CreateOneListItemUserName(tableCell2, tableCell3, text2, text, sipAddress, listItemForOneContact);
		if (m_bIsDisplayJobTitle && !string.IsNullOrEmpty(value))
		{
			tableCell3.Controls.Add(new LiteralControl("<BR>"));
			tableCell3.Controls.Add(CreateOneListItemString(value));
		}
		if (m_bIsDisplayPicture && !string.IsNullOrEmpty(text3))
		{
			SPContext current = SPContext.Current;
			if (SPUtility.IsCompatibilityLevel15Up && current != null && current.Site != null && (SPPersistedObject)(object)current.Site.WebApplication != (SPPersistedObject)null && current.Site.WebApplication.CrossDomainPhotosEnabled && !UserProfileGlobal.IsUrlOnSameHostAndPort(text3))
			{
				text3 = UserProfileGlobal.GetCrossDomainUserPhotoUrl(null, UserPhotoSize.Medium, text3);
			}
			ListItemPropertyImage child = CreateOneListItemPicture(listItemForOneContact, text3, text2);
			tableCell.Controls.Add(child);
		}
		tableCell3.Controls.Add(new LiteralControl("</div>"));
	}

	private void CreateOneListItemUserName(TableCell tdUserIcon, TableCell tdUserInfo, string displayName, string emailAddress, string sipAddress, SPListItem contactUserListItem)
	{
		if (string.IsNullOrEmpty(sipAddress))
		{
			sipAddress = emailAddress;
		}
		if (!string.IsNullOrEmpty(sipAddress))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<SPAN>");
			Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.RenderIMPawn(stringBuilder, "contact" + ((Control)(object)this).UniqueID, emailAddress, sipAddress, fShowOfflinePawn: true);
			stringBuilder.Append("</SPAN>");
			stringBuilder.Append("<img alt=\"\" height=1 width=3 src=\"");
			stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "trans.gif")));
			stringBuilder.Append("\">");
			tdUserIcon.Controls.Add(new LiteralControl(stringBuilder.ToString()));
		}
		if (string.IsNullOrEmpty(displayName))
		{
			return;
		}
		if (SPServiceContext.Current != (SPServiceContext)null && UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
		{
			HyperLink hyperLink = new HyperLink();
			if (contactUserListItem != null)
			{
				hyperLink.NavigateUrl = UserProfileGlobal.GetUserProfileURL("?accountname=", (string)((SPItem)contactUserListItem)["Name"]);
			}
			else
			{
				hyperLink.NavigateUrl = UserProfileGlobal.GetUserProfileURL("?user=", displayName);
			}
			hyperLink.Text = SPHttpUtility.HtmlEncode(displayName);
			tdUserInfo.Controls.Add(hyperLink);
		}
		else if (contactUserListItem != null)
		{
			HyperLink hyperLink2 = new HyperLink();
			hyperLink2.NavigateUrl = ResourceFilePath.LayoutsPageUrlWithSubWeb("userdisp.aspx") + "?" + SPHttpUtility.UrlKeyValueEncode("ID", ((SPItem)contactUserListItem).ID.ToString(CultureInfo.InvariantCulture));
			hyperLink2.Text = SPHttpUtility.HtmlEncode(displayName);
			tdUserInfo.Controls.Add(hyperLink2);
		}
		else
		{
			LiteralControl child = new LiteralControl(SPHttpUtility.HtmlEncode(displayName));
			tdUserInfo.Controls.Add(child);
		}
	}

	private Control CreateOneListItemString(string value)
	{
		return new LiteralControl((value != null) ? SPHttpUtility.HtmlEncode(value) : string.Empty);
	}

	private static ListItemPropertyImage CreateOneListItemPicture(SPListItem itm, string pictureUrl, string userName)
	{
		ListItemPropertyImage listItemPropertyImage = new ListItemPropertyImage();
		listItemPropertyImage.PictureUrl = new Uri(pictureUrl);
		listItemPropertyImage.ID = "contactFieldCtrl";
		listItemPropertyImage.ShowPlaceholder = false;
		listItemPropertyImage.AlternateText = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)7215), new object[1] { userName });
		listItemPropertyImage.ColumnName = GetStringSharePointUserInfoListFieldValueFromPropertyName(itm, "PictureURL");
		return listItemPropertyImage;
	}

	private string GetModifyWebPartLink()
	{
		StringBuilder stringBuilder = new StringBuilder(128);
		stringBuilder.Append("<a id=\"contactpart_modify_");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)this).ID));
		stringBuilder.Append("\" href=\"");
		stringBuilder.Append(ToolPane.GetShowToolPaneEvent((WebPart)(object)this, WebPartManager.EditDisplayMode));
		stringBuilder.Append("\">");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6602)));
		stringBuilder.Append("</a>");
		return stringBuilder.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (RenderCachedOutput(ref output))
		{
			return;
		}
		if (m_bShouldHide)
		{
			output.WriteLine("<div style='padding:4x'>");
			if (((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)262144))
			{
				output.WriteLine(GetModifyWebPartLink());
			}
			else
			{
				output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)6615)));
			}
			output.WriteLine("</div>");
		}
		else
		{
			base.RenderWebPart(output);
		}
		StoreCachedOutput(ref output);
	}
}
