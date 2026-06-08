using System;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017C4 RID: 6084
	internal class RestApiClientUtility
	{
		// Token: 0x0600FCC7 RID: 64711 RVA: 0x006380B4 File Offset: 0x006362B4
		public static T ReadObjectFromResponse<T>(HttpWebResponse response) where T : class
		{
			try
			{
				using (StreamReader streamReader = new StreamReader(response.GetResponseStream()))
				{
					if (streamReader != null)
					{
						string text = streamReader.ReadToEnd();
						return JsonConvert.DeserializeObject<T>(text);
					}
				}
			}
			catch (SerializationException)
			{
			}
			return default(T);
		}
	}
}
