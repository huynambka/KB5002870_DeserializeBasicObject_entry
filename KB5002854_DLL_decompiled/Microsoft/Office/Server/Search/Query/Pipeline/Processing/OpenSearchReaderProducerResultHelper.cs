using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Metadata;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class OpenSearchReaderProducerResultHelper
{
	private static string componentName = typeof(OpenSearchReaderProducerResultHelper).FullName;

	private OpenSearchReaderProducerResultParser OpenSearchResultParser;

	private IUpdateableStringField TitleField;

	private IUpdateableStringField PathField;

	private IUpdateableStringField SummaryField;

	private IUpdateableDateTimeField WriteDateField;

	private IUpdateableStringField SingleResultRawXmlField;

	private IUpdateableInt32Field ResultTypeField;

	private long SequenceId;

	private IList<ResultTypeCalculator> _calculators;

	public IUpdateableRecord Holder { get; private set; }

	public string OpenSearchAllResultXml { get; private set; }

	public long TotalHits { get; private set; }

	public long RowCount { get; private set; }

	public void InitializeForOutput(IRecordTypeDescriptor resultOutputType)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		Holder = RecordImplDescriptors.StandardImplementation(resultOutputType).CreateUpdatableRecord();
		TitleField = (IUpdateableStringField)Holder[0];
		PathField = (IUpdateableStringField)Holder[1];
		SummaryField = (IUpdateableStringField)Holder[2];
		WriteDateField = (IUpdateableDateTimeField)Holder[3];
		SingleResultRawXmlField = (IUpdateableStringField)Holder[4];
		ResultTypeField = (IUpdateableInt32Field)Holder[5];
	}

	public void InitializeForRequest()
	{
		OpenSearchAllResultXml = null;
		SequenceId = 0L;
		TotalHits = -1L;
	}

	public void InitializeResults(XDocument results, QueryConfiguration queryConfiguration, Guid sourceId)
	{
		if (results == null)
		{
			throw new ArgumentNullException("results");
		}
		_calculators = null;
		if (queryConfiguration != null)
		{
			_calculators = queryConfiguration.GetResultTypeCalculators(sourceId);
		}
		if (OpenSearchAllResultXml == null)
		{
			OpenSearchAllResultXml = XDocumentToString(results);
		}
		if (TotalHits < 0)
		{
			TotalHits = ReadFirstOrDefaultDescendantLong(results, OpenSearch.TotalResults) ?? (-1);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2200028u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : TotalHits: [{0}]", new object[1] { TotalHits });
			}
		}
		OpenSearchResultParser = OpenSearchReaderProducerResultParser.GetParser(results.Root);
	}

	public IEnumerable<IRecord> EnumerateResults()
	{
		RowCount = OpenSearchResultParser.EnumerableResults.LongCount();
		foreach (XElement singleResultElement in OpenSearchResultParser.EnumerableResults)
		{
			OpenSearchResultParser.PopulateForNewSingleResult(singleResultElement);
			TitleField.StringValue = OpenSearchResultParser.Title;
			PathField.StringValue = OpenSearchResultParser.Path;
			SummaryField.StringValue = OpenSearchResultParser.Summary;
			WriteDateField.DateTimeValue = OpenSearchResultParser.WriteDate;
			SingleResultRawXmlField.StringValue = OpenSearchResultParser.SingleResultRawXml;
			if (_calculators != null)
			{
				for (int num = _calculators.Count - 1; num >= 0; num--)
				{
					ResultTypeCalculator resultTypeCalculator = _calculators[num];
					int num2 = 0;
					if (((ExpressionList<int>)resultTypeCalculator).Execute((IRecord)(object)Holder, ref num2))
					{
						ResultTypeField.Int32Value = num2;
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
						{
							ULS.SendTraceTag(2368211u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, $"{componentName}: Calculated result type {num2}");
						}
						break;
					}
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2368212u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, $"{componentName}: Failed to calculate result type");
					}
				}
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2200030u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Result: [Path=<name>{0}</name>], [WriteDate={1}]", new object[2] { PathField.StringValue, WriteDateField.DateTimeValue });
			}
			((IRecordMetadata)Holder.Metadata).SequenceId = SequenceId++;
			yield return (IRecord)(object)Holder;
		}
	}

	private static long? ReadFirstOrDefaultDescendantLong(XContainer container, XName name)
	{
		XElement xElement = container.Descendants(name).FirstOrDefault();
		if (xElement != null && long.TryParse(xElement.Value, out var result))
		{
			return result;
		}
		return null;
	}

	private static string XDocumentToString(XDocument document)
	{
		if (document == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (document.Declaration != null)
		{
			stringBuilder.AppendLine(document.Declaration.ToString());
		}
		stringBuilder.AppendLine(document.ToString());
		return stringBuilder.ToString();
	}
}
