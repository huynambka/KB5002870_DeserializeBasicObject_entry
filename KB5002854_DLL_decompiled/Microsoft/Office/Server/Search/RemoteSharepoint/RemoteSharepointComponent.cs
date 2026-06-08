using System;
using Microsoft.Ceres.CoreServices.Services.Configuration;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.InteractionEngine.Component;
using Microsoft.Office.Server.Search.Query.Pipeline;

namespace Microsoft.Office.Server.Search.RemoteSharepoint;

public class RemoteSharepointComponent : AbstractContainerConfigurable, IRemoteSharepointService
{
	private IEvaluatorBinder _RemoteSharepointEvaluatorBinder;

	private IEvaluationService _EvaluationService;

	public override Type ConfigurationType => typeof(IRemoteSharepointComponentConfig);

	[Exposed]
	public IRemoteSharepointService RemoteSharepointService => this;

	[Injected]
	public IFlowHandleRegistry FlowHandleRegistry { get; set; }

	[Injected]
	public IQueryPipelineService QueryPipelineService { get; set; }

	[Exposed]
	public IEvaluatorBinder RemoteSharepointEvaluatorBinder => _RemoteSharepointEvaluatorBinder ?? (_RemoteSharepointEvaluatorBinder = (IEvaluatorBinder)(object)new RemoteSharepointEvaluatorBinder(this)
	{
		EvaluationService = _EvaluationService
	});

	protected override void Configured(object previousConfiguration, object newConfiguration)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (newConfiguration != null)
		{
			IRemoteSharepointComponentConfig remoteSharepointComponentConfig = newConfiguration as IRemoteSharepointComponentConfig;
			if (remoteSharepointComponentConfig == null)
			{
				throw new ConfigException(string.Concat("Wrong configuration type recieved. Expected: ", typeof(IRemoteSharepointComponentConfig), " but was: ", newConfiguration.GetType()));
			}
		}
	}

	[Injected]
	public void SetEvaluationService(IEvaluationService service)
	{
		_EvaluationService = service;
		if (_RemoteSharepointEvaluatorBinder != null)
		{
			((RemoteSharepointEvaluatorBinder)(object)_RemoteSharepointEvaluatorBinder).EvaluationService = _EvaluationService;
		}
	}
}
