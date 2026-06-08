using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Cobalt.ProgressReporting;

public abstract class Progress : IDisposable
{
	public static readonly Progress Nil = new NilProgress();

	public abstract ProgressState State { get; }

	public abstract string Name { get; }

	public abstract string DescriptiveProgress { get; set; }

	public abstract IWorkValue WorkDone { get; set; }

	public CancellationToken CancellationToken { get; set; }

	public abstract Progress Parent { get; }

	public abstract IEnumerable<Progress> Children { get; }

	public abstract int CountOfChildren { get; }

	public LineWriter NormalOutput => GetOutputWriter(Verbosity.Info);

	public LineWriter VerboseOutput => GetOutputWriter(Verbosity.Verbose);

	public virtual LineWriter ErrorOutput => GetOutputWriter(Verbosity.Error);

	public event EventHandler StartEvent;

	public event EventHandler WorkDoneChange;

	public event EventHandler DescriptiveProgressChange;

	public event EventHandler ChildHierarchyChange;

	public event EventHandler DoneEvent;

	public abstract void SetName(string name);

	public abstract void AddWorkDone(IWorkValue work);

	public static Progress operator +(Progress progress, IWorkValue value)
	{
		progress.AddWorkDone(value);
		return progress;
	}

	public virtual void Tickle()
	{
	}

	public abstract void Done();

	public abstract Progress CreateChildProgress(IWorkValue childWork, string childName = null);

	public Progress CreateChildProgress(string childName = null)
	{
		return CreateChildProgress(new AbsoluteWorkValue(0u), childName);
	}

	public virtual bool IsVerbosityEnabled(Verbosity verbosity)
	{
		return true;
	}

	public virtual LineWriter GetOutputWriter(Verbosity verbosity)
	{
		return LineWriter.Null;
	}

	protected virtual void OnStart(Progress sender)
	{
		if (this.StartEvent != null)
		{
			this.StartEvent(sender, EventArgs.Empty);
		}
		Parent?.OnStart(sender);
	}

	protected virtual void OnWorkDoneChange(Progress sender)
	{
		if (this.WorkDoneChange != null)
		{
			this.WorkDoneChange(sender, EventArgs.Empty);
		}
		Parent?.OnWorkDoneChange(sender);
	}

	protected virtual void OnDescriptiveProgressChange(Progress sender)
	{
		if (this.DescriptiveProgressChange != null)
		{
			this.DescriptiveProgressChange(sender, EventArgs.Empty);
		}
		Parent?.OnDescriptiveProgressChange(sender);
	}

	protected virtual void OnChildHierarchyChange(Progress sender)
	{
		if (this.ChildHierarchyChange != null)
		{
			this.ChildHierarchyChange(sender, EventArgs.Empty);
		}
		Parent?.OnChildHierarchyChange(sender);
	}

	protected virtual void OnDone(Progress sender)
	{
		if (this.DoneEvent != null)
		{
			this.DoneEvent(sender, EventArgs.Empty);
		}
		Parent?.OnDone(sender);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			Done();
		}
	}

	public static Progress Create(string name, TextWriter textWriter)
	{
		return ProgressWriterProgress.Create(name, new TextWriterProgressWriter(textWriter));
	}

	public static Progress Create(string name, Action<string> writeLine)
	{
		return ProgressWriterProgress.Create(name, new WriteLineActionProgressWriter(writeLine));
	}

	public static Progress CreateConsole(string name)
	{
		return ProgressWriterProgress.Create(name, new ConsoleProgressWriter());
	}

	public static Progress Ensure(Progress progress, string name)
	{
		progress = progress ?? Nil;
		progress.SetName(name);
		return progress;
	}
}
