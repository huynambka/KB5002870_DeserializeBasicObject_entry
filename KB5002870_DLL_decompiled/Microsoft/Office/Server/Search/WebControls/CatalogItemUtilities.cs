using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

internal static class CatalogItemUtilities
{
	private static string[] sep = new string[1] { " | " };

	internal static string GetRenderValueUsingPropertyType(string managedPropertyName, string managedPropertyValue)
	{
		if (string.IsNullOrEmpty(managedPropertyName) || string.IsNullOrEmpty(managedPropertyValue))
		{
			return string.Empty;
		}
		string result = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(managedPropertyValue);
		switch (AutoCreatedPropertyUtils.GetFieldTypeFromManagedPropertyName(managedPropertyName))
		{
		case "DateTime":
			result = GetDateTimeValue(managedPropertyValue, dateOnly: true);
			break;
		case "Integer":
		case "Number":
			result = GetNumberValue(managedPropertyValue, isCurrency: false, 2);
			break;
		case "Currency":
			result = GetNumberValue(managedPropertyValue, isCurrency: true, 2);
			break;
		case "Boolean":
			result = ((!(managedPropertyValue.Trim() == "1")) ? WebPartPlatform.Current.GetLocResourceString(LocStringId.ServerSideRender_Bool_NoValue) : WebPartPlatform.Current.GetLocResourceString(LocStringId.ServerSideRender_Bool_YesValue));
			break;
		case "User":
			result = ParseUserFieldValue(managedPropertyValue);
			break;
		case "Taxonomy":
			result = ExtractTermLabel(managedPropertyValue);
			break;
		case "URL":
			result = GetPictureOrHyperLinkMarkup(managedPropertyValue, isPicture: true);
			break;
		case "HTML":
			result = managedPropertyValue;
			break;
		}
		return result;
	}

	internal static string ExtractTermLabel(string managedPropertyValue)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(managedPropertyValue))
		{
			Dictionary<string, List<KeyValuePair<string, string>>> dictionary = SearchUtilities.ParseTaxonomyProperty(managedPropertyValue);
			if (dictionary != null && dictionary.ContainsKey(SearchUtilities.TaxonomyLabelValuePrefix))
			{
				foreach (KeyValuePair<string, string> item in dictionary[SearchUtilities.TaxonomyLabelValuePrefix])
				{
					if (text.Length > 0)
					{
						text += ", ";
					}
					text += item.Value;
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return managedPropertyValue;
	}

	internal static string ParseUserFieldValue(string managedPropertyValue)
	{
		if (!string.IsNullOrEmpty(managedPropertyValue))
		{
			string[] array = managedPropertyValue.Split(sep, StringSplitOptions.None);
			if (array.Length % 3 != 0)
			{
				return managedPropertyValue;
			}
			string text = string.Empty;
			for (int i = 0; i < array.Length / 3; i++)
			{
				if (text.Length > 0)
				{
					text += ",";
				}
				text += array[i * 3 + 1].Trim();
			}
			return text;
		}
		return managedPropertyValue;
	}

	internal static string FormatDataForRendering(string data, string renderFormat)
	{
		if (string.IsNullOrEmpty(data) || string.IsNullOrEmpty(renderFormat))
		{
			return string.Empty;
		}
		string result = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(data);
		try
		{
			XDocument xDocument = XDocument.Parse(renderFormat, LoadOptions.PreserveWhitespace);
			XAttribute xAttribute = xDocument.Root.Attribute("Type");
			if (xAttribute != null)
			{
				string value = xAttribute.Value;
				List<XNode> list = (from item in xDocument.Descendants()
					where item.NodeType != XmlNodeType.Comment
					select item)?.ToList();
				if (list != null && list.Count > 0)
				{
					switch (value)
					{
					case "DateTime":
						result = GetDateTimeValue(list, data);
						break;
					case "Integer":
					case "Number":
					case "Currency":
						result = GetNumberValue(list, data);
						break;
					case "URL":
					{
						bool isPictureValue = GetIsPictureValue(list);
						result = GetPictureOrHyperLinkMarkup(data, isPictureValue);
						break;
					}
					case "HTML":
						result = data;
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1352209u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CatalogItemUtilities::FormatDataForRendering Exception {0}. Render Format:{1}", ex.GetType(), renderFormat);
		}
		return result;
	}

	private static string GetDateTimeValue(List<XNode> elementNodes, string searchData)
	{
		string result = searchData;
		foreach (XElement elementNode in elementNodes)
		{
			if (elementNode.Name == CatalogDefaultSnippets.DateOnlyNodeName)
			{
				if (!bool.TryParse(elementNode.Value, out var result2))
				{
					result2 = true;
				}
				result = GetDateTimeValue(searchData, result2);
			}
		}
		return result;
	}

	private static string GetDateTimeValue(string searchData, bool dateOnly)
	{
		string result = searchData;
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		if (DateTime.TryParse(searchData, currentCulture.DateTimeFormat, DateTimeStyles.AssumeUniversal, out var result2))
		{
			result = (dateOnly ? result2.Date.ToString("D", currentCulture.DateTimeFormat) : result2.ToString("f", currentCulture.DateTimeFormat));
		}
		return result;
	}

	private static string GetNumberValue(List<XNode> elementNodes, string searchData)
	{
		string result = searchData;
		int result2 = -1;
		bool result3 = false;
		foreach (XElement elementNode in elementNodes)
		{
			if (elementNode.Name == CatalogDefaultSnippets.NumberNodeName)
			{
				int.TryParse(elementNode.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2);
			}
			else if (elementNode.Name == CatalogDefaultSnippets.CurrencyNodeName)
			{
				bool.TryParse(elementNode.Value, out result3);
			}
		}
		if (result2 >= 0)
		{
			result = GetNumberValue(searchData, result3, result2);
		}
		return result;
	}

	private static string GetNumberValue(string searchData, bool isCurrency, int formatInfo)
	{
		string result = searchData;
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		string empty = string.Empty;
		empty = ((!isCurrency) ? ("N" + formatInfo.ToString(CultureInfo.InvariantCulture)) : ("C" + formatInfo.ToString(CultureInfo.InvariantCulture)));
		if (double.TryParse(searchData, NumberStyles.AllowDecimalPoint | NumberStyles.AllowCurrencySymbol, currentCulture.NumberFormat, out var result2))
		{
			result = result2.ToString(empty, currentCulture.NumberFormat);
		}
		return result;
	}

	private static bool GetIsPictureValue(List<XNode> elementNodes)
	{
		bool result = true;
		foreach (XElement elementNode in elementNodes)
		{
			if (elementNode.Name == CatalogDefaultSnippets.PictureNodeName && !bool.TryParse(elementNode.Value, out result))
			{
				result = true;
			}
		}
		return result;
	}

	private static string GetPictureOrHyperLinkMarkup(string searchData, bool isPicture)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		SPFieldUrlValue val = new SPFieldUrlValue(searchData);
		if (val == null || string.IsNullOrWhiteSpace(val.Url))
		{
			return searchData;
		}
		string text = SPHttpUtility.UrlPathEncode(val.Url, true);
		string format = "<img src=\"{0}\" alt=\"{1}\"/>";
		if (!isPicture)
		{
			format = "<a href=\"{0}\">{1}</a>";
		}
		return string.Format(CultureInfo.InvariantCulture, format, new object[2]
		{
			text,
			SPHttpUtility.HtmlEncode(val.Description)
		});
	}
}
