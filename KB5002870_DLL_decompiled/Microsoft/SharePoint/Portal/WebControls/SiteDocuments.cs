using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:sitedocumentswebpart")]
public class SiteDocuments : WebPartLoc, IPostBackEventHandler, ICallbackEventHandler
{
	internal const string k_strRadioSelectionValue = "Select";

	private const string k_designTimeText = "\r\n<table id='example' cellpadding=0 cellspacing=0 width='100%'>\r\n <tr>\r\n  <td>\r\n    <table class='ms-menutoolbar' cellpadding='2' cellspacing='0' border='0' id='example2' width='100%'>\r\n     <tr>\r\n      <td id='example3'><div id='example4' class='ms-menubuttoninactivehover' nowrap='nowrap'><a href='#'>{0}</a></div></td>\r\n      <td class=ms-separator>|</td>\r\n      <td class='ms-toolbar' nowrap='true'>\r\n       <table height='100%' cellspacing='0' id='example5' class='ms-vb ms-splitbutton'>\r\n        <tr>\r\n         <td valign='middle' class='ms-splitbuttontext' nowrap='nowrap'><a href='#'>{1}</a></td>\r\n        </tr>\r\n       </table>\r\n      </td>\r\n      <td width='99%' class='ms-toolbar' nowrap><IMG SRC='/_layouts/images/blank.gif' width=1 height=18 alt=''></td>\r\n     </tr>\r\n    </table>\r\n   </td>\r\n  </tr>\r\n  <tr>\r\n   <td width='100%' height='100%'>\r\n    <table width='100%' height='100%'  id='example6'>\r\n     <tr>\r\n      <td class='ms-vb' style='padding-left:4px; padding-right:4px'><a  href='#' target='_top'>{2}</a></td>\r\n     </tr>\r\n     <tr>\r\n      <td>\r\n       <table TOPLEVEL border='0' cellpadding='0' cellspacing='0' width='100%'>\r\n        <tr>\r\n         <td>\r\n          <table border='0' cellpadding='0' cellspacing='0' width='100%'>\r\n           <tr class='ms-WPHeader'>\r\n            <td title='Documents' id='example7' style='width:100%;'><h3 class='ms-standardHeader ms-WPTitle'><nobr><span>{3}</span><span id='example8'></span></nobr></h3></td>\r\n           </tr>\r\n          </table>\r\n         </td>\r\n        </tr>\r\n        <tr>\r\n         <td class='' valign='top'>\r\n          <div WebPartID='00000000-0000-0000-0000-000000000000' HasPers='true' id='example9' width='100%' OnlyForMePart='true' allowDelete='false' style='' >\r\n           <table width='100%'>\r\n            <tr><td class='ms-vb'>{4}</td></tr>\r\n           </table>\r\n          </div>\r\n         </td>\r\n        </tr>\r\n       </table>\r\n      </td>\r\n     </tr>\r\n     <tr>\r\n      <td>\r\n       <div class='ms-PartSpacingVertical'></div>\r\n      </td>\r\n     </tr>\r\n     <tr>\r\n      <td>\r\n       <table TOPLEVEL border='0' cellpadding='0' cellspacing='0' width='100%'>\r\n        <tr>\r\n         <td>\r\n          <table border='0' cellpadding='0' cellspacing='0' width='100%'>\r\n           <tr class='ms-WPHeader'>\r\n            <td title='Documents' id='example7' style='width:100%;'><h3 class='ms-standardHeader ms-WPTitle'><nobr><span>{5}</span><span id='example8'></span></nobr></h3></td>\r\n           </tr>\r\n          </table>\r\n         </td>\r\n        </tr>\r\n        <tr>\r\n         <td class='' valign='top'>\r\n          <div WebPartID='00000000-0000-0000-0000-000000000000' HasPers='true' id='example9' width='100%' OnlyForMePart='true' allowDelete='false' style='' >\r\n           <table width='100%'>\r\n            <tr><td class='ms-vb'>{4}</td></tr>\r\n           </table>\r\n          </div>\r\n         </td>\r\n        </tr>\r\n       </table>\r\n      </td>\r\n     </tr>\r\n    </table>\r\n   </td>\r\n  </tr>\r\n </table>";

	private const int k_showTasksFallBackHeight = 400;

	private const int k_noShowTasksFallBackHeight = 325;

	private string m_eventArgument;

	private SerializableTab m_forceSelectTab;

	private static readonly Guid ValidateInputUrlKillSwitch = new Guid("6D79361E-2F69-42FA-8637-BCF662EB453F");

