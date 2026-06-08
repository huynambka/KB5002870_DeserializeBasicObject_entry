using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SecurableAuthData : AuthenticationData
{
	private const string SecureKeyPrefix = "SEARCH_SECURE_KEY_";

	[DataMember]
	private IDictionary<string, string> _NameValuePairs;

	[DataMember]
	private IDictionary<string, SecureString> _SecurableNameValuePairs;

	public IDictionary<string, string> NameValuePairs
	{
		get
		{
			return _NameValuePairs;
		}
		set
		{
			_NameValuePairs = value;
		}
	}

	public IDictionary<string, SecureString> SecureableNameValuePairs
	{
		get
		{
			return _SecurableNameValuePairs;
		}
		set
		{
			_SecurableNameValuePairs = value;
		}
	}

	[DataMember(Order = 2)]
	internal IDictionary<string, string> SerializableSecurableNameValuePairs
	{
		get
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>();
			if (_SecurableNameValuePairs != null && _SecurableNameValuePairs.Count > 0)
			{
				foreach (string key2 in _SecurableNameValuePairs.Keys)
				{
					string key = "SEARCH_SECURE_KEY_" + key2;
					dictionary.Add(key, SearchAdminUtils.SecureStringToString(_SecurableNameValuePairs[key2]));
				}
			}
			return dictionary;
		}
		set
		{
			if (value == null)
			{
				return;
			}
			_SecurableNameValuePairs = new Dictionary<string, SecureString>();
			foreach (string key2 in value.Keys)
			{
				if (!string.IsNullOrEmpty(key2) && key2.StartsWith("SEARCH_SECURE_KEY_", StringComparison.Ordinal))
				{
					string key = key2.Substring("SEARCH_SECURE_KEY_".Length);
					SecureString value2 = SearchAdminUtils.SecureStringFromString(value[key2]);
					_SecurableNameValuePairs.Add(key, value2);
				}
			}
		}
	}

	public SecurableAuthData()
	{
		_NameValuePairs = new Dictionary<string, string>();
		_SecurableNameValuePairs = new Dictionary<string, SecureString>();
	}

	internal SecurableAuthData(SearchServiceApplication searchApp, IDictionary<string, string> nameValuePairs, string otherData, EncryptionType encryptionType)
		: this()
	{
		base.SearchApplication = searchApp;
		if (nameValuePairs == null || nameValuePairs.Count <= 0)
		{
			ULS.SendTraceTag(1684825657u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No data were found. nameValuePairs is null");
			return;
		}
		foreach (string key2 in nameValuePairs.Keys)
		{
			if (!string.IsNullOrEmpty(key2))
			{
				if (key2.StartsWith("SEARCH_SECURE_KEY_", StringComparison.Ordinal))
				{
					IEncryptionUtility encryptionUtility = GetEncryptionUtility(encryptionType);
					string key = key2.Substring("SEARCH_SECURE_KEY_".Length);
					SecureString value = SearchAdminUtils.SecureStringFromString(encryptionUtility.Decrypt(nameValuePairs[key2]));
					_SecurableNameValuePairs.Add(key, value);
				}
				else
				{
					_NameValuePairs.Add(key2, nameValuePairs[key2]);
				}
			}
		}
	}

	internal override IDictionary<string, string> GetNameValueData(EncryptionType encryptionType)
	{
		IDictionary<string, string> dictionary = ((_NameValuePairs == null || _NameValuePairs.Count <= 0) ? new Dictionary<string, string>() : new Dictionary<string, string>(_NameValuePairs));
		if (_SecurableNameValuePairs != null && _SecurableNameValuePairs.Count > 0)
		{
			if ((SPPersistedObject)(object)base.SearchApplication == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1684825905u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "No Search Application has been set. Cannot encrypt data.");
				throw new InvalidOperationException("No Search Application has been set. Cannot encrypt data.");
			}
			IEncryptionUtility encryptionUtility = GetEncryptionUtility(encryptionType);
			foreach (string key2 in _SecurableNameValuePairs.Keys)
			{
				string key = "SEARCH_SECURE_KEY_" + key2;
				dictionary.Add(key, encryptionUtility.Encrypt(SearchAdminUtils.SecureStringToString(_SecurableNameValuePairs[key2])));
			}
		}
		return dictionary;
	}

	internal override string GetOtherData()
	{
		return null;
	}
}
