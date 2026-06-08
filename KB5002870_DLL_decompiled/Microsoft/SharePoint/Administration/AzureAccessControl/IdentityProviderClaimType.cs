using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl;

[DataServiceKey("Id")]
[EntitySet("IdentityProviderClaimTypes")]
internal class IdentityProviderClaimType : INotifyPropertyChanged
{
	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _Id;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _ClaimTypeId;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _IdentityProviderId;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private bool _SystemReserved;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private byte[] _Version;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private ClaimType _ClaimType;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private IdentityProvider _IdentityProvider;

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
	public long ClaimTypeId
	{
		get
		{
			return _ClaimTypeId;
		}
		set
		{
			_ClaimTypeId = value;
			OnPropertyChanged("ClaimTypeId");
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
	public ClaimType ClaimType
	{
		get
		{
			return _ClaimType;
		}
		set
		{
			_ClaimType = value;
			OnPropertyChanged("ClaimType");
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
	public event PropertyChangedEventHandler PropertyChanged;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public static IdentityProviderClaimType CreateIdentityProviderClaimType(long ID, long claimTypeId, long identityProviderId, bool systemReserved)
	{
		IdentityProviderClaimType identityProviderClaimType = new IdentityProviderClaimType();
		identityProviderClaimType.Id = ID;
		identityProviderClaimType.ClaimTypeId = claimTypeId;
		identityProviderClaimType.IdentityProviderId = identityProviderId;
		identityProviderClaimType.SystemReserved = systemReserved;
		return identityProviderClaimType;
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
