using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Reporting.ReportingDataClasses;

internal class TimesheetCustomFieldData : IDisposable
{
	private ReportingCustomFieldCodeDataSet m_customFieldValuesCode;

	private ReportingCustomFieldDateTimeDataSet m_customFieldValuesDate;

	private ReportingCustomFieldDecimalDataSet m_customFieldValuesDuration;

	private ReportingCustomFieldBooleanDataSet m_customFieldValuesFlag;

	private ReportingCustomFieldDecimalDataSet m_customFieldValuesNumber;

	private ReportingCustomFieldStringDataSet m_customFieldValuesText;

	private bool _disposed;

	private string _disposedMessage;

	public ReportingCustomFieldCodeDataSet CustomFieldValuesCode
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "TimesheetCustomFieldData", _disposedMessage);
			return m_customFieldValuesCode;
		}
		set
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "TimesheetCustomFieldData", _disposedMessage);
			m_customFieldValuesCode = value;
		}
	}

	public ReportingCustomFieldDateTimeDataSet CustomFieldValuesDate
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "TimesheetCustomFieldData", _disposedMessage);
			return m_customFieldValuesDate;
		}
		set
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "TimesheetCustomFieldData", _disposedMessage);
			m_customFieldValuesDate = value;
		}
	}

	public ReportingCustomFieldDecimalDataSet CustomFieldValuesDuration
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "TimesheetCustomFieldData", _disposedMessage);
			return m_customFieldValuesDuration;
		}
		set
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "TimesheetCustomFieldData", _disposedMessage);
			m_customFieldValuesDuration = value;
		}
	}

	public ReportingCustomFieldBooleanDataSet CustomFieldValuesFlag
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "TimesheetCustomFieldData", _disposedMessage);
			return m_customFieldValuesFlag;
		}
		set
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "TimesheetCustomFieldData", _disposedMessage);
			m_customFieldValuesFlag = value;
		}
	}

	public ReportingCustomFieldDecimalDataSet CustomFieldValuesNumber
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "TimesheetCustomFieldData", _disposedMessage);
			return m_customFieldValuesNumber;
		}
		set
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "TimesheetCustomFieldData", _disposedMessage);
			m_customFieldValuesNumber = value;
		}
	}

	public ReportingCustomFieldStringDataSet CustomFieldValuesText
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "TimesheetCustomFieldData", _disposedMessage);
			return m_customFieldValuesText;
		}
		set
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "TimesheetCustomFieldData", _disposedMessage);
			m_customFieldValuesText = value;
		}
	}

	public TimesheetCustomFieldData()
	{
		m_customFieldValuesCode = new ReportingCustomFieldCodeDataSet();
		m_customFieldValuesDate = new ReportingCustomFieldDateTimeDataSet();
		m_customFieldValuesDuration = new ReportingCustomFieldDecimalDataSet();
		m_customFieldValuesFlag = new ReportingCustomFieldBooleanDataSet();
		m_customFieldValuesNumber = new ReportingCustomFieldDecimalDataSet();
		m_customFieldValuesText = new ReportingCustomFieldStringDataSet();
	}

	private void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (m_customFieldValuesCode != null)
			{
				m_customFieldValuesCode.Dispose();
				m_customFieldValuesCode = null;
			}
			if (m_customFieldValuesDate != null)
			{
				m_customFieldValuesDate.Dispose();
				m_customFieldValuesDate = null;
			}
			if (m_customFieldValuesDuration != null)
			{
				m_customFieldValuesDuration.Dispose();
				m_customFieldValuesDuration = null;
			}
			if (m_customFieldValuesFlag != null)
			{
				m_customFieldValuesFlag.Dispose();
				m_customFieldValuesFlag = null;
			}
			if (m_customFieldValuesNumber != null)
			{
				m_customFieldValuesNumber.Dispose();
				m_customFieldValuesNumber = null;
			}
			if (m_customFieldValuesText != null)
			{
				m_customFieldValuesText.Dispose();
				m_customFieldValuesText = null;
			}
		}
		_disposed = true;
		_disposedMessage = string.Format(CultureInfo.InvariantCulture, "dispose stacktrace = {0}, managed thread id = {1}", new object[2]
		{
			new StackTrace(),
			Thread.CurrentThread.ManagedThreadId
		});
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
