using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Portal.Project;

internal static class SuggestedTagsHelper
{
	private const string SuggestedTagsKey = "Microsoft.SharePoint.Portal.Project.SuggestedTags";

	private static string SerializeTags(IEnumerable<SuggestedTag> tags)
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(SuggestedTag[]));
		xmlSerializer.Serialize(stringWriter, tags.ToArray());
		stringWriter.Flush();
		return stringWriter.ToString();
	}

	private static IEnumerable<SuggestedTag> DeserializeTags(string tagsXml)
	{
		try
		{
			using StringReader textReader = new StringReader(tagsXml);
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(SuggestedTag[]));
			return xmlSerializer.Deserialize(textReader) as SuggestedTag[];
		}
		catch (InvalidOperationException)
		{
			return null;
		}
	}

	internal static IEnumerable<SuggestedTag> GetSuggestedTags(this SPListItem item)
	{
		string text = item.Properties["Microsoft.SharePoint.Portal.Project.SuggestedTags"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			return DeserializeTags(text);
		}
		return null;
	}

	internal static void SetSuggestedTags(this SPListItem item, IEnumerable<SuggestedTag> suggestedTags)
	{
		string value = SerializeTags(suggestedTags);
		item.Properties["Microsoft.SharePoint.Portal.Project.SuggestedTags"] = value;
	}
}
