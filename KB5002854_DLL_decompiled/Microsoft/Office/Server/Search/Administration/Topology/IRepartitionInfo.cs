namespace Microsoft.Office.Server.Search.Administration.Topology;

internal interface IRepartitionInfo
{
	bool IsRepartitioningOngoing { get; }

	bool IsRepartitioningCanceling { get; }

	void SetOngoingRepartitioning();

	void SetCancelingRepartitioning();

	void ResetOngoingRepartitioning();

	void ResetCancelingRepartitioning();
}
