using System;
using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Query.Pipeline;

namespace Microsoft.Office.Server.Search.Administration.Query;

[ServiceContract]
public interface IQuerypipelineManager
{
	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	void AddResultSource(SourceRecord source);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	void DeleteResultSource(string sourceName, SearchObjectOwner owner);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	SourceRecord UpdateResultSource(SourceRecord source);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	DateTime? UpdateResultSourceActiveValue(Guid sourceId, SearchObjectOwner owner, bool active);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	SourceRecord GetResultSourceById(Guid sourceId, SearchObjectOwner owner);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	SourceRecord GetResultSourceByName(string name, SearchObjectOwner owner);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	List<SourceRecord> GetResultSourceList(SearchObjectFilter filter, bool includeInactive);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	List<SourceRecord> GetResultSourceListWithDefault(SearchObjectFilter filter, bool includeInactive, out SourceRecord defaultSource);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	SourceRecord GetDefaultResultSource(SearchObjectOwner owner);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	SourceRecord UpdateDefaultResultSource(Guid sourceId, SearchObjectOwner owner);

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	List<SearchProvider> GetSearchProviderList();

	[FaultContract(typeof(QueryPipelineFault))]
	[OperationContract]
	IDictionary<Guid, string> GetResultSourceNamesByIds(IEnumerable<Guid> sourceIds);
}
