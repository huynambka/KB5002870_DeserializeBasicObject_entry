using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "LicenseOption", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class LicenseOption : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private AccountSkuIdentifier AccountSkuIdField;

	private string[] DisabledServicePlansField;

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
	public AccountSkuIdentifier AccountSkuId
	{
		get
		{
			return AccountSkuIdField;
		}
		set
		{
			AccountSkuIdField = value;
		}
	}

	[DataMember]
	public string[] DisabledServicePlans
	{
		get
		{
			return DisabledServicePlansField;
		}
		set
		{
			DisabledServicePlansField = value;
		}
	}
}
