using System;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

[Serializable]
internal class FileOpenException : AccessServerMessageIdException
{
	private string m_workbookName;

	private ULSEvent m_ulsEvent;

	private bool m_ulsEventSet;

	private string m_ulsEventParameter;

	private StringManager.StringId[] m_unsupportedFeatureIds;

	internal FileOpenException(AccessServerMessageId messageId, Uri workbookUri)
		: base(messageId, null, workbookUri.OriginalString)
	{
		m_workbookName = workbookUri.OriginalString;
	}

	internal FileOpenException(AccessServerMessageId messageId, string workbookName)
		: base(messageId, null, workbookName)
	{
		m_workbookName = workbookName;
	}

	internal FileOpenException(AccessServerMessageId messageId, Uri workbookUri, ULSEvent ulsEvent)
		: this(messageId, workbookUri, ulsEvent, null)
	{
	}

	internal FileOpenException(AccessServerMessageId messageId, Uri workbookUri, ULSEvent ulsEvent, string ulsEventParameter)
		: this(messageId, workbookUri, null, ulsEvent, ulsEventParameter)
	{
	}

	internal FileOpenException(AccessServerMessageId messageId, Uri workbookUri, Exception innerException, ULSEvent ulsEvent)
		: this(messageId, workbookUri, innerException, ulsEvent, null)
	{
	}

	internal FileOpenException(AccessServerMessageId messageId, Uri workbookUri, Exception innerException, ULSEvent ulsEvent, string ulsEventParameter)
		: this(messageId, workbookUri.OriginalString, innerException, ulsEvent, ulsEventParameter)
	{
	}

	internal FileOpenException(AccessServerMessageId messageId, string workbookName, ULSEvent ulsEvent)
		: this(messageId, workbookName, ulsEvent, (string)null)
	{
	}

	internal FileOpenException(AccessServerMessageId messageId, string workbookName, ULSEvent ulsEvent, string ulsEventParameter)
		: this(messageId, workbookName, null, ulsEvent, ulsEventParameter)
	{
	}

	private FileOpenException(AccessServerMessageId messageId, string workbookName, Exception innerException, ULSEvent ulsEvent, string ulsEventParameter)
		: base(messageId, innerException, workbookName)
	{
		m_workbookName = workbookName;
		m_ulsEvent = ulsEvent;
		m_ulsEventParameter = ulsEventParameter;
		m_ulsEventSet = true;
	}

	private FileOpenException(AccessServerMessageId messageId, string workbookName, ULSEvent ulsEvent, StringManager.StringId[] unsupportedFeatureIds)
		: base(messageId, null, CreateUnsupportedFeaturesName(unsupportedFeatureIds))
	{
		m_unsupportedFeatureIds = unsupportedFeatureIds;
		m_workbookName = workbookName;
		m_ulsEvent = ulsEvent;
		m_ulsEventSet = true;
	}

	public override object Clone()
	{
		FileOpenException ex;
		if (m_unsupportedFeatureIds == null)
		{
			ex = new FileOpenException(base.ExceptionMessage.Id, m_workbookName, this, m_ulsEvent, m_ulsEventParameter);
			ex.m_ulsEventSet = m_ulsEventSet;
		}
		else
		{
			ex = new FileOpenException(base.ExceptionMessage.Id, m_workbookName, m_ulsEvent, m_unsupportedFeatureIds);
		}
		return ex;
	}

	internal static FileOpenException NewWorkbookNotSupportedException(Uri workbookUri, StringManager.StringId[] unsupportedFeatureIds)
	{
		return new FileOpenException(AccessServerMessageId.InternalError, workbookUri.OriginalString, null, unsupportedFeatureIds);
	}

	internal static FileOpenException NewUnsupportedFeatureEditWarningException(Uri workbookUri, StringManager.StringId[] unsupportedFeatureIds)
	{
		return new FileOpenException(AccessServerMessageId.InternalError, workbookUri.OriginalString, null, unsupportedFeatureIds);
	}

	internal FileOpenException CreateWorkbookNotSupportedViewRightException()
	{
		return new FileOpenException(AccessServerMessageId.InternalError, m_workbookName, m_ulsEvent, m_unsupportedFeatureIds);
	}

