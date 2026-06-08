using System;

namespace Cobalt.ProgressReporting;

public class ProgressWriterProgress : ProgressBase
{
	private class ChildProgress : ProgressBase
	{
		private readonly ProgressWriterProgress _rootProgress;

		private readonly int _level;

		private readonly LineWriter _lineWriter;

		public ChildProgress(ProgressWriterProgress rootProgress, ProgressBase parent, IWorkValue childWork, int level)
			: base(parent, childWork)
		{
			_rootProgress = rootProgress;
			_level = level;
			_lineWriter = _rootProgress._progressWriter.GetTextWriter(checked(level + 1));
		}

		protected override void OnStart(Progress sender)
		{
			base.OnStart(sender);
			if (sender == this)
			{
				_rootProgress._progressWriter.WriteLine(Name, _level);
			}
		}

		protected override ProgressBase CreateChildInternal(ProgressBase parent, IWorkValue childWork)
		{
			return new ChildProgress(_rootProgress, parent, childWork, checked(_level + 1));
		}

		public override LineWriter GetOutputWriter(Verbosity verbosity)
		{
			return _lineWriter;
		}

		public override void Tickle()
		{
			_rootProgress._progressWriter.Tickle(checked(_level + 1));
			base.Tickle();
		}
	}

	private readonly ProgressWriter _progressWriter;

	private readonly LineWriter _lineWriter;

	public static Progress Create(string name, ProgressWriter progressWriter)
	{
		return new ProgressWriterProgress(name, progressWriter);
	}

	protected override void OnStart(Progress sender)
	{
		base.OnStart(sender);
		if (sender == this)
		{
			_progressWriter.OnNameSet(Name);
			_progressWriter.WriteLine(Name, 0);
		}
	}

	protected override void OnWorkDoneChange(Progress sender)
	{
		base.OnWorkDoneChange(sender);
		if (sender == this)
		{
			_progressWriter.OnWorkDoneChange(WorkDone);
			_progressWriter.SetStatus(WorkDone.GetPercentage(), 1);
		}
	}

	protected override void OnDescriptiveProgressChange(Progress sender)
	{
		base.OnDescriptiveProgressChange(sender);
		_progressWriter.OnActivityChange(GetActivity());
	}

	protected override void OnChildHierarchyChange(Progress sender)
	{
		base.OnChildHierarchyChange(sender);
		_progressWriter.OnActivityChange(GetActivity());
	}

	protected override void OnDone(Progress sender)
	{
		base.OnDone(sender);
		if (sender == this)
		{
			_progressWriter.OnDone();
		}
	}

	public override void Tickle()
	{
		base.Tickle();
		_progressWriter.Tickle(1);
	}

	protected override ProgressBase CreateChildInternal(ProgressBase parent, IWorkValue childWork)
	{
		return new ChildProgress(this, parent, childWork, 1);
	}

	public override LineWriter GetOutputWriter(Verbosity verbosity)
	{
		return _lineWriter;
	}

	private string GetActivity()
	{
		string activity = string.Empty;
		int depth = 0;
		GetActivity(this, 0, ref activity, ref depth);
		return activity;
	}

	private static void GetActivity(Progress progress, int currentDepth, ref string activity, ref int depth)
	{
		if (currentDepth > 0)
		{
			if (!string.IsNullOrWhiteSpace(progress.DescriptiveProgress))
			{
				if (currentDepth >= depth)
				{
					activity = progress.DescriptiveProgress;
					depth = currentDepth;
				}
			}
			else if (!string.IsNullOrWhiteSpace(progress.Name) && currentDepth >= depth)
			{
				activity = progress.Name;
				depth = currentDepth;
			}
		}
		foreach (Progress child in progress.Children)
		{
			GetActivity(child, checked(currentDepth + 1), ref activity, ref depth);
		}
	}

	protected ProgressWriterProgress(string name, ProgressWriter progressWriter)
		: base(name)
	{
		if (progressWriter == null)
		{
			throw new ArgumentNullException("progressWriter");
		}
		_progressWriter = progressWriter;
		_lineWriter = _progressWriter.GetTextWriter(1);
		if (!string.IsNullOrWhiteSpace(name))
		{
			_progressWriter.OnNameSet(name);
		}
	}
}
