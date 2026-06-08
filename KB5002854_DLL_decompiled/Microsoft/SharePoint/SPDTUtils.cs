using System.Collections;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint;

internal static class SPDTUtils
{
	public static int CurVer = 2;

	public static string Version = "ver";

	public static string ConfigInfo = "ci";

	public static string PeopleToAlert = "pta";

	public static string AccountName = "an";

	public static string SiteUrl = "su";

	public static string HandlerAssembly = "ha";

	public static string HandlerClass = "hc";

	public static string TransformerId = "ti";

	public static string NewFileName = "nf";

	public static string SendACopy = "sc";

	public static string SiteId = "si";

	public static string WebId = "wi";

	public static string FileId = "fi";

	private static string s_SerializedPropertiesRoot = "ps";

	private static string s_SerializedProperty = "p";

	private static string s_SerializedPropertyName = "n";

	public static byte[] EncodeProperties(Hashtable htProps)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement(s_SerializedPropertiesRoot);
		xmlDocument.AppendChild(xmlElement);
		xmlElement.SetAttribute(Version, CurVer.ToString(CultureInfo.InvariantCulture));
		foreach (object key in htProps.Keys)
		{
			XmlElement xmlElement2 = xmlDocument.CreateElement(s_SerializedProperty);
			xmlElement2.SetAttribute(s_SerializedPropertyName, key.ToString());
			xmlElement2.InnerText = htProps[key].ToString();
			xmlElement.AppendChild(xmlElement2);
		}
		using MemoryStream memoryStream = new MemoryStream();
		xmlDocument.Save(memoryStream);
		return memoryStream.ToArray();
	}

	public static Hashtable DecodeProperties(byte[] rgProps)
	{
		Hashtable hashtable = new Hashtable();
		XmlDocument xmlDocument = new XmlDocument();
		using (MemoryStream input = new MemoryStream(rgProps))
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		hashtable.Add(Version, xmlDocument.DocumentElement.GetAttribute(Version));
		foreach (XmlElement childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			string attribute = childNode.GetAttribute(s_SerializedPropertyName);
			hashtable.Add(attribute, childNode.InnerText);
		}
		return hashtable;
	}
}
