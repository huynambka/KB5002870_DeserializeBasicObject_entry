using System.Xml.Linq;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.Processing;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class DirectMapperXmlParserProducer : AbstractImplicitXmlParserProducer
{
	internal DirectMapperXmlParserProducer(IEvaluationContext context)
		: base(context)
	{
	}

	protected override void Map(IUpdateableRecord record, XElement recordRoot)
	{
		DoAttributes(recordRoot, record);
		foreach (XElement item in recordRoot.Elements())
		{
			MapElementToField(item.Name.LocalName, item, record);
		}
	}
}
