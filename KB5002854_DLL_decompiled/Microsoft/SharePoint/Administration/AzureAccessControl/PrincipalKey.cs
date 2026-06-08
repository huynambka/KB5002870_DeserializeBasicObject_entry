using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl;

[DataServiceKey("Id")]
[EntitySet("PrincipalKeys")]
internal class PrincipalKey : INotifyPropertyChanged
{
	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _Id;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _PrincipalId;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _DisplayName;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private bool _IsPrimary;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _Type;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _Usage;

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
	public bool IsPrimary
	{
		get
		{
			return _IsPrimary;
		}
		set
		{
			_IsPrimary = value;
			OnPropertyChanged("IsPrimary");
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
	public static PrincipalKey CreatePrincipalKey(long ID, long principalId, bool isPrimary, bool systemReserved, DateTime startDate, DateTime endDate)
	{
		PrincipalKey principalKey = new PrincipalKey();
		principalKey.Id = ID;
		principalKey.PrincipalId = principalId;
		principalKey.IsPrimary = isPrimary;
		principalKey.SystemReserved = systemReserved;
		principalKey.StartDate = startDate;
		principalKey.EndDate = endDate;
		return principalKey;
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
