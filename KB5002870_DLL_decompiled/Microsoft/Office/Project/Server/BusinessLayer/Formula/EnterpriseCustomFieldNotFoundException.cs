using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

[Serializable]
internal class EnterpriseCustomFieldNotFoundException : ApplicationException
{
	private string enterpriseCustomFieldName;

	public string EnterpriseCustomFieldName => enterpriseCustomFieldName;

	public EnterpriseCustomFieldNotFoundException(string enterpriseCustomFieldName)
	{
		this.enterpriseCustomFieldName = enterpriseCustomFieldName;
	}

	protected EnterpriseCustomFieldNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
