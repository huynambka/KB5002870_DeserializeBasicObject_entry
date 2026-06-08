namespace Microsoft.Owin.Host.SystemWeb.IntegratedPipeline;

internal class IntegratedPipelineBlueprint
{
	private readonly OwinAppContext _appContext;

	private readonly IntegratedPipelineBlueprintStage _firstStage;

	private readonly string _pathBase;

	public OwinAppContext AppContext => _appContext;

	public IntegratedPipelineBlueprintStage FirstStage => _firstStage;

	public string PathBase => _pathBase;

	public IntegratedPipelineBlueprint(OwinAppContext appContext, IntegratedPipelineBlueprintStage firstStage, string pathBase)
	{
		_appContext = appContext;
		_firstStage = firstStage;
		_pathBase = pathBase;
	}
}
