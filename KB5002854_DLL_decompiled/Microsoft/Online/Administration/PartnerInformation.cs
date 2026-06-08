using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "PartnerInformation", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class PartnerInformation : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private CompanyType? CompanyTypeField;

	private Guid[] ContractsField;

	private bool? DapEnabledField;

	private Guid? ObjectIdField;

	private string PartnerCommerceUrlField;

	private string PartnerCompanyNameField;

	private PartnerContract[] PartnerContractsField;

	private string PartnerHelpUrlField;

	private string[] PartnerSupportEmailsField;

	private string[] PartnerSupportTelephonesField;

	private string PartnerSupportUrlField;

	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

	[DataMember]
	public CompanyType? CompanyType
	{
		get
		{
			return CompanyTypeField;
		}
		set
		{
			CompanyTypeField = value;
		}
	}

	[DataMember]
	public Guid[] Contracts
	{
		get
		{
			return ContractsField;
		}
		set
		{
			ContractsField = value;
		}
	}

	[DataMember]
	public bool? DapEnabled
	{
		get
		{
			return DapEnabledField;
		}
		set
		{
			DapEnabledField = value;
		}
	}

	[DataMember]
	public Guid? ObjectId
	{
		get
		{
			return ObjectIdField;
		}
		set
		{
			ObjectIdField = value;
		}
	}

	[DataMember]
	public string PartnerCommerceUrl
	{
		get
		{
			return PartnerCommerceUrlField;
		}
		set
		{
			PartnerCommerceUrlField = value;
		}
	}

	[DataMember]
	public string PartnerCompanyName
	{
		get
		{
			return PartnerCompanyNameField;
		}
		set
		{
			PartnerCompanyNameField = value;
		}
	}

	[DataMember]
	public PartnerContract[] PartnerContracts
	{
		get
		{
			return PartnerContractsField;
		}
		set
		{
			PartnerContractsField = value;
		}
	}

	[DataMember]
	public string PartnerHelpUrl
	{
		get
		{
			return PartnerHelpUrlField;
		}
		set
		{
			PartnerHelpUrlField = value;
		}
	}

	[DataMember]
	public string[] PartnerSupportEmails
	{
		get
		{
			return PartnerSupportEmailsField;
		}
		set
		{
			PartnerSupportEmailsField = value;
		}
	}

	[DataMember]
	public string[] PartnerSupportTelephones
	{
		get
		{
			return PartnerSupportTelephonesField;
		}
		set
		{
			PartnerSupportTelephonesField = value;
		}
	}

	[DataMember]
	public string PartnerSupportUrl
	{
		get
		{
			return PartnerSupportUrlField;
		}
		set
		{
			PartnerSupportUrlField = value;
		}
	}
}
