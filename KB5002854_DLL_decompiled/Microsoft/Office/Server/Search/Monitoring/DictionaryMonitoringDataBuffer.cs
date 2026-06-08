using System;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Monitoring;

internal sealed class DictionaryMonitoringDataBuffer : DataBuffer
{
	internal Guid CorrelationId;

	internal string NodeName;

	internal int EventId;

	internal DictionaryDeploymentEventAggregator.DeploymentStatus Status;

	internal string FlowName;

	internal string DictionaryName;

	internal string Version;

	internal int Entries;

	internal long Size;

	internal long CompilationDuration;

	internal long TermsRead;

	internal long TenantsRead;

	internal long TenantsInDictionary;

	internal string Message;

	internal DateTime DeploymentStartTime;

	internal DateTime DeploymentEndTime;

	public DictionaryMonitoringDataBuffer()
	{
		CorrelationId = Guid.Empty;
		NodeName = (FlowName = (DictionaryName = (Version = (Message = string.Empty))));
		Status = DictionaryDeploymentEventAggregator.DeploymentStatus.InProgress;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "DictionaryMonitoringDataBuffer(CorrelationId={0}, NodeName={1}, EventId={2}, Status={3}, FlowName={4}, DictionaryName={5}, Version={6}, Entries={7}, Size={8}, CompilationDuration={9}, TermsRead={10}, TenantsRead={11}, TenantsInDictionary={12}, Message={13}, DeploymentStartTime={14}, DeploymentEndTime={15})", CorrelationId, NodeName, EventId, Status, FlowName, DictionaryName, Version, Entries, Size, CompilationDuration, TermsRead, TenantsRead, TenantsInDictionary, Message, DeploymentStartTime, DeploymentEndTime);
	}
}
