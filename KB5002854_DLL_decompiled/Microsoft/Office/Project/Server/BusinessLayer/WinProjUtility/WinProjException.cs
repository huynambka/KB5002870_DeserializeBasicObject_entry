using System;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

[Serializable]
internal class WinProjException : ProjectServerGeneralErrorException
{
	internal WinProjException(WinProjTraceContext wpTraceContext, string message, Exception innerEx, string errorName, PSErrorID errorNum, params object[] attributeValues)
		: base(wpTraceContext.Context, message, innerEx, errorName, errorNum, wpTraceContext.TraceCategory, attributeValues)
	{
	}

	internal WinProjException(WinProjTraceContext wpTraceContext, string errorName, PSErrorID errorNum, params object[] attributeValues)
		: this(wpTraceContext, errorName, null, errorName, errorNum, attributeValues)
	{
	}

	internal WinProjException(WinProjTraceContext wpTraceContext, string message, string errorName, PSErrorID errorNum, params object[] attributeValues)
		: this(wpTraceContext, message, null, errorName, errorNum, attributeValues)
	{
	}

	internal WinProjException(WinProjTraceContext wpTraceContext, Exception innerEx, string errName, PSErrorID errorNum, params object[] attributeValues)
		: this(wpTraceContext, errName, innerEx, errName, errorNum, attributeValues)
	{
	}
}
