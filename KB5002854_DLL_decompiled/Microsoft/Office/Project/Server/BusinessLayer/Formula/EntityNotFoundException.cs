using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

[Serializable]
internal class EntityNotFoundException : ApplicationException
{
	private Guid entityUid;

	private string fieldName;

	public string FieldName => fieldName;

	public Guid EntityUid => entityUid;

	public EntityNotFoundException()
	{
	}

	public EntityNotFoundException(string fieldName, Guid entityUid)
	{
		this.fieldName = fieldName;
		this.entityUid = entityUid;
	}

	protected EntityNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
