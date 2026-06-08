using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Xml.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.Design;

internal static class CatalogDefaultSnippets
{
	internal static string catalogSnippetQueryKey = "SnippetGenerator";

	internal static string FormatNodeName = "Format";

	internal static string DateOnlyNodeName = "DateOnly";

	internal static string NumberNodeName = "DecimalPlaces";

	internal static string CurrencyNodeName = "Currency";

	internal static string PictureNodeName = "Picture";

	internal static string ValueAttributeName = "Value";

	internal static string XmlFormat = "<!--SPM:<{0}>-->{1}<!--SPM:</{0}>-->";

	internal static string XmlFormatWithType = "<!--SPM:<{0} Type=\"{2}\"> -->{1}<!--SPM:</{0}> -->";

	internal static string DefaultDecimalPlaces = "2";

	internal static string DefaultTextFormat => GetCommentSnippet(Resources.GetString("CatalogSnippetCommentText"));

	internal static string DefaultDateTimeFormat
	{
		get
		{
			string text = GetCommentSnippet(Resources.GetString("CatalogSnippetCommentDateTime")) + string.Format(CultureInfo.InvariantCulture, XmlFormat, new object[2]
			{
				DateOnlyNodeName,
				bool.TrueString
			});
			return string.Format(CultureInfo.InvariantCulture, XmlFormatWithType, new object[3] { FormatNodeName, text, "DateTime" });
		}
	}

	internal static string DefaultNumberFormat
	{
		get
		{
			string text = string.Format(CultureInfo.InvariantCulture, XmlFormat, new object[2] { NumberNodeName, DefaultDecimalPlaces });
			string text2 = GetCommentSnippet(Resources.GetString("CatalogSnippetCommentNumber")) + string.Format(CultureInfo.InvariantCulture, XmlFormat, new object[2]
			{
				CurrencyNodeName,
				bool.FalseString
			});
			return string.Format(CultureInfo.InvariantCulture, XmlFormatWithType, new object[3]
			{
				FormatNodeName,
				text + text2,
				"Number"
			});
		}
	}

	internal static string DefaultCurrencyFormat
	{
		get
		{
			string text = string.Format(CultureInfo.InvariantCulture, XmlFormat, new object[2] { NumberNodeName, DefaultDecimalPlaces });
			string text2 = GetCommentSnippet(Resources.GetString("CatalogSnippetCommentNumber")) + string.Format(CultureInfo.InvariantCulture, XmlFormat, new object[2]
			{
				CurrencyNodeName,
				bool.TrueString
			});
			return string.Format(CultureInfo.InvariantCulture, XmlFormatWithType, new object[3]
			{
				FormatNodeName,
				text + text2,
				"Number"
			});
		}
	}

	internal static string DefaultPictureFormat
	{
		get
		{
			string text = string.Format(CultureInfo.InvariantCulture, XmlFormat, new object[2]
			{
				PictureNodeName,
				bool.TrueString
			});
			return string.Format(CultureInfo.InvariantCulture, XmlFormatWithType, new object[3] { FormatNodeName, text, "URL" });
		}
	}

