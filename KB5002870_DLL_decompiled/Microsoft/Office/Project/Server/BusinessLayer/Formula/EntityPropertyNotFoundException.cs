using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

[Serializable]
internal class EntityPropertyNotFoundException : ApplicationException
{
	private string entityPropertyName;

	public string EntityPropertyName => entityPropertyName;

	public EntityPropertyNotFoundException()
	{
	}

	public EntityPropertyNotFoundException(string entityPropertyName)
	{
		this.entityPropertyName = entityPropertyName;
	}

	protected EntityPropertyNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
