using System;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class StorageProgress
{
	[XmlType("StorageProgressStatus")]
	public enum ProgressStatus
	{
		Ready,
		InProgress,
		Completed,
		Canceling,
		Canceled,
		Failed
	}

	private ProgressStatus status;

	private string description;

	private int? percentage;

	private Exception exception;

	private object result;

	public ProgressStatus Status => status;

	public string Description => description;

	public int? Percentage => percentage;

	public Exception Exception => exception;

	public object Result => result;

	public StorageProgress()
	{
		lock (this)
		{
			status = ProgressStatus.Ready;
		}
	}

	public bool IsDone()
	{
		lock (this)
		{
			return status == ProgressStatus.Completed || status == ProgressStatus.Canceled || status == ProgressStatus.Failed;
		}
	}

	internal void Start(string description)
	{
		lock (this)
		{
			if (status == ProgressStatus.Ready)
			{
				status = ProgressStatus.InProgress;
				if (!string.IsNullOrEmpty(description))
				{
					this.description = description;
				}
				else
				{
					this.description = StorageSR.Starting;
				}
			}
		}
	}

	internal void Update(string description, int? percentage)
	{
		lock (this)
		{
			if (status != ProgressStatus.InProgress)
			{
				return;
			}
			if (percentage.HasValue)
			{
				int? num = percentage;
				if (0 <= num.GetValueOrDefault() && num.HasValue && percentage <= 100)
				{
					this.percentage = percentage;
				}
				else
				{
					this.percentage = null;
				}
			}
			if (!string.IsNullOrEmpty(description))
			{
				this.description = description;
			}
			else
			{
				this.description = StorageSR.InProgress;
			}
		}
	}

	internal void CompleteSuccessfully(string description, object result)
	{
		lock (this)
		{
			if (status == ProgressStatus.InProgress)
			{
				status = ProgressStatus.Completed;
				if (!string.IsNullOrEmpty(description))
				{
					this.description = description;
				}
				else
				{
					this.description = StorageSR.Done;
				}
				this.result = result;
			}
		}
	}

	public void RequestCancel(string description)
	{
		lock (this)
		{
			if (status == ProgressStatus.InProgress)
			{
				status = ProgressStatus.Canceling;
				if (!string.IsNullOrEmpty(description))
				{
					this.description = description;
				}
				else
				{
					this.description = StorageSR.Canceling;
				}
			}
		}
	}

	internal void ProgressCanceled(string description, object result)
	{
		lock (this)
		{
			if (status == ProgressStatus.Canceling)
			{
				status = ProgressStatus.Canceled;
				if (!string.IsNullOrEmpty(description))
				{
					this.description = description;
				}
				else
				{
					this.description = StorageSR.Canceled;
				}
				this.result = result;
			}
		}
	}

	internal void FailWithException(string description, Exception exception, object result)
	{
		lock (this)
		{
			if (status == ProgressStatus.InProgress)
			{
				status = ProgressStatus.Failed;
				this.exception = exception;
				if (!string.IsNullOrEmpty(description))
				{
					this.description = description;
				}
				else
				{
					this.description = StorageSR.Failed;
				}
				this.result = result;
			}
		}
	}
}
