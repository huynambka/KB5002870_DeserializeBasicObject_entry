using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[Designer(typeof(SPControlDesigner))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:ThisWeekInPicturesWebPart")]
public sealed class ThisWeekInPicturesWebPart : WebPart, IDesignerEventAccessor
{
	private enum ThisWeekInPicturesWebPartStatus
	{
		Normal,
		WebBindingFailed,
		PictureLibraryBindingFailed,
		ListBindingFailed,
		UnKnown
	}

	private const string webImageWidth = "880";

	private const string webImageHeight = "640";

	private ThisWeekInPicturesWebPartStatus status;

	private string UnKnownErrorMessage = "";

	private PortalListItemSiteMapNode item;

	private static CultureInfo cultureInfo = CultureInfo.CurrentCulture;

	private PortalSiteMapProvider siteMapProvider;

	private PortalWebSiteMapNode webNode;

	private PortalListSiteMapNode cachedList;

	private SiteMapNodeCollection listItemNodeCollection;

	private string m_strImageLibrary = "";

	private string m_strWebImageWidth = "880";

	private string m_strWebImageHeight = "640";

	[DefaultValue("")]
	[Resources("TWIPWebpart_Property_ImageLibrary_Text", "TWIPWebpart_ToolPart_Group", "TWIPWebpart_Property_ImageLibrary_Description")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ImageLibrary
	{
		get
		{
			return m_strImageLibrary;
		}
		set
		{
			m_strImageLibrary = value;
		}
	}

	[DefaultValue("880")]
	[Resources("TWIPWebpart_Property_SlideShowPopUp_Width_Text", "TWIPWebpart_ToolPart_Group", "TWIPWebpart_Property_SlideShowPopUp_Width_Description")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string WebImageWidth
	{
		get
		{
			return m_strWebImageWidth;
		}
		set
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				ushort.Parse(value, cultureInfo);
			}
			catch
			{
				throw new WebPartPageUserException(string.Format(cultureInfo, StringResourceManager.GetString((LocStringId)6506), new object[1] { value }));
			}
			m_strWebImageWidth = value;
		}
	}

	[DefaultValue("640")]
	[Resources("TWIPWebpart_Property_SlideShowPopUp_Height_Text", "TWIPWebpart_ToolPart_Group", "TWIPWebpart_Property_SlideShowPopUp_Height_Description")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string WebImageHeight
	{
		get
		{
			return m_strWebImageHeight;
		}
		set
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				ushort.Parse(value, cultureInfo);
			}
			catch
			{
				throw new WebPartPageUserException(string.Format(cultureInfo, StringResourceManager.GetString((LocStringId)6507), new object[1] { value }));
			}
			m_strWebImageHeight = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ToolPart[] array = (ToolPart[])(object)new ToolPart[2];
		array[1] = (ToolPart)new CustomPropertyToolPart();
		array[0] = (ToolPart)new WebPartToolPart();
		((CustomPropertyToolPart)array[1]).Expand(0);
		return array;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string strId)
	{
		string stringByStringId = StringResourceManager.GetStringByStringId(strId);
		if (stringByStringId == null)
		{
			return ((WebPart)this).LoadResource(strId);
		}
		return stringByStringId;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		SPWeb val = null;
		string text = "";
		ULS.SendTraceTag(926509168u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: Begin OnPreRender...");
		try
		{
			val = SPControl.GetContextWeb(((Control)(object)this).Context);
			if (val != null)
			{
				if (!string.IsNullOrEmpty(m_strImageLibrary))
				{
					siteMapProvider = PortalSiteMapProvider.WebSiteMapProvider;
					if (siteMapProvider != null)
					{
						ref PortalWebSiteMapNode reference = ref webNode;
						SiteMapNode siteMapNode = ((SiteMapProvider)(object)siteMapProvider).FindSiteMapNode(val.ServerRelativeUrl);
						reference = (PortalWebSiteMapNode)(object)((siteMapNode is PortalWebSiteMapNode) ? siteMapNode : null);
						if (webNode != null)
						{
							cachedList = siteMapProvider.GetCachedList(webNode, m_strImageLibrary, val);
							if (cachedList != null)
							{
								if (((object)cachedList.ListTemplateType).Equals((object)(SPListTemplateType)109))
								{
									SPQuery val2 = new SPQuery();
									val2.Query = "<View><Query><OrderBy><FieldRef Name=\"Modified\" Ascending=\"TRUE\" /></OrderBy></Query></View>";
									listItemNodeCollection = siteMapProvider.GetCachedListItemsByQuery(webNode, m_strImageLibrary, val2, val);
								}
								else
								{
									ULS.SendTraceTag(943141225u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: List " + ((SiteMapNode)(object)cachedList).Title + " retrieved from cache is not a Picture Libray");
									status = ThisWeekInPicturesWebPartStatus.PictureLibraryBindingFailed;
								}
							}
							else
							{
								ULS.SendTraceTag(943141226u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: List returned by cache is null.");
								status = ThisWeekInPicturesWebPartStatus.ListBindingFailed;
							}
						}
						else
						{
							ULS.SendTraceTag(943141227u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: PortalSiteMapNode for the web " + val.ServerRelativeUrl + " is null.");
							status = ThisWeekInPicturesWebPartStatus.UnKnown;
						}
					}
					else
					{
						ULS.SendTraceTag(943141228u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: PortalSiteMapProvider is null.");
						status = ThisWeekInPicturesWebPartStatus.UnKnown;
					}
				}
				else
				{
					ULS.SendTraceTag(943141229u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: Webpart property ImageLibrary is null or empty.");
					status = ThisWeekInPicturesWebPartStatus.ListBindingFailed;
				}
			}
			else
			{
				ULS.SendTraceTag(926509170u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: Web is null.");
				status = ThisWeekInPicturesWebPartStatus.WebBindingFailed;
			}
			if (listItemNodeCollection != null)
			{
				ULS.SendTraceTag(943141230u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: Got the items from the image library list...");
				text = cachedList.RootFolderUrl;
				if (listItemNodeCollection.Count > 0)
				{
					ref PortalListItemSiteMapNode reference2 = ref item;
					SiteMapNode siteMapNode2 = listItemNodeCollection[checked(listItemNodeCollection.Count - 1)];
					reference2 = (PortalListItemSiteMapNode)(object)((siteMapNode2 is PortalListItemSiteMapNode) ? siteMapNode2 : null);
				}
				string text2 = "\r\n                                            function ViewSlideShow_" + ((Control)(object)this).ClientID + "()\r\n                                            {\r\n                                                var slideShowUrl = \"" + text + "/Forms/SlidShow.aspx?ViewStyle=slideshow\";\r\n                                                var width=" + m_strWebImageWidth + ";\r\n                                                var height=" + m_strWebImageHeight + ";\r\n                                                var win=window.open(slideShowUrl,\"slideshow\",\"height=\" + height + \",width=\" + width + \",toolbar=no,menubar=no,scrollbars=no\");\r\n                                                if(win!=null)\r\n                                                    win.focus(); \r\n                                            }\r\n                                    ";
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "ViewSlideShowScript_" + ((Control)(object)this).ClientID, text2);
				ULS.SendTraceTag(926509172u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: Registered client script block ViewSlideShowScript_" + ((Control)(object)this).ClientID + "...");
				((WebPart)(object)this).TitleUrl = HttpEncodingUtility.UrlPathDecode(((SiteMapNode)(object)cachedList).Url);
			}
			else
			{
				ULS.SendTraceTag(926509173u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: List is null.");
				status = ThisWeekInPicturesWebPartStatus.ListBindingFailed;
			}
			ULS.SendTraceTag(926509174u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: End OnPreRender...");
		}
		catch (IndexOutOfRangeException ex)
		{
			ULS.SendTraceTag(943141231u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: Unexpected exception occured. Please review the call stack: " + ex.StackTrace);
			status = ThisWeekInPicturesWebPartStatus.UnKnown;
		}
		catch (NullReferenceException ex2)
		{
			ULS.SendTraceTag(943141232u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: Unexpected exception occured. Please review the call stack: " + ex2.StackTrace);
			status = ThisWeekInPicturesWebPartStatus.UnKnown;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		ULS.SendTraceTag(926509360u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: Begin RenderWebPart...");
		switch (status)
		{
		case ThisWeekInPicturesWebPartStatus.Normal:
			RenderHtml(writer);
			break;
		case ThisWeekInPicturesWebPartStatus.ListBindingFailed:
			if (string.IsNullOrEmpty(m_strImageLibrary))
			{
				SPHttpUtility.NoEncode((object)string.Format(cultureInfo, StringResourceManager.GetString((LocStringId)6501), new object[1] { ToolPane.GetShowToolPaneEvent((WebPart)(object)this, WebPartManager.EditDisplayMode) }), (TextWriter)writer);
			}
			else
			{
				SPHttpUtility.HtmlEncode(string.Format(cultureInfo, StringResourceManager.GetString((LocStringId)6502), new object[1] { m_strImageLibrary }), (TextWriter)writer);
			}
			break;
		case ThisWeekInPicturesWebPartStatus.WebBindingFailed:
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6503), (TextWriter)writer);
			break;
		case ThisWeekInPicturesWebPartStatus.PictureLibraryBindingFailed:
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6504), (TextWriter)writer);
			break;
		case ThisWeekInPicturesWebPartStatus.UnKnown:
			SPHttpUtility.HtmlEncode(string.Format(cultureInfo, StringResourceManager.GetString((LocStringId)6505), new object[1] { UnKnownErrorMessage }), (TextWriter)writer);
			break;
		default:
			ULS.SendTraceTag(926509361u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: Unsupported webpart status...");
			break;
		}
	}

	private void RenderHtml(HtmlTextWriter HtwWriter)
	{
		//IL_0266: Expected O, but got Unknown
		try
		{
			if (listItemNodeCollection.Count > 0 && item != null)
			{
				string text = "<TABLE border=\"0\" width=\"100%\" xmlns:twip=\"urn:schemas-microsoft-com:sharepoint:ThisWeekInPicturesWebPart\">";
				DateTime dateTime = DateTime.MinValue;
				object obj = item["ImageCreateDate"];
				if (obj != null)
				{
					try
					{
						dateTime = (DateTime)obj;
					}
					catch (InvalidCastException)
					{
						dateTime = DateTime.MinValue;
					}
				}
				if (dateTime != DateTime.MinValue)
				{
					text = text + "<TR>\r\n                            <TD align=\"center\">" + SPHttpUtility.HtmlEncode(dateTime.ToString("D", CultureInfo.CurrentCulture)) + " \r\n                            </TD>\r\n                            </TR>";
				}
				string value = ((item["EncodedAbsThumbnailUrl"] != null) ? item["EncodedAbsThumbnailUrl"].ToString() : null);
				string text2 = "";
				if (!string.IsNullOrEmpty(value))
				{
					text2 = item["Description"] as string;
					string text3 = ((SiteMapNode)(object)item).Title;
					if (text3 == null)
					{
						text3 = "";
					}
					string text4 = text;
					text = text4 + "<TR>\r\n                                            <TD align=\"center\">\r\n                                                <A ID=\"diidSlideShowButton\" accesskey=\"1\" HREF=\"javascript:\" onClick=\"javascript:ViewSlideShow_" + ((Control)(object)this).ClientID + "();javascript:return false;\">\r\n                                                <IMG align=\"center\" border=\"0\" SRC=\"" + SPHttpUtility.HtmlUrlAttributeEncode(item["EncodedAbsThumbnailUrl"].ToString()) + "\" alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(text3) + "\">\r\n                                                </A>\r\n                                            </TD>\r\n                                        </TR>";
				}
				if (!string.IsNullOrEmpty(text2))
				{
					text = text + "<TR>\r\n                                            <TD align=\"center\">\r\n                                                " + SPHttpUtility.HtmlEncode(text2) + "\r\n                                            </TD>\r\n                                        </TR>";
				}
				string text5 = text;
				text = text5 + "<TR>\r\n                                            <TD align=\"left\">\r\n                                             <table width=100% cellpadding=0 cellspacing=0 border=0 > \r\n                                                 <tr> \r\n                                                  <td colspan=\"2\" class=\"ms-partline\">\r\n                                                   <IMG SRC=\"/_layouts/images/blank.gif\" width=\"1\" height=\"1\" alt=\"\"></td></tr>\r\n                                                 <tr>\r\n                                                   <td class=\"ms-addnew\" style=\"padding-bottom: 3px\">\r\n                                                     <img src=\"/_layouts/images/rect.gif\" alt=\"\">&nbsp;\r\n                                                     <A accesskey=\"2\" style=\"font-family: tahoma;font-size: 8pt;color: #003399;text-decoration: none;\" ID=\"diidSlideShowButton\" HREF=\"javascript:\" onClick=\"javascript:ViewSlideShow_" + ((Control)(object)this).ClientID + "();javascript:return false;\">\r\n                                                         " + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7066)) + "\r\n\t                                                </A>\r\n                                                   </td>\r\n                                                  </tr>\r\n                                              </table>\r\n                                            </TD>\r\n                                        </TR>";
				text += "</TABLE>";
				HtwWriter.Write(text);
				ULS.SendTraceTag(926509362u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: Item from the image library " + m_strImageLibrary + " rendered.");
			}
			else
			{
				string value2 = "<TABLE border=\"0\" width=\"100%\" xmlns:twip=\"urn:schemas-microsoft-com:sharepoint:ThisWeekInPicturesWebPart\">\r\n                                        <tr>\r\n                                            <td>" + string.Format(cultureInfo, StringResourceManager.GetString((LocStringId)6500), new object[1] { m_strImageLibrary }) + "\r\n                                            </td>\r\n                                        </tr>\r\n                                        </TABLE>\r\n                                     ";
				HtwWriter.Write(value2);
			}
			ULS.SendTraceTag(926509363u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "ThisWeekInPictures: End RenderWebPart...");
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			HtwWriter.Write(((Exception)(object)ex3).Message);
			ULS.SendExceptionTag(926509364u, ULSCat.msoulscat_SPS_WebParts, (Exception)(object)ex3);
		}
		catch (ArgumentException ex4)
		{
			HtwWriter.Write(ex4.Message);
			ULS.SendExceptionTag(926509365u, ULSCat.msoulscat_SPS_WebParts, ex4);
		}
		catch (IndexOutOfRangeException ex5)
		{
			HtwWriter.Write(ex5.Message);
			ULS.SendExceptionTag(926509366u, ULSCat.msoulscat_SPS_WebParts, ex5);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
	{
		((Control)(object)this).OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
	{
		((Control)(object)this).OnPreRender(e);
	}
}
