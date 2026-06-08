using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Microsoft.Owin.Host.SystemWeb.IntegratedPipeline;

internal class IntegratedPipelineContextStage
{
	private readonly IntegratedPipelineContext _context;

	private readonly IntegratedPipelineBlueprintStage _stage;

	private StageAsyncResult _result;

	private bool _responseShouldEnd;

	public IntegratedPipelineContextStage(IntegratedPipelineContext context, IntegratedPipelineBlueprintStage stage)
	{
		_context = context;
		_stage = stage;
	}

	public void Reset()
	{
		_result = null;
		_responseShouldEnd = false;
	}

	public IAsyncResult BeginEvent(object sender, EventArgs e, AsyncCallback cb, object extradata)
	{
		if (_result != null)
		{
			throw new InvalidOperationException();
		}
		if (_context.PreventNextStage)
		{
			StageAsyncResult stageAsyncResult = new StageAsyncResult(cb, extradata, delegate
			{
			});
			stageAsyncResult.TryComplete();
			stageAsyncResult.InitialThreadReturning();
			return stageAsyncResult;
		}
		_context.PreventNextStage = true;
		_responseShouldEnd = true;
		_context.PushExecutingStage(this);
		Func<IDictionary<string, object>, Task> entryPoint = _stage.EntryPoint ?? _context.PrepareInitialContext((HttpApplication)sender);
		IDictionary<string, object> dictionary = _context.TakeLastEnvironment();
		TaskCompletionSource<object> tcs = _context.TakeLastCompletionSource();
		StageAsyncResult stageAsyncResult2 = (_result = new StageAsyncResult(cb, extradata, delegate
		{
			HttpApplication httpApplication = (HttpApplication)sender;
			if (_responseShouldEnd)
			{
				httpApplication.CompleteRequest();
			}
		}));
		dictionary["integratedpipeline.CurrentStage"] = _stage.Name;
		RunApp(entryPoint, dictionary, tcs, stageAsyncResult2);
		stageAsyncResult2.InitialThreadReturning();
		return stageAsyncResult2;
	}

	private async Task RunApp(Func<IDictionary<string, object>, Task> entryPoint, IDictionary<string, object> environment, TaskCompletionSource<object> tcs, StageAsyncResult result)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			await entryPoint(environment);
			tcs.TrySetResult(null);
			result.TryComplete();
		}
		catch (Exception exception)
		{
			tcs.TrySetException(exception);
			result.TryComplete();
		}
	}

	public void EndEvent(IAsyncResult ar)
	{
		StageAsyncResult.End(ar);
	}

	public Task DefaultAppInvoked(IDictionary<string, object> env)
	{
		return Epilog(env);
	}

	public Task ExitPointInvoked(IDictionary<string, object> env)
	{
		_context.PreventNextStage = false;
		return Epilog(env);
	}

	private Task Epilog(IDictionary<string, object> env)
	{
		TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
		_responseShouldEnd = false;
		_context.PushLastObjects(env, taskCompletionSource);
		Interlocked.Exchange(ref _result, null)?.TryComplete();
		return taskCompletionSource.Task;
	}
}
