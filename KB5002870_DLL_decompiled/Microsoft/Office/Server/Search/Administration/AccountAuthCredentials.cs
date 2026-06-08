using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class AccountAuthCredentials : AuthenticationData
{
	[DataMember]
	private string _UserName;

	private SecureString _SecurePassword;

	public string UserName
	{
		get
		{
			return _UserName;
		}
		set
		{
			_UserName = value;
		}
	}

	[DataMember]
	public string Password
	{
		get
		{
			return SearchAdminUtils.SecureStringToString(_SecurePassword);
		}
		set
		{
			_SecurePassword = SearchAdminUtils.SecureStringFromString(value);
		}
	}

	public SecureString SecurePassword
	{
		get
		{
			return _SecurePassword;
		}
		set
		{
			_SecurePassword = value;
		}
	}

	public AccountAuthCredentials()
	{
	}

	internal AccountAuthCredentials(SearchServiceApplication searchApp, IDictionary<string, string> nameValuePairs, string otherData, EncryptionType encryptionType)
	{
		base.SearchApplication = searchApp;
		if (nameValuePairs == null)
		{
			ULS.SendTraceTag(1684825906u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No credentials were found. nameValuePairs is null");
			return;
		}
		if (nameValuePairs.Count != 1)
		{
			ULS.SendTraceTag(1684825907u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Unexpected number of credentials. nameValuePairs.Count = {0}", nameValuePairs.Count.ToString(CultureInfo.InvariantCulture));
			return;
		}
		foreach (string key in nameValuePairs.Keys)
		{
			if (!string.IsNullOrEmpty(key))
			{
				_UserName = key;
				IEncryptionUtility encryptionUtility = GetEncryptionUtility(encryptionType);
				Password = encryptionUtility.Decrypt(nameValuePairs[key]);
				break;
			}
		}
	}

	internal override IDictionary<string, string> GetNameValueData(EncryptionType encryptionType)
	{
		if (string.IsNullOrEmpty(UserName))
		{
			return null;
		}
		IDictionary<string, string> dictionary = new Dictionary<string, string>();
		if (SecurePassword != null && SecurePassword.Length > 0)
		{
			if ((SPPersistedObject)(object)base.SearchApplication == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1684825908u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "No Search Application has been set. Cannot encrypt data.");
				throw new InvalidOperationException("No Search Application has been set. Cannot encrypt data.");
			}
			IEncryptionUtility encryptionUtility = GetEncryptionUtility(encryptionType);
			dictionary.Add(UserName, encryptionUtility.Encrypt(Password));
		}
		else
		{
			dictionary.Add(UserName, Password);
		}
		return dictionary;
	}

	internal override string GetOtherData()
	{
		return null;
	}
}
