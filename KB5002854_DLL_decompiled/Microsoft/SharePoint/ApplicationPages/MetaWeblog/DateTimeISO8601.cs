using System;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.MetaWeblog;

[Serializable]
public class DateTimeISO8601 : IXmlSerializable
{
	private const string iso8601LocalPattern = "yyyyMMddTHH:mm:ss";

	private const string iso8601LocalEnhancedPattern = "yyyy-MM-ddTHH:mm:ss";

	private const string iso8601WithZonePattern = "yyyyMMddTHH:mm:ssz";

	private const string iso8601Pattern = "yyyyMMddTHH:mm:ssZ";

	private const string iso8601EnhancedPattern = "yyyy-MM-ddTHH:mm:ssZ";

	private static string[] expectedLocalPatterns = new string[2] { "yyyyMMddTHH:mm:ss", "yyyy-MM-ddTHH:mm:ss" };

	private static string[] expectedPatterns = new string[3] { "yyyyMMddTHH:mm:ssZ", "yyyy-MM-ddTHH:mm:ssZ", "yyyyMMddTHH:mm:ssz" };

	public DateTime dateTime;

	public DateTimeISO8601()
	{
	}

	public DateTimeISO8601(DateTime dt)
	{
		dateTime = dt;
	}

	public void WriteXml(XmlWriter writer)
	{
		writer?.WriteString(dateTime.ToString("yyyyMMddTHH:mm:ssZ", CultureInfo.InvariantCulture));
	}

	public void ReadXml(XmlReader reader)
	{
		if (reader != null)
		{
			string s = reader.ReadElementString();
			if (!DateTime.TryParseExact(s, expectedLocalPatterns, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out dateTime))
			{
				dateTime = DateTime.ParseExact(s, expectedPatterns, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal);
			}
		}
	}

	public XmlSchema GetSchema()
	{
		return null;
	}
}
