using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal class AccessExceptionHandler
{
	protected int m_exceptionId;

	protected Exception m_exception;

	protected AccessExceptionMap m_exceptionMap;

	internal AccessException AccessException
	{
		get
		{
			IList<string> parameters;
			AccessServerMessageId accessExceptionId = m_exceptionMap.GetAccessExceptionId(m_exceptionId, m_exception.Message, out parameters);
			ULS.SendTraceTag(2151577u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessExceptionHandler.AccessException: Mapped exception Id '{0}'.", accessExceptionId);
			return new AccessException(accessExceptionId, parameters);
		}
	}

	internal AccessExceptionHandler(Exception exception, int exceptionId)
		: this(exception, exceptionId, new AccessExceptionMap())
	{
	}

	internal AccessExceptionHandler(Exception exception, int exceptionId, AccessExceptionMap exceptionMap)
	{
		ULS.SendTraceTag(2151576u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessExceptionHandler.AccessExceptionHandler: Handling exception #{0}: '{1}'.", exceptionId, exception.Message);
		m_exception = exception;
		m_exceptionId = exceptionId;
		m_exceptionMap = exceptionMap;
	}
}
