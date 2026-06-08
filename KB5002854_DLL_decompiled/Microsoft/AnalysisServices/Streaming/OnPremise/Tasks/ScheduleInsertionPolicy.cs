using System;

namespace Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

internal class ScheduleInsertionPolicy
{
	private class KeepAllScope : ScheduleInsertionScope
	{
		public override BaseTask TaskToInsert => base.OriginalTaskToInsert;

		public KeepAllScope(BaseTask taskToInsert)
			: base(taskToInsert)
		{
		}

		public override BaseTask Process(BaseTask task)
		{
			return task;
		}
	}

	private class KeepAllExcludeMemoryTaskScope : KeepAllScope
	{
		public KeepAllExcludeMemoryTaskScope(BaseTask taskToInsert)
			: base(taskToInsert)
		{
		}

		public override BaseTask Process(BaseTask task)
		{
			BaseTask baseTask = base.Process(task);
			if (baseTask.GetType() == typeof(MemoryTask) && baseTask.Server == base.OriginalTaskToInsert.Server)
			{
				baseTask = null;
			}
			return baseTask;
		}
	}

	private class KeepFirstScope : ScheduleInsertionScope
	{
		private bool insertTask;

		public override BaseTask TaskToInsert
		{
			get
			{
				if (!insertTask)
				{
					return null;
				}
				return base.OriginalTaskToInsert;
			}
		}

		public KeepFirstScope(BaseTask taskToInsert)
			: base(taskToInsert)
		{
			insertTask = true;
		}

		public override BaseTask Process(BaseTask task)
		{
			if (task.GetType() == base.OriginalTaskToInsert.GetType() && task.Server == base.OriginalTaskToInsert.Server)
			{
				if (task.ScheduledExecutionTime > base.OriginalTaskToInsert.ScheduledExecutionTime)
				{
					return null;
				}
				insertTask = false;
			}
			return task;
		}
	}

	private class KeepFirstExcludeMemoryTaskScope : KeepFirstScope
	{
		public KeepFirstExcludeMemoryTaskScope(BaseTask taskToInsert)
			: base(taskToInsert)
		{
		}

		public override BaseTask Process(BaseTask task)
		{
			BaseTask baseTask = base.Process(task);
			if (baseTask != null && baseTask.GetType() == typeof(MemoryTask) && baseTask.Server == base.OriginalTaskToInsert.Server)
			{
				baseTask = null;
			}
			return baseTask;
		}
	}

	private class KeepLastScope : ScheduleInsertionScope
	{
		private bool insertTask;

		public override BaseTask TaskToInsert
		{
			get
			{
				if (!insertTask)
				{
					return null;
				}
				return base.OriginalTaskToInsert;
			}
		}

		public KeepLastScope(BaseTask taskToInsert)
			: base(taskToInsert)
		{
			insertTask = true;
		}

		public override BaseTask Process(BaseTask task)
		{
			if (task.GetType() == base.OriginalTaskToInsert.GetType())
			{
				if (task.ScheduledExecutionTime < base.OriginalTaskToInsert.ScheduledExecutionTime && task.Server == base.OriginalTaskToInsert.Server)
				{
					return null;
				}
				insertTask = false;
				return task;
			}
			return task;
		}
	}

	public static readonly ScheduleInsertionPolicy KeepAll = new ScheduleInsertionPolicy((BaseTask task) => new KeepAllScope(task));

	public static readonly ScheduleInsertionPolicy KeepAllExcludeMemoryTasks = new ScheduleInsertionPolicy((BaseTask task) => new KeepAllExcludeMemoryTaskScope(task));

	public static readonly ScheduleInsertionPolicy KeepFirst = new ScheduleInsertionPolicy((BaseTask task) => new KeepFirstScope(task));

	public static readonly ScheduleInsertionPolicy KeepFirstExcludeMemoryTasks = new ScheduleInsertionPolicy((BaseTask task) => new KeepFirstExcludeMemoryTaskScope(task));

	public static readonly ScheduleInsertionPolicy KeepLast = new ScheduleInsertionPolicy((BaseTask task) => new KeepLastScope(task));

	private Func<BaseTask, ScheduleInsertionScope> createScopeCallback;

	private ScheduleInsertionPolicy(Func<BaseTask, ScheduleInsertionScope> createScopeCallback)
	{
		this.createScopeCallback = createScopeCallback;
	}

	public ScheduleInsertionScope CreateScope(BaseTask task)
	{
		return createScopeCallback(task);
	}
}
