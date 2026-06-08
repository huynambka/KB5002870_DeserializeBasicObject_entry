using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.CoreServices.Services.Package;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

[DynamicComponent]
public class NlpEvaluatorBinderSource : AbstractContainerManaged, IPackageManagerHolder
{
	private static readonly string ComponentName = typeof(NlpEvaluatorBinderSource).FullName;

	private readonly Mutex mutex = new Mutex();

	private IPackageManager packageManager;

	private NlpEvaluatorBinder nlpBinder;

	private IEvaluationService nlpEvaluationService;

	private IOperatorDecorator decorator;

	private static ISchemaCatalogLookup schemaLookup;

	[Exposed]
	public IEvaluatorBinder NlpEvaluatorBinder
	{
		get
		{
			nlpBinder = new NlpEvaluatorBinder(this)
			{
				EvaluationService = nlpEvaluationService,
				Decorator = decorator
			};
			return (IEvaluatorBinder)(object)nlpBinder;
		}
	}

	[Injected(Optional = true)]
	public IPackageManager PackageManager
	{
		get
		{
			lock (mutex)
			{
				return packageManager;
			}
		}
		set
		{
			lock (mutex)
			{
				packageManager = value;
				ULS.SendTraceTag(2218144u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": The package manager has been injected");
			}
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

	[Injected]
	public void SetEvaluationService(IEvaluationService service)
	{
		nlpEvaluationService = service;
		if (nlpBinder != null)
		{
			nlpBinder.EvaluationService = nlpEvaluationService;
		}
	}

	[Injected]
	public void SetOperatorDecorator(IOperatorDecorator decorator)
	{
		this.decorator = decorator;
		if (nlpBinder != null)
		{
			nlpBinder.Decorator = this.decorator;
		}
	}

	internal static void SetSchemaService(ISchemaCatalogLookup testSchemaLookup)
	{
		schemaLookup = testSchemaLookup;
	}

	internal static ISchemaCatalogLookup GetSchemaCatalogLookup()
	{
		return schemaLookup;
	}
}
