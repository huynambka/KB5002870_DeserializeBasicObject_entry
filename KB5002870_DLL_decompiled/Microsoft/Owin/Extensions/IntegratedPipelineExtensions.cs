using System;
using Owin;

namespace Microsoft.Owin.Extensions;

public static class IntegratedPipelineExtensions
{
	private const string IntegratedPipelineStageMarker = "integratedpipeline.StageMarker";

	public static IAppBuilder UseStageMarker(this IAppBuilder app, string stageName)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		if (app.Properties.TryGetValue("integratedpipeline.StageMarker", out var value))
		{
			Action<IAppBuilder, string> action = (Action<IAppBuilder, string>)value;
			action(app, stageName);
		}
		return app;
	}

	public static IAppBuilder UseStageMarker(this IAppBuilder app, PipelineStage stage)
	{
		return app.UseStageMarker(stage.ToString());
	}
}
