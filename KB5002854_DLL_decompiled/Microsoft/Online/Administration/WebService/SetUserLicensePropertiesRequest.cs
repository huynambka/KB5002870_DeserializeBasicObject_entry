using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetUserLicensePropertiesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetUserLicensePropertiesRequest : Request
{
	private string ServicePlanField;

	private string UserPrincipalNameField;

	private XmlElement XmlSettingsField;

	[DataMember]
	public string ServicePlan
	{
		get
		{
			return ServicePlanField;
		}
		set
		{
			ServicePlanField = value;
		}
	}

	[DataMember]
	public string UserPrincipalName
	{
		get
		{
			return UserPrincipalNameField;
		}
		set
		{
			UserPrincipalNameField = value;
		}
	}

	[DataMember]
	public XmlElement XmlSettings
	{
		get
		{
			return XmlSettingsField;
		}
		set
		{
			XmlSettingsField = value;
		}
	}
}
