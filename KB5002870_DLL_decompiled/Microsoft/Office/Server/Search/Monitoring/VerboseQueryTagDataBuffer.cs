using System;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class VerboseQueryTagDataBuffer : DataBuffer
{
	public QueryTags Tags = new QueryTags();

	public Guid CorrelationId;

	public Guid ParentCorrelationId;

	public string QueryId;

	public string FederatedSourceId;

	public string QueryRuleName;

	internal bool PersistBuffer { get; set; }

	public VerboseQueryTagDataBuffer()
	{
		PersistBuffer = false;
	}
}
