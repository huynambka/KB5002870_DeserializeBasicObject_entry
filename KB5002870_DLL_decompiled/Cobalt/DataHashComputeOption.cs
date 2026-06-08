namespace Cobalt;

public enum DataHashComputeOption
{
	ComputeNothing,
	ComputeUnhashedNodes,
	ComputeUnhashedNodesThatAreAlreadyLoaded,
	RecomputeIfLoadedOrUnhashed,
	RecomputeEverything
}
