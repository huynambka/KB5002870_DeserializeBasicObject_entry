using System;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public class CellStorageConfig
{
	public delegate DataElementHashes AllocateHashesDelegate(Atom atom, ArrayGuid cellSchemaId);

	public bool AssignStoreSerialNumbers { get; set; }

	public bool IgnoreRevisionManifestIndexUpdateCoherency { get; set; }

	public ArrayGuid WaterlineGuid { get; set; }

	public bool FavorCoherencyFailureOverNotFound { get; set; }

	public int OptimizeRevisionDependencyChainsHead { get; set; }

	public int OptimizeRevisionDependencyChainsThreshold { get; set; }

	public int PinnedRevisionLengthBeforeInflection { get; set; }

	public int MinimumRevisionsForInflection { get; set; }

	public ulong StoreFragmentSize { get; set; }

	public bool SupportExtendedGuidAllocations { get; set; }

	public uint MinAllocationsPerAllocRequest { get; set; }

	public uint MaxAllocationsPerAllocRequest { get; set; }

	public int MaxGuidAllocations { get; set; }

	public AllocateHashesDelegate AllocateHashes { get; set; }

	public bool EnableLocalIdCompression { get; set; }

	public bool DisableCorruptionChecks { get; set; }

	public bool SafeToReturnUpdatedWaterlinesForPutChanges { get; set; }

	public bool UseWaterlineGuidForSerialNumberKnowledge { get; set; }

	public int MaxGenerationsInLineage { get; set; }

	public bool O15SharePointHackMainStoreChangeNotPersisted { get; set; }

	public bool ComputeDataHashes { get; set; }

	public TimeSpan? RequestTimeout { get; set; }

	public int CollabVectorClockMaxCapacity { get; set; }

	public int CollabVectorClockExpiryTimeInHours { get; set; }

	public CellStorageConfig()
	{
		AssignStoreSerialNumbers = true;
		StoreFragmentSize = 2097152uL;
		SupportExtendedGuidAllocations = true;
		MinAllocationsPerAllocRequest = 1000u;
		MaxAllocationsPerAllocRequest = 100000u;
		MaxGuidAllocations = 256;
		EnableLocalIdCompression = true;
		SafeToReturnUpdatedWaterlinesForPutChanges = true;
		OptimizeRevisionDependencyChainsHead = 5;
		OptimizeRevisionDependencyChainsThreshold = 10;
		PinnedRevisionLengthBeforeInflection = 6;
		MinimumRevisionsForInflection = 15;
		WaterlineGuid = ArrayGuid.Empty;
		MaxGenerationsInLineage = 1024;
		CollabVectorClockMaxCapacity = 500;
		CollabVectorClockExpiryTimeInHours = 720;
	}
}
