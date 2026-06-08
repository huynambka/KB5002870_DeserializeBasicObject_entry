using System;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Exceptions;

[Serializable]
internal class ProjectServerRowErrorException : ApplicationException
{
	private IPlatformContext _context;

	private string _columnName;

	private PSErrorID _errorNum;

	private ULSCat _category;

	private DataRow _dr;

	internal PSErrorID ErrorNum => _errorNum;

	internal string ColumnName => _columnName;

	internal ULSCat Category => _category;

	internal DataRow Row => _dr;

	internal ProjectServerRowErrorException(IPlatformContext context, string message, Exception innerEx, string columnName, DataRow dr, PSErrorID errorNum, ULSCat category, params object[] attributeValues)
		: base(message, innerEx)
	{
		_context = context;
		_columnName = columnName;
		_errorNum = errorNum;
		_category = category;
		_dr = dr;
		if (errorNum != PSErrorID.NoError)
		{
			_context.Error.AddRowErrorTag(1836677744u, category, dr, columnName, errorNum, attributeValues);
		}
	}

	internal ProjectServerRowErrorException(IPlatformContext context, string columnName, DataRow dr, PSErrorID errorNum, ULSCat category, params object[] attributeValues)
		: this(context, columnName, null, columnName, dr, errorNum, category, attributeValues)
	{
	}

	internal ProjectServerRowErrorException(IPlatformContext context, string message, string columnName, DataRow dr, PSErrorID errorNum, ULSCat category, params object[] attributeValues)
		: this(context, message, null, columnName, dr, errorNum, category, attributeValues)
	{
	}

	internal ProjectServerRowErrorException(IPlatformContext context, Exception innerEx, string columnName, DataRow dr, PSErrorID errorNum, ULSCat category, params object[] attributeValues)
		: this(context, columnName, innerEx, columnName, dr, errorNum, category, attributeValues)
	{
	}
}
