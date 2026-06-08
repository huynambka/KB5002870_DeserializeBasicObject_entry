using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.FieldResultReaders;

internal sealed class RankDetailFieldResultsReader : IFieldResultsReader
{
	private readonly IResultSet resultSet;

	public string Name { get; set; }

	public RankDetailFieldResultsReader(IResultSet resultSet)
	{
		this.resultSet = resultSet;
	}

	public void TransferValueToField(int index, IUpdateableField field)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		string rankLog = resultSet.Results[index].RankLog;
		((IUpdateableStringField)field).StringValue = rankLog;
	}
}
