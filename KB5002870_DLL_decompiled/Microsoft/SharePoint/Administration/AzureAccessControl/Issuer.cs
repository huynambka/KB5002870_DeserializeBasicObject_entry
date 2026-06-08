using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl;

[DataServiceKey("Id")]
[EntitySet("Issuers")]
internal class Issuer : INotifyPropertyChanged
{
	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _Id;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _Name;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private bool _SystemReserved;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private byte[] _Version;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceCollection<Authorization> _Authorizations = new DataServiceCollection<Authorization>(null, TrackingMode.None);

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceCollection<ConditionalRule> _ConditionalRules = new DataServiceCollection<ConditionalRule>(null, TrackingMode.None);

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceCollection<IdentityProvider> _IdentityProviders = new DataServiceCollection<IdentityProvider>(null, TrackingMode.None);

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DataServiceCollection<Rule> _Rules = new DataServiceCollection<Rule>(null, TrackingMode.None);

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
	public DataServiceCollection<Authorization> Authorizations
	{
		get
		{
			return _Authorizations;
		}
		set
		{
			_Authorizations = value;
			OnPropertyChanged("Authorizations");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceCollection<ConditionalRule> ConditionalRules
	{
		get
		{
			return _ConditionalRules;
		}
		set
		{
			_ConditionalRules = value;
			OnPropertyChanged("ConditionalRules");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceCollection<IdentityProvider> IdentityProviders
	{
		get
		{
			return _IdentityProviders;
		}
		set
		{
			_IdentityProviders = value;
			OnPropertyChanged("IdentityProviders");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DataServiceCollection<Rule> Rules
	{
		get
		{
			return _Rules;
		}
		set
		{
			_Rules = value;
			OnPropertyChanged("Rules");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public event PropertyChangedEventHandler PropertyChanged;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public static Issuer CreateIssuer(long ID, bool systemReserved)
	{
		Issuer issuer = new Issuer();
		issuer.Id = ID;
		issuer.SystemReserved = systemReserved;
		return issuer;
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
