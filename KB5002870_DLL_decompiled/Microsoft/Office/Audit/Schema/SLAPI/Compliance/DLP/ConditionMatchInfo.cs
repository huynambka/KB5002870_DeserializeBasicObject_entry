using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP;

[DataContract]
public class ConditionMatchInfo : IExtensibleDataObject, IVerifiable
{
	[DataMember(EmitDefaultValue = false)]
	public List<SensitiveInformationInfo> SensitiveInformation { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<DocumentProperties>")]
	public List<NameValuePair> DocumentProperties { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<NameValuePair> OtherConditions { get; set; }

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