	private Hashtable m_htMemberships = new Hashtable();

	private bool? m_HasPermissionToEdit;

	private int m_NumCharsBeforeEllipses = 30;

	private int m_NumLinksBeforeMore = 5;

	private bool m_UserControlledNav;

	private bool m_ShowTasks;

	private bool m_ShowMemberships = true;

	private string m_xmlUserTabs;

	private string m_AppendUrl = "_layouts/MyInfo.aspx";

	protected override string DesignTimeHtml => string.Format(CultureInfo.InvariantCulture, "\r\n<table id='example' cellpadding=0 cellspacing=0 width='100%'>\r\n <tr>\r\n  <td>\r\n    <table class='ms-menutoolbar' cellpadding='2' cellspacing='0' border='0' id='example2' width='100%'>\r\n     <tr>\r\n      <td id='example3'><div id='example4' class='ms-menubuttoninactivehover' nowrap='nowrap'><a href='#'>{0}</a></div></td>\r\n      <td class=ms-separator>|</td>\r\n      <td class='ms-toolbar' nowrap='true'>\r\n       <table height='100%' cellspacing='0' id='example5' class='ms-vb ms-splitbutton'>\r\n        <tr>\r\n         <td valign='middle' class='ms-splitbuttontext' nowrap='nowrap'><a href='#'>{1}</a></td>\r\n        </tr>\r\n       </table>\r\n      </td>\r\n      <td width='99%' class='ms-toolbar' nowrap><IMG SRC='/_layouts/images/blank.gif' width=1 height=18 alt=''></td>\r\n     </tr>\r\n    </table>\r\n   </td>\r\n  </tr>\r\n  <tr>\r\n   <td width='100%' height='100%'>\r\n    <table width='100%' height='100%'  id='example6'>\r\n     <tr>\r\n      <td class='ms-vb' style='padding-left:4px; padding-right:4px'><a  href='#' target='_top'>{2}</a></td>\r\n     </tr>\r\n     <tr>\r\n      <td>\r\n       <table TOPLEVEL border='0' cellpadding='0' cellspacing='0' width='100%'>\r\n        <tr>\r\n         <td>\r\n          <table border='0' cellpadding='0' cellspacing='0' width='100%'>\r\n           <tr class='ms-WPHeader'>\r\n            <td title='Documents' id='example7' style='width:100%;'><h3 class='ms-standardHeader ms-WPTitle'><nobr><span>{3}</span><span id='example8'></span></nobr></h3></td>\r\n           </tr>\r\n          </table>\r\n         </td>\r\n        </tr>\r\n        <tr>\r\n         <td class='' valign='top'>\r\n          <div WebPartID='00000000-0000-0000-0000-000000000000' HasPers='true' id='example9' width='100%' OnlyForMePart='true' allowDelete='false' style='' >\r\n           <table width='100%'>\r\n            <tr><td class='ms-vb'>{4}</td></tr>\r\n           </table>\r\n          </div>\r\n         </td>\r\n        </tr>\r\n       </table>\r\n      </td>\r\n     </tr>\r\n     <tr>\r\n      <td>\r\n       <div class='ms-PartSpacingVertical'></div>\r\n      </td>\r\n     </tr>\r\n     <tr>\r\n      <td>\r\n       <table TOPLEVEL border='0' cellpadding='0' cellspacing='0' width='100%'>\r\n        <tr>\r\n         <td>\r\n          <table border='0' cellpadding='0' cellspacing='0' width='100%'>\r\n           <tr class='ms-WPHeader'>\r\n            <td title='Documents' id='example7' style='width:100%;'><h3 class='ms-standardHeader ms-WPTitle'><nobr><span>{5}</span><span id='example8'></span></nobr></h3></td>\r\n           </tr>\r\n          </table>\r\n         </td>\r\n        </tr>\r\n        <tr>\r\n         <td class='' valign='top'>\r\n          <div WebPartID='00000000-0000-0000-0000-000000000000' HasPers='true' id='example9' width='100%' OnlyForMePart='true' allowDelete='false' style='' >\r\n           <table width='100%'>\r\n            <tr><td class='ms-vb'>{4}</td></tr>\r\n           </table>\r\n          </div>\r\n         </td>\r\n        </tr>\r\n       </table>\r\n      </td>\r\n     </tr>\r\n    </table>\r\n   </td>\r\n  </tr>\r\n </table>", StringResourceManager.GetString((LocStringId)6637), StringResourceManager.GetString((LocStringId)1735), StringResourceManager.GetString((LocStringId)7354), StringResourceManager.GetString((LocStringId)6616), StringResourceManager.GetString((LocStringId)7355), StringResourceManager.GetString((LocStringId)6617));

