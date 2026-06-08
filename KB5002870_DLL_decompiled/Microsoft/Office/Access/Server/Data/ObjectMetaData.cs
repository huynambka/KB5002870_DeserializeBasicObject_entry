using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Data;

internal class ObjectMetaData : IObjectMetaData
{
	private const string AttachmentsFieldName = "Attachments";

	private const string AttachmentsFieldDefaultValue = "0";

	private SchemaFields m_schemaFields;

	private SPList m_list;

	private IMSysAsoItem m_item;

	public string Name
	{
		get
		{
			if (m_item == null)
			{
				throw new NotSupportedException("ObjectMetaData.Name: Name for an Ad-hoc Query object is not supported.");
			}
			return m_item.Name;
		}
	}

	public SchemaFields Fields
	{
		get
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected O, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Invalid comparison between I4 and Unknown
			if (m_schemaFields == null)
			{
				m_schemaFields = new SchemaFields();
				if (m_list == null)
				{
					return m_schemaFields;
				}
				SPField fieldByInternalName = m_list.Fields.GetFieldByInternalName("ID");
				m_schemaFields.Add(new SchemaField(fieldByInternalName));
				bool flag = false;
				foreach (SPField item in (SPBaseCollection)m_list.Fields)
				{
					SPField val = item;
					if (val.Hidden || val.InternalName == "ID")
					{
						continue;
					}
					if (!IsSupportedType(val.Type))
					{
						ULS.SendTraceTag(1684222324u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Unsupported field type found for field '{0}' in list '{1}'. The field will be excluded from data results.", val.Title, m_list.Title);
						continue;
					}
					if (19 == (int)val.Type)
					{
						if (!m_list.EnableAttachments)
						{
							continue;
						}
						flag = true;
					}
					m_schemaFields.Add(new SchemaField(val));
				}
				if (m_list.EnableAttachments && !flag)
				{
					SchemaField schemaField = new SchemaField("Attachments", (SPFieldType)2, "0", isKey: false, required: false, -1, updatable: false);
					schemaField.SPInternalName = null;
					m_schemaFields.Add(schemaField);
				}
			}
			return m_schemaFields;
		}
	}

	public AccessServerObjectType ObjectType
	{
		get
		{
			if (m_item == null)
			{
				return AccessServerObjectType.Query;
			}
			return m_item.ObjectType;
		}
	}

	public IMSysAsoItem MSysAsoItem
	{
		get
		{
			if (m_item == null)
			{
				throw new NotSupportedException("ObjectMetaData.MSysAsoItem: MSysAsoItem for an Ad-hoc Query object is not supported.");
			}
			return m_item;
		}
	}

	public int ItemCount
	{
		get
		{
			if (m_list == null)
			{
				throw new NotSupportedException("ObjectMetaData.ItemCount: ItemCount for a Query object is not supported.");
			}
			return m_list.ItemCount;
		}
	}

	public Guid ObjectGuid
	{
		get
		{
			if (m_list == null)
			{
				throw new NotSupportedException("ObjectMetaData.ObjectGuid: ObjectGuid for a non-Entity object is not supported.");
			}
			return m_list.ID;
		}
	}

	public ObjectMetaData(SPList list, IMSysAsoItem item)
	{
		m_list = list;
		m_item = item;
	}

	private static bool IsSupportedType(SPFieldType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected I4, but got Unknown
		switch (type - 1)
		{
		case 0:
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 13:
		case 14:
		case 16:
		case 18:
		case 19:
			return true;
		default:
			return false;
		}
	}
}
