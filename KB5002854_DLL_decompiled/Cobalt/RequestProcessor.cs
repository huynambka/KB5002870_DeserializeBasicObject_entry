using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Cobalt.AllMetrics;
using Cobalt.PerformanceTracing;
using Cobalt.ProgressReporting;

namespace Cobalt;

public abstract class RequestProcessor : CobaltEndpoint
{
	public enum HowToHandleRequestException
	{
		ThrowOutOfExecuteRequestBatch,
		UnexpectedException,
		ExpectedException
	}

	private readonly bool _internalImplementation;

	private bool _inExecuteRequestBatch;

	private HowToHandleRequestExceptionHandler _howToHandleRequestExceptionHandler;

	public bool NoLogIntercept { get; set; }

	protected RequestProcessor()
	{
		_internalImplementation = GetType().Assembly == typeof(RequestProcessor).Assembly;
	}

	public sealed override void ExecuteRequestBatch(RequestBatch requestBatch)
	{
		bool isComplete = HighLevelRequestLoggingComplete.IsComplete;
		using ResourceMonitor resourceMonitor = ResourceMonitor.Create();
		using (ComponentTracer.Create(ComponentId.RequestProcessing, isComplete ? Log.Level.Verbose : Log.Level.VerboseEx, "ExecuteRequestBatch", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\RequestProcessor.cs", 48))
		{
			using RequestBatchLogInterceptor requestBatchLogInterceptor = new RequestBatchLogInterceptor();
			BeginExecuteRequestBatch(requestBatch, requestBatchLogInterceptor);
			try
			{
				_inExecuteRequestBatch = true;
				OnBeforeExecuteRequestBatch(requestBatch);
				IEnumerable<Request> requestsInDependencySortedOrder = requestBatch.GetRequestsInDependencySortedOrder();
				foreach (Request item in requestsInDependencySortedOrder)
				{
					ExecuteRequest(item);
				}
				OnAfterExecuteRequestBatch(requestBatch);
			}
			catch (ErrorException ex)
			{
				Log.WriteTag(17909402u, ComponentId.RequestBatch, ex, Log.Level.Verbose, logStackTrace: false, "ExecuteRequestBatch", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\RequestProcessor.cs", 74);
				requestBatch.FailAllRequests(ex.Error);
			}
			catch (Exception exception)
			{
				HandleExecuteRequestBatchException(requestBatch, exception);
			}
			finally
			{
				_inExecuteRequestBatch = false;
			}
			EndExecuteRequestBatch(requestBatch, resourceMonitor);
		}
	}

	public sealed override async Task ExecuteRequestBatchAsync(RequestBatch requestBatch, AsyncArgs asyncArgs = null)
	{
		asyncArgs = asyncArgs ?? AsyncArgs.Empty;
		using (CallContext.Set(asyncArgs))
		{
			bool alreadyLogged = HighLevelRequestLoggingComplete.IsComplete;
			using ResourceMonitor monitor = ResourceMonitor.Create();
			using (ComponentTracer.Create(ComponentId.RequestProcessing, alreadyLogged ? Log.Level.Verbose : Log.Level.VerboseEx, "ExecuteRequestBatchAsync", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\RequestProcessor.cs", 106))
			{
				using RequestBatchLogInterceptor requestBatchLogInterceptor = new RequestBatchLogInterceptor();
				BeginExecuteRequestBatch(requestBatch, requestBatchLogInterceptor);
				try
				{
					int num = default(int);
					_ = num;
					_ = 0;
					try
					{
						_inExecuteRequestBatch = true;
						OnBeforeExecuteRequestBatch(requestBatch);
						IEnumerable<Request> topologicalSort = requestBatch.GetRequestsInDependencySortedOrder();
						foreach (Request requestToExecute in topologicalSort)
						{
							using (CallContext.PauseForThreadSwitch())
							{
								await ExecuteRequestAsync(requestToExecute, asyncArgs.Get(default(NoWorkValue)));
							}
						}
						OnAfterExecuteRequestBatch(requestBatch);
					}
					catch (ErrorException ex)
					{
						Log.WriteTag(18952596u, ComponentId.RequestBatch, Log.Level.Verbose, "Exception {0} during Execute", ex);
						requestBatch.FailAllRequests(ex.Error);
					}
					catch (Exception exception)
					{
						HandleExecuteRequestBatchException(requestBatch, exception);
					}
				}
				finally
				{
					_inExecuteRequestBatch = false;
				}
				EndExecuteRequestBatch(requestBatch, monitor);
			}
		}
	}

	private void BeginExecuteRequestBatch(RequestBatch requestBatch, RequestBatchLogInterceptor requestBatchLogInterceptor)
	{
		if (_inExecuteRequestBatch)
		{
			throw new InvalidOperationException("Already within ExecuteRequestBatch");
		}
		if (!NoLogIntercept)
		{
			requestBatchLogInterceptor.Set(requestBatch);
		}
		if (Log.IsEnabled(ComponentId.RequestBatch, Log.Level.Verbose))
		{
			Log.WriteTag(17909400u, ComponentId.RequestBatch, Log.Level.Verbose, "UserAgent={0}", requestBatch.CoreRequestBatchOption.Input.UserAgent);
			if (!string.IsNullOrEmpty(requestBatch.GenericRequestBatchOption.Input.DocUrl))
			{
				Log.WriteTag(17909401u, ComponentId.RequestBatch, Log.Level.Verbose, "Url={0}", requestBatch.GenericRequestBatchOption.Input.DocUrl);
			}
			Log.WriteCollection(ComponentId.RequestBatch, Log.Level.Verbose, "Requests", requestBatch.Requests, (Request r) => r.GetType().Name);
		}
		DiagnosticRequestBatchOption diagnosticRequestBatchOption = requestBatch.RequestBatchOptions.OptionOrNull<DiagnosticRequestBatchOption>();
		if (diagnosticRequestBatchOption != null && diagnosticRequestBatchOption.Input.GetBuildNumber)
		{
			diagnosticRequestBatchOption.Output.BuildNumber = BuildNumber.GetAssemblyBuildNumber(Assembly.GetExecutingAssembly());
		}
		foreach (Request request in requestBatch.Requests)
		{
			request.EnsureInputObject();
		}
	}

	private void EndExecuteRequestBatch(RequestBatch requestBatch, ResourceMonitor resourceMonitor)
	{
		requestBatch.FailAllIncompleteRequests(new Error(ErrorValue.RequestNotSupported));
		requestBatch.HasExecuted = true;
		requestBatch.GetMetrics<ResourceConsumptionMetrics>(ensureExist: true).SetFromMonitor(resourceMonitor);
		ReferenceGuidHashTableMetrics metrics = PushContext.Current.GuidInternTable.ByteArrayInternTable.Metrics;
		if (metrics != null)
		{
			requestBatch.AddMetrics(metrics);
		}
		DiagnosticRequestBatchOption diagnosticRequestBatchOption = requestBatch.RequestBatchOptions.OptionOrNull<DiagnosticRequestBatchOption>();
		if (diagnosticRequestBatchOption != null && diagnosticRequestBatchOption.Input != null && diagnosticRequestBatchOption.Input.GetTelemetryInfo)
		{
			diagnosticRequestBatchOption.Output.TelemetryInfo = new RequestBatchTelemetry(requestBatch);
		}
	}

	private void HandleExecuteRequestBatchException(RequestBatch requestBatch, Exception exception)
	{
		if (HostServices.Current.IsInternalHostException(exception))
		{
			throw exception;
		}
		Log.WriteTag(17909403u, ComponentId.RequestBatch, exception, Log.Level.Error, logStackTrace: false, "HandleExecuteRequestBatchException", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\RequestProcessor.cs", 235);
		requestBatch.FailAllRequests(Error.FromException(exception));
	}

	public void ExecuteRequest(Request request)
	{
		using ResourceMonitor resourceMonitor = ResourceMonitor.Create();
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.RequestProcessing, Log.Level.Info, "Executing {0}", request.GetType().Name))
		{
			Log.WriteObject(ComponentId.RequestBatch, Log.Level.VerboseEx, "Input", request.InputObject);
			request.FailRequestIfDependenciesNotSatisfied();
			if (!request.Completed)
			{
				List<RequestManipulator> list = new List<RequestManipulator>();
				try
				{
					RouteRequest(request, out var requestExecutor, out var routers);
					foreach (RequestManipulator item in routers.OfType<RequestManipulator>())
					{
						item.OnBeforeExecuteRequest(request);
						list.Add(item);
					}
					Type[] array = (from x in routers.OfType<RequestManipulator>()
						where x.Unique
						select x.GetType()).ToArray();
					if (array.Distinct().Count() != array.Length)
					{
						throw new ShipAssertFailedException("Non unique RequestManipulator detected");
					}
					if (!request.Completed)
					{
						using (_internalImplementation ? null : ComponentTracer.Create(ComponentId.Untracked, Log.Level.VerboseEx, "ExecuteRequest", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\RequestProcessor.cs", 291))
						{
							if (requestExecutor != null)
							{
								requestExecutor.OnExecuteRequestInternal(request);
							}
							else
							{
								request.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported));
							}
						}
					}
				}
				catch (ErrorException errorException)
				{
					request.ForceSetCompletedWithError(ClientCompatabilityShim.ShimResponseErrorException(request, errorException).Error);
				}
				catch (Exception e)
				{
					HandleExecuteRequestException(request, e);
				}
				finally
				{
					list.Reverse();
					foreach (RequestManipulator item2 in list)
					{
						try
						{
							item2.OnAfterExecuteRequest(request);
						}
						catch (ErrorException errorException2)
						{
							request.ForceSetCompletedWithError(ClientCompatabilityShim.ShimResponseErrorException(request, errorException2).Error);
						}
						catch (Exception e2)
						{
							HandleExecuteRequestException(request, e2);
						}
					}
				}
			}
			EndExecuteRequest(request, resourceMonitor);
		}
	}

	public virtual async Task ExecuteRequestAsync(Request request, AsyncArgs asyncArgs = null)
	{
		asyncArgs = asyncArgs ?? AsyncArgs.Empty;
		using (CallContext.Set(asyncArgs))
		{
			bool alreadyLogged = HighLevelRequestLoggingComplete.IsComplete;
			using ResourceMonitor monitor = (alreadyLogged ? null : ResourceMonitor.Create());
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.RequestProcessing, Log.Level.Info, "Executing {0}", request.GetType().Name))
			{
				using (new HighLevelRequestLoggingComplete())
				{
					if (!alreadyLogged)
					{
						Log.WriteObject(ComponentId.RequestBatch, Log.Level.VerboseEx, "Input", request.InputObject);
					}
					request.FailRequestIfDependenciesNotSatisfied();
					if (!request.Completed)
					{
						try
						{
							using (_internalImplementation ? null : ComponentTracer.Create(ComponentId.Untracked, Log.Level.VerboseEx, "ExecuteRequestAsync", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\RequestProcessor.cs", 367))
							{
								using (CallContext.PauseForThreadSwitch())
								{
									RouteRequest(request, out var requestProcessor, out var routers);
									Type[] uniqueManipulatorTypes = (from x in routers.OfType<RequestManipulator>()
										where x.Unique
										select x.GetType()).ToArray();
									if (uniqueManipulatorTypes.Distinct().Count() != uniqueManipulatorTypes.Length)
									{
										throw new ShipAssertFailedException("Non unique RequestManipulator detected");
									}
									foreach (RequestManipulator item in routers.OfType<RequestManipulator>())
									{
										item.OnBeforeExecuteRequest(request);
									}
									if (!request.Completed)
									{
										if (requestProcessor != null)
										{
											await requestProcessor.OnExecuteRequestInternalAsync(request, asyncArgs.Get(default(NoWorkValue)));
										}
										else
										{
											request.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported));
										}
									}
									foreach (RequestManipulator item2 in routers.OfType<RequestManipulator>().Reverse())
									{
										item2.OnAfterExecuteRequest(request);
									}
								}
							}
						}
						catch (ErrorException errorException)
						{
							request.ForceSetCompletedWithError(ClientCompatabilityShim.ShimResponseErrorException(request, errorException).Error);
						}
						catch (Exception e)
						{
							HandleExecuteRequestException(request, e);
						}
					}
					EndExecuteRequest(request, monitor);
				}
			}
		}
	}

	private static void EndExecuteRequest(Request request, ResourceMonitor resourceMonitor)
	{
		if (!request.Completed)
		{
			request.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported));
		}
		request.EnsureOutputObject();
		if (request.CompletedSuccessfully)
		{
			if (Log.IsEnabled(ComponentId.RequestBatch, Log.Level.VerboseEx))
			{
				Log.WriteObject(ComponentId.RequestBatch, Log.Level.VerboseEx, "Request successful. Output:", request.OutputObject);
			}
			else
			{
				Log.WriteTag(17909407u, ComponentId.RequestBatch, Log.Level.Verbose, "Request successful.");
			}
		}
		else
		{
			Log.WriteTag(17909408u, ComponentId.RequestBatch, Log.Level.Info, "Request failed. Error: {0}", request.Error);
		}
		if (resourceMonitor != null)
		{
			request.GetMetrics<ResourceConsumptionMetrics>(ensureExist: true).SetFromMonitor(resourceMonitor);
		}
	}

