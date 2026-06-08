using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class JsonSerializer
{
	internal static string ToJson<T>(this T data) where T : class
	{
		string text;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
			dataContractJsonSerializer.WriteObject(memoryStream, data);
			text = Encoding.UTF8.GetString(memoryStream.ToArray());
		}
		if (!text.Equals("null"))
		{
			return text;
		}
		return string.Empty;
	}

	internal static T FromJson<T>(string toDeserialize) where T : class
	{
		T result = null;
		if (!string.IsNullOrWhiteSpace(toDeserialize))
		{
			using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(toDeserialize)))
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
				try
				{
					return (T)dataContractJsonSerializer.ReadObject(stream);
				}
				catch (SerializationException ex)
				{
					ULS.SendTraceTag(839837u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Failed to de-serialize object of type {0}", typeof(T).ToString());
					throw new RefinerConfigurationException(ex.Message, ex);
				}
			}
		}
		return result;
	}
}
