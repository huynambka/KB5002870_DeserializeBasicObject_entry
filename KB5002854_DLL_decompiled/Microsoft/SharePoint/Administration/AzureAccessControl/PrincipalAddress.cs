using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl;

[DataServiceKey("Id")]
[EntitySet("PrincipalAddresses")]
internal class PrincipalAddress : INotifyPropertyChanged
{
	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _Id;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _PrincipalId;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _EndpointType;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _Address;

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
	public string EndpointType
	{
		get
		{
			return _EndpointType;
		}
		set
		{
			_EndpointType = value;
			OnPropertyChanged("EndpointType");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string Address
	{
		get
		{
			return _Address;
		}
		set
		{
			_Address = value;
			OnPropertyChanged("Address");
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
	public static PrincipalAddress CreatePrincipalAddress(long ID, long principalId, bool systemReserved)
	{
		PrincipalAddress principalAddress = new PrincipalAddress();
		principalAddress.Id = ID;
		principalAddress.PrincipalId = principalId;
		principalAddress.SystemReserved = systemReserved;
		return principalAddress;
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
