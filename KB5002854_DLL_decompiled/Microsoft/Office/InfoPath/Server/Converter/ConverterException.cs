using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

[Serializable]
[XmlRoot("ConverterLog", Namespace = "", IsNullable = false)]
internal sealed class ConverterException : InfoPathException
{
	private static string LogPropertyName = "_converterLog";

	private ConverterLog _converterLog;

	internal ConverterLog ConverterLog => _converterLog;

	internal ConverterException()
	{
	}

	internal ConverterException(string message)
		: base(message)
	{
	}

	internal ConverterException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	internal ConverterException(ConverterLog converterLog)
	{
		_converterLog = converterLog;
	}

	internal ConverterException(ConverterLog converterLog, string message)
		: base(message)
	{
		_converterLog = converterLog;
	}

	internal ConverterException(ConverterLog converterLog, string message, Exception innerException)
		: base(message, innerException)
	{
		_converterLog = converterLog;
	}

	internal ConverterException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		_converterLog = (ConverterLog)info.GetValue(LogPropertyName, typeof(ConverterLog));
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue(LogPropertyName, _converterLog);
		base.GetObjectData(info, context);
	}

	internal static ConverterException GetConverterException(Exception e)
	{
		if (UserMessages.IsFatalException(e))
		{
			return null;
		}
		ConverterException ex = null;
		for (Exception ex2 = e; ex2 != null; ex2 = ex2.InnerException)
		{
			ex = ex2 as ConverterException;
			if (ex != null)
			{
				break;
			}
		}
		return ex;
	}
}
