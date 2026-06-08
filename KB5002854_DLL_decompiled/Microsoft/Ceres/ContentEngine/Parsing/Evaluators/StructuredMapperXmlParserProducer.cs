using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class StructuredMapperXmlParserProducer : AbstractImplicitXmlParserProducer
{
	private const string ComponentName = "StructuredMapperXmlParserProducer - ";

	internal StructuredMapperXmlParserProducer(IEvaluationContext context)
		: base(context)
	{
	}

	protected override void Map(IUpdateableRecord record, XElement recordRoot)
	{
		DoAttributes(recordRoot, record);
		foreach (XElement item in recordRoot.Elements(((RecordProducerBase<XmlParserOperator>)(object)this).Operator.FieldElement))
		{
			IEnumerable<XElement> source = item.Elements(((RecordProducerBase<XmlParserOperator>)(object)this).Operator.FieldNameElement);
			if (!source.Any())
			{
				continue;
			}
			try
			{
				XElement xElement = source.Single();
				IEnumerable<XElement> enumerable = item.Elements(((RecordProducerBase<XmlParserOperator>)(object)this).Operator.FieldValueElement);
				foreach (XElement item2 in enumerable)
				{
					MapElementToField(xElement.Value, item2, record);
				}
			}
			catch (InvalidOperationException)
			{
				ULS.SendTraceTag(2216207u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)15, "StructuredMapperXmlParserProducer - " + Resources.SF_MoreThanOneXmlElementInField, new object[1] { ((RecordProducerBase<XmlParserOperator>)(object)this).Operator.FieldNameElement });
			}
		}
	}
}
