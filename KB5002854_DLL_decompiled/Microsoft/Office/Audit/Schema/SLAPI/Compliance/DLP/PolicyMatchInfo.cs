using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP;

[DataContract]
public class PolicyMatchInfo : IExtensibleDataObject, IVerifiable
{
	[DataMember(IsRequired = true)]
	public Guid PolicyId { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<PolicyName>")]
	public string PolicyName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<RuleMatchInfo> Rules { get; set; }

	ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

	public virtual void Initialize()
	{
	}

	public virtual void Validate()
	{
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
