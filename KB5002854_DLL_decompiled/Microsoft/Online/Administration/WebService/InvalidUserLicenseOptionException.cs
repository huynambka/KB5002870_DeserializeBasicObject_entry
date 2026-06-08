using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "InvalidUserLicenseOptionException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class InvalidUserLicenseOptionException : InvalidParameterException
{
	private string AccountNameField;

	private string ServicePlanNameField;

	private string SkuPartNumberField;

	[DataMember]
	public string AccountName
	{
		get
		{
			return AccountNameField;
		}
		set
		{
			AccountNameField = value;
		}
	}

	[DataMember]
	public string ServicePlanName
	{
		get
		{
			return ServicePlanNameField;
		}
		set
		{
			ServicePlanNameField = value;
		}
	}

	[DataMember]
	public string SkuPartNumber
	{
		get
		{
			return SkuPartNumberField;
		}
		set
		{
			SkuPartNumberField = value;
		}
	}
}
