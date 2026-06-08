using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[KnownType(typeof(Cookie))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CookieAuthData : AuthenticationData
{
	[DataMember]
	private CookieCollection _Cookies;

	[DataMember]
	private string _ErrorPageUrl;

	public CookieCollection Cookies
	{
		get
		{
			return _Cookies;
		}
		set
		{
			_Cookies = value;
		}
	}

	public string ErrorPageUrl
	{
		get
		{
			return _ErrorPageUrl;
		}
		set
		{
			_ErrorPageUrl = value;
		}
	}

	public CookieAuthData()
	{
		_Cookies = new CookieCollection();
	}

	internal CookieAuthData(SearchServiceApplication searchApp, IDictionary<string, string> nameValuePairs, string otherData, EncryptionType encryptionType)
		: this()
	{
		base.SearchApplication = searchApp;
		if (nameValuePairs == null)
		{
			ULS.SendTraceTag(1684825652u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No cookies were found. nameValuePairs is null");
			return;
		}
		foreach (string value in nameValuePairs.Values)
		{
			if (string.IsNullOrEmpty(value))
			{
				continue;
			}
			try
			{
				byte[] buffer = Convert.FromBase64String(value);
				using MemoryStream serializationStream = new MemoryStream(buffer);
				if (new BinaryFormatter
				{
					Binder = new Microsoft.Office.Server.Security.SafeSerialization.ExplicitReferenceSerializationBinder<Cookie>("DeserializeCookieAuthData")
				}.Deserialize(serializationStream) is Cookie cookie)
				{
					_Cookies.Add(cookie);
				}
			}
			catch (SerializationException ex)
			{
				ULS.SendTraceTag(1684825653u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while deserializing the cookies: {0}", ex.ToString());
			}
		}
		if (_Cookies.Count <= 0)
		{
			ULS.SendTraceTag(1684825654u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No cookies were found.");
		}
		_ErrorPageUrl = otherData;
	}

	internal override IDictionary<string, string> GetNameValueData(EncryptionType encryptionType)
	{
		IDictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (Cookie cookie in _Cookies)
		{
			string name = cookie.Name;
			if (dictionary.ContainsKey(name))
			{
				ULS.SendTraceTag(1684825655u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Duplicate cookie name. Skipping this cookie: {0}", name);
				continue;
			}
			try
			{
				using MemoryStream memoryStream = new MemoryStream();
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				binaryFormatter.Serialize(memoryStream, cookie);
				string value = Convert.ToBase64String(memoryStream.ToArray());
				dictionary.Add(name, value);
			}
			catch (SerializationException ex)
			{
				ULS.SendTraceTag(1684825656u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while serializing the cookies: {0}", ex.ToString());
				throw;
			}
		}
		if (dictionary == null || dictionary.Count <= 0)
		{
			return null;
		}
		return dictionary;
	}

	internal override string GetOtherData()
	{
		return ErrorPageUrl;
	}
}
