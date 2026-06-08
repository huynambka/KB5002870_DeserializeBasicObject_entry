using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Graphing;
using Cobalt.ProgressReporting;

namespace Cobalt;

public class DataElementGraphDump : Dump, IDiagnosticDumpable
{
	private StoreAsDataElements _storeAsDataElements;

	public FormattedString DiagnosticDumpName => "DataElementGraph Dump";

	public DataElementGraphStore Store { get; private set; }

	public StoreAsDataElements StoreAsDataElements
	{
		get
		{
			if (_storeAsDataElements == null)
			{
				_storeAsDataElements = ((DataElementGraph.Root != null) ? DataElementGraph.Root.ToDataElementCollection(isRoot: true) : StoreAsDataElements.Empty);
			}
			return _storeAsDataElements;
		}
	}

	public DataElementGraphNew DataElementGraph { get; private set; }

	public static DataElementGraphDump FromDataElements(StoreAsDataElements storeAsDataElements)
	{
		storeAsDataElements = storeAsDataElements ?? StoreAsDataElements.Empty;
		return FromDataElementGraphStore(new DataElementGraphStoreFromDataElements(storeAsDataElements));
	}

	public static DataElementGraphDump FromDataElementGraphStore(DataElementGraphStore dataElementGraphStore)
	{
		return new DataElementGraphDump(dataElementGraphStore);
	}

	public static DataElementGraphDump FromDownload(CobaltEndpoint endpoint, Progress progress = null, UserAgent userAgent = null, ulong bufferSize = 0uL, VersionToken version = null, bool userContentEquivalentVersionOk = false, FilePartitionId? filePartitionId = null)
	{
		bufferSize = ((bufferSize != 0) ? bufferSize : 4194304);
		using (progress = Progress.Ensure(progress, "Downloading Dump"))
		{
			List<DataElement> list = new List<DataElement>();
			DataElementId nil = DataElementId.Nil;
			int num = 0;
			Knowledge knowledge = null;
			QueryChangesRequest queryChangesRequest;
			do
			{
				RequestBatch requestBatch = new RequestBatch();
				queryChangesRequest = requestBatch.QueryChanges();
				queryChangesRequest.Input = new QueryChangesRequest.InputType
				{
					Knowledge = knowledge,
					DataElementQuotaInBytes = Math.Max(bufferSize, 1048576uL),
					AllowFragments = false,
					Version = version,
					UserContentEquivalentVersionOk = userContentEquivalentVersionOk
				};
				queryChangesRequest.PartitionId = filePartitionId ?? FilePartitionId.Content;
				endpoint.ExecuteRequestBatchWithRetry(requestBatch, progress, 5, new TimeSpan(0, 0, 0, 2));
				queryChangesRequest.ThrowIfError();
				num = checked(num + 1);
				list.AddRange(queryChangesRequest.RequestBatch.CellRequestBatchOption.Output.ResponseDataElementCollection);
				knowledge = Knowledge.Merge(knowledge, queryChangesRequest.Output.LearnedKnowledge);
			}
			while (queryChangesRequest.Output.IsPartialResult);
			nil = queryChangesRequest.Output.StorageIndexId;
			return FromDataElements(new StoreAsDataElements(list, nil));
		}
	}

	public DataElementGraphDump(DataElementGraphStore dataElementGraphStore)
	{
		Store = dataElementGraphStore;
		DataElementGraph = new DataElementGraphNew(dataElementGraphStore, DataElementGraphNew.Config.DefaultReadOnly);
	}

	public override DumpReport GetReport(Progress progress)
	{
		DumpReport dumpReport = new DumpReport("DataElementGraph");
		try
		{
			using (progress = Progress.Ensure(progress, "Checking data element graph integrity"))
			{
				dumpReport.MarkChecked();
				HashSet<DataElementId> hashSet = new HashSet<DataElementId>();
				Counts<string> counts = new Counts<string>("Data Element Counts");
				Values<ulong, ValuesUnits.Bytes> values = new Values<ulong, ValuesUnits.Bytes>();
				bool flag = true;
				using (progress.CreateChildProgress("Graph traversal"))
				{
					DepthFirstTraverser<DataElementGraphNode> depthFirstTraverser = DataElementGraph.GetDepthFirstTraverser();
					try
					{
						foreach (DataElementGraphNode item in depthFirstTraverser)
						{
							if (item is MissingDataElementNode)
							{
								dumpReport.AddIssue("Unreferenced data element node: {0}", ((MissingDataElementNode)item).Id);
								flag = false;
							}
							else if (item is DataElementNode dataElementNode)
							{
								hashSet.Add(dataElementNode.Id.AsDataElementId);
							}
							counts.Increment(item.GetType().Name);
							values.Add(item.SerializedSize);
						}
					}
					catch (ErrorException ex)
					{
						dumpReport.AddIssue("Error exception during graph traversal: {0}", ex.Error);
					}
				}
				dumpReport.AddDiagnosticObject($"Data Element Counts ({counts.Total} total)", counts);
				dumpReport.AddDiagnosticObject("Data Element Sizes", values);
				bool flag2 = false;
				using (progress.CreateChildProgress("Checking for unrooted data elements"))
				{
					StoreAsDataElements storeAsDataElements = new StoreAsDataElements(Store);
					HashSet<DataElementId> hashSet2 = new HashSet<DataElementId>(from x in storeAsDataElements.DataElements
						where !x.IsEphemeral
						select x.Id);
					hashSet2.ExceptWith(hashSet);
					foreach (DataElementId item2 in hashSet2)
					{
						dumpReport.AddIssue("Unrooted data element detected {0}", item2);
						flag2 = true;
					}
				}
				if (flag2 && flag)
				{
					dumpReport.AddIssue(DumpReport.IssueSeverity.Info, "Graph is fully connected");
				}
				progress.Done();
			}
		}
		catch (Exception exception)
		{
			dumpReport.AddIssue("Dump creation failed", exception);
		}
		return dumpReport;
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Storage Index", StoreAsDataElements.StorageIndex);
		diagnosticDumpTable.AddRow("Data Elements", StoreAsDataElements.DataElements);
		return diagnosticDumpTable;
	}
}
