using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.StatusApprovalUtility;

[Serializable]
internal class StatusApprovalException : Exception
{
	private IPlatformContext _context;

	private string _errorName;

	private PSErrorID _errorNum;

	internal PSErrorID ErrorNum => _errorNum;

	internal string ErrorName => _errorName;

	internal StatusApprovalException(IPlatformContext context, string message, Exception innerEx, string errorName, PSErrorID errorNum, params object[] attributeValues)
		: base(message, innerEx)
	{
		_context = context;
		_errorName = errorName;
		_errorNum = errorNum;
		if (errorNum != PSErrorID.NoError && !_context.Error.HasGeneralError(errorName))
		{
			_context.Error.AddGeneralErrorTag(926365297u, ULSCat.msoulscat_PS_ProjectStatus, errorName, errorNum, attributeValues);
		}
	}

	internal StatusApprovalException(IPlatformContext context, string errorName, PSErrorID errorNum, params object[] attributeValues)
		: this(context, errorName, null, errorName, errorNum, attributeValues)
	{
	}

	internal StatusApprovalException(IPlatformContext context, string message, string errorName, PSErrorID errorNum, params object[] attributeValues)
		: this(context, message, null, errorName, errorNum, attributeValues)
	{
	}

	internal StatusApprovalException(IPlatformContext context, Exception innerEx, string errName, PSErrorID errorNum, params object[] attributeValues)
		: this(context, errName, innerEx, errName, errorNum, attributeValues)
	{
	}
}
