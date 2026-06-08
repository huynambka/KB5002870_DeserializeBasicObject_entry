using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common;

[DataContract]
[Serializable]
public class LoggingCorrelationData
{
	[DataMember]
	public string Version { get; set; }

	[DataMember]
	public string MachineName { get; set; }

	[DataMember]
	public Guid CorrelationID { get; set; }

	public LoggingCorrelationData()
		: this(Microsoft.Office.Web.Common.Version.FullBuildVersion, Environment.MachineName, Guid.Empty)
	{
	}

	public LoggingCorrelationData(string version, string machineName, Guid correlationID)
	{
		Version = version;
		MachineName = machineName;
		CorrelationID = correlationID;
	}
}
