using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFieldValueException : SPException
{
	private const string FieldInternalNameSerializationName = "m_fieldInternalName";

	private const string ItemIdSerializationName = "m_itemId";

	private string m_fieldInternalName;

	private int m_itemId;

	public string FieldInternalName => m_fieldInternalName;

	public int ItemId => m_itemId;

	private void InitItemAndFieldInfo(SPListItem item, SPField field)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		m_itemId = item.ID;
		m_fieldInternalName = field.InternalName;
	}

	private SPFieldValueException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
		m_fieldInternalName = (string)serializationInfo.GetValue("m_fieldInternalName", typeof(string));
		m_itemId = (int)serializationInfo.GetValue("m_itemId", typeof(int));
	}

	public SPFieldValueException(SPListItem item, SPField field)
	{
		InitItemAndFieldInfo(item, field);
	}

	public SPFieldValueException(SPListItem item, SPField field, string message)
		: base(message)
	{
		InitItemAndFieldInfo(item, field);
	}

	public SPFieldValueException(SPListItem item, SPField field, string message, Exception innerException)
		: base(message, innerException)
	{
		InitItemAndFieldInfo(item, field);
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext context)
	{
		if (serializationInfo == null)
		{
			throw new ArgumentNullException("serializationInfo");
		}
		base.GetObjectData(serializationInfo, context);
		serializationInfo.AddValue("m_fieldInternalName", m_fieldInternalName, typeof(string));
		serializationInfo.AddValue("m_itemId", m_itemId, typeof(int));
	}
}
