using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Server.UI;

[DataContract]
public class EventBinding
{
	[DataMember(EmitDefaultValue = false)]
	public string EventName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ScriptName { get; set; }

	public EventBinding(string eventName, string scriptName)
	{
		EventName = eventName;
		ScriptName = scriptName;
	}
}
