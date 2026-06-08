using Microsoft.Ceres.ContentEngine.Services.FlowService;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.InteractionEngine.Services.ProcessingEngine;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

[DynamicComponent]
public class ContextTransformationEvaluatorBinderSource : AbstractContainerManaged
{
	private readonly ContextTransformationEvaluatorBinder binder = new ContextTransformationEvaluatorBinder();

	private readonly object mutex = new object();

	private static ISchemaCatalogLookup schemaLookup;

	private static INodeLocal nodeLocal;

	[Injected]
	public INodeLocal NodeLocal
	{
		get
		{
			return nodeLocal;
		}
		set
		{
			nodeLocal = value;
		}
	}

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

	internal static ISchemaCatalogLookup GetSchemaLookup => schemaLookup;

	[Injected]
	public IFlowService FlowService
	{
		get
		{
			return binder.FlowService;
		}
		set
		{
			binder.FlowService = value;
		}
	}

	[Injected]
	public IProcessingEngine ProcessingEngine
	{
		get
		{
			return binder.ProcessingEngine;
		}
		set
		{
			binder.ProcessingEngine = value;
		}
	}

	[Exposed]
	public IEvaluatorBinder ContextTransformationEvaluatorBinder => (IEvaluatorBinder)(object)binder;

	internal static INodeLocal GetNodeLocal()
	{
		return nodeLocal;
	}

	internal static void SetSchemaService(ISchemaCatalogLookup testSchemaLookup)
	{
		schemaLookup = testSchemaLookup;
	}

	public override void Readying()
	{
	}
}
