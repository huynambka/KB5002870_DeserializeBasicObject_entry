using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "LoginUserResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class LoginUserResponse : Response
{
	private AccountSkuDetails[] AccountSkusField;

	private CompanyInformation CompanyInformationField;

	private Domain[] DomainsField;

	private MsolTask[] TasksField;

	private User UserField;

	[DataMember]
	public AccountSkuDetails[] AccountSkus
	{
		get
		{
			return AccountSkusField;
		}
		set
		{
			AccountSkusField = value;
		}
	}

	[DataMember]
	public CompanyInformation CompanyInformation
	{
		get
		{
			return CompanyInformationField;
		}
		set
		{
			CompanyInformationField = value;
		}
	}

	[DataMember]
	public Domain[] Domains
	{
		get
		{
			return DomainsField;
		}
		set
		{
			DomainsField = value;
		}
	}

	[DataMember]
	public MsolTask[] Tasks
	{
		get
		{
			return TasksField;
		}
		set
		{
			TasksField = value;
		}
	}

	[DataMember]
	public User User
	{
		get
		{
			return UserField;
		}
		set
		{
			UserField = value;
		}
	}
}
