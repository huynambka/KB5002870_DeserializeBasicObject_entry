using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.FieldResultReaders;

internal sealed class CollapseCountsFieldResultsReader : IFieldResultsReader
{
	private readonly IDocSums docSums;

	public string Name { get; set; }

	public CollapseCountsFieldResultsReader(IDocSums docSums)
	{
		this.docSums = docSums;
	}

	public void TransferValueToField(int index, IUpdateableField field)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		int num = docSums.CollapseCounts[index];
		((IUpdateableInt64Field)field).Int64Value = num;
	}
}
