using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl;

[DataServiceKey("Id")]
[EntitySet("PrincipalIdentityProviders")]
internal class PrincipalIdentityProvider : INotifyPropertyChanged
{
	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _Id;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _IdentityProviderId;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _PrincipalId;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private bool _SystemReserved;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private byte[] _Version;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private IdentityProvider _IdentityProvider;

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
	public long IdentityProviderId
	{
		get
		{
			return _IdentityProviderId;
		}
		set
		{
			_IdentityProviderId = value;
			OnPropertyChanged("IdentityProviderId");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public long PrincipalId
	{
		get
		{
			return _PrincipalId;
		}
		set
		{
			_PrincipalId = value;
			OnPropertyChanged("PrincipalId");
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
	public IdentityProvider IdentityProvider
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
	public static PrincipalIdentityProvider CreatePrincipalIdentityProvider(long ID, long identityProviderId, long principalId, bool systemReserved)
	{
		PrincipalIdentityProvider principalIdentityProvider = new PrincipalIdentityProvider();
		principalIdentityProvider.Id = ID;
		principalIdentityProvider.IdentityProviderId = identityProviderId;
		principalIdentityProvider.PrincipalId = principalId;
		principalIdentityProvider.SystemReserved = systemReserved;
		return principalIdentityProvider;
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
