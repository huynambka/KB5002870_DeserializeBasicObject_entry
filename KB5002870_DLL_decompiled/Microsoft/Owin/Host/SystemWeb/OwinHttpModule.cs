using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Owin.Host.SystemWeb.IntegratedPipeline;
using Owin;

namespace Microsoft.Owin.Host.SystemWeb;

internal sealed class OwinHttpModule : IHttpModule
{
	private static IntegratedPipelineBlueprint _blueprint;

	private static bool _blueprintInitialized;

	private static object _blueprintLock = new object();

	public void Init(HttpApplication context)
	{
		IntegratedPipelineBlueprint integratedPipelineBlueprint = LazyInitializer.EnsureInitialized(ref _blueprint, ref _blueprintInitialized, ref _blueprintLock, InitializeBlueprint);
		if (integratedPipelineBlueprint != null)
		{
			IntegratedPipelineContext integratedPipelineContext = new IntegratedPipelineContext(integratedPipelineBlueprint);
			integratedPipelineContext.Initialize(context);
		}
	}

	public void Dispose()
	{
	}

	private IntegratedPipelineBlueprint InitializeBlueprint()
	{
		IntegratedPipelineBlueprintStage firstStage = null;
		Action<IAppBuilder> startup = OwinBuilder.GetAppStartup();
		OwinAppContext appContext = OwinBuilder.Build(delegate(IAppBuilder builder)
		{
			EnableIntegratedPipeline(builder, delegate(IntegratedPipelineBlueprintStage stage)
			{
				firstStage = stage;
			});
			startup(builder);
		});
		string pathBase = Utils.NormalizePath(HttpRuntime.AppDomainAppVirtualPath);
		return new IntegratedPipelineBlueprint(appContext, firstStage, pathBase);
	}

	private static void EnableIntegratedPipeline(IAppBuilder app, Action<IntegratedPipelineBlueprintStage> onStageCreated)
	{
		IntegratedPipelineBlueprintStage stage = new IntegratedPipelineBlueprintStage
		{
			Name = "PreHandlerExecute"
		};
		onStageCreated(stage);
		Action<IAppBuilder, string> value = delegate(IAppBuilder builder, string name)
		{
			Func<Func<IDictionary<string, object>, Task>, Func<IDictionary<string, object>, Task>> func = delegate(Func<IDictionary<string, object>, Task> next)
			{
				if (string.Equals(name, stage.Name, StringComparison.OrdinalIgnoreCase))
				{
					return next;
				}
				if (!IntegratedPipelineContext.VerifyStageOrder(name, stage.Name))
				{
					return next;
				}
				stage.EntryPoint = next;
				stage = new IntegratedPipelineBlueprintStage
				{
					Name = name,
					NextStage = stage
				};
				onStageCreated(stage);
				return IntegratedPipelineContext.ExitPointInvoked;
			};
			app.Use((object)func, new object[0]);
		};
		app.Properties["integratedpipeline.StageMarker"] = value;
		app.Properties["builder.DefaultApp"] = new Func<IDictionary<string, object>, Task>(IntegratedPipelineContext.DefaultAppInvoked);
	}
}
