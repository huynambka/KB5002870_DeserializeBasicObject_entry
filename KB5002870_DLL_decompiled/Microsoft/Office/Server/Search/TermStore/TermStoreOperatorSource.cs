using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Office.Server.Search.TermStore.Operators;

namespace Microsoft.Office.Server.Search.TermStore;

[DynamicComponent]
public class TermStoreOperatorSource : NamedPlugInSource<OperatorBase>
{
	protected override void AddPlugIns()
	{
		Add(typeof(TermStoreLookupOperator), () => new TermStoreLookupOperator());
		Add(typeof(TaxonomyDictionarySizeDBWriterOperator), () => new TaxonomyDictionarySizeDBWriterOperator());
	}
}
