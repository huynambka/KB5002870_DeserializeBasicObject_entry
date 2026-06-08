using System.Xml.Linq;
using System.Xml.XPath;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.Processing;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class XPathXmlParserProducer : AbstractXmlParserProducer
{
	internal XPathXmlParserProducer(IEvaluationContext context)
		: base(context)
	{
	}

	protected override void MapElements(IRecord inputRecord, IUpdateableRecord record, XElement recordRoot)
	{
		foreach (XmlToFieldMappingDescriptor value in base.Mappings.Values)
		{
			UpdateMappedField(record, value, recordRoot.XPathEvaluate(value.XmlToFieldMapping.XmlEntityExpression));
		}
	}
}
