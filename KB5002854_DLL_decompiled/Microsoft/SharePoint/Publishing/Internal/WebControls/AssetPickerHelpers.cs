using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal static class AssetPickerHelpers
{
	internal const string AssetPickerViewQParam = "APDView";

	private const string LinksElementName = "lnks";

	private const string LinkElementName = "lnk";

	private const string KeyAttributeName = "key";

	internal const string AssetTypeImage = "Image";

	internal const string AssetTypeMedia = "Media";

	internal static List<SPView> GetXslViews(SPList list)
	{
		List<SPView> list2 = new List<SPView>();
		List<SPView> uncustomizedViewsMinimal = GetUncustomizedViewsMinimal(list);
		foreach (SPView item in uncustomizedViewsMinimal)
		{
			SPView uncustomizedViewByBaseViewId = list.GetUncustomizedViewByBaseViewId(int.Parse(item.BaseViewID, CultureInfo.InvariantCulture));
			if (!string.IsNullOrEmpty(uncustomizedViewByBaseViewId.XslLink))
			{
				list2.Add(uncustomizedViewByBaseViewId);
			}
		}
		return list2;
	}

	internal static List<SPView> GetUncustomizedViewsMinimal(SPList list)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		List<SPView> list2 = new List<SPView>();
		string propertiesXmlForUncustomizedViews = list.GetPropertiesXmlForUncustomizedViews();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(propertiesXmlForUncustomizedViews);
		XmlNodeList childNodes = xmlDocument.FirstChild.ChildNodes;
		foreach (XmlNode item in childNodes)
		{
			XmlDocument xmlDocument2 = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(item.OuterXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument2.Load(xmlTextReader);
			}
			list2.Add(new SPView(list, xmlDocument2));
		}
		return list2;
	}

	internal static string GetEncodedLinks(Dictionary<string, string> links)
	{
		string empty = string.Empty;
		TextWriter textWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(textWriter);
		xmlTextWriter.WriteStartDocument();
		xmlTextWriter.WriteStartElement("lnks");
		if (links != null)
		{
			foreach (string key in links.Keys)
			{
				xmlTextWriter.WriteStartElement("lnk");
				xmlTextWriter.WriteStartAttribute("key");
				xmlTextWriter.WriteValue(key);
				xmlTextWriter.WriteEndAttribute();
				xmlTextWriter.WriteValue(links[key]);
				xmlTextWriter.WriteEndElement();
			}
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndDocument();
		empty = textWriter.ToString();
		textWriter.Close();
		string text = Convert.ToBase64String(Encoding.UTF8.GetBytes(empty));
		return text.Replace('+', '*').Replace('/', '-');
	}

	internal static Dictionary<string, string> GetLinksFromBase64(string base64String)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string s = base64String.Replace('-', '/').Replace('*', '+');
		byte[] array = Convert.FromBase64String(s);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			stringBuilder.Append(Convert.ToChar(array[i]));
		}
		string text = string.Empty;
		string value = string.Empty;
		string text2 = string.Empty;
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringBuilder.ToString()));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		while (xmlTextReader.Read())
		{
			switch (xmlTextReader.NodeType)
			{
			case XmlNodeType.Element:
				text2 = xmlTextReader.LocalName;
				if (text2.Equals("lnk"))
				{
					text = xmlTextReader.GetAttribute("key");
				}
				break;
			case XmlNodeType.Text:
				if (text2.Equals("lnk"))
				{
					value = xmlTextReader.ReadString();
				}
				break;
			}
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(value))
			{
				dictionary.Add(text, value);
				text = string.Empty;
				value = string.Empty;
			}
		}
		xmlTextReader.Close();
		return dictionary;
	}

	internal static bool IsSelectingImages(HttpContext currentContext)
	{
		string text = currentContext.Request.QueryString["AssetType"];
		if (!string.IsNullOrEmpty(text))
		{
			return text.Equals("Image", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static string GetAssetPickerViewState(HttpContext currentContext)
	{
		string text = string.Empty;
		if (currentContext != null)
		{
			text = currentContext.Request.Form["APDView"];
			if (text == null)
			{
				text = currentContext.Request.QueryString["APDView"];
			}
		}
		return text;
	}

	internal static void RegisterHiddenAssetPickerViewState(HttpContext currentContext, Page page)
	{
		if (page != null)
		{
			string assetPickerViewState = GetAssetPickerViewState(currentContext);
			SPPageContentManager.RegisterHiddenField(page, "APDView", assetPickerViewState);
		}
	}

	internal static void EnsureThumbnailSizes(SPView view, SPList list)
	{
		SPDocumentLibrary val = (SPDocumentLibrary)(object)((list is SPDocumentLibrary) ? list : null);
		if (val == null || (!val.ThumbnailsEnabled && !(val is SPPictureLibrary)))
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		foreach (string item in (SPBaseCollection)view.ViewFields)
		{
			if (item.Equals("ImageHeight"))
			{
				flag2 = true;
			}
			if (item.Equals("ImageWidth"))
			{
				flag = true;
			}
			if (item.Equals("PreviewOnForm"))
			{
				flag3 = true;
			}
			if (item.Equals("ThumbnailOnForm"))
			{
				flag4 = true;
			}
			if (item.Equals("SelectedFlag"))
			{
				flag5 = true;
			}
		}
		if (!flag4)
		{
			view.ViewFields.Add("ThumbnailOnForm");
			flag4 = true;
		}
		if (flag3)
		{
			view.ViewFields.Delete("PreviewOnForm");
			flag3 = false;
		}
		if (!flag)
		{
			view.ViewFields.Add("ImageWidth");
		}
		if (!flag2)
		{
			view.ViewFields.Add("ImageHeight");
		}
		if (flag5)
		{
			view.ViewFields.Delete("SelectedFlag");
		}
	}

	internal static Dictionary<string, string> GetDefaultSiteCollectionLinks(string siteUrl)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		Dictionary<string, string> result = new Dictionary<string, string>();
		SPSite val = null;
		SPSecurity.CatchAccessDeniedException = false;
		val = (SPSite)(string.IsNullOrEmpty(siteUrl) ? ((object)SPControl.GetContextSite(HttpContext.Current)) : ((object)new SPSite(siteUrl)));
		if (val == null)
		{
			return result;
		}
		PublishingSite publishingSite = null;
		SPList val2 = null;
		try
		{
			publishingSite = new PublishingSite(val);
			val2 = publishingSite.PublishedLinksList;
		}
		catch (InvalidPublishingWebException ex)
		{
			ULS.SendTraceTag(895758970u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AssetPickerHelpers.GetDefaultSIteCollectionLinks: local publishing links not found because - '{0}'", ex.Message);
		}
		catch (UnauthorizedAccessException)
		{
			val2 = null;
		}
		if (publishingSite != null && val2 != null)
		{
			ContentIterator contentIterator = new ContentIterator();
			char[] sep = new char[1] { ',' };
			contentIterator.ProcessListItems(val2, delegate(SPListItem item)
			{
				string text = item[FieldId.PublishedLinksUrl] as string;
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Split(sep)[0];
					if (!result.ContainsKey(text))
					{
						result.Add(text, item[SPBuiltInFieldId.Title] as string);
					}
				}
			}, (SPListItem item, Exception e) => true);
		}
		return result;
	}

	internal static void CommonStyleMenu(Menu menu)
	{
		CommonUtility.ConfirmNotNull(menu, "menu");
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			menu.HoverCellActiveCssClass = "ms-menubuttonactivehover";
			menu.HoverCellInActiveCssClass = "ms-menubuttonactivehover";
			return;
		}
		menu.HoverCellActiveCssClass = "ms-menu-althov-active ms-viewselectorhover";
		string cssClass = (menu.HoverCellInActiveCssClass = "ms-menu-althov ms-viewselector");
		((WebControl)(object)menu).CssClass = cssClass;
		menu.MenuAlignment = (MenuAlignment)1;
	}
}
