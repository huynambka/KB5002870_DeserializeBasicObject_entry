using System;
using System.ComponentModel;
using System.Threading;

namespace Microsoft.PerformancePoint.Scorecards;

public class CultureAwareBackgroundWorker : IDisposable
{
	private BackgroundWorker backgroudWorker;

	public bool CancellationPending => backgroudWorker.CancellationPending;

	public bool IsBusy => backgroudWorker.IsBusy;

	public bool WorkerReportsProgress
	{
		get
		{
			return backgroudWorker.WorkerReportsProgress;
		}
		set
		{
			backgroudWorker.WorkerReportsProgress = value;
		}
	}

	public bool WorkerSupportsCancellation
	{
		get
		{
			return backgroudWorker.WorkerSupportsCancellation;
		}
		set
		{
			backgroudWorker.WorkerSupportsCancellation = value;
		}
	}

	public event DoWorkEventHandler DoWork;

	public event RunWorkerCompletedEventHandler RunWorkerCompleted;

	public event ProgressChangedEventHandler ProgressChanged;

	public CultureAwareBackgroundWorker()
	{
		backgroudWorker = new BackgroundWorker();
		backgroudWorker.DoWork += DoWorkWraper;
		backgroudWorker.RunWorkerCompleted += RunWorkerCompletedWraper;
		backgroudWorker.ProgressChanged += ProgressChangedWraper;
	}

	public CultureAwareBackgroundWorker(DoWorkEventHandler doWorkEventHandler, RunWorkerCompletedEventHandler runWorkerCompletedEventHandler)
		: this(doWorkEventHandler, runWorkerCompletedEventHandler, null, workerReportsProgress: false, workerSupportsCancellation: false)
	{
	}

	public CultureAwareBackgroundWorker(DoWorkEventHandler doWorkEventHandler, RunWorkerCompletedEventHandler runWorkerCompletedEventHandler, ProgressChangedEventHandler progressChangedEventHandler, bool workerReportsProgress, bool workerSupportsCancellation)
		: this()
	{
		DoWork += doWorkEventHandler;
		RunWorkerCompleted += runWorkerCompletedEventHandler;
		ProgressChanged += progressChangedEventHandler;
		WorkerReportsProgress = workerReportsProgress;
		WorkerSupportsCancellation = workerSupportsCancellation;
	}

	private void DoWorkWraper(object sender, DoWorkEventArgs e)
	{
		Thread.CurrentThread.CurrentCulture = Helper.GetCurrentCulture();
		Thread.CurrentThread.CurrentUICulture = Helper.GetCurrentUICulture();
		this.DoWork?.Invoke(sender, e);
	}

	private void ProgressChangedWraper(object sender, ProgressChangedEventArgs e)
	{
		this.ProgressChanged?.Invoke(sender, e);
	}

	private void RunWorkerCompletedWraper(object sender, RunWorkerCompletedEventArgs e)
	{
		this.RunWorkerCompleted?.Invoke(sender, e);
	}

	public void CancelAsync()
	{
		backgroudWorker.CancelAsync();
	}

	public void ReportProgress(int percentProgress)
	{
		backgroudWorker.ReportProgress(percentProgress);
	}

	public void ReportProgress(int percentProgress, object userState)
	{
		backgroudWorker.ReportProgress(percentProgress, userState);
	}

	public void RunWorkerAsync()
	{
		backgroudWorker.RunWorkerAsync();
	}

	public void RunWorkerAsync(object argument)
	{
		backgroudWorker.RunWorkerAsync(argument);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && backgroudWorker != null)
		{
			backgroudWorker.Dispose();
			backgroudWorker = null;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
