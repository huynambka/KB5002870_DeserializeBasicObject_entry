using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class SqlReadonlyOrConnectionErrorAction
{
	public Action Action { get; private set; }

	public bool Completed { get; private set; }

	public Predicate<Exception> IgnoreSqlReadonlyOrConnectionErrorPredicate { get; private set; }

	public SqlReadonlyOrConnectionErrorAction(Action action, Predicate<Exception> ignoreSqlReadonlyOrConnectionErrorPredicate)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		Action = action;
		IgnoreSqlReadonlyOrConnectionErrorPredicate = ignoreSqlReadonlyOrConnectionErrorPredicate;
	}

	public void Run()
	{
		QueueUtils.RunActionWithIgnoreExceptionPredicate(Action, IgnoreSqlReadonlyOrConnectionErrorPredicate, out var isIgnorableException);
		if (!isIgnorableException)
		{
			Completed = true;
		}
	}
}
