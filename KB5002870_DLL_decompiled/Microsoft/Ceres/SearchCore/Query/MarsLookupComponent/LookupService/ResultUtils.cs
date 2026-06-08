using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.GraphQueryModel;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.FieldResultReaders;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal static class ResultUtils
{
	public static IResultSet GetResultSet(this ExecuteQueryResult2 result)
	{
		if (result.SerializedQueryResult != null)
		{
			return Packer.UnpackResultSet(result.SerializedQueryResult);
		}
		return null;
	}

	public static IGraphResult GetGraphResult(this ExecuteGraphQueryResult result)
	{
		if (result.SerializedQueryResult != null)
		{
			return Packer.UnpackGraphResult(result.SerializedQueryResult);
		}
		return null;
	}

	public static IDocSums GetDocSums(this ExecuteQueryResult2 result)
	{
		if (result.SerializedDocSumResult != null)
		{
			return Packer.UnpackDocSums(result.SerializedDocSumResult);
		}
		return null;
	}

	public static void LoadAllResults(QueryResult result, ISecondPassDescription spDesc, IResultSet resultSet, IDocSums docSums, List<byte[]> aggrBlobs, IEnumerable<FieldSpec> fields, IRefinerManager refinerManager, ref EventTimer timer, bool enableRankLog)
	{
		LoadFirstPassResults(result, resultSet, fields, enableRankLog);
		LoadRefiners(result, refinerManager, aggrBlobs, ref timer);
		LoadSecondPassResults(result, docSums, fields);
	}

	public static void LoadFirstPassResults(QueryResult result, IResultSet resultSet, IEnumerable<FieldSpec> fields, bool enableRankLog)
	{
		result.TotalResults = resultSet.NumResults;
		result.TotalResultsIncludingDuplicates = resultSet.TotalIncludingDuplicates;
		result.DocIds = new long[resultSet.Results.Count];
		result.Ranks = new float[resultSet.Results.Count];
		result.SortBlobData = new byte[resultSet.Results.Count][];
		int num = fields?.Count() ?? 0;
		if (enableRankLog)
		{
			num++;
		}
		result.FieldResults = (IList<IFieldResultsReader>)(object)((num == 0) ? null : new IFieldResultsReader[num]);
		result.CollapseValues = (ICollapseValues[])(object)new ICollapseValues[resultSet.Results.Count];
		result.CollapsingStatuses = new bool[resultSet.Results.Count];
		for (int i = 0; i < resultSet.Results.Count; i++)
		{
			IResult val = resultSet.Results[i];
			result.DocIds[i] = val.MarsDocumentId;
			result.Ranks[i] = val.Rank;
			result.SortBlobData[i] = val.SortData;
			result.CollapseValues[i] = val.HitCollapseValues;
			result.CollapsingStatuses[i] = val.HasDuplicates;
		}
		if (enableRankLog)
		{
			result.FieldResults[num - 1] = GetRankLogField(resultSet);
		}
	}

	public static string LoadRefiners(QueryResult result, IRefinerManager refinerHandler, IEnumerable<byte[]> blobs, ref EventTimer timer)
	{
		string secondPassAggregationSpecicification = null;
		if (refinerHandler != null && !string.IsNullOrWhiteSpace(refinerHandler.GetAggregationSpec()) && result.TotalResults > 0)
		{
			timer.StartLoadRefinerResult();
			result.Refiners = (IEnumerable<IRefinerResult>)GetRefinerResults(refinerHandler, blobs, out secondPassAggregationSpecicification);
			timer.StopLoadRefinerResult();
		}
		else
		{
			result.Refiners = new List<IRefinerResult>(0);
		}
		return secondPassAggregationSpecicification;
	}

	public static void LoadSecondPassResults(QueryResult result, IDocSums docSums, IEnumerable<FieldSpec> fields)
	{
		if (result.ReturnedResults <= 0 || fields == null || !fields.Any())
		{
			return;
		}
		IList<IFieldResultsReader> list = result.FieldResults ?? ((IList<IFieldResultsReader>)(object)new IFieldResultsReader[fields.Count()]);
		int num = 0;
		foreach (FieldSpec field in fields)
		{
			if (MarsLookupUtils.IsCollapseCounts(field))
			{
				list[num] = GetCollapseCountsField(docSums, field);
				if (result.CollapsingStatuses != null && docSums.CollapseCounts != null)
				{
					int num2 = Math.Min(result.CollapsingStatuses.Length, docSums.CollapseCounts.Count);
					for (int i = 0; i < num2; i++)
					{
						if (docSums.CollapseCounts[i] > 1)
						{
							result.CollapsingStatuses[i] = true;
						}
					}
				}
			}
			else if (!MarsLookupUtils.IsRankDetail(field))
			{
				list[num] = GetDocSumField(docSums, field);
			}
			num++;
		}
		result.FieldResults = list;
	}

	private static IList<RefinerResult> GetRefinerResults(IRefinerManager refinerHandler, IEnumerable<byte[]> aggregationData, out string secondPassAggregationSpecicification)
	{
		secondPassAggregationSpecicification = null;
		if (refinerHandler.SetAggregationData(aggregationData))
		{
			return refinerHandler.GetResults();
		}
		secondPassAggregationSpecicification = refinerHandler.GetAggregationSpec();
		return new List<RefinerResult>(0);
	}

	private static IFieldResultsReader GetRankLogField(IResultSet resultSet)
	{
		RankDetailFieldResultsReader rankDetailFieldResultsReader = new RankDetailFieldResultsReader(resultSet);
		rankDetailFieldResultsReader.Name = MarsLookupUtils.RankDetailFieldName;
		return (IFieldResultsReader)(object)rankDetailFieldResultsReader;
	}

	private static IFieldResultsReader GetCollapseCountsField(IDocSums docsums, FieldSpec field)
	{
		CollapseCountsFieldResultsReader collapseCountsFieldResultsReader = new CollapseCountsFieldResultsReader(docsums);
		collapseCountsFieldResultsReader.Name = field.Name;
		return (IFieldResultsReader)(object)collapseCountsFieldResultsReader;
	}

	private static IFieldResultsReader GetDocSumField(IDocSums docSums, FieldSpec field)
	{
		foreach (IDocSum entry in docSums.Entries)
		{
			if (entry.Name.Equals(field.PhysicalName, StringComparison.InvariantCultureIgnoreCase))
			{
				return FetchFieldResult(field, entry.Values);
			}
		}
		throw new ArgumentException("The requested property " + field.Name + " was not returned to MLS.");
	}

	private static IFieldResultsReader FetchFieldResult(FieldSpec field, IList<IDocSumField> result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		IndexSystemFieldType fieldType = field.FieldType;
		return (IFieldResultsReader)((fieldType - 1) switch
		{
			0 => new StringFieldResultsReader(field.Name, result, field.MultiValue), 
			1 => new Int64FieldResultsReader(field.Name, result, field.MultiValue), 
			2 => new DoubleFieldResultsReader(field.Name, result, field.MultiValue), 
			5 => new BooleanFieldResultsReader(field.Name, result, field.MultiValue), 
			6 => new BlobFieldResultsReader(field.Name, result, field.MultiValue), 
			4 => new DateTimeFieldResultsReader(field.Name, result, field.MultiValue), 
			3 => new DecimalFieldResultsReader(field.Name, result, field.MultiValue), 
			_ => throw new ArgumentException("Unexpected field type, " + field.FieldType), 
		});
	}
}
