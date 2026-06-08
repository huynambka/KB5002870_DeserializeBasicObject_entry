using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl;

[DataServiceKey("Id")]
[EntitySet("Delegations")]
internal class Delegation : INotifyPropertyChanged
{
	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _Id;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _ActorId;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _ScopeId;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _IdentityProvider;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _NameIdentifier;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _Permissions;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _AuthorizationCode;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private bool _SystemReserved;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private byte[] _Version;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private Principal _Principal;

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
	public long ActorId
	{
		get
		{
			return _ActorId;
		}
		set
		{
			_ActorId = value;
			OnPropertyChanged("ActorId");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public long ScopeId
	{
		get
		{
			return _ScopeId;
		}
		set
		{
			_ScopeId = value;
			OnPropertyChanged("ScopeId");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string IdentityProvider
	{
		get
		{
			return _IdentityProvider;
		}
		set
		{
			_IdentityProvider = value;
			OnPropertyChanged("IdentityProvider");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string NameIdentifier
	{
		get
		{
			return _NameIdentifier;
		}
		set
		{
			_NameIdentifier = value;
			OnPropertyChanged("NameIdentifier");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string Permissions
	{
		get
		{
			return _Permissions;
		}
		set
		{
			_Permissions = value;
			OnPropertyChanged("Permissions");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string AuthorizationCode
	{
		get
		{
			return _AuthorizationCode;
		}
		set
		{
			_AuthorizationCode = value;
			OnPropertyChanged("AuthorizationCode");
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
	public Principal Principal
	{
		get
		{
			return _Principal;
		}
		set
		{
			_Principal = value;
			OnPropertyChanged("Principal");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public event PropertyChangedEventHandler PropertyChanged;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public static Delegation CreateDelegation(long ID, long actorId, long scopeId, bool systemReserved)
	{
		Delegation delegation = new Delegation();
		delegation.Id = ID;
		delegation.ActorId = actorId;
		delegation.ScopeId = scopeId;
		delegation.SystemReserved = systemReserved;
		return delegation;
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
