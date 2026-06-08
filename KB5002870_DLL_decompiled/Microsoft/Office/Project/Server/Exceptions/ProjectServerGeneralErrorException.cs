using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Exceptions;

[Serializable]
internal class ProjectServerGeneralErrorException : ApplicationException
{
	private IPlatformContext _context;

	private string _errorName;

	private PSErrorID _errorNum;

	private ULSCat _category;

	internal PSErrorID ErrorNum => _errorNum;

	internal string ErrorName => _errorName;

	internal ULSCat Category => _category;

	internal ProjectServerGeneralErrorException(IPlatformContext context, string message, Exception innerEx, string errorName, PSErrorID errorNum, ULSCat category, params object[] attributeValues)
		: base(message, innerEx)
	{
		_context = context;
		_errorName = errorName;
		_errorNum = errorNum;
		_category = category;
		if (errorNum != PSErrorID.NoError && !_context.Error.HasGeneralError(errorName))
		{
			_context.Error.AddGeneralErrorTag(1836677743u, category, errorName, errorNum, attributeValues);
		}
	}

	internal ProjectServerGeneralErrorException(IPlatformContext context, string errorName, PSErrorID errorNum, ULSCat category, params object[] attributeValues)
		: this(context, errorName, null, errorName, errorNum, category, attributeValues)
	{
	}

	internal ProjectServerGeneralErrorException(IPlatformContext context, string message, string errorName, PSErrorID errorNum, ULSCat category, params object[] attributeValues)
		: this(context, message, null, errorName, errorNum, category, attributeValues)
	{
	}

	internal ProjectServerGeneralErrorException(IPlatformContext context, Exception innerEx, string errName, PSErrorID errorNum, ULSCat category, params object[] attributeValues)
		: this(context, errName, innerEx, errName, errorNum, category, attributeValues)
	{
	}
}
