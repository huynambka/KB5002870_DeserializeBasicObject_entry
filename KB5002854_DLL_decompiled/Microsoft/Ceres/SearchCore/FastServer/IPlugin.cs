using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Ceres.SearchCore.FastServer.IndexDump;

namespace Microsoft.Ceres.SearchCore.FastServer;

public interface IPlugin
{
	PartInfo[] Init(IList<Property> propertyList, IList<RankingModel> rankModelList, Dictionary<string, string> configList);

	void UpdateConfig(IList<Property> propertyList, IList<RankingModel> rankModelList, Dictionary<string, string> configList);

	PartInfo[] GetParts();

	string GetPartPath(string updateGroup, Guid id);

	void SetUpRecorder([MarshalAs(UnmanagedType.U1)] bool force);

	void SetUpRecorder();

	IIndexer CreateIndexer();

	[return: MarshalAs(UnmanagedType.U1)]
	bool Stop();

	[return: MarshalAs(UnmanagedType.U1)]
	bool Start();

	int Lookup(byte[] queryBuffer, long generationId, out byte[] resultBuffer, out byte[] refineBuffer, long maxNumHitsToReturn, long offsetInResultSet, [MarshalAs(UnmanagedType.U1)] bool enableRankLog, string ranking_model, string aggrspec, string sortspec, string defaultIndex, [MarshalAs(UnmanagedType.U1)] bool skiplistEnabled, [MarshalAs(UnmanagedType.U1)] bool precalcEnabled, TimeSpan timeout, Dictionary<string, string> perQueryFlights, string docACLs, [MarshalAs(UnmanagedType.U1)] bool expectSecurityTrimming, byte[] filterQueryBuffer, string dynamicContextLists);

	byte[] DocSums(byte[] queryBuffer, byte[] requestBuffer, long generationId, TimeSpan timeout);

	byte[] Refiners(byte[] queryBuffer, long generationId, string aggrspec, TimeSpan timeout, Dictionary<string, string> perQueryFlights, string docACLs, [MarshalAs(UnmanagedType.U1)] bool expectSecurityTrimming);

	byte[] ReadDictionary(string tenantId, string fullTextIndex, long minFrequency, string startWord, int maxCount, [MarshalAs(UnmanagedType.U1)] bool useOccCount, TimeSpan timeout);

	byte[] GetTermFrequency(string tenantId, string fullTextIndex, IList<string> terms, [MarshalAs(UnmanagedType.U1)] bool useOccCount, TimeSpan timeout);

	void GetTermFrequency(byte[] queryBuffer, long generationId, out byte[] termFreqBuffer, string rankingModel, [MarshalAs(UnmanagedType.U1)] bool skiplistEnabled, [MarshalAs(UnmanagedType.U1)] bool precalcEnabled, TimeSpan timeout);

	void Warmup(byte[] queryBuffer, long generationId, int warmupSpecification, string defaultIndex, TimeSpan timeout);

	long GetNewestGenerationId();

	void Pause();

	void Resume();

	int MinAvailablePartitionIds();

	long GetTotalItemCountInIndexPartitions(string updateGroup);

	void ClearCaches();

	Task<PartInfo[]> MergeAsync(string updateGroup, Guid mergeId, IList<Guid> partIds, [MarshalAs(UnmanagedType.U1)] bool isMaster);

	void AbortMerge(string updateGroup, Guid id);

	[return: MarshalAs(UnmanagedType.U1)]
	bool IsReadyForMerge(string updateGroup, Guid id);

	byte[] GetSeedingSnapshot(string path);

	byte[] GetSeedingSnapshot([MarshalAs(UnmanagedType.U1)] bool forBackup);

	long ReleaseSeedingSnapshot(long id);

	long GetSizeEstimate();

	long[] GetIdentifiers(long first, uint count);

	long[] GetIdentifiersForTenant(long first, uint count, Guid tenantId);

	[return: MarshalAs(UnmanagedType.U1)]
	bool ExtractDocs(Dictionary<string, long[]> idList, string rootPath);

	PartInfo[] AddPartitions(string rootPath);

	void AbortIndexSplitting();

	PartInfo[] Checkpoint(long genid);

	string InstanceId();

	ulong GetNumDocs();

	ulong GetTenantSize(Guid tenantId);

	IList<TenantSize> GetAllTenantsSize();

	IList<TenantStats> GetAllTenantStats(IList<byte[]> queryBuffers, int bucketIdx, int numBuckets, long maxBytes);

	byte[] GetHealthInfo([MarshalAs(UnmanagedType.U1)] bool verbose);

	void InjectMemberIssueIntoFastServer(int code, string message, int severity);

	[return: MarshalAs(UnmanagedType.U1)]
	bool GetDeepReconfiguration();

	void DumpIndex(IndexDumpParameters parameters, string outputPath);
}
