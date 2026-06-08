using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

[Serializable]
internal class UseOfP11PropertyException : ApplicationException
{
	private string fieldName;

	public string FieldName => fieldName;

	public UseOfP11PropertyException()
	{
	}

	public UseOfP11PropertyException(string fieldName)
	{
		this.fieldName = fieldName;
	}

	protected UseOfP11PropertyException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
