using System;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.AnalysisServices.BackEnd;

public static class GlobalExceptionHandlerHelper
{
	[ThreadStatic]
	private static bool insideExceptionHandlerWrapper;

	public static void ExceptionHandlerCatcher<T>(Action action) where T : Exception
	{
		if (insideExceptionHandlerWrapper)
		{
			action();
			return;
		}
		try
		{
			insideExceptionHandlerWrapper = true;
			action();
		}
		catch (T)
		{
		}
		catch (AdomdConnectionException)
		{
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			insideExceptionHandlerWrapper = false;
		}
	}

	public static void TransactionFailureExceptionCatcher(Action action)
	{
		ExceptionHandlerCatcher<TransactionCreationFailureException>(action);
	}

	public static EventHandler CreateEventHandlerWrapper(EventHandler callback)
	{
		return new EventHandlerWrapper(callback).Handler;
	}
}
