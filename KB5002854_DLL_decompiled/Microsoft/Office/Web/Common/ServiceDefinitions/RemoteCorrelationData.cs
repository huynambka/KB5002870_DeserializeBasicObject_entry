using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.ServiceDefinitions;

[DataContract]
public class RemoteCorrelationData
{
	[DataMember]
	public readonly Guid CorrelationId;

	public RemoteCorrelationData()
		: this(Log.CorrelationGet())
	{
	}

	public RemoteCorrelationData(Guid correlationId)
	{
		CorrelationId = correlationId;
	}
}
