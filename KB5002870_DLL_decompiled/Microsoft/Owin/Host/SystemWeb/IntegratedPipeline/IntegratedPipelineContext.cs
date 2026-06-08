using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Owin.Host.SystemWeb.CallEnvironment;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb.IntegratedPipeline;

internal class IntegratedPipelineContext
{
	private struct State
	{
		public IDictionary<string, object> LastEnvironment;

		public TaskCompletionSource<object> LastCompletionSource;

		public Task OriginalTask;

		public OwinCallContext CallContext;

		public bool PreventNextStage;

		public IntegratedPipelineContextStage ExecutingStage;
	}

	private static readonly IList<string> StageNames = new string[11]
	{
		"Authenticate", "PostAuthenticate", "Authorize", "PostAuthorize", "ResolveCache", "PostResolveCache", "MapHandler", "PostMapHandler", "AcquireState", "PostAcquireState",
		"PreHandlerExecute"
	};

	private readonly IntegratedPipelineBlueprint _blueprint;

	private State _state;

	public bool PreventNextStage
	{
		get
		{
			return _state.PreventNextStage;
		}
		set
		{
			_state.PreventNextStage = value;
		}
	}

	public IntegratedPipelineContext(IntegratedPipelineBlueprint blueprint)
	{
		_blueprint = blueprint;
	}

