using System.Web.Http.ExceptionHandling;

namespace System.Web.Http.Owin;

public static class OwinExceptionCatchBlocks
{
	private static readonly ExceptionContextCatchBlock _httpMessageHandlerAdapterBufferContent = new ExceptionContextCatchBlock(typeof(HttpMessageHandlerAdapter).Name + ".BufferContent", true, true);

	private static readonly ExceptionContextCatchBlock _httpMessageHandlerAdapterBufferError = new ExceptionContextCatchBlock(typeof(HttpMessageHandlerAdapter).Name + ".BufferError", true, false);

	private static readonly ExceptionContextCatchBlock _httpMessageHandlerAdapterComputeContentLength = new ExceptionContextCatchBlock(typeof(HttpMessageHandlerAdapter).Name + ".ComputeContentLength", true, false);

	private static readonly ExceptionContextCatchBlock _httpMessageHandlerAdapterStreamContent = new ExceptionContextCatchBlock(typeof(HttpMessageHandlerAdapter).Name + ".StreamContent", true, false);

	public static ExceptionContextCatchBlock HttpMessageHandlerAdapterBufferContent => _httpMessageHandlerAdapterBufferContent;

	public static ExceptionContextCatchBlock HttpMessageHandlerAdapterBufferError => _httpMessageHandlerAdapterBufferError;

	public static ExceptionContextCatchBlock HttpMessageHandlerAdapterComputeContentLength => _httpMessageHandlerAdapterComputeContentLength;

	public static ExceptionContextCatchBlock HttpMessageHandlerAdapterStreamContent => _httpMessageHandlerAdapterStreamContent;
}
