using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "ReferenceSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ReferenceSearchDefinition : SearchDefinition
{
	private bool BackReferenceField;

	private string[] IncludedPropertiesField;

	private Guid ObjectIdField;

	private string ReferenceTypeField;

	[DataMember]
	public bool BackReference
	{
		get
		{
			return BackReferenceField;
		}
		set
		{
			BackReferenceField = value;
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
	public Guid ObjectId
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
	public string ReferenceType
	{
		get
		{
			return ReferenceTypeField;
		}
		set
		{
			ReferenceTypeField = value;
		}
	}
}
