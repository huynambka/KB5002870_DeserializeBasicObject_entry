using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ConnectedServices.Identity;

[DataContract]
[Serializable]
public class AuthResult
{
	protected const string AuthSuccesfulString = "AuthSuccessful";

	protected const string ConfigIdentifierString = "ConfigIdentifier";

	protected const string TokenAcquiredFromString = "TokenAcquiredFrom";

	protected const LogCategory LogCategory = (LogCategory)414;

	protected const string SerializationExcErrorMsg = "Unable to Create an AuthResult from serilized data as required Nodes are missing. Exception: '{0}'";

	protected const string InvalidCastExcErrorMsg = "Unable to Create an AuthResult from serilized data as Nodes contain the wrong data. Exception: '{0}'";

	protected const string InfoParameter = "info";

	protected const string NullSerializationInfoMsg = "Given SerializationInfo cannot be null";

	protected const string DataTupleFormat = "({0}:{1})";

	[DataMember]
	private AuthFailure _authFailure;

	[DataMember]
	private bool _authSuccessful;

	[DataMember]
	private string _configIdentifier;

	[DataMember]
	private TokenLocation _tokenAcquiredFrom;

	[DataMember]
	public string ConfigIdentifier
	{
		get
		{
			return _configIdentifier;
		}
		set
		{
			_configIdentifier = value;
		}
	}

	[DataMember]
	public AuthFailure AuthFailure
	{
		get
		{
			return _authFailure;
		}
		set
		{
			_authFailure = value;
		}
	}

	[DataMember]
	public bool AuthSuccessful
	{
		get
		{
			return _authSuccessful;
		}
		protected set
		{
			_authSuccessful = value;
		}
	}

	[DataMember]
	public TokenLocation TokenAcquiredFrom
	{
		get
		{
			return _tokenAcquiredFrom;
		}
		protected set
		{
			_tokenAcquiredFrom = value;
		}
	}

	public virtual Scope UserConsents
	{
		get
		{
			if (AuthSuccessful)
			{
				return Scope.All;
			}
			return Scope.None;
		}
	}

	public virtual string ProviderAppId => string.Empty;

	public AuthResult(bool authSuccessful, TokenLocation tokenLoc, AuthFailure authFailure = null)
	{
		_authSuccessful = authSuccessful;
		_tokenAcquiredFrom = tokenLoc;
		_authFailure = authFailure;
	}

	public AuthResult(string configIdentifier, TokenLocation tokenLoc = TokenLocation.Unknown)
	{
		_configIdentifier = configIdentifier;
		_authSuccessful = true;
		_tokenAcquiredFrom = tokenLoc;
	}

	public AuthResult(AuthFailure authFailure)
	{
		_authSuccessful = false;
		_authFailure = authFailure;
	}

	public AuthResult(ParsedAuthResult parsedAuthResult)
	{
		if (parsedAuthResult != null)
		{
			_authSuccessful = parsedAuthResult.AuthSuccessful;
			_configIdentifier = parsedAuthResult.ConfigIdentifier;
			_tokenAcquiredFrom = parsedAuthResult.TokenAcquiredFrom;
		}
		else
		{
			DefaultInit();
		}
	}

	private void DefaultInit()
	{
		_authSuccessful = false;
		_tokenAcquiredFrom = TokenLocation.Unknown;
	}

	public virtual bool IsFirstPartyApp()
	{
		return true;
	}

	public override string ToString()
	{
		return "AuthResult:" + string.Format(CultureInfo.InvariantCulture, "({0}:{1})", new object[2] { "AuthSuccessful", AuthSuccessful }) + string.Format(CultureInfo.InvariantCulture, "({0}:{1})", new object[2] { "ConfigIdentifier", ConfigIdentifier }) + string.Format(CultureInfo.InvariantCulture, "({0}:{1})", new object[2] { "TokenAcquiredFrom", TokenAcquiredFrom });
	}
}
