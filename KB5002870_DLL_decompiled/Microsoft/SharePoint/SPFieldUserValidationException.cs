using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPFieldUserValidationException : SPFieldValidationException
{
	private List<PickerEntity> m_entities;

	internal List<PickerEntity> Entities => m_entities;

	public SPFieldUserValidationException(string message, List<PickerEntity> entities)
		: base(message)
	{
		m_entities = entities;
	}

	public SPFieldUserValidationException()
	{
	}

	public SPFieldUserValidationException(string message)
		: base(message)
	{
	}

	public SPFieldUserValidationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SPFieldUserValidationException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
		m_entities = (List<PickerEntity>)serializationInfo.GetValue("Entities", typeof(List<PickerEntity>));
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo si, StreamingContext context)
	{
		if (si == null)
		{
			throw new ArgumentNullException("si");
		}
		base.GetObjectData(si, context);
		si.AddValue("Entities", Entities, typeof(List<PickerEntity>));
	}
}
