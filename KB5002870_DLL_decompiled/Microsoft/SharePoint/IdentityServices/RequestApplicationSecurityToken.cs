using System.IO;
using System.IdentityModel.Tokens;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.SharePoint.IdentityServices;

[DataContract(Name = "rst", Namespace = "http://schemas.microsoft.com/sharepoint/2011/05/securitytokenservice")]
internal sealed class RequestApplicationSecurityToken
{
	[DataMember(Name = "requestType")]
	private string _requestType;

	[DataMember(Name = "appliesTo")]
	private string _appliesTo;

	[DataMember(Name = "nameId")]
	private string _nameId;

	[DataMember(Name = "onBehalfOf")]
	private string _onBehalfOf;

	[DataMember(Name = "appContext")]
	private string _appContext;

	[DataMember(Name = "homeRealm")]
	private string _homeRealm;

	[DataMember(Name = "targetRealm")]
	private string _targetRealm;

	[DataMember(Name = "loopbackTTL")]
	private int _loopbackTTL;

	private JsonWebSecurityToken _cachedOnBehalfOfToken;

	public string RequestType
	{
		get
		{
			return _requestType;
		}
		set
		{
			_requestType = value;
		}
	}

	public string AppliesTo
	{
		get
		{
			return _appliesTo;
		}
		set
		{
			_appliesTo = value;
		}
	}

	public string NameId
	{
		get
		{
			return _nameId;
		}
		set
		{
			_nameId = value;
		}
	}

	public string HomeRealm
	{
		get
		{
			return _homeRealm;
		}
		set
		{
			_homeRealm = value;
		}
	}

	public string TargetRealm
	{
		get
		{
			return _targetRealm;
		}
		set
		{
			_targetRealm = value;
		}
	}

	public JsonWebSecurityToken OnBehalfOf
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected O, but got Unknown
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			if (_onBehalfOf == null)
			{
				return null;
			}
			if (_cachedOnBehalfOfToken == null)
			{
				JsonWebSecurityTokenRequirement val = new JsonWebSecurityTokenRequirement();
				val.AllowActorToken = true;
				JsonWebSecurityTokenHandler val2 = new JsonWebSecurityTokenHandler(val);
				((SecurityTokenHandler)val2).Configuration = new SecurityTokenHandlerConfiguration();
				_cachedOnBehalfOfToken = (JsonWebSecurityToken)val2.ReadToken(_onBehalfOf);
			}
			return _cachedOnBehalfOfToken;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected O, but got Unknown
			if (value == null)
			{
				_onBehalfOf = null;
				return;
			}
			JsonWebSecurityTokenRequirement val = new JsonWebSecurityTokenRequirement();
			val.AllowActorToken = true;
			JsonWebSecurityTokenHandler val2 = new JsonWebSecurityTokenHandler(val);
			((SecurityTokenHandler)val2).Configuration = new SecurityTokenHandlerConfiguration();
			_onBehalfOf = val2.WriteTokenAsString((SecurityToken)(object)value);
			_cachedOnBehalfOfToken = null;
		}
	}

	public string ApplicationContext
	{
		get
		{
			return _appContext;
		}
		set
		{
			_appContext = value;
		}
	}

	public int LoopbackLifetime
	{
		get
		{
			return _loopbackTTL;
		}
		set
		{
			_loopbackTTL = value;
		}
	}

	public override string ToString()
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(RequestApplicationSecurityToken));
		using MemoryStream memoryStream = new MemoryStream();
		dataContractSerializer.WriteObject(memoryStream, this);
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}
}