	internal void LogEventIfNeeded(string sessionId)
	{
		try
		{
			if (m_ulsEventSet)
			{
				string str = string.Empty;
				if (UserPrincipal.IsCurrentIdentitySet)
				{
					str = UserPrincipal.CurrentIdentityNameForTrace;
				}
				string text = StringUtilities.ToScrubString(str);
				if (m_ulsEvent.Id == ULSEvent.eventAccSrvFailedToLoadWorkbook_AccessDenied_sss.Id)
				{
					ULSEvent.eventAccSrvFailedToLoadWorkbook_AccessDenied_sss.Send(m_workbookName, sessionId, text);
				}
				else if (m_ulsEvent.Id == ULSEvent.eventAccSrvFailedToLoadWorkbook_DiskFull_sss.Id)
				{
					ULSEvent.eventAccSrvFailedToLoadWorkbook_DiskFull_sss.Send(m_workbookName, sessionId, text);
				}
				else if (m_ulsEvent.Id == ULSEvent.eventAccSrvFailedToLoadWorkbook_Generic_ssss.Id)
				{
					ULSEvent.eventAccSrvFailedToLoadWorkbook_Generic_ssss.Send(m_workbookName, m_ulsEventParameter, sessionId, text);
				}
				else if (m_ulsEvent.Id == ULSEvent.eventAccSrvFailedToLoadWorkbook_LocationNotTrusted_sss.Id)
				{
					ULSEvent.eventAccSrvFailedToLoadWorkbook_LocationNotTrusted_sss.Send(m_workbookName, sessionId, text);
				}
				else if (m_ulsEvent.Id == ULSEvent.eventAccSrvFailedToLoadWorkbook_PathNotFound_sss.Id)
				{
					ULSEvent.eventAccSrvFailedToLoadWorkbook_PathNotFound_sss.Send(m_workbookName, sessionId, text);
				}
				else if (m_ulsEvent.Id == ULSEvent.eventAccSrvFailedToLoadWorkbook_WorkbookCacheFull_ssss.Id)
				{
					ULSEvent.eventAccSrvFailedToLoadWorkbook_WorkbookCacheFull_ssss.Send(m_workbookName, m_ulsEventParameter, sessionId, text);
				}
				else if (m_ulsEvent.Id == ULSEvent.eventAccSrvFailedToLoadWorkbook_WorkbookCorrupt_sss.Id)
				{
					ULSEvent.eventAccSrvFailedToLoadWorkbook_WorkbookCorrupt_sss.Send(m_workbookName, sessionId, text);
				}
				else if (m_ulsEvent.Id == ULSEvent.eventAccSrvFailedToLoadWorkbook_WorkbookLockedRead_sss.Id)
				{
					ULSEvent.eventAccSrvFailedToLoadWorkbook_WorkbookLockedRead_sss.Send(m_workbookName, sessionId, text);
				}
				else if (m_ulsEvent.Id == ULSEvent.eventAccSrvFailedToLoadWorkbook_WorkbookTooLarge_ssss.Id)
				{
					ULSEvent.eventAccSrvFailedToLoadWorkbook_WorkbookTooLarge_ssss.Send(m_workbookName, m_ulsEventParameter, sessionId, text);
				}
				else if (m_ulsEvent.Id == ULSEvent.eventAccSrvFailedToLoadWorkbook_WorkbookNotSupported_ssss.Id)
				{
					ULSEvent.eventAccSrvFailedToLoadWorkbook_WorkbookNotSupported_ssss.Send(m_workbookName, CreateUnsupportedFeaturesName(m_unsupportedFeatureIds), sessionId, text);
				}
				else if (m_ulsEvent.Id == ULSEvent.eventAccSrvIRMedWorkbook_ss.Id)
				{
					ULSEvent.eventAccSrvIRMedWorkbook_ss.Send(sessionId, text);
				}
				else if (m_ulsEvent.Id == ULSEvent.eventAccSrvFailedToLoadWorkbook_WorkbookInternalLimit_sss.Id)
				{
					ULSEvent.eventAccSrvFailedToLoadWorkbook_WorkbookInternalLimit_sss.Send(m_workbookName, sessionId, text);
				}
			}
		}
		catch
		{
		}
	}

	private static string CreateUnsupportedFeaturesName(StringManager.StringId[] unsupportedFeatureIds)
	{
		if (unsupportedFeatureIds != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (StringManager.StringId id in unsupportedFeatureIds)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("\r\n");
				}
				stringBuilder.Append(StringManager.GetString(id));
			}
			return stringBuilder.ToString();
		}
		return null;
	}
}
