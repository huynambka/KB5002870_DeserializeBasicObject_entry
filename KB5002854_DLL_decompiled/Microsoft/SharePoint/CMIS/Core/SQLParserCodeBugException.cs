using System;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class SQLParserCodeBugException : InnerLogicErrorException
{
	public SQLParserCodeBugException()
	{
	}

	public SQLParserCodeBugException(string message)
		: base(message)
	{
	}

	public SQLParserCodeBugException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected SQLParserCodeBugException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public static void Assert(bool b)
	{
		if (!b)
		{
			ULS.SendTraceTag(373277u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SQLParserCodeBugException::Assert - Assert failed. Throwing.");
			throw new SQLParserCodeBugException();
		}
	}
}
