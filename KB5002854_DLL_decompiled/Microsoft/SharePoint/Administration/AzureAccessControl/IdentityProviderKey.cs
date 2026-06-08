using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl;

[DataServiceKey("Id")]
[EntitySet("IdentityProviderKeys")]
internal class IdentityProviderKey : INotifyPropertyChanged
{
	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _Id;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _IdentityProviderId;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _DisplayName;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _Usage;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _Type;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private byte[] _Value;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private byte[] _Password;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private bool _SystemReserved;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DateTime _StartDate;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private DateTime _EndDate;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private byte[] _Version;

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
	public string Usage
	{
		get
		{
			return _Usage;
		}
		set
		{
			_Usage = value;
			OnPropertyChanged("Usage");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string Type
	{
		get
		{
			return _Type;
		}
		set
		{
			_Type = value;
			OnPropertyChanged("Type");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public byte[] Value
	{
		get
		{
			if (_Value != null)
			{
				return (byte[])_Value.Clone();
			}
			return null;
		}
		set
		{
			_Value = value;
			OnPropertyChanged("Value");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public byte[] Password
	{
		get
		{
			if (_Password != null)
			{
				return (byte[])_Password.Clone();
			}
			return null;
		}
		set
		{
			_Password = value;
			OnPropertyChanged("Password");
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
	public DateTime StartDate
	{
		get
		{
			return _StartDate;
		}
		set
		{
			_StartDate = value;
			OnPropertyChanged("StartDate");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public DateTime EndDate
	{
		get
		{
			return _EndDate;
		}
		set
		{
			_EndDate = value;
			OnPropertyChanged("EndDate");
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
	public event PropertyChangedEventHandler PropertyChanged;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public static IdentityProviderKey CreateIdentityProviderKey(long ID, long identityProviderId, bool systemReserved, DateTime startDate, DateTime endDate)
	{
		IdentityProviderKey identityProviderKey = new IdentityProviderKey();
		identityProviderKey.Id = ID;
		identityProviderKey.IdentityProviderId = identityProviderId;
		identityProviderKey.SystemReserved = systemReserved;
		identityProviderKey.StartDate = startDate;
		identityProviderKey.EndDate = endDate;
		return identityProviderKey;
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
