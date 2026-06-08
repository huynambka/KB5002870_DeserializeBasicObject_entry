using System;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd.Helpers;

internal static class TabularPartitionExtensions
{
	public static QueryPartitionSource GetQueryPartitionSource(this Partition partition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)partition.SourceType == 1)
		{
			PartitionSource source = partition.Source;
			return (QueryPartitionSource)(object)((source is QueryPartitionSource) ? source : null);
		}
		throw new InvalidOperationException(StorageSR.PartitionSourceTypeNotQuery);
	}

	public static DataSource GetQueryPartitionDataSource(this Partition partition)
	{
		return partition.GetQueryPartitionSource().DataSource;
	}

	public static CalculatedPartitionSource GetCalculatedPartitionSource(this Partition partition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)partition.SourceType == 2)
		{
			PartitionSource source = partition.Source;
			return (CalculatedPartitionSource)(object)((source is CalculatedPartitionSource) ? source : null);
		}
		throw new InvalidOperationException(StorageSR.PartitionSourceTypeNotCalulated);
	}

	public static DataSource GetPartitionSource(this Partition partition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		PartitionSourceType sourceType = partition.SourceType;
		if ((int)sourceType == 1)
		{
			return ((QueryPartitionSource)partition.Source).DataSource;
		}
		return null;
	}
}
