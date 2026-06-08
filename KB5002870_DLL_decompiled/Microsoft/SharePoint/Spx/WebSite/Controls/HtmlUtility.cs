using System.IO;
using System.Net;
using System.Text;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

public static class HtmlUtility
{
	public static string GetWebData(string url)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		WebProxy webProxy = Proxy.GetWebProxy();
		if (webProxy != null)
		{
			httpWebRequest.Proxy = webProxy;
		}
		HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.GetEncoding(httpWebResponse.CharacterSet));
		string result = streamReader.ReadToEnd();
		streamReader.Close();
		httpWebResponse.Close();
		return result;
	}

	public static string WHDecodeControlAttribute(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return str;
		}
		int num = 0;
		StringBuilder stringBuilder = null;
		for (int i = 0; i < str.Length; i++)
		{
			if (str[i] != '\\' || str.Length <= i + 1)
			{
				continue;
			}
			char c = str[i + 1];
			if (c == '\\' || c == 'n' || c == 'r')
			{
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder(str.Length);
				}
				stringBuilder.Append(str, num, i - num);
				num = i + 2;
				i++;
				switch (c)
				{
				case '\\':
					stringBuilder.Append('\\');
					break;
				case 'n':
					stringBuilder.Append('\n');
					break;
				case 'r':
					stringBuilder.Append('\r');
					break;
				}
			}
		}
		if (stringBuilder != null)
		{
			if (num < str.Length)
			{
				stringBuilder.Append(str, num, str.Length - num);
			}
			return stringBuilder.ToString();
		}
		return str;
	}
}
