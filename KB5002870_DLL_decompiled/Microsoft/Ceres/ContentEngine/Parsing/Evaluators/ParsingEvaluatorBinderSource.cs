using Microsoft.Ceres.ContentEngine.Parsing.Evaluators.Json;
using Microsoft.Ceres.ContentEngine.Services.AliasLookupTable;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Flighting;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

[DynamicComponent]
public class ParsingEvaluatorBinderSource : AbstractContainerManaged
{
	private sealed class JsonParserConfiguration : IJsonParserConfiguration
	{
		public bool ValidateTenantId => VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-1419214945));
	}

	private readonly IJsonParserConfiguration jsonParserConfiguration = new JsonParserConfiguration();

	private IAliasLookupService aliasLookupService;

	private ParsingEvaluatorBinder parsingBinder;

	[Exposed]
	public IEvaluatorBinder ParsingEvaluatorBinder
	{
		get
		{
			parsingBinder = new ParsingEvaluatorBinder
			{
				AliasLookupService = aliasLookupService,
				JsonParserConfiguration = jsonParserConfiguration
			};
			return (IEvaluatorBinder)(object)parsingBinder;
		}
	}

	[Injected]
	public IAliasLookupService AliasLookupService
	{
		set
		{
			aliasLookupService = value;
			if (parsingBinder != null)
			{
				parsingBinder.AliasLookupService = aliasLookupService;
			}
		}
	}
}
