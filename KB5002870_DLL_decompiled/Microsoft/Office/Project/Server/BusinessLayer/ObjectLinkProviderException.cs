using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class ObjectLinkProviderException : Exception
{
	private IPlatformContext _context;

	private string _errorName;

	private PSErrorID _errorNum;

	internal PSErrorID ErrorNum => _errorNum;

	internal string ErrorName => _errorName;

	internal ObjectLinkProviderException(IPlatformContext context, string message, Exception innerEx, string errorName, PSErrorID errorNum, params object[] attributeValues)
		: base(message, innerEx)
	{
		_context = context;
		_errorName = errorName;
		_errorNum = errorNum;
		if (errorNum != PSErrorID.NoError)
		{
			_context.Error.SendTraceTag(926317159u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "An ObjectLinkProviderException was thrown: " + message);
			_context.Error.AddGeneralErrorTag(959787874u, ULSCat.msoulscat_PS_ProjectOperations, errorName, errorNum, attributeValues);
		}
	}

	internal ObjectLinkProviderException(IPlatformContext context, string errorName, PSErrorID errorNum, params object[] attributeValues)
		: this(context, null, null, errorName, errorNum, attributeValues)
	{
	}

	internal ObjectLinkProviderException(IPlatformContext context, string message, string errorName, PSErrorID errorNum, params object[] attributeValues)
		: this(context, message, null, errorName, errorNum, attributeValues)
	{
	}

	internal ObjectLinkProviderException(IPlatformContext context, Exception innerEx, string errName, PSErrorID errorNum, params object[] attributeValues)
		: this(context, null, innerEx, errName, errorNum, attributeValues)
	{
	}
}
