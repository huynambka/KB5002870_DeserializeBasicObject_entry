using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "RightsManagementCompanyProperties", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RightsManagementCompanyProperties : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private RightsManagementCompanyKey[] CompanyKeysField;

	private RightsManagementCompanyConfiguration ConfigurationField;

	private RightsManagementCompanyConfiguration[] LastKnownGoodConfigurationField;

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
	public RightsManagementCompanyKey[] CompanyKeys
	{
		get
		{
			return CompanyKeysField;
		}
		set
		{
			CompanyKeysField = value;
		}
	}

	[DataMember]
	public RightsManagementCompanyConfiguration Configuration
	{
		get
		{
			return ConfigurationField;
		}
		set
		{
			ConfigurationField = value;
		}
	}

	[DataMember]
	public RightsManagementCompanyConfiguration[] LastKnownGoodConfiguration
	{
		get
		{
			return LastKnownGoodConfigurationField;
		}
		set
		{
			LastKnownGoodConfigurationField = value;
		}
	}
}