	public void Initialize(HttpApplication application)
	{
		for (IntegratedPipelineBlueprintStage integratedPipelineBlueprintStage = _blueprint.FirstStage; integratedPipelineBlueprintStage != null; integratedPipelineBlueprintStage = integratedPipelineBlueprintStage.NextStage)
		{
			IntegratedPipelineContextStage integratedPipelineContextStage = new IntegratedPipelineContextStage(this, integratedPipelineBlueprintStage);
			switch (integratedPipelineBlueprintStage.Name)
			{
			case "Authenticate":
				application.AddOnAuthenticateRequestAsync(integratedPipelineContextStage.BeginEvent, integratedPipelineContextStage.EndEvent);
				break;
			case "PostAuthenticate":
				application.AddOnPostAuthenticateRequestAsync(integratedPipelineContextStage.BeginEvent, integratedPipelineContextStage.EndEvent);
				break;
			case "Authorize":
				application.AddOnAuthorizeRequestAsync(integratedPipelineContextStage.BeginEvent, integratedPipelineContextStage.EndEvent);
				break;
			case "PostAuthorize":
				application.AddOnPostAuthorizeRequestAsync(integratedPipelineContextStage.BeginEvent, integratedPipelineContextStage.EndEvent);
				break;
			case "ResolveCache":
				application.AddOnResolveRequestCacheAsync(integratedPipelineContextStage.BeginEvent, integratedPipelineContextStage.EndEvent);
				break;
			case "PostResolveCache":
				application.AddOnPostResolveRequestCacheAsync(integratedPipelineContextStage.BeginEvent, integratedPipelineContextStage.EndEvent);
				break;
			case "MapHandler":
				application.AddOnMapRequestHandlerAsync(integratedPipelineContextStage.BeginEvent, integratedPipelineContextStage.EndEvent);
				break;
			case "PostMapHandler":
				application.AddOnPostMapRequestHandlerAsync(integratedPipelineContextStage.BeginEvent, integratedPipelineContextStage.EndEvent);
				break;
			case "AcquireState":
				application.AddOnAcquireRequestStateAsync(integratedPipelineContextStage.BeginEvent, integratedPipelineContextStage.EndEvent);
				break;
			case "PostAcquireState":
				application.AddOnPostAcquireRequestStateAsync(integratedPipelineContextStage.BeginEvent, integratedPipelineContextStage.EndEvent);
				break;
			case "PreHandlerExecute":
				application.AddOnPreRequestHandlerExecuteAsync(integratedPipelineContextStage.BeginEvent, integratedPipelineContextStage.EndEvent);
				break;
			default:
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, Resources.Exception_UnsupportedPipelineStage, new object[1] { integratedPipelineBlueprintStage.Name }));
			}
		}
		application.AddOnEndRequestAsync(BeginFinalWork, EndFinalWork);
	}

	private void Reset()
	{
		PushExecutingStage(null);
		_state = default(State);
	}

	public static Task DefaultAppInvoked(IDictionary<string, object> env)
	{
		if (env.TryGetValue("integratedpipeline.Context", out var value))
		{
			IntegratedPipelineContext integratedPipelineContext = (IntegratedPipelineContext)value;
			return integratedPipelineContext._state.ExecutingStage.DefaultAppInvoked(env);
		}
		throw new InvalidOperationException();
	}

	public static Task ExitPointInvoked(IDictionary<string, object> env)
	{
		if (env.TryGetValue("integratedpipeline.Context", out var value))
		{
			IntegratedPipelineContext integratedPipelineContext = (IntegratedPipelineContext)value;
			return integratedPipelineContext._state.ExecutingStage.ExitPointInvoked(env);
		}
		throw new InvalidOperationException();
	}

	private IAsyncResult BeginFinalWork(object sender, EventArgs e, AsyncCallback cb, object extradata)
	{
		StageAsyncResult stageAsyncResult = new StageAsyncResult(cb, extradata, delegate
		{
		});
		TakeLastCompletionSource()?.TrySetResult(null);
		if (_state.OriginalTask != null)
		{
			DoFinalWork(stageAsyncResult);
		}
		else
		{
			stageAsyncResult.TryComplete();
		}
		stageAsyncResult.InitialThreadReturning();
		return stageAsyncResult;
	}

	private async Task DoFinalWork(StageAsyncResult result)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			await _state.OriginalTask;
			_state.CallContext.OnEnd();
			CallContextAsyncResult.End(_state.CallContext.AsyncResult);
			result.TryComplete();
		}
		catch (Exception exception)
		{
			_state.CallContext.AbortIfHeaderSent();
			result.Fail(ErrorState.Capture(exception));
		}
	}

	private void EndFinalWork(IAsyncResult ar)
	{
		Reset();
		StageAsyncResult.End(ar);
	}

	public Func<IDictionary<string, object>, Task> PrepareInitialContext(HttpApplication application)
	{
		IDictionary<string, object> initialEnvironment = GetInitialEnvironment(application);
		TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
		_state.OriginalTask = taskCompletionSource.Task;
		PushLastObjects(initialEnvironment, taskCompletionSource);
		return _blueprint.AppContext.AppFunc;
	}

	public IDictionary<string, object> GetInitialEnvironment(HttpApplication application)
	{
		if (_state.CallContext != null)
		{
			return _state.CallContext.Environment;
		}
		string requestPathBase = application.Request.Path.Substring(0, _blueprint.PathBase.Length);
		string requestPath = application.Request.AppRelativeCurrentExecutionFilePath.Substring(1) + application.Request.PathInfo;
		_state.CallContext = _blueprint.AppContext.CreateCallContext(application.Request.RequestContext, requestPathBase, requestPath, null, null);
		_state.CallContext.CreateEnvironment();
		AspNetDictionary environment = _state.CallContext.Environment;
		environment.IntegratedPipelineContext = this;
		return environment;
	}

	public void PushExecutingStage(IntegratedPipelineContextStage stage)
	{
		Interlocked.Exchange(ref _state.ExecutingStage, stage)?.Reset();
	}

	public void PushLastObjects(IDictionary<string, object> environment, TaskCompletionSource<object> completionSource)
	{
		IDictionary<string, object> dictionary = Interlocked.CompareExchange(ref _state.LastEnvironment, environment, null);
		TaskCompletionSource<object> taskCompletionSource = Interlocked.CompareExchange(ref _state.LastCompletionSource, completionSource, null);
		if (dictionary != null || taskCompletionSource != null)
		{
			throw new InvalidOperationException();
		}
	}

	public IDictionary<string, object> TakeLastEnvironment()
	{
		return Interlocked.Exchange(ref _state.LastEnvironment, null);
	}

	public TaskCompletionSource<object> TakeLastCompletionSource()
	{
		return Interlocked.Exchange(ref _state.LastCompletionSource, null);
	}

	internal static bool VerifyStageOrder(string stage1, string stage2)
	{
		int num = StageNames.IndexOf(stage1);
		int num2 = StageNames.IndexOf(stage2);
		if (num == -1 || num2 == -1)
		{
			return false;
		}
		return num < num2;
	}
}
