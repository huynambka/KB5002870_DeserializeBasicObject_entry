using System;
using System.Collections.Concurrent;
using System.Globalization;
using Microsoft.Ceres.Evaluation.DataModel;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

public static class ProcessingErrors
{
	public class UnknownErrorIdException : EvaluationException
	{
		public UnknownErrorIdException(string message)
			: base(message)
		{
		}
	}

	private class ErrorDescriptor
	{
		internal string ErrorMessage { get; private set; }

		internal Func<string, Exception, Exception> CreateException { get; private set; }

		internal ErrorDescriptor(string errorMessage, Func<string, Exception, Exception> createException)
		{
			ErrorMessage = errorMessage;
			CreateException = createException;
		}
	}

	private const string ErrorId = "ErrorId";

	private static readonly ConcurrentDictionary<int, ErrorDescriptor> ErrorMappings = new ConcurrentDictionary<int, ErrorDescriptor>();

	public static Exception CreateError(int id, Exception innerException, params object[] args)
	{
		if (ErrorMappings.TryGetValue(id, out var value))
		{
			string arg;
			try
			{
				arg = string.Format(CultureInfo.CurrentCulture, value.ErrorMessage, args);
			}
			catch (FormatException)
			{
				arg = string.Format(CultureInfo.CurrentCulture, value.ErrorMessage);
			}
			Exception ex2 = value.CreateException(arg, innerException);
			AddErrorIdToException(ex2, id);
			return ex2;
		}
		return (Exception)(object)new UnknownErrorIdException("Unknown Error ID.");
	}

	public static bool RegisterError(int errorId, string errorMessage, Func<string, Exception, Exception> createExceptionDelegate)
	{
		ErrorDescriptor value = new ErrorDescriptor(errorMessage, createExceptionDelegate);
		return ErrorMappings.TryAdd(errorId, value);
	}

	private static void AddErrorIdToException(Exception e, int id)
	{
		EvaluationException ex = (EvaluationException)(object)((e is EvaluationException) ? e : null);
		if (ex != null)
		{
			ex.ErrorId = id;
		}
		else
		{
			e.Data.Add("ErrorId", id);
		}
	}
}
