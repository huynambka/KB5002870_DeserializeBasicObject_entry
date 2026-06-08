using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP;

[DataContract]
public class ExceptionInfo : IExtensibleDataObject, IVerifiable
{
	[DataMember(EmitDefaultValue = false)]
	public string Reason { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool? FalsePositive { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<Justification>")]
	public string Justification { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<Guid?> Rules { get; set; }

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
