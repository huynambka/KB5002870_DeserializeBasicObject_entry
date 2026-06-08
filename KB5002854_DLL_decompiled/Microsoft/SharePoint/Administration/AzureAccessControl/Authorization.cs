using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl;

[DataServiceKey("Id")]
[EntitySet("Authorizations")]
internal class Authorization : INotifyPropertyChanged
{
	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _Id;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _RuleGroupId;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _IssuerId;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _Description;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _PrincipalClaimType;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _PrincipalClaimValue;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _ActionClaimType;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _ActionClaimValue;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _ResourceClaimType;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _ResourceClaimValue;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private bool _SystemReserved;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private bool _ReadOnly;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private byte[] _Version;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private Issuer _Issuer;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private RuleGroup _RuleGroup;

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
	public long RuleGroupId
	{
		get
		{
			return _RuleGroupId;
		}
		set
		{
			_RuleGroupId = value;
			OnPropertyChanged("RuleGroupId");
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
	public string PrincipalClaimType
	{
		get
		{
			return _PrincipalClaimType;
		}
		set
		{
			_PrincipalClaimType = value;
			OnPropertyChanged("PrincipalClaimType");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string PrincipalClaimValue
	{
		get
		{
			return _PrincipalClaimValue;
		}
		set
		{
			_PrincipalClaimValue = value;
			OnPropertyChanged("PrincipalClaimValue");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string ActionClaimType
	{
		get
		{
			return _ActionClaimType;
		}
		set
		{
			_ActionClaimType = value;
			OnPropertyChanged("ActionClaimType");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string ActionClaimValue
	{
		get
		{
			return _ActionClaimValue;
		}
		set
		{
			_ActionClaimValue = value;
			OnPropertyChanged("ActionClaimValue");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string ResourceClaimType
	{
		get
		{
			return _ResourceClaimType;
		}
		set
		{
			_ResourceClaimType = value;
			OnPropertyChanged("ResourceClaimType");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string ResourceClaimValue
	{
		get
		{
			return _ResourceClaimValue;
		}
		set
		{
			_ResourceClaimValue = value;
			OnPropertyChanged("ResourceClaimValue");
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
	public bool ReadOnly
	{
		get
		{
			return _ReadOnly;
		}
		set
		{
			_ReadOnly = value;
			OnPropertyChanged("ReadOnly");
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
	public RuleGroup RuleGroup
	{
		get
		{
			return _RuleGroup;
		}
		set
		{
			_RuleGroup = value;
			OnPropertyChanged("RuleGroup");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public event PropertyChangedEventHandler PropertyChanged;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public static Authorization CreateAuthorization(long ID, long ruleGroupId, long issuerId, bool systemReserved, bool readOnly)
	{
		Authorization authorization = new Authorization();
		authorization.Id = ID;
		authorization.RuleGroupId = ruleGroupId;
		authorization.IssuerId = issuerId;
		authorization.SystemReserved = systemReserved;
		authorization.ReadOnly = readOnly;
		return authorization;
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
