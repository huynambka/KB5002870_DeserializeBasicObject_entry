using System.Runtime.Serialization;

namespace Microsoft.Vroom.Helpers;

[DataContract]
public sealed class JsonValueArrayWrapper<T>
{
	[DataMember(EmitDefaultValue = false, Name = "value", IsRequired = false)]
	public T[] Array { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "@odata.nextLink", IsRequired = false)]
	public string NextLink { get; set; }
}
