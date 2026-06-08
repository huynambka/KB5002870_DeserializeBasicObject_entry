using System;

namespace Microsoft.Office.Access.Services.Host;

[Serializable]
internal sealed class HostFileException : Exception
{
	internal enum HostFileExceptionType
	{
		FileOpenAccessDenied,
		FileOpenNotFound,
		IRMedWorkbook,
		GenericFileOpenError,
		GenericFileSaveError,
		SavingWorkbookAccessDenied,
		SavingWorkbookNoWorkbookName,
		SavingWorkbookInvalidFileName,
		SavingWorkbookLockingFailure,
		SavingWorkbookInvalidLocation,
		SavingWorkbookInvalidLocationWithSuggestion,
		SavingFileExists,
		SavingFileExistsWithSuggestion,
		NoPermissionToUploadFile,
		FileNotCheckedOut
	}

	private HostFileExceptionType m_exceptionType;

	private string m_hostContext;

	internal HostFileExceptionType ExceptionType => m_exceptionType;

	internal string HostContext
	{
		get
		{
			return m_hostContext;
		}
		set
		{
			m_hostContext = value;
		}
	}

	internal HostFileException(HostFileExceptionType exceptionType)
		: this(exceptionType, string.Empty)
	{
	}

	internal HostFileException(HostFileExceptionType exceptionType, string message)
		: this(exceptionType, message, null)
	{
	}

	internal HostFileException(HostFileExceptionType exceptionType, Exception innerException)
		: this(exceptionType, string.Empty, innerException)
	{
	}

	internal HostFileException(HostFileExceptionType exceptionType, string message, Exception innerException)
		: base(message, innerException)
	{
		m_exceptionType = exceptionType;
	}
}