	internal bool HasPermissionToEdit
	{
		get
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Invalid comparison between Unknown and I4
			if (!m_HasPermissionToEdit.HasValue)
			{
				WebPartManager webPartManager = ((WebPart)(object)this).WebPartManager;
				SPWebPartManager val = (SPWebPartManager)(object)((webPartManager is SPWebPartManager) ? webPartManager : null);
				if (val == null)
				{
					return false;
				}
				Permissions permissions = val.GetPermissions((WebPart)(object)this);
				m_HasPermissionToEdit = (int)permissions == 0;
			}
			return m_HasPermissionToEdit.Value;
		}
	}

	[DefaultValue(30)]
	[Resources("Webpart_Property_NumCharsBeforeEllipses_Text", "Webpart_PropertySection_View_Text", "Webpart_Property_NumCharsBeforeEllipses_Description")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int NumberOfCharactersBeforeEllipses
	{
		get
		{
			return m_NumCharsBeforeEllipses;
		}
		set
		{
			m_NumCharsBeforeEllipses = ((value <= 0) ? 30 : value);
		}
	}

	[Browsable(false)]
	[DefaultValue(5)]
	[Resources("Webpart_Property_NumTabsBeforeMoreDropdown_Text", "Webpart_PropertySection_View_Text", "Webpart_Property_NumTabsBeforeMoreDropdown_Description")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int NumberOfLinksBeforeMoreMenu
	{
		get
		{
			return m_NumLinksBeforeMore;
		}
		set
		{
			m_NumLinksBeforeMore = ((value <= 0) ? 5 : value);
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool UserControlledNavigation
	{
		get
		{
			return m_UserControlledNav;
		}
		set
		{
			m_UserControlledNav = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowTasks
	{
		get
		{
			return m_ShowTasks;
		}
		set
		{
			m_ShowTasks = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowMemberships
	{
		get
		{
			return m_ShowMemberships;
		}
		set
		{
			m_ShowMemberships = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string UserTabs
	{
		get
		{
			return m_xmlUserTabs;
		}
		set
		{
			m_xmlUserTabs = value;
		}
	}

	[DefaultValue("_layouts/MyInfo.aspx")]
	[Resources("Webpart_Property_AppendUrl_Text", "Webpart_PropertySection_URL_Text", "Webpart_Property_AppendUrl_Description")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string AppendUrl
	{
		get
		{
			return m_AppendUrl;
		}
		set
		{
			m_AppendUrl = value;
		}
	}

	private static void ValidateInputUrl(string url)
	{
		if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7288));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaiseCallbackEvent(string eventArgument)
	{
		m_eventArgument = eventArgument;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		//IL_0041: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		ValidateInputUrl(m_eventArgument);
		Uri uri = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(new Uri(m_eventArgument), (SPUrlZone?)(SPUrlZone)0);
		try
		{
			SearchServiceApplicationProxy val = null;
			try
			{
				val = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
			}
			catch (SearchServiceNotFoundException ex)
			{
				SearchServiceNotFoundException ex2 = ex;
				ULS.SendTraceTag(1667904631u, ULSCat.msoulscat_SPS_People, ULSTraceLevel.High, "SiteDocuments: Search Service not found, {0}", ((object)ex2).ToString());
			}
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				FullTextSqlQuery val2 = new FullTextSqlQuery(val);
				try
				{
					string text = PersonalSpaceGlobal.EnsureNoTrailingSlash(uri.AbsoluteUri).Replace("'", "''");
					((Query)val2).QueryText = "select title from scope() where path = '" + text + "' and (contentclass = 'STS_Site' or contentclass = 'STS_Web')";
					((Query)val2).ResultTypes = (ResultType)1;
					ResultTableCollection val3 = ((Query)val2).Execute();
					_ = string.Empty;
					ResultTable val4 = val3[(ResultType)1];
					try
					{
						if (val4.Read())
						{
							return (string)val4["title"];
						}
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(959473721u, ULSCat.msoulscat_SPS_UserProfiles, ex3);
			return string.Empty;
		}
		return string.Empty;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		SerializableTab serializableTab = SerializableTab.DeSerializeTab(eventArgument);
		SerializableTab serializableTab2 = null;
		if (serializableTab.TabType == TabType.CreateForm)
		{
			string[] array = serializableTab.Pair.Text.Split(':');
			if (array.Length == 4)
			{
				string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, array[0], (SPRequestParameterSource)1);
				string value2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, array[1], (SPRequestParameterSource)1);
				string value3 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, array[2], (SPRequestParameterSource)1);
				string text = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, array[3], (SPRequestParameterSource)1);
				if (!SPKillSwitch.IsActivated(ValidateInputUrlKillSwitch, "4/1/2017", "ValidateInputUrl"))
				{
					ValidateInputUrl(text);
				}
				if (value == "Select")
				{
					serializableTab2 = SerializableTab.DeSerializeTab(value2);
				}
				else
				{
					serializableTab2 = new SerializableTab();
					serializableTab2.TabType = TabType.UserChoice;
					serializableTab2.Pair = new TextUriPair(value3, null);
					if (text.EndsWith("default.aspx", StringComparison.OrdinalIgnoreCase))
					{
						text = text.Substring(0, checked(text.Length - "default.aspx".Length));
					}
					serializableTab2.Pair.uri = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(new Uri(text), (SPUrlZone?)ServerApplication.CurrentUrlZone);
				}
			}
		}
		else
		{
			serializableTab2 = serializableTab;
		}
		if (serializableTab2 == null)
		{
			ULS.SendTraceTag(959473761u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "Tab was posted back but there is nothing to do.");
			return;
		}
		List<SerializableTab> list = SerializableTab.DeSerializeTabList(m_xmlUserTabs);
		IPersonalPage personalPage = ((Control)(object)this).Page as IPersonalPage;
		if (list.Count == 0 && personalPage != null)
		{
			list = GetHarvestedTabs(personalPage);
			while (list.Count > NumberOfLinksBeforeMoreMenu)
			{
				list.RemoveAt(NumberOfLinksBeforeMoreMenu);
			}
		}
		SerializableTab serializableTab3 = null;
		foreach (SerializableTab item in list)
		{
			if (item.Pair.uri == serializableTab2.Pair.uri)
			{
				serializableTab3 = item;
				break;
			}
		}
		if (serializableTab3 != null)
		{
			list.Remove(serializableTab3);
		}
		if (serializableTab2.TabType != TabType.Delete)
		{
			list.Add(serializableTab2);
			if (serializableTab2.TabType == TabType.UserChoice)
			{
				m_forceSelectTab = serializableTab2;
			}
		}
		UserTabs = SerializableTab.SerializeTabList(list);
		((WebPart)this).SaveProperties = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(object sender, EventArgs e)
	{
		IPersonalPage personalPage = ((Control)(object)this).Page as IPersonalPage;
		if (((WebPart)(object)this).Hidden)
		{
			return;
		}
		CssRegistration.Register("Themable/portal.css");
		if (personalPage == null && ShowMemberships)
		{
			((Control)(object)this).Controls.Add(new LiteralControl("<a class=ms-vb>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4470)) + "</a>"));
			return;
		}
		int result = 0;
		if (((WebPart)this).Height != null && ((WebPart)this).Height.EndsWith("px", StringComparison.OrdinalIgnoreCase))
		{
			string s = ((WebPart)this).Height.Substring(0, checked(((WebPart)this).Height.Length - 2));
			if (!int.TryParse(s, out result))
			{
				result = 0;
			}
		}
		int num = (ShowTasks ? 400 : 325);
		if (num < result)
		{
			num = result;
		}
		SiteDocumentFraming siteDocumentFraming = new SiteDocumentFraming(result, num);
		SiteDocumentsAddControl siteDocumentsAddControl = null;
		if (UserControlledNavigation)
		{
			siteDocumentsAddControl = new SiteDocumentsAddControl(this);
		}
		((WebPart)this).UseDefaultStyles = false;
		((Control)(object)this).Controls.Add(new LiteralControl("<table id='" + HttpEncodingUtility.HtmlAttributeEncode(((Control)(object)this).ClientID + "_sitedocswp") + "' cellpadding=0 cellspacing=0 width='100%' height='100%'><tr><td>"));
		bool fEditable = UserControlledNavigation && HasPermissionToEdit;
		SiteDocumentInfo siteDocumentInfo = new SiteDocumentInfo(fEditable);
		SiteDocumentSelector siteDocumentSelector = ((!UserControlledNavigation) ? ((SiteDocumentSelector)new AutomaticSiteDocumentsSelector(siteDocumentsAddControl, siteDocumentInfo, siteDocumentFraming, this, personalPage)) : ((SiteDocumentSelector)new UserControlledSiteDocumentsSelector(siteDocumentsAddControl, siteDocumentInfo, siteDocumentFraming, this, personalPage)));
		((Control)(object)this).Controls.Add(siteDocumentSelector);
		((Control)(object)this).Controls.Add(new LiteralControl("</td></tr>"));
		if (UserControlledNavigation && ShowMemberships && !HasPermissionToEdit)
		{
			((Control)(object)this).Controls.Add(new LiteralControl("<tr><td><div class=\"ms-listdescription ms-vb\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6622)) + "</div></td></tr>"));
		}
		((Control)(object)this).Controls.Add(new LiteralControl("<tr><td width='100%' height='100%'>"));
		((Control)(object)this).Controls.Add(siteDocumentFraming);
		if (siteDocumentsAddControl != null)
		{
			((Control)(object)this).Controls.Add(siteDocumentsAddControl);
		}
		((Control)(object)this).Controls.Add(siteDocumentInfo);
		((Control)(object)this).Controls.Add(new LiteralControl("</td></tr></table>"));
		PopulateSelector(siteDocumentSelector, personalPage);
		if (!m_UserControlledNav && siteDocumentSelector.TabCount <= 0)
		{
			((Control)(object)this).Controls.Clear();
			string format = StringResourceManager.GetString((LocStringId)8071);
			format = string.Format(CultureInfo.CurrentCulture, format, new object[1] { (string)personalPage.Profile["PreferredName"].Value });
			((Control)(object)this).Controls.Add(new LiteralControl("<div style=\"padding: 5px;\">" + SPHttpUtility.HtmlEncode(format) + "</div>"));
		}
		if (!((WebPart)(object)this).Hidden)
		{
			base.OnPreRender(sender, e);
		}
	}

	private void PopulateSelector(SiteDocumentSelector selector, IPersonalPage objPage)
	{
		List<SerializableTab> harvestedTabs = GetHarvestedTabs(objPage);
		if (UserControlledNavigation)
		{
			List<SerializableTab> list = null;
			list = SerializableTab.DeSerializeTabList(m_xmlUserTabs);
			if (list.Count == 0)
			{
				for (int i = 0; i < NumberOfLinksBeforeMoreMenu && i < harvestedTabs.Count; i = checked(i + 1))
				{
					list.Add(harvestedTabs[i]);
				}
			}
			selector.SetUserChoice(list, m_forceSelectTab);
		}
		selector.SetHarvested(harvestedTabs);
		selector.NodePushComplete();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		((WebPart)this).Render(writer);
	}

	private SerializableTab TabFromMemberGroup(long memberGroupId)
	{
		MemberGroup memberGroup = (MemberGroup)m_htMemberships[memberGroupId];
		if (memberGroup == null)
		{
			ULS.SendTraceTag(959473763u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "SiteDocuments.TabFromMemberGroup: Tried to add member group that was not in the pre-cached list of all groups, might have been deleted.");
			return null;
		}
		if (memberGroup.Source != MembershipSource.SharePointSite)
		{
			return null;
		}
		Uri uriInit = new Uri(memberGroup.Url);
		SerializableTab serializableTab = new SerializableTab();
		serializableTab.TabType = TabType.UserChoice;
		serializableTab.Pair = new TextUriPair(memberGroup.DisplayName, uriInit);
		return serializableTab;
	}

	private List<SerializableTab> GetHarvestedTabs(IPersonalPage objPage)
	{
		List<SerializableTab> list = new List<SerializableTab>();
		if (objPage == null || !ShowMemberships)
		{
			return list;
		}
		UserProfile profile = objPage.Profile;
		Membership[] array = null;
		try
		{
			array = profile.Memberships.GetItems(MySitePublicWebPartPage.GetEffectivePrivacy(((Control)(object)this).Page), MembershipSortType.Size);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929593720u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SiteDocuments: Error loading Memberships: {0}.", ex);
		}
		if (array != null)
		{
			Membership[] array2 = array;
			foreach (Membership membership in array2)
			{
				MemberGroup membershipGroup = membership.MembershipGroup;
				m_htMemberships[membershipGroup.Id] = membershipGroup;
				SerializableTab serializableTab = TabFromMemberGroup(membershipGroup.Id);
				if (serializableTab != null)
				{
					list.Add(serializableTab);
				}
			}
		}
		return list;
	}
}
