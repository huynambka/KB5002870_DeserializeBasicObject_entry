using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl;

[DataServiceKey("Id")]
[EntitySet("IdentityProviders")]
internal class IdentityProvider : INotifyPropertyChanged
{
	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _Id;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _IssuerId;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _DisplayName;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _Description;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _WebSSOProtocolType;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _Realm;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _LoginLinkName;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _LoginParameters;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private bool _SystemReserved;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private byte[] _Version;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceCollection<IdentityProviderAddress> _IdentityProviderAddresses = new DataServiceCollection<IdentityProviderAddress>(null, TrackingMode.None);

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceCollection<IdentityProviderClaimType> _IdentityProviderClaimTypes = new DataServiceCollection<IdentityProviderClaimType>(null, TrackingMode.None);

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceCollection<IdentityProviderKey> _IdentityProviderKeys = new DataServiceCollection<IdentityProviderKey>(null, TrackingMode.None);

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private Issuer _Issuer;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceCollection<PrincipalIdentityProvider> _PrincipalIdentityProviders = new DataServiceCollection<PrincipalIdentityProvider>(null, TrackingMode.None);

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public long Id
	{
		get
		{
			return _Id;
		}
		set
		{
			_Id = value;
			OnPropertyChanged("Id");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public long IssuerId
	{
		get
		{
			return _IssuerId;
		}
		set
		{
			_IssuerId = value;
			OnPropertyChanged("IssuerId");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string DisplayName
	{
		get
		{
			return _DisplayName;
		}
		set
		{
			_DisplayName = value;
			OnPropertyChanged("DisplayName");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string Description
	{
		get
		{
			return _Description;
		}
		set
		{
			_Description = value;
			OnPropertyChanged("Description");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string WebSSOProtocolType
	{
		get
		{
			return _WebSSOProtocolType;
		}
		set
		{
			_WebSSOProtocolType = value;
			OnPropertyChanged("WebSSOProtocolType");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string Realm
	{
		get
		{
			return _Realm;
		}
		set
		{
			_Realm = value;
			OnPropertyChanged("Realm");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string LoginLinkName
	{
		get
		{
			return _LoginLinkName;
		}
		set
		{
			_LoginLinkName = value;
			OnPropertyChanged("LoginLinkName");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string LoginParameters
	{
		get
		{
			return _LoginParameters;
		}
		set
		{
			_LoginParameters = value;
			OnPropertyChanged("LoginParameters");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public bool SystemReserved
	{
		get
		{
			return _SystemReserved;
		}
		set
		{
			_SystemReserved = value;
			OnPropertyChanged("SystemReserved");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public byte[] Version
	{
		get
		{
			if (_Version != null)
			{
				return (byte[])_Version.Clone();
			}
			return null;
		}
		set
		{
			_Version = value;
			OnPropertyChanged("Version");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceCollection<IdentityProviderAddress> IdentityProviderAddresses
	{
		get
		{
			return _IdentityProviderAddresses;
		}
		set
		{
			_IdentityProviderAddresses = value;
			OnPropertyChanged("IdentityProviderAddresses");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceCollection<IdentityProviderClaimType> IdentityProviderClaimTypes
	{
		get
		{
			return _IdentityProviderClaimTypes;
		}
		set
		{
			_IdentityProviderClaimTypes = value;
			OnPropertyChanged("IdentityProviderClaimTypes");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceCollection<IdentityProviderKey> IdentityProviderKeys
	{
		get
		{
			return _IdentityProviderKeys;
		}
		set
		{
			_IdentityProviderKeys = value;
			OnPropertyChanged("IdentityProviderKeys");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public Issuer Issuer
	{
		get
		{
			return _Issuer;
		}
		set
		{
			_Issuer = value;
			OnPropertyChanged("Issuer");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceCollection<PrincipalIdentityProvider> PrincipalIdentityProviders
	{
		get
		{
			return _PrincipalIdentityProviders;
		}
		set
		{
			_PrincipalIdentityProviders = value;
			OnPropertyChanged("PrincipalIdentityProviders");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public event PropertyChangedEventHandler PropertyChanged;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public static IdentityProvider CreateIdentityProvider(long ID, long issuerId, bool systemReserved)
	{
		IdentityProvider identityProvider = new IdentityProvider();
		identityProvider.Id = ID;
		identityProvider.IssuerId = issuerId;
		identityProvider.SystemReserved = systemReserved;
		return identityProvider;
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	protected virtual void OnPropertyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}
}
