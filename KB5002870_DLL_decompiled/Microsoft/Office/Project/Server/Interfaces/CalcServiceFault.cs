using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Interfaces;

[DataContract]
internal class CalcServiceFault
{
	[DataMember]
	internal CalcServiceFaultType Type { get; private set; }

	[DataMember]
	internal string ExceptionMessage { get; private set; }

	internal CalcServiceFault(CalcServiceFaultType faultType, string exceptionMessage)
	{
		Type = faultType;
		ExceptionMessage = exceptionMessage;
	}
}
