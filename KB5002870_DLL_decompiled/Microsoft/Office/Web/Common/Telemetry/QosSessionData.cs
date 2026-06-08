using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.Telemetry;

[DataContract]
public struct QosSessionData
{
	[DataMember(Name = "name")]
	public string Name { get; private set; }

	[DataMember(Name = "dataType")]
	public string DataType { get; private set; }

	[DataMember(Name = "value")]
	public object Value { get; private set; }

	public QosSessionData(string name, string dataType, object value)
	{
		Name = name;
		DataType = dataType;
		Value = value;
	}
}
