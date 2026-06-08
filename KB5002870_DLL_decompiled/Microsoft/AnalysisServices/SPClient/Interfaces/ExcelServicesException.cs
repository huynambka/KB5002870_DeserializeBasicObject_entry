using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.SPClient.Interfaces;

[Serializable]
public sealed class ExcelServicesException : Exception, ISerializable
{
	private string excelStatusMessage;

	private string name;

	private string severity;

	public string ExcelStatusMessage => excelStatusMessage;

	public string Name => name;

	public string Severity => severity;

	public ExcelServicesException()
	{
	}

	public ExcelServicesException(string message)
		: base(message)
	{
	}

	public ExcelServicesException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public ExcelServicesException(string name, string excelStatusMessage, string severity)
		: base(MessageForExcelStatus(excelStatusMessage, name, severity))
	{
		this.excelStatusMessage = excelStatusMessage;
		this.name = name;
		this.severity = severity;
	}

	public ExcelServicesException(string message, Exception innerException, string name, string excelStatusMessage, string severity)
		: base(message, innerException)
	{
		this.excelStatusMessage = excelStatusMessage;
		this.name = name;
		this.severity = severity;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	private ExcelServicesException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		excelStatusMessage = (string)info.GetValue("excelStatusMessage", typeof(string));
		name = (string)info.GetValue("name", typeof(string));
		severity = (string)info.GetValue("severity", typeof(string));
	}

	[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("excelStatusMessage", excelStatusMessage, typeof(string));
		info.AddValue("name", name, typeof(string));
		info.AddValue("severity", severity, typeof(string));
	}

	private static string MessageForExcelStatus(string message, string name, string severity)
	{
		return string.Format(CultureInfo.InvariantCulture, "ECS failed with non-zero return status. First error is name='{0}'; message='{1}'; severity='{2}'", name, message, severity);
	}
}
