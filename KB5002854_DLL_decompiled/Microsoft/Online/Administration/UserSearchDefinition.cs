using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "UserSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class UserSearchDefinition : SearchDefinition
{
	private AccountSkuIdentifier AccountSkuField;

	private bool? BlackberryUsersOnlyField;

	private string CityField;

	private string CountryField;

	private string DepartmentField;

	private string DomainNameField;

	private UserEnabledFilter? EnabledFilterField;

	private bool? HasErrorsOnlyField;

	private string[] IncludedPropertiesField;

	private IndirectLicenseFilter IndirectLicenseFilterField;

	private bool? LicenseReconciliationNeededOnlyField;

	private bool? ReturnDeletedUsersField;

	private string StateField;

	private bool? SynchronizedField;

	private string TitleField;

	private bool? UnlicensedUsersOnlyField;

	private string UsageLocationField;

	[DataMember]
	public AccountSkuIdentifier AccountSku
	{
		get
		{
			return AccountSkuField;
		}
		set
		{
			AccountSkuField = value;
		}
	}

	[DataMember]
	public bool? BlackberryUsersOnly
	{
		get
		{
			return BlackberryUsersOnlyField;
		}
		set
		{
			BlackberryUsersOnlyField = value;
		}
	}

	[DataMember]
	public string City
	{
		get
		{
			return CityField;
		}
		set
		{
			CityField = value;
		}
	}

	[DataMember]
	public string Country
	{
		get
		{
			return CountryField;
		}
		set
		{
			CountryField = value;
		}
	}

	[DataMember]
	public string Department
	{
		get
		{
			return DepartmentField;
		}
		set
		{
			DepartmentField = value;
		}
	}

	[DataMember]
	public string DomainName
	{
		get
		{
			return DomainNameField;
		}
		set
		{
			DomainNameField = value;
		}
	}

	[DataMember]
	public UserEnabledFilter? EnabledFilter
	{
		get
		{
			return EnabledFilterField;
		}
		set
		{
			EnabledFilterField = value;
		}
	}

	[DataMember]
	public bool? HasErrorsOnly
	{
		get
		{
			return HasErrorsOnlyField;
		}
		set
		{
			HasErrorsOnlyField = value;
		}
	}

	[DataMember]
	public string[] IncludedProperties
	{
		get
		{
			return IncludedPropertiesField;
		}
		set
		{
			IncludedPropertiesField = value;
		}
	}

	[DataMember]
	public IndirectLicenseFilter IndirectLicenseFilter
	{
		get
		{
			return IndirectLicenseFilterField;
		}
		set
		{
			IndirectLicenseFilterField = value;
		}
	}

	[DataMember]
	public bool? LicenseReconciliationNeededOnly
	{
		get
		{
			return LicenseReconciliationNeededOnlyField;
		}
		set
		{
			LicenseReconciliationNeededOnlyField = value;
		}
	}

	[DataMember]
	public bool? ReturnDeletedUsers
	{
		get
		{
			return ReturnDeletedUsersField;
		}
		set
		{
			ReturnDeletedUsersField = value;
		}
	}

	[DataMember]
	public string State
	{
		get
		{
			return StateField;
		}
		set
		{
			StateField = value;
		}
	}

	[DataMember]
	public bool? Synchronized
	{
		get
		{
			return SynchronizedField;
		}
		set
		{
			SynchronizedField = value;
		}
	}

	[DataMember]
	public string Title
	{
		get
		{
			return TitleField;
		}
		set
		{
			TitleField = value;
		}
	}

	[DataMember]
	public bool? UnlicensedUsersOnly
	{
		get
		{
			return UnlicensedUsersOnlyField;
		}
		set
		{
			UnlicensedUsersOnlyField = value;
		}
	}

	[DataMember]
	public string UsageLocation
	{
		get
		{
			return UsageLocationField;
		}
		set
		{
			UsageLocationField = value;
		}
	}
}