	private void HandleExecuteRequestException(Request request, Exception e)
	{
		GetHowToHandleRequestException(request, e, out var howToHandle, out var requestFailureError);
		if (requestFailureError == null)
		{
			requestFailureError = Error.FromException(e);
		}
		switch (howToHandle)
		{
		case HowToHandleRequestException.ThrowOutOfExecuteRequestBatch:
			throw e;
		default:
			Log.WriteTag(17909405u, ComponentId.CellStorage, Log.Level.Error, "HostServices callback found unhandled exception:" + requestFailureError.Message + " callstack:" + e.StackTrace);
			request.ForceSetCompletedWithError(requestFailureError);
			break;
		case HowToHandleRequestException.ExpectedException:
			Log.WriteTag(17909406u, ComponentId.CellStorage, Log.Level.Info, "Host failed request with error :" + requestFailureError.Message);
			request.ForceSetCompletedWithError(requestFailureError);
			break;
		}
	}

	public abstract bool HandlesRequest(Request request);

	protected virtual void OnBeforeExecuteRequestBatch(RequestBatch requestBatch)
	{
	}

	protected virtual void OnAfterExecuteRequestBatch(RequestBatch requestBatch)
	{
	}

	protected virtual void GetHowToHandleRequestException(Request request, Exception exception, out HowToHandleRequestException howToHandle, out Error requestFailureError)
	{
		if (_howToHandleRequestExceptionHandler != null)
		{
			_howToHandleRequestExceptionHandler(request, exception, out howToHandle, out requestFailureError);
			return;
		}
		howToHandle = HowToHandleRequestException.UnexpectedException;
		requestFailureError = null;
	}

	protected virtual void OnSetHowToHandleRequestExceptionHandler(HowToHandleRequestExceptionHandler howToHandleRequestExceptionHandler)
	{
	}

	public void SetHowToHandleRequestExceptionHandler(HowToHandleRequestExceptionHandler howToHandleRequestExceptionHandler)
	{
		if (_howToHandleRequestExceptionHandler != null)
		{
			throw new InvalidOperationException("Handler is already set");
		}
		_howToHandleRequestExceptionHandler = howToHandleRequestExceptionHandler;
		OnSetHowToHandleRequestExceptionHandler(howToHandleRequestExceptionHandler);
	}

	protected abstract void RouteRequest(Request request, out RequestExecutor requestExecutor, out IList<RequestRouter> routers);
}
