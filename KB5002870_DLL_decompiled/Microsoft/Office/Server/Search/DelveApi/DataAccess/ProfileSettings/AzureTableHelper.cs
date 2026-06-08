using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.ProfileSettings;

internal sealed class AzureTableHelper : AzureRestHelper
{
	private const string AzureAcnt = "delveprofile";

	private const string AzureConn = "0RfdYGnApl0LbaoXtfUmzXwYZqzYUiTPiut58Ws8ZH9XYYnfFo3a/nLPNTWesAuJHVZoK9olIP7Xn4iGnRxu1w==";

	public AzureTableHelper()
		: base("https://delveprofile.table.core.windows.net/", "delveprofile", "0RfdYGnApl0LbaoXtfUmzXwYZqzYUiTPiut58Ws8ZH9XYYnfFo3a/nLPNTWesAuJHVZoK9olIP7Xn4iGnRxu1w==")
	{
		base.IsTableStorage = true;
	}

	public List<string> ListTables()
	{
		return AzureRestHelper.Retry(delegate
		{
			List<string> list = new List<string>();
			list = new List<string>();
			try
			{
				if (!(CreateRESTRequest("GET", "Tables").GetResponse() is HttpWebResponse httpWebResponse))
				{
					return list;
				}
				if (httpWebResponse.StatusCode == HttpStatusCode.OK)
				{
					using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream());
					string text = streamReader.ReadToEnd();
					XNamespace xNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices";
					XElement xElement = XElement.Parse(text, LoadOptions.SetBaseUri);
					foreach (XElement item in xElement.Descendants(xNamespace + "TableName"))
					{
						list.Add(item.Value);
					}
				}
				httpWebResponse.Close();
				return list;
			}
			catch (WebException ex)
			{
				if (ex.Status != WebExceptionStatus.ProtocolError || !(ex.Response is HttpWebResponse) || ((HttpWebResponse)ex.Response).StatusCode != HttpStatusCode.NotFound)
				{
					throw;
				}
				return (List<string>)null;
			}
		});
	}

	public bool CreateTable(string tableName)
	{
		return AzureRestHelper.Retry(delegate
		{
			try
			{
				string text = DateTime.UtcNow.ToString("o");
				string requestBody = string.Format("<?xml version=\"1.0\" encoding=\"utf-8\" standalone=\"yes\"?><entry xmlns:d=\"http://schemas.microsoft.com/ado/2007/08/dataservices\"       xmlns:m=\"http://schemas.microsoft.com/ado/2007/08/dataservices/metadata\"       xmlns=\"http://www.w3.org/2005/Atom\">   <title />   <updated>" + text + "</updated>   <author>    <name/>   </author>   <id/>   <content type=\"application/xml\">    <m:properties>      <d:TableName>{0}</d:TableName>    </m:properties>  </content> </entry>", tableName);
				if (CreateRESTRequest("POST", "Tables", requestBody).GetResponse() is HttpWebResponse httpWebResponse)
				{
					httpWebResponse.Close();
				}
				return true;
			}
			catch (WebException ex)
			{
				if (ex.Status != WebExceptionStatus.ProtocolError || !(ex.Response is HttpWebResponse) || ((HttpWebResponse)ex.Response).StatusCode != HttpStatusCode.Conflict)
				{
					throw;
				}
				return false;
			}
		});
	}

	public bool InsertEntity(string tableName, string partitionKey, string rowKey, object obj)
	{
		return AzureRestHelper.Retry(delegate
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(string.Format("<d:{0}>{1}</d:{0}>\n", "PartitionKey", partitionKey));
				stringBuilder.Append(string.Format("<d:{0}>{1}</d:{0}>\n", "RowKey", rowKey));
				Type type = obj.GetType();
				PropertyInfo[] properties = type.GetProperties();
				PropertyInfo[] array = properties;
				foreach (PropertyInfo propertyInfo in array)
				{
					try
					{
						MethodInfo getMethod = propertyInfo.GetGetMethod();
						stringBuilder.Append(string.Format("<d:{0}>{1}</d:{0}>\n", propertyInfo.Name, getMethod.Invoke(obj, null).ToString()));
					}
					catch (NullReferenceException)
					{
					}
				}
				string requestBody = string.Format("<?xml version=\"1.0\" encoding=\"utf-8\" standalone=\"yes\"?><entry xmlns:d=\"http://schemas.microsoft.com/ado/2007/08/dataservices\"       xmlns:m=\"http://schemas.microsoft.com/ado/2007/08/dataservices/metadata\"       xmlns=\"http://www.w3.org/2005/Atom\">   <title />   <updated>2009-03-18T11:48:34.9840639-07:00</updated>   <author>    <name/>   </author>   <id/>   <content type=\"application/xml\">  <m:properties>{1}  </m:properties>  </content> </entry>", tableName, stringBuilder);
				if (CreateRESTRequest("POST", tableName, requestBody).GetResponse() is HttpWebResponse httpWebResponse)
				{
					httpWebResponse.Close();
				}
				return true;
			}
			catch (WebException ex2)
			{
				if (ex2.Status != WebExceptionStatus.ProtocolError || !(ex2.Response is HttpWebResponse) || (((HttpWebResponse)ex2.Response).StatusCode != HttpStatusCode.NotFound && ((HttpWebResponse)ex2.Response).StatusCode != HttpStatusCode.Conflict))
				{
					throw;
				}
				return false;
			}
		});
	}

	public string GetEntity(string tableName, string partitionKey, string rowKey)
	{
		return AzureRestHelper.Retry(delegate
		{
			string result = null;
			try
			{
				string resource = string.Format(tableName + "(PartitionKey='{0}',RowKey='{1}')", partitionKey, rowKey);
				SortedList<string, string> headers = new SortedList<string, string> { { "If-Match", "*" } };
				HttpWebRequest httpWebRequest = CreateRESTRequest("GET", resource, null, headers);
				httpWebRequest.Accept = "application/atom+xml";
				HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse;
				if (httpWebResponse.StatusCode == HttpStatusCode.OK)
				{
					using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream());
					string text = streamReader.ReadToEnd();
					XElement xElement = XElement.Parse(text);
					result = xElement.ToString();
				}
				httpWebResponse.Close();
				return result;
			}
			catch (WebException ex)
			{
				if (ex.Status != WebExceptionStatus.ProtocolError || !(ex.Response is HttpWebResponse) || ((HttpWebResponse)ex.Response).StatusCode != HttpStatusCode.Conflict)
				{
					throw;
				}
				return (string)null;
			}
		});
	}

	public bool ReplaceUpdateEntity(string tableName, string partitionKey, string rowKey, object obj)
	{
		return AzureRestHelper.Retry(delegate
		{
			try
			{
				string text = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(string.Format("<d:{0}>{1}</d:{0}>\n", "PartitionKey", partitionKey));
				stringBuilder.Append(string.Format("<d:{0}>{1}</d:{0}>\n", "RowKey", rowKey));
				stringBuilder.Append(string.Format("<d:{0} m:type=\"Edm.DateTime\">{1}</d:{0}>\n", "Timestamp", text));
				Type type = obj.GetType();
				PropertyInfo[] properties = type.GetProperties();
				PropertyInfo[] array = properties;
				foreach (PropertyInfo propertyInfo in array)
				{
					try
					{
						MethodInfo getMethod = propertyInfo.GetGetMethod();
						stringBuilder.Append(string.Format("<d:{0}>{1}</d:{0}>\n", propertyInfo.Name, getMethod.Invoke(obj, null).ToString()));
					}
					catch (NullReferenceException)
					{
					}
				}
				string arg = $"http://{base.StorageAccount}.table.core.windows.net/{tableName}(PartitionKey='{partitionKey}',RowKey='{rowKey}')";
				string requestBody = $"<?xml version=\"1.0\" encoding=\"utf-8\" standalone=\"yes\"?><entry xmlns:d=\"http://schemas.microsoft.com/ado/2007/08/dataservices\"       xmlns:m=\"http://schemas.microsoft.com/ado/2007/08/dataservices/metadata\"       xmlns=\"http://www.w3.org/2005/Atom\">   <title />   <updated>{text}</updated>   <author>    <name/>   </author>   <id>{arg}</id>   <content type=\"application/xml\">  <m:properties>{stringBuilder}  </m:properties>  </content> </entry>";
				string resource = string.Format(tableName + "(PartitionKey='{0}',RowKey='{1}')", partitionKey, rowKey);
				SortedList<string, string> headers = new SortedList<string, string> { { "If-Match", "*" } };
				HttpWebRequest httpWebRequest = CreateRESTRequest("PUT", resource, requestBody, headers);
				httpWebRequest.Accept = "application/atom+xml";
				if (httpWebRequest.GetResponse() is HttpWebResponse httpWebResponse)
				{
					httpWebResponse.Close();
				}
				return true;
			}
			catch (WebException ex2)
			{
				if (ex2.Status != WebExceptionStatus.ProtocolError || !(ex2.Response is HttpWebResponse) || (((HttpWebResponse)ex2.Response).StatusCode != HttpStatusCode.NotFound && ((HttpWebResponse)ex2.Response).StatusCode != HttpStatusCode.Conflict))
				{
					throw;
				}
				return false;
			}
		});
	}
}
