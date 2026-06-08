using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class AuthenticationInformation
{
	private SearchServiceApplication _SearchApp;

	private FederationAuthType _AuthenticationType;

	private AuthenticationData _Data;

	internal SearchServiceApplication SearchApplication
	{
		get
		{
			return _SearchApp;
		}
		set
		{
			_SearchApp = value;
			if (_Data != null)
			{
				_Data.SearchApplication = value;
			}
		}
	}

	[DataMember]
	public FederationAuthType AuthenticationType
	{
		get
		{
			return _AuthenticationType;
		}
		set
		{
			_AuthenticationType = value;
		}
	}

	[DataMember]
	public AuthenticationData Data
	{
		get
		{
			return _Data;
		}
		set
		{
			_Data = value;
			if (_Data != null)
			{
				_Data.SearchApplication = SearchApplication;
			}
		}
	}

	public AuthenticationInformation(FederationAuthType type)
	{
		AuthenticationType = type;
	}

	internal string GetSerializedData()
	{
		if (Data != null)
		{
			return Data.SerializeForSQL();
		}
		return null;
	}
}
