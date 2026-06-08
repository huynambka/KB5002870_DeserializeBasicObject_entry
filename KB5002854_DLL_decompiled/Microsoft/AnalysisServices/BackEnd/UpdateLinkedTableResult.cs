using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class UpdateLinkedTableResult
{
	public enum Status
	{
		Success,
		Failure,
		Warning
	}

	private Status status;

	private Exception exception;

	private string warningMessage;

	private List<string> deletedColumns;

	public Status Result => status;

	public Exception Exception
	{
		get
		{
			return exception;
		}
		set
		{
			if (value != null)
			{
				status = Status.Failure;
				exception = value;
				warningMessage = null;
			}
		}
	}

	public string WarningMessage
	{
		get
		{
			return warningMessage;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				status = Status.Warning;
				exception = null;
				warningMessage = value;
			}
		}
	}

	public ReadOnlyCollection<string> DeletedColumns => new ReadOnlyCollection<string>(deletedColumns);

	public UpdateLinkedTableResult()
	{
		status = Status.Success;
		deletedColumns = new List<string>();
	}

	internal void AddDeletedColumn(string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			deletedColumns.Add(name);
		}
	}
}
