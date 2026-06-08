using System.IO;
using System.Net;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Deployment;

internal class RestApiClientUtility
{
	public static T ReadObjectFromResponse<T>(HttpWebResponse response) where T : class
	{
		try
		{
			using StreamReader streamReader = new StreamReader(response.GetResponseStream());
			if (streamReader != null)
			{
				string text = streamReader.ReadToEnd();
				return JsonConvert.DeserializeObject<T>(text);
			}
		}
		catch (SerializationException)
		{
		}
		return null;
	}
}
