using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl;

[DataServiceKey("Id")]
[EntitySet("Principals")]
internal class Principal : INotifyPropertyChanged
{
	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _Id;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private int _PrincipalType;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _Name;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _DisplayName;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _Description;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _TokenType;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private int? _TokenLifetime;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private bool _AsymmetricTokenEncryptionRequired;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private bool _SystemReserved;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private byte[] _Version;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceCollection<Delegation> _Delegations = new DataServiceCollection<Delegation>(null, TrackingMode.None);

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceCollection<PrincipalAddress> _PrincipalAddresses = new DataServiceCollection<PrincipalAddress>(null, TrackingMode.None);

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceCollection<PrincipalIdentityProvider> _PrincipalIdentityProviders = new DataServiceCollection<PrincipalIdentityProvider>(null, TrackingMode.None);

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceCollection<PrincipalKey> _PrincipalKeys = new DataServiceCollection<PrincipalKey>(null, TrackingMode.None);

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceCollection<PrincipalRuleGroup> _PrincipalRuleGroups = new DataServiceCollection<PrincipalRuleGroup>(null, TrackingMode.None);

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
	public int PrincipalType
	{
		get
		{
			return _PrincipalType;
		}
		set
		{
			_PrincipalType = value;
			OnPropertyChanged("PrincipalType");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
			OnPropertyChanged("Name");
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
	public string TokenType
	{
		get
		{
			return _TokenType;
		}
		set
		{
			_TokenType = value;
			OnPropertyChanged("TokenType");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public int? TokenLifetime
	{
		get
		{
			return _TokenLifetime;
		}
		set
		{
			_TokenLifetime = value;
			OnPropertyChanged("TokenLifetime");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public bool AsymmetricTokenEncryptionRequired
	{
		get
		{
			return _AsymmetricTokenEncryptionRequired;
		}
		set
		{
			_AsymmetricTokenEncryptionRequired = value;
			OnPropertyChanged("AsymmetricTokenEncryptionRequired");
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
	public DataServiceCollection<Delegation> Delegations
	{
		get
		{
			return _Delegations;
		}
		set
		{
			_Delegations = value;
			OnPropertyChanged("Delegations");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceCollection<PrincipalAddress> PrincipalAddresses
	{
		get
		{
			return _PrincipalAddresses;
		}
		set
		{
			_PrincipalAddresses = value;
			OnPropertyChanged("PrincipalAddresses");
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
	public DataServiceCollection<PrincipalKey> PrincipalKeys
	{
		get
		{
			return _PrincipalKeys;
		}
		set
		{
			_PrincipalKeys = value;
			OnPropertyChanged("PrincipalKeys");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceCollection<PrincipalRuleGroup> PrincipalRuleGroups
	{
		get
		{
			return _PrincipalRuleGroups;
		}
		set
		{
			_PrincipalRuleGroups = value;
			OnPropertyChanged("PrincipalRuleGroups");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public event PropertyChangedEventHandler PropertyChanged;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public static Principal CreatePrincipal(long ID, int principalType, bool asymmetricTokenEncryptionRequired, bool systemReserved)
	{
		Principal principal = new Principal();
		principal.Id = ID;
		principal.PrincipalType = principalType;
		principal.AsymmetricTokenEncryptionRequired = asymmetricTokenEncryptionRequired;
		principal.SystemReserved = systemReserved;
		return principal;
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