	internal static NameValuePair CatalogReuseWebPartAssemblyInfo
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			NameValuePair val = new NameValuePair();
			Type typeFromHandle = typeof(CatalogItemReuseWebPart);
			if (typeFromHandle != null)
			{
				val.Name = typeFromHandle.Namespace;
				val.Value = typeFromHandle.Assembly.FullName;
			}
			return val;
		}
	}

	internal static NameValuePair ContentSearchWebPartAssemblyInfo
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			NameValuePair val = new NameValuePair();
			Type typeFromHandle = typeof(ContentBySearchWebPart);
			if (typeFromHandle != null)
			{
				val.Name = typeFromHandle.Namespace;
				val.Value = typeFromHandle.Assembly.FullName;
			}
			return val;
		}
	}

	internal static NameValuePair WebPartAssemblyInfo
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			NameValuePair val = new NameValuePair();
			Type typeFromHandle = typeof(WebPartZone);
			if (typeFromHandle != null)
			{
				val.Name = typeFromHandle.Namespace;
				val.Value = typeFromHandle.Assembly.FullName;
			}
			return val;
		}
	}

	internal static NameValuePair TaxonomyAssemblyInfo
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			NameValuePair val = new NameValuePair();
			Type typeFromHandle = typeof(TermProperty);
			if (typeFromHandle != null)
			{
				val.Name = typeFromHandle.Namespace;
				val.Value = typeFromHandle.Assembly.FullName;
			}
			return val;
		}
	}

	internal static string ReuseWPSnippetMasterFormat
	{
		get
		{
			NameValuePair webPartAssemblyInfo = WebPartAssemblyInfo;
			NameValuePair catalogReuseWebPartAssemblyInfo = CatalogReuseWebPartAssemblyInfo;
			return string.Concat("<Snippet><div><!--CS: Start Web Part Zone Snippet-->\r\n                        <!--SPM:<%@Register Tagprefix=\"WebPartPages\" Namespace=\"", webPartAssemblyInfo.Name, "\" Assembly=\"", webPartAssemblyInfo.Value, "\"%>-->\r\n                        <!--SPM:<%@Register Tagprefix=\"cc1\"  Namespace=\"", catalogReuseWebPartAssemblyInfo.Name, "\" Assembly=\"", catalogReuseWebPartAssemblyInfo.Value, "\" %>-->\r\n                          <!--MS:<WebPartPages:WebPartZone runat=\"server\" Title=\"&#60;%$Resources:cms,WebPartZoneTitle_Body%&#62;\" AllowPersonalization=\"False\" FrameType=\"TitleBarOnly\" ID=\"Body\" Orientation=\"Vertical\">-->\r\n                           <!--MS:<ZoneTemplate>--><!--CS: [{3}] Start Catalog-Item Reuse Snippet-->", GetCommentSnippet(Resources.GetString("CatalogSnippetCommentRender")), "<!--SPM:<cc1:CatalogItemReuseWebPart runat=\"server\" UseServerSideRenderFormat=\"True\" ResultType=\"\" NumberOfItems=\"1\" AddSEOPropertiesFromSearch=\"True\" LogAnalyticsViewEvent=\"True\" UseSharedDataProvider=\"False\" OverwriteResultPath=\"False\" DataProviderJSON=\"{{&#34;QueryTemplate&#34;:&#34;{0}&#34;,&#34;SourceID&#34;:&#34;{1}&#34;,&#34;PropertiesJson&#34;:&#34;{2}&#34;}}\" ResultsPerPage=\"1\"  SelectedPropertiesJson=\"[&#34;{3}&#34;]\" Title=\"$Resources:Microsoft.Office.Server.Search,CBSItem_Title;\" Description=\"$Resources:Microsoft.Office.Server.Search,CBSItem_Description;\" MissingAssembly=\"Cannot import this Web Part.\" ID=\"{4}\" __WebPartId=\"{{{6}}}\">-->\r\n                            <!--SPM:<RenderFormat>-->{5}<!--SPM:</RenderFormat>-->\r\n                          <!--SPM:</cc1:CatalogItemReuseWebPart>-->\r\n                        <!--ME:</ZoneTemplate>-->\r\n                      <!--ME:</WebPartPages:WebPartZone>-->\r\n                        <!--CE:End Catalog-Item Reuse Snippet--></div></Snippet>");
		}
	}

	internal static string ReuseWPSnippetSharedFormat => "<Snippet><div><!--CS: [{0}] Start Catalog-Item Reuse Snippet-->\r\n                        <!--SPM:<cc1:CatalogItemReuseWebPart runat=\"server\" UseServerSideRenderFormat=\"True\" ResultType=\"\" NumberOfItems=\"1\" UseSharedDataProvider=\"True\" OverwriteResultPath=\"False\" ResultsPerPage=\"1\"  SelectedPropertiesJson=\"[&#34;{0}&#34;]\" Title=\"$Resources:Microsoft.Office.Server.Search,CBSItem_Title;\" Description=\"$Resources:Microsoft.Office.Server.Search,CBSItem_Description;\" MissingAssembly=\"Cannot import this Web Part.\" ID=\"{1}\" __WebPartId=\"{{{3}}}\">-->\r\n                                <!--SPM:<RenderFormat>-->{2}<!--SPM:</RenderFormat>-->\r\n                                <!--SPM:</cc1:CatalogItemReuseWebPart>-->\r\n                        <!--CE:End Catalog-Item Reuse Snippet--></div></Snippet>";

	internal static string CategoryPageCBSSnippet
	{
		get
		{
			NameValuePair webPartAssemblyInfo = WebPartAssemblyInfo;
			NameValuePair contentSearchWebPartAssemblyInfo = ContentSearchWebPartAssemblyInfo;
			return string.Concat("<Snippet><div><!--CS: Start Web Part Zone Snippet-->\r\n                        <!--SPM:<%@Register Tagprefix=\"WebPartPages\" Namespace=\"", webPartAssemblyInfo.Name, "\" Assembly=\"", webPartAssemblyInfo.Value, "\"%>-->\r\n                        <div xmlns:ie=\"ie\">\r\n                            <!--MS:<WebPartPages:WebPartZone runat=\"server\" AllowPersonalization=\"False\" FrameType=\"TitleBarOnly\" ID=\"Body\" Title=\"&#60;%$Resources:cms,WebPartZoneTitle_Body%&#62;\" Orientation=\"Vertical\">-->\r\n                                <!--MS:<ZoneTemplate>-->\r\n                                    <!--CS: Start Content Search Snippet-->\r\n                        <!--SPM:<%@Register Tagprefix=\"a781102493\" Namespace=\"", contentSearchWebPartAssemblyInfo.Name, "\" Assembly=\"", contentSearchWebPartAssemblyInfo.Value, "\"%>-->\r\n                        <!--MS:<a781102493:ContentBySearchWebPart runat=\"server\" DataProviderJSON=\"{{&#34;QueryTemplate&#34;:&#34;&#34;,&#34;SourceID&#34;:&#34;{0}&#34;,&#34;PropertiesJson&#34;:&#34;{{'Tag':'{{Term.IDWithChildren}}','Scope':'{1}', 'TryCache':true}}&#34;}}\" ResultsPerPage=\"3\" RenderTemplateId=\"~sitecollection/_catalogs/masterpage/Display Templates/Content Web Parts/Control_ListWithPaging.js\" ItemTemplateId=\"~sitecollection/_catalogs/masterpage/Display Templates/Content Web Parts/Item_PictureOnTop.js\" SelectedPropertiesJson=\"[&#34;WorkId&#34;,&#34;Rank&#34;,&#34;Title&#34;,&#34;Author&#34;,&#34;Size&#34;,&#34;Path&#34;,&#34;Description&#34;,&#34;Write&#34;,&#34;CollapsingStatus&#34;,&#34;HitHighlightedSummary&#34;,&#34;HitHighlightedProperties&#34;,&#34;ContentClass&#34;,&#34;PictureThumbnailURL&#34;,&#34;ServerRedirectedURL&#34;,&#34;ServerRedirectedEmbedURL&#34;,&#34;ServerRedirectedPreviewURL&#34;,&#34;FileExtension&#34;,&#34;ContentTypeId&#34;,&#34;ParentLink&#34;,&#34;ViewsLifeTime&#34;,&#34;ViewsRecent&#34;,&#34;SectionNames&#34;,&#34;SectionIndexes&#34;,&#34;SiteLogo&#34;,&#34;SiteDescription&#34;,&#34;deeplinks&#34;,&#34;importance&#34;]\" ShouldHideControlWhenEmpty=\"True\" FrameType=\"None\" SuppressWebPartChrome=\"False\" Description=\"$Resources:Microsoft.Office.Server.Search,CBS_Description;\" IsIncluded=\"True\" ZoneID=\"\" PartOrder=\"0\" FrameState=\"Normal\" AllowRemove=\"True\" AllowZoneChange=\"True\" AllowMinimize=\"True\" AllowConnect=\"True\" AllowEdit=\"True\" AllowHide=\"True\" IsVisible=\"True\" DetailLink=\"\" HelpLink=\"\" HelpMode=\"Modeless\" Dir=\"Default\" PartImageSmall=\"\" IsIncludedFilter=\"\" ExportControlledProperties=\"True\" ConnectionID=\"00000000-0000-0000-0000-000000000000\" ID=\"{2}\" ChromeType=\"None\" ExportMode=\"All\" __MarkupType=\"vsattributemarkup\" __WebPartId=\"{3}\" WebPart=\"true\" Height=\"\" Width=\"\" Title=\"$Resources:cms,WebPartZoneTitle_Dynamic;\" >-->\r\n                        <!--ME:</a781102493:ContentBySearchWebPart>-->\r\n                        <!--CE: End Content Search Snippet-->\r\n                              <!--ME:</ZoneTemplate>-->\r\n                            <!--ME:</WebPartPages:WebPartZone>-->\r\n                        <table cellpadding=\"4\" cellspacing=\"0\" border=\"0\" width=\"100%\" height=\"100%\">\r\n                            <tr><td valign=\"top\" height=\"100%\">\r\n                                    <!--MS:<WebPartPages:WebPartZone runat=\"server\" Title=\"&#60;%$Resources:cms,WebPartZoneTitle_Left%&#62;\" ID=\"CenterLeftColumn\">-->\r\n                                        <!--MS:<ZoneTemplate>-->\r\n                                            <!--DC: Replace this comment with default web parts for new pages. -->\r\n                                        <!--ME:</ZoneTemplate>-->\r\n                                    <!--ME:</WebPartPages:WebPartZone>-->\r\n                                </td>\r\n                                <td valign=\"top\" height=\"100%\">\r\n                                    <!--MS:<WebPartPages:WebPartZone runat=\"server\" Title=\"&#60;%$Resources:cms,WebPartZoneTitle_BottomCenter%&#62;\" ID=\"CenterColumn\">-->\r\n                                        <!--MS:<ZoneTemplate>-->\r\n                                            <!--DC: Replace this comment with default web parts for new pages. -->\r\n                                        <!--ME:</ZoneTemplate>-->\r\n                                    <!--ME:</WebPartPages:WebPartZone>-->\r\n                                </td>\r\n                                <td valign=\"top\" height=\"100%\">\r\n                                    <!--MS:<WebPartPages:WebPartZone runat=\"server\" Title=\"&#60;%$Resources:cms,WebPartZoneTitle_Right%&#62;\" ID=\"CenterRightColumn\">-->\r\n                                        <!--MS:<ZoneTemplate>-->\r\n                                            <!--DC: Replace this comment with default web parts for new pages. -->\r\n                                        <!--ME:</ZoneTemplate>-->\r\n                                    <!--ME:</WebPartPages:WebPartZone>-->\r\n                                </td>\r\n                            </tr>\r\n                        </table>\r\n                        </div>\r\n                        <!--CE: End Web Part Zone Snippet--></div></Snippet>");
		}
	}

	internal static string CategoryTitleSnippet
	{
		get
		{
			NameValuePair taxonomyAssemblyInfo = TaxonomyAssemblyInfo;
			return string.Concat("<Snippet><!--CS: Start Taxonomy TermProperty Snippet-->\r\n                                  <!--SPM:<%@Register Tagprefix=\"Taxonomy\"  Namespace=\"", taxonomyAssemblyInfo.Name, "\" Assembly=\"", taxonomyAssemblyInfo.Value, "\" %>-->\r\n                                  <!--MS:<Taxonomy:TermProperty Property=\"Name\" runat=\"server\">-->\r\n                                  <!--ME:</Taxonomy:TermProperty>--></Snippet>");
		}
	}

	internal static string CategorySiteMapSnippet => "<Snippet><!--SPM:<asp:SiteMapPath runat=\"server\" ParentLevelsDisplayed=\"1\" SiteMapProvider=\"CurrentNavigationSwitchableProvider\" />--></Snippet>";

	private static string GetCommentSnippet(string commentString)
	{
		if (string.IsNullOrEmpty(commentString))
		{
			return string.Empty;
		}
		XComment xComment = new XComment("DC:" + commentString);
		return xComment.ToString();
	}

	internal static IEnumerable<ManagedPropertyInfo> GetCatalogManagedProperties(SPSite site, CatalogConnectionSettings catalogInfo)
	{
		if (site == null || catalogInfo == null)
		{
			return null;
		}
		string catalogId = (string.IsNullOrEmpty(catalogInfo.CatalogId) ? catalogInfo.CatalogUrl : catalogInfo.CatalogId);
		IEnumerable<ManagedPropertyInfo> result = null;
		IEnumerable<Refinement> managedPropertiesPropertyForCatalog = PublishingCatalogUtility.GetManagedPropertiesPropertyForCatalog(site, catalogInfo.CatalogSiteUrl, catalogId);
		if (managedPropertiesPropertyForCatalog != null)
		{
			IEnumerable<Refinement> refinementProperties = managedPropertiesPropertyForCatalog.Where((Refinement rp) => (AutoCreatedPropertyUtils.IsAutoCreatedManagedProperty(rp.RefinementValue) || SearchUtilities.DefaultPKeyMappings.Values.Contains(rp.RefinementValue, StringComparer.OrdinalIgnoreCase)) && !SearchUtilities.ExcludedPropertyNames.Contains(rp.RefinementValue, StringComparer.OrdinalIgnoreCase)).ToList();
			result = SearchUtilities.GetRefinementsWithSchema(site, refinementProperties, true, null);
		}
		return result;
	}

	internal static string GetSnippetQuery(CatalogConnectionSettings catalogInfo, out string propertiesJson)
	{
		propertiesJson = string.Empty;
		if (catalogInfo == null)
		{
			return string.Empty;
		}
		if (catalogInfo.ResultSourceId == Guid.Empty)
		{
			return "contentclass:sts_ListItem Path:" + catalogInfo.CatalogUrl;
		}
		string[] catalogItemPrimaryKeyProperties = catalogInfo.GetCatalogItemPrimaryKeyProperties();
		StringBuilder stringBuilder = new StringBuilder();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		int num = catalogItemPrimaryKeyProperties.Length;
		string[] array = catalogItemPrimaryKeyProperties;
		foreach (string arg in array)
		{
			stringBuilder.AppendFormat(" {0}:{{URLTOKEN.{1}}}", arg, checked(num--));
		}
		dictionary.Add("Scope", catalogInfo.CatalogUrl);
		if (CatalogConnectionManager.CatalogImprovementKillSwitchIsActivated && !string.IsNullOrWhiteSpace(catalogInfo.CatalogTaxonomyManagedProperty))
		{
			dictionary.Add("Tag", "{Term}");
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		propertiesJson = javaScriptSerializer.Serialize(dictionary).Replace("\"", "'");
		return stringBuilder.ToString().Trim();
	}

	internal static string GetCategoryWebPartSnippet(CatalogConnectionSettings catalogInfo)
	{
		CommonUtilities.ConfirmNotNull(catalogInfo, "catalogInfo");
		string text = Guid.NewGuid().ToString();
		string text2 = "g_" + text.Replace('-', '_').Replace("{", "").Replace("}", "");
		string text3 = ((catalogInfo.ResultSourceId == Guid.Empty) ? "" : catalogInfo.ResultSourceId.ToString().ToUpperInvariant());
		return string.Format(CultureInfo.InvariantCulture, CategoryPageCBSSnippet, text3, catalogInfo.CatalogUrl, text2, text);
	}

	internal static string GetPropertySnippet(ManagedPropertyInfo managedProperty, CatalogConnectionSettings catalogInfo, bool isShared)
	{
		CommonUtilities.ConfirmNotNull(managedProperty, "managedProperty");
		string empty = string.Empty;
		switch (AutoCreatedPropertyUtils.GetFieldTypeFromManagedPropertyName(((BaseInfo)managedProperty).Name))
		{
		case "DateTime":
			empty = DefaultDateTimeFormat;
			break;
		case "Number":
		case "Integer":
			empty = DefaultNumberFormat;
			break;
		case "Currency":
			empty = DefaultCurrencyFormat;
			break;
		case "URL":
			empty = DefaultPictureFormat;
			break;
		default:
			empty = DefaultTextFormat;
			break;
		}
		string text = Guid.NewGuid().ToString();
		string text2 = "g_" + text.Replace('-', '_').Replace("{", "").Replace("}", "");
		if (isShared)
		{
			return string.Format(CultureInfo.InvariantCulture, ReuseWPSnippetSharedFormat, HttpUtility.HtmlEncode(((BaseInfo)managedProperty).Name), text2, empty, text);
		}
		CommonUtilities.ConfirmNotNull(catalogInfo, "catalogInfo");
		string propertiesJson;
		string snippetQuery = GetSnippetQuery(catalogInfo, out propertiesJson);
		string text3 = ((catalogInfo.ResultSourceId == Guid.Empty) ? "" : catalogInfo.ResultSourceId.ToString().ToUpperInvariant());
		return string.Format(CultureInfo.InvariantCulture, ReuseWPSnippetMasterFormat, HttpUtility.HtmlEncode(snippetQuery), text3, HttpUtility.HtmlEncode(propertiesJson), HttpUtility.HtmlEncode(((BaseInfo)managedProperty).Name), text2, empty, text);
	}
}
