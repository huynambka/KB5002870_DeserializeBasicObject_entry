using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public sealed class AdditionalDiagnostics
{
	public string Server { get; set; }

	public ExceptionRecord[] ExceptionRecords { get; set; }

	public AdditionalDiagnostics()
	{
	}

	public AdditionalDiagnostics(string server, Exception exception)
	{
		Server = server;
		int num = 0;
		List<ExceptionRecord> list = null;
		while (exception != null && num < 10)
		{
			num++;
			if (list == null)
			{
				list = new List<ExceptionRecord>(4);
			}
			list.Add(new ExceptionRecord(exception));
			exception = exception.InnerException;
		}
		if (list != null)
		{
			ExceptionRecords = list.ToArray();
		}
	}

	public string Serialize()
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(AdditionalDiagnostics));
		using StringWriter stringWriter = new StringWriter();
		xmlSerializer.Serialize(stringWriter, this);
		stringWriter.Flush();
		return stringWriter.ToString();
	}
}
