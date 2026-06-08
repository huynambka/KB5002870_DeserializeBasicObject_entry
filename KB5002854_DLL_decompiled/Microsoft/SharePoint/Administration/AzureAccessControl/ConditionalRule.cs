using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data.Services.Common;

namespace Microsoft.SharePoint.Administration.AzureAccessControl;

[DataServiceKey("Id")]
[EntitySet("ConditionalRules")]
internal class ConditionalRule : INotifyPropertyChanged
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
	private string _InputClaimType;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _InputClaimValue;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private long _ConditionIssuerId;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _ConditionClaimType;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _ConditionClaimValue;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _OutputClaimType;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private string _OutputClaimValue;

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	private bool _SystemReserved;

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
	public string InputClaimType
	{
		get
		{
			return _InputClaimType;
		}
		set
		{
			_InputClaimType = value;
			OnPropertyChanged("InputClaimType");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string InputClaimValue
	{
		get
		{
			return _InputClaimValue;
		}
		set
		{
			_InputClaimValue = value;
			OnPropertyChanged("InputClaimValue");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public long ConditionIssuerId
	{
		get
		{
			return _ConditionIssuerId;
		}
		set
		{
			_ConditionIssuerId = value;
			OnPropertyChanged("ConditionIssuerId");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string ConditionClaimType
	{
		get
		{
			return _ConditionClaimType;
		}
		set
		{
			_ConditionClaimType = value;
			OnPropertyChanged("ConditionClaimType");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string ConditionClaimValue
	{
		get
		{
			return _ConditionClaimValue;
		}
		set
		{
			_ConditionClaimValue = value;
			OnPropertyChanged("ConditionClaimValue");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string OutputClaimType
	{
		get
		{
			return _OutputClaimType;
		}
		set
		{
			_OutputClaimType = value;
			OnPropertyChanged("OutputClaimType");
		}
	}

	[GeneratedCode("System.Data.Services.Design", "1.0.0")]
	public string OutputClaimValue
	{
		get
		{
			return _OutputClaimValue;
		}
		set
		{
			_OutputClaimValue = value;
			OnPropertyChanged("OutputClaimValue");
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
	public static ConditionalRule CreateConditionalRule(long ID, long ruleGroupId, long issuerId, long conditionIssuerId, bool systemReserved)
	{
		ConditionalRule conditionalRule = new ConditionalRule();
		conditionalRule.Id = ID;
		conditionalRule.RuleGroupId = ruleGroupId;
		conditionalRule.IssuerId = issuerId;
		conditionalRule.ConditionIssuerId = conditionIssuerId;
		conditionalRule.SystemReserved = systemReserved;
		return conditionalRule;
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
