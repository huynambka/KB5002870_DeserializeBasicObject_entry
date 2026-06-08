using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP;

[DataContract]
public class RuleMatchInfo : IExtensibleDataObject, IVerifiable
{
	[DataMember(IsRequired = true)]
	public Guid RuleId { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<RuleName>")]
	public string RuleName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string RuleMode { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<string> Actions { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<string> ActionParameters { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<string> OverriddenActions { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Severity { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public ConditionMatchInfo ConditionsMatched { get; set; }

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
