using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

[Serializable]
internal class CustomFieldTypeMismatchException : ApplicationException
{
	private string fieldName;

	public string FieldName => fieldName;

	public CustomFieldTypeMismatchException()
	{
	}

	public CustomFieldTypeMismatchException(string fieldName)
	{
		this.fieldName = fieldName;
	}

	protected CustomFieldTypeMismatchException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
