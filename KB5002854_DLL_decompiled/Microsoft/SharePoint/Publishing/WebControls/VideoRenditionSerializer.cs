using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal class VideoRenditionSerializer
{
	public static string SerializeToString(IEnumerable<VideoRendition> renditions)
	{
		string result = null;
		try
		{
			result = renditions.ToJson();
		}
		catch (SerializationException ex)
		{
			ULS.SendTraceTag(1835742318u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Failed to serialize renditions for MediaWebPart. Exception: {0}", ex);
		}
		return result;
	}

	public static IEnumerable<VideoRendition> DeserializeFromString(string value)
	{
		IEnumerable<VideoRendition> enumerable = new List<VideoRendition>();
		if (string.IsNullOrEmpty(value))
		{
			return enumerable;
		}
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(enumerable.GetType());
		using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(value)))
		{
			try
			{
				enumerable = dataContractJsonSerializer.ReadObject(stream) as IEnumerable<VideoRendition>;
			}
			catch (SerializationException ex)
			{
				ULS.SendTraceTag(1835742319u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Failed to deserialize renditions for MediaWebPart from string {0}. Exception: {1}", value, ex);
			}
		}
		return enumerable;
	}
}
