using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.ContentEngine.Operators.Mars;

[DynamicComponent]
public sealed class MarsOperatorSource : NamedPlugInSource<OperatorBase>
{
	protected override void AddPlugIns()
	{
		Add(typeof(CrawledPropertiesExtractionOperator), () => new CrawledPropertiesExtractionOperator());
		Add(typeof(IndexWriterOperator), () => (OperatorBase)(object)new IndexWriterOperator());
		Add(typeof(MarsDocumentConverterOperator), () => new MarsDocumentConverterOperator());
		Add(typeof(GraphConverterOperator), () => new GraphConverterOperator());
		Add(typeof(DeleteSelectionConverterOperator), () => new DeleteSelectionConverterOperator());
		Add(typeof(MarsDocumentMergerOperator), () => new MarsDocumentMergerOperator());
	}
}
