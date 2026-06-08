using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:BlogView")]
public class BlogView : DataFormWebPart, IDesignTimeHtmlProvider
{
	private BlogViewDataSource m_DataSource;

	private SPWeb m_BlogWeb;

	private int m_PostsToShow = 3;

	internal SPWeb BlogWeb => m_BlogWeb;

	[Browsable(true)]
	[DefaultValue(3)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int PostsToShow
	{
		get
		{
			return m_PostsToShow;
		}
		set
		{
			m_PostsToShow = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnUnload(EventArgs e)
	{
		((WebPart)this).OnUnload(e);
		if (m_BlogWeb != null)
		{
			m_BlogWeb.Close();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void DataBind()
	{
		if (!((WebPart)(object)this).Hidden)
		{
			((DataFormWebPart)this).DataBind();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void DataBind(bool raiseOnDataBinding)
	{
		if (!((WebPart)(object)this).Hidden)
		{
			((Control)this).DataBind(raiseOnDataBinding);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((WebPart)this).OnInit(e);
		if (((Control)this).DesignMode || ((Control)(object)this).Page.IsCallback)
		{
			return;
		}
		if (SPContext.Current.IsDesignTime)
		{
			((DataFormWebPart)this).DataSourceID = string.Empty;
			((DataFormWebPart)this).DataSource = null;
			return;
		}
		RetrieveUserProfile();
		if (!(((Control)(object)this).Page is IPersonalPage { PersonalSite: var personalSite }))
		{
			((WebPart)(object)this).Hidden = true;
			return;
		}
		if (personalSite == null)
		{
			((WebPart)(object)this).Hidden = true;
			return;
		}
		string text = ((StringDictionary)(object)personalSite.RootWeb.Properties)["urn:schemas-microsoft-com:sharepoint:portal:profile:BlogWebId"];
		if (string.IsNullOrEmpty(text))
		{
			if (personalSite.RootWeb.CurrentUser != null && personalSite.RootWeb.CurrentUser.IsSiteAdmin)
			{
				ShowCreateBlogLink();
			}
			else
			{
				((WebPart)(object)this).Hidden = true;
			}
			return;
		}
		string empty = string.Empty;
		string empty2 = string.Empty;
		Guid empty3 = Guid.Empty;
		try
		{
			Guid guid = new Guid(text);
			m_BlogWeb = personalSite.OpenWeb(guid);
			empty = PersonalSpaceGlobal.EnsureTrailingSlash(m_BlogWeb.Url);
			empty2 = empty + SPUtility.GetLocalizedString("$Resources:core,lists_Folder", (string)null, m_BlogWeb.Language) + "/" + SPUtility.GetLocalizedString("$Resources:core,blogcatagories_Folder", (string)null, m_BlogWeb.Language) + "/Category.aspx";
			empty3 = personalSite.ID;
			SPList val = null;
			try
			{
				val = BlogViewUtility.GetList(m_BlogWeb, (SPListTemplateType)301);
			}
			catch (ArgumentException)
			{
				((WebPart)(object)this).Hidden = true;
				return;
			}
			if (val.ItemCount == 0 && ((Control)(object)this).Page is MySitePublicWebPartPage)
			{
				((WebPart)(object)this).Hidden = true;
				return;
			}
			((WebPart)(object)this).TitleUrl = empty;
			((DataFormWebPart)this).ParameterBindings = "\r\n    \t            <ParameterBinding Name='webUrl' Location='None' DefaultValue='" + empty + "'/>\r\n    \t            <ParameterBinding Name='webCategoriesUrl' Location='None' DefaultValue='" + empty2 + "'/>\r\n            \t    <ParameterBinding Name='emptyText' Location='None' DefaultValue='There are no posts in this category.'/>";
			m_DataSource = new BlogViewDataSource(this, ((Control)(object)this).Page is MySitePublicWebPartPage);
			m_DataSource.SelectParameters.Add("SiteID", empty3.ToString());
			m_DataSource.ID = "postdatasource";
			m_DataSource.UseInternalName = true;
			m_DataSource.IncludeHidden = true;
			m_DataSource.SelectCommand = "<View>\r\n                    <RowLimit>" + PostsToShow.ToString(CultureInfo.InvariantCulture) + "</RowLimit>\r\n                    <Query>\r\n                        <Where>\r\n                                <Geq><FieldRef Name='PublishedDate'/><Value Type='DateTime'>" + SPUtility.CreateISO8601DateTimeFromSystemDateTime(DateTime.Now.AddMonths(-1)) + "</Value></Geq>\r\n                        </Where>\r\n                        <OrderBy>\r\n                            <FieldRef Name='PublishedDate' Ascending='FALSE'/><FieldRef Name='ID' Ascending='FALSE'/>\r\n                        </OrderBy>\r\n                    </Query></View>";
			((DataFormWebPart)this).DataSource = m_DataSource;
		}
		catch (FileNotFoundException)
		{
			if (personalSite.RootWeb.CurrentUser.IsSiteAdmin)
			{
				ShowCreateBlogLink();
			}
			else
			{
				((WebPart)(object)this).Hidden = true;
			}
			return;
		}
		catch (UnauthorizedAccessException)
		{
			((WebPart)(object)this).Hidden = true;
			return;
		}
		if (string.IsNullOrEmpty(((DataFormWebPart)this).Xsl) && string.IsNullOrEmpty(((DataFormWebPart)this).XslLink))
		{
			((DataFormWebPart)this).Xsl = "<xsl:stylesheet xmlns:x=\"http://www.w3.org/2001/XMLSchema\" xmlns:d=\"http://schemas.microsoft.com/sharepoint/dsp\" version=\"1.0\" exclude-result-prefixes=\"d xsl msxsl ddwrt xmlns x __designer WebControls asp ddwrt2\" xmlns:ddwrt=\"http://schemas.microsoft.com/WebParts/v2/DataView/runtime\" xmlns:asp=\"http://schemas.microsoft.com/ASPNET/20\" xmlns:__designer=\"http://schemas.microsoft.com/WebParts/v2/DataView/designer\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\" xmlns:WebControls=\"Microsoft.Sharepoint.WebControls\" xmlns:ddwrt2=\"urn:frontpage:internal\">\r\n<xsl:output method=\"html\" indent=\"no\"/>\r\n<xsl:param name=\"dvt_apos\">'</xsl:param>\r\n<xsl:param name=\"filterParam\"></xsl:param>\r\n<xsl:param name=\"webUrl\"></xsl:param>\r\n<xsl:param name=\"emptyText\"></xsl:param>\r\n<xsl:variable name=\"dvt_1_automode\">0</xsl:variable>\r\n<xsl:template match=\"/\">\r\n   <xsl:call-template name=\"dvt_1\"/>\r\n</xsl:template>\r\n<xsl:template name=\"dvt_1\" xmlns:ddwrt=\"http://schemas.microsoft.com/WebParts/v2/DataView/runtime\" xmlns:asp=\"http://schemas.microsoft.com/ASPNET/20\" xmlns:__designer=\"http://schemas.microsoft.com/WebParts/v2/DataView/designer\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\" xmlns:WebControls=\"Microsoft.Sharepoint.WebControls\">\r\n   <xsl:param name=\"ParentPath\" />\r\n   <xsl:variable name=\"dvt_StyleName\">Commas</xsl:variable>\r\n   <xsl:variable name=\"Rows\" select=\"/dsQueryResponse/NewDataSet/Row\" />\r\n   <xsl:variable name=\"RowCount\" select=\"count($Rows)\"/>\r\n   <xsl:variable name=\"IsEmpty\" select=\"$RowCount = 0\"/>\r\n   <xsl:choose>\r\n      <xsl:when test=\"$IsEmpty\">\r\n         <xsl:call-template name=\"dvt_1.empty\"/>\r\n      </xsl:when>\r\n      <xsl:otherwise>\r\n         <xsl:call-template name=\"dvt_1.body\">\r\n            <xsl:with-param name=\"ParentPath\" select=\"$ParentPath\" />\r\n            <xsl:with-param name=\"Rows\" select=\"$Rows\" />\r\n         </xsl:call-template>\r\n      </xsl:otherwise>\r\n   </xsl:choose>\r\n</xsl:template>\r\n<xsl:template name=\"dvt_1.empty\" xmlns:ddwrt=\"http://schemas.microsoft.com/WebParts/v2/DataView/runtime\" xmlns:asp=\"http://schemas.microsoft.com/ASPNET/20\" xmlns:__designer=\"http://schemas.microsoft.com/WebParts/v2/DataView/designer\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\" xmlns:WebControls=\"Microsoft.Sharepoint.WebControls\">\r\n   <xsl:value-of select=\"$emptyText\"/>\r\n</xsl:template>\r\n<xsl:template name=\"dvt_1.body\" xmlns:ddwrt=\"http://schemas.microsoft.com/WebParts/v2/DataView/runtime\" xmlns:asp=\"http://schemas.microsoft.com/ASPNET/20\" xmlns:__designer=\"http://schemas.microsoft.com/WebParts/v2/DataView/designer\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\" xmlns:WebControls=\"Microsoft.Sharepoint.WebControls\">\r\n   <xsl:param name=\"ParentPath\" />\r\n   <xsl:param name=\"Rows\" />\r\n   <xsl:for-each select=\"$Rows\">\r\n      <xsl:variable name=\"SrcPos\">\r\n         <xsl:number />\r\n      </xsl:variable>\r\n      <xsl:call-template name=\"dvt_1.rowview\">\r\n         <xsl:with-param name=\"ParentPath\" select=\"$ParentPath\" />\r\n         <xsl:with-param name=\"SrcPos\" select=\"$SrcPos\" />\r\n      </xsl:call-template>\r\n   </xsl:for-each>\r\n</xsl:template>\r\n<xsl:template name=\"dvt_1.rowview\" xmlns:ddwrt=\"http://schemas.microsoft.com/WebParts/v2/DataView/runtime\" xmlns:asp=\"http://schemas.microsoft.com/ASPNET/20\" xmlns:__designer=\"http://schemas.microsoft.com/WebParts/v2/DataView/designer\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\" xmlns:WebControls=\"Microsoft.Sharepoint.WebControls\">\r\n   <xsl:param name=\"ParentPath\" />\r\n   <xsl:param name=\"SrcPos\" />\r\n   <h3 class=\"ms-PostDate\" style='margin-left:5px;padding-top:3px;'>\r\n      <xsl:value-of select=\"ddwrt:FormatDateTime(string(@PublishedDate),1033, 'MMMM dd, yyyy')\" />\r\n   </h3>\r\n   <div class=\"ms-PostTitle\" style='margin-left:5px;'>\r\n      <a style=\"color: #295AC6;\">\r\n         <xsl:attribute name=\"href\"><xsl:value-of select=\"$webUrl\" disable-output-escaping=\"yes\" />$Resources:core,lists_Folder;/$Resources:core,blogpost_Folder;/Post.aspx?ID=<xsl:value-of select=\"@ID\"/></xsl:attribute><xsl:value-of select=\"@Title\" />\r\n      </a>\r\n   </div>\r\n   <div class=\"ms-PostBody\" style='margin-left:5px;'>\r\n      <xsl:value-of select=\"@Body\" disable-output-escaping=\"yes\" />\r\n   </div>\r\n   <div class=\"ms-PostFooter\" style='margin-left:5px;'>\r\n      $Resources:core,blog_postfooter_postby; <xsl:value-of select=\"@Author\" disable-output-escaping=\"yes\" /> $Resources:core,blog_postfooter_at; <xsl:value-of select=\"ddwrt:FormatDate(string(@PublishedDate),1033, 5)\" />\r\n      <xsl:if test=\"normalize-space(@PostCategory) != ''\"> | Category: <a><xsl:attribute name=\"href\"><xsl:value-of select=\"$webUrl\" disable-output-escaping=\"yes\" />$Resources:core,lists_Folder;/$Resources:core,blogcategories_Folder;/Category.aspx?ID=<xsl:value-of select=\"@CategoryID\"/></xsl:attribute><xsl:value-of select=\"@PostCategory\" /></a></xsl:if> | \r\n      <a><xsl:attribute name=\"href\"><xsl:value-of select=\"$webUrl\" disable-output-escaping=\"yes\" />$Resources:core,lists_Folder;/$Resources:core,blogpost_Folder;/Post.aspx?ID=<xsl:value-of select=\"@ID\"/></xsl:attribute>$Resources:core,blog_postfooter_permalink;</a> | \r\n      <a><xsl:attribute name=\"href\"><xsl:value-of select=\"$webUrl\" disable-output-escaping=\"yes\" />$Resources:core,lists_Folder;/$Resources:core,blogpost_Folder;/Post.aspx?ID=<xsl:value-of select=\"@ID\"/>#Comments</xsl:attribute>$Resources:core,comments_schema_blg_title;(<xsl:value-of select=\"@NumComments\" />)</a>\r\n   </div>\r\n</xsl:template>\r\n</xsl:stylesheet>";
		}
		((WebPart)this).OnInit(e);
	}

	private void ShowCreateBlogLink()
	{
		string text = StringResourceManager.GetString((LocStringId)8070);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<div style='padding: 5px 0px;'><div style='float:left; width: 35px;'>");
		stringBuilder.AppendLine("<span style='");
		stringBuilder.AppendLine("height:32px;width:32px;position:relative;display:inline-block;overflow:hidden;");
		stringBuilder.AppendLine("'><img src='");
		stringBuilder.AppendLine(MOSSClusteredImageDimensions.RibbonBlog32.ImageUrl);
		stringBuilder.AppendLine("' style='");
		stringBuilder.AppendLine("left:-0px !important;top:-164px !important;position:absolute;");
		stringBuilder.AppendLine("'/></span>");
		stringBuilder.AppendLine("</div><div>");
		stringBuilder.AppendLine(SPHttpUtility.HtmlEncode(text));
		stringBuilder.AppendLine("<a href=\"");
		stringBuilder.AppendLine(SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(SharingCenterWebPart.CreateBlogUrl)));
		stringBuilder.AppendLine("\">");
		stringBuilder.AppendLine(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7228)));
		stringBuilder.AppendLine("</a></div></div>");
		((Control)(object)this).Controls.Add(new LiteralControl(stringBuilder.ToString()));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		argList.SetParameter("LocaleID", string.Empty, (object)CultureInfo.CurrentCulture.LCID);
		((DataFormWebPart)this).ModifyXsltArgumentList(argList);
	}

	protected UserProfile RetrieveUserProfile()
	{
		if (((Control)(object)this).Page is IPersonalPage)
		{
			if (!((IPersonalPage)((Control)(object)this).Page).IsPersonal && ((IPersonalPage)((Control)(object)this).Page).IsProfileError)
			{
				((WebPart)(object)this).Hidden = true;
				return null;
			}
			return ((IPersonalPage)((Control)(object)this).Page).Profile;
		}
		return PersonalSpaceGlobal2.GetUserProfileNotPersonalPage(((Control)(object)this).Page);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return StringResourceManager.GetString((LocStringId)7317);
	}
}
