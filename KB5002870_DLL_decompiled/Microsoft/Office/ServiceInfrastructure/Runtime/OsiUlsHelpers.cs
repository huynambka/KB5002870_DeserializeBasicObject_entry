using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using Microsoft.Office.ServiceInfrastructure.Definitions;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime;

public static class OsiUlsHelpers
{
	public static OsiUlsTraceThresholdOverride ParseOsiUlsTraceThresholdOverride(string threshold)
	{
		if (!Enum.TryParse<OsiUlsTraceThresholdOverride>(threshold, ignoreCase: true, out var result))
		{
			result = OsiUlsTraceThresholdOverride.Default;
			Log.TraceTag(7942800u, (LogCategory)385, Log.Level.Warning, "Unexpected trace threshold parse request: {0}; defaulting to Default.", threshold);
		}
		return result;
	}

	public static OsiUlsEventThresholdOverride ParseOsiUlsEventThresholdOverride(string threshold)
	{
		if (!Enum.TryParse<OsiUlsEventThresholdOverride>(threshold, ignoreCase: true, out var result))
		{
			result = OsiUlsEventThresholdOverride.Default;
			Log.TraceTag(7942801u, (LogCategory)385, Log.Level.Warning, "Unexpected event threshold parse request: {0}; defaulting to Default.", threshold);
		}
		return result;
	}

	public static uint LogCategoryToUInt32(LogCategory category)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		uint num = (uint)(int)category;
		if ((0xFFFF0000u & num) != 0)
		{
			return ((num & 0xFFFF0000u) >> 4) | (num & 0xFFF);
		}
		throw new ArgumentOutOfRangeException("category", category, string.Concat("Requested category '", category, "' is invalid (the Product portion of the category is 0)."));
	}

	internal static LogCategory CreateLogCategory(Guid productGuid, uint categoryNumber)
	{
		byte[] array = productGuid.ToByteArray();
		int num = (array[3] << 24) | (array[2] << 16);
		uint num2 = 0xFFF & categoryNumber;
		return (LogCategory)(num | (int)num2);
	}

	private static IEnumerable<OsiUlsCategory> ReadCategoriesFromManifest(XDocument manifest)
	{
		XmlNamespaceManager xnm = new XmlNamespaceManager(new NameTable());
		xnm.AddNamespace("my", "http://schemas.microsoft.com/win/2004/08/events");
		XElement stringTable = manifest.XPathSelectElement("my:instrumentationManifest/my:localization/my:resources[@culture='en-US']/my:stringTable", xnm);
		checked
		{
			foreach (XElement item in manifest.XPathSelectElements("my:instrumentationManifest/my:instrumentation/my:events/my:provider", xnm))
			{
				string productSymbol = item.Attribute("symbol").Value;
				productSymbol = productSymbol.Substring(0, productSymbol.Length - 6);
				Guid legacyProductId = new Guid(item.Attribute("guid").Value);
				string text = item.Attribute("message").Value.Substring(9).Trim(')');
				string text2 = stringTable.XPathSelectElement("my:string[@id='" + text + "']", xnm).Attribute("value").Value;
				int num = text2.LastIndexOf('-');
				if (num >= 0)
				{
					text2 = text2.Substring(num + 1);
				}
				OsiUlsProduct osiUlsProduct = new OsiUlsProduct(productSymbol, text2, legacyProductId);
				foreach (XElement item2 in item.XPathSelectElements("my:tasks/my:task", xnm))
				{
					string value = item2.Attribute("name").Value;
					string categorySymbol = value.Substring(value.IndexOf(productSymbol, StringComparison.InvariantCultureIgnoreCase) + productSymbol.Length + 1);
					uint categoryNumber = uint.Parse(item2.Attribute("value").Value);
					string text3 = item2.Attribute("message").Value.Substring(9).Trim(')');
					string categoryFriendlyName = stringTable.XPathSelectElement("my:string[@id='" + text3 + "']", xnm).Attribute("value").Value;
					if (Enum.TryParse<LogCategory>(categorySymbol, out LogCategory result))
					{
						yield return new OsiUlsCategory(categorySymbol, categoryFriendlyName, osiUlsProduct, categoryNumber, result);
					}
					else
					{
						yield return new OsiUlsCategory(categorySymbol, categoryFriendlyName, osiUlsProduct, categoryNumber);
					}
				}
			}
		}
	}

	public static void LoadLegacyCategoriesFromEmbeddedManifest()
	{
		using Stream input = typeof(LogCategory).Assembly.GetManifestResourceStream("OsiDatacenterManifest.man");
		using XmlReader reader = XmlReader.Create(input);
		foreach (OsiUlsCategory item in ReadCategoriesFromManifest(XDocument.Load(reader)))
		{
			_ = item;
		}
	}
}
