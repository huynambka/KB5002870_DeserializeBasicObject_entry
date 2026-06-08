using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

public static class XmlUtils
{
	internal static readonly XmlSerializer MemberCollectionSerializer = new XmlSerializer(typeof(MemberCollection));

	public static string SerializeToString(XmlSerializer serializer, object obj)
	{
		if (serializer == null)
		{
			throw new ArgumentNullException("serializer");
		}
		StringBuilder stringBuilder = new StringBuilder(1024);
		StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
		try
		{
			serializer.Serialize(stringWriter, obj);
			return stringBuilder.ToString();
		}
		finally
		{
			stringWriter.Close();
		}
	}
}
