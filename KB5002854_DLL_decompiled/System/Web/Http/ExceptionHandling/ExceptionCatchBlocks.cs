using System.Web.Http.Batch;
using System.Web.Http.Dispatcher;
using System.Web.Http.Filters;

namespace System.Web.Http.ExceptionHandling;

public static class ExceptionCatchBlocks
{
	private static readonly ExceptionContextCatchBlock _httpBatchHandler = new ExceptionContextCatchBlock(typeof(HttpBatchHandler).Name, isTopLevel: false, callsHandler: true);

	private static readonly ExceptionContextCatchBlock _httpControllerDispatcher = new ExceptionContextCatchBlock(typeof(HttpControllerDispatcher).Name, isTopLevel: false, callsHandler: true);

	private static readonly ExceptionContextCatchBlock _httpServer = new ExceptionContextCatchBlock(typeof(HttpServer).Name, isTopLevel: true, callsHandler: true);

	private static readonly ExceptionContextCatchBlock _exceptionFilter = new ExceptionContextCatchBlock(typeof(IExceptionFilter).Name, isTopLevel: false, callsHandler: true);

	public static ExceptionContextCatchBlock HttpBatchHandler => _httpBatchHandler;

	public static ExceptionContextCatchBlock HttpControllerDispatcher => _httpControllerDispatcher;

	public static ExceptionContextCatchBlock HttpServer => _httpServer;

	public static ExceptionContextCatchBlock IExceptionFilter => _exceptionFilter;
}
