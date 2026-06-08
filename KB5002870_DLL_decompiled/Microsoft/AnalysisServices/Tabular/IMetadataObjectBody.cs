using System.Collections.Generic;
using Microsoft.AnalysisServices.Tabular.DataRefresh;

namespace Microsoft.AnalysisServices.Tabular;

internal interface IMetadataObjectBody : ITxObjectBody
{
	bool IsRemoved { get; set; }

	bool RefreshRequested { get; set; }

	RefreshTypeMask RequestedRefreshMask { get; set; }

	ICollection<OverrideCollection> Overrides { get; set; }

	bool MergePartitionsRequested { get; }

	IEnumerable<Partition> MergePartitionSources { get; set; }

	ObjectId Id { get; set; }

	MetadataObject LastParent { get; set; }

	int CompatLevelRequirement { get; }

	string CompatLevelRequestingPath { get; }

	void CompareWith(IMetadataObjectBody other, CompareContext context);

	void UpdateCompatLevelRequirement(int compatLevel, string requestingPath);
}
