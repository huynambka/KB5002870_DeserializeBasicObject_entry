using System;
using Microsoft.Ceres.CoreServices.Services.Logging;

namespace Microsoft.Ceres.SearchCore.Seeding;

public interface IRetryStrategy
{
	T WhileNull<T>(Func<T> func, LogContext log, string failureMessage) where T : class;

	bool WhileFalse(Func<bool> func, LogContext log, string failureMessage);
}
