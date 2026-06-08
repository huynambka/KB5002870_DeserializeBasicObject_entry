using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SsoAuthData : AuthenticationData
{
	[DataMember]
	private IDictionary<string, string> _nameValuePairs;

	[DataMember]
	private string _SsoAppId;

	public string AuthScheme
	{
		get
		{
			try
			{
				if (_nameValuePairs != null)
				{
					return _nameValuePairs["AuthScheme"];
				}
				return null;
			}
			catch (KeyNotFoundException)
			{
			}
			return null;
		}
		set
		{
			if (_nameValuePairs == null)
			{
				_nameValuePairs = new Dictionary<string, string>();
			}
			_nameValuePairs["AuthScheme"] = value;
		}
	}

	public string SsoAppId
	{
		get
		{
			return _SsoAppId;
		}
		set
		{
			_SsoAppId = value;
		}
	}

	public SsoAuthData()
	{
	}

	internal SsoAuthData(SearchServiceApplication searchApp, IDictionary<string, string> nameValuePairs, string otherData, EncryptionType encryptionType)
	{
		base.SearchApplication = searchApp;
		_nameValuePairs = nameValuePairs;
		_SsoAppId = otherData;
	}

	internal override IDictionary<string, string> GetNameValueData(EncryptionType encryptionType)
	{
		return _nameValuePairs;
	}

	internal override string GetOtherData()
	{
		return _SsoAppId;
	}
}
