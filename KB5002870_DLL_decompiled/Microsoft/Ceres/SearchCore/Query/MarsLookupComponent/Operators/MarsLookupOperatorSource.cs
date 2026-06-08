using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

[DynamicComponent]
public class MarsLookupOperatorSource : NamedPlugInSource<OperatorBase>, IInjectionResolved
{
	private static readonly object mutex = new object();

	private static ISchemaCatalogLookup schemaLookup;

	private static INodeLocal nodeLocal;

	[Injected(Optional = true)]
	public ISchemaCatalogLookup SchemaLookup
	{
		get
		{
			return schemaLookup;
		}
		set
		{
			if (value != null)
			{
				lock (mutex)
				{
					schemaLookup = value;
				}
			}
		}
	}

	[Injected]
	public INodeLocal NodeLocal
	{
		get
		{
			lock (mutex)
			{
				return nodeLocal;
			}
		}
		set
		{
			lock (mutex)
			{
				nodeLocal = value;
			}
		}
	}

	public bool IsResolved()
	{
		lock (mutex)
		{
			return nodeLocal != null && schemaLookup != null;
		}
	}

	internal static ISchemaCatalogLookup GetSchemaLookup()
	{
		return schemaLookup;
	}

	internal static void SetSchemaService(ISchemaCatalogLookup testSchemaLookup)
	{
		schemaLookup = testSchemaLookup;
	}

	internal static string GetNodeName()
	{
		if (nodeLocal != null)
		{
			return nodeLocal.NodeProperties["Node.Name"].ToString();
		}
		return "UnknownComponent";
	}

	protected override void AddPlugIns()
	{
		Add(typeof(MarsLookupOperator), () => new MarsLookupOperator());
		Add(typeof(TermFrequencyOperator), () => new TermFrequencyOperator());
		Add(typeof(TermFrequencyReaderOperator), () => new TermFrequencyReaderOperator());
		Add(typeof(DescribeResultsOperator), () => new DescribeResultsOperator());
		Add(typeof(QueryTermStatisticsOperator), () => new QueryTermStatisticsOperator());
		Add(typeof(UserIdExtractorOperator), () => new UserIdExtractorOperator());
		Add(typeof(GraphLookupOperator), () => new GraphLookupOperator());
		Add(typeof(ActorSecurityTrimmerOperator), () => new ActorSecurityTrimmerOperator());
		Add(typeof(DocumentIdLookupOperator), () => new DocumentIdLookupOperator());
		Add(typeof(RefinementRetrievalOperator), () => new RefinementRetrievalOperator());
		Add(typeof(SingleUserActorOperator), () => new SingleUserActorOperator());
		Add(typeof(ActorIdsListExtractorOperator), () => new ActorIdsListExtractorOperator());
		Add(typeof(ActorGuidExtractorOperator), () => new ActorGuidExtractorOperator());
		Add(typeof(PeopleUpnDocIdMappingOperator), () => new PeopleUpnDocIdMappingOperator());
		Add(typeof(IndexLookupTemplateExpansionOperator), () => new IndexLookupTemplateExpansionOperator());
	}
}
