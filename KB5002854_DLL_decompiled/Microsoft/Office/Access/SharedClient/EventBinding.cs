using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient;

[DataContract]
[Imported]
public class EventBinding
{
	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string EventName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string ScriptName { get; set; }

	public EventBinding(string eventName, string scriptName)
	{
		EventName = eventName;
		ScriptName = scriptName;
	}
}
