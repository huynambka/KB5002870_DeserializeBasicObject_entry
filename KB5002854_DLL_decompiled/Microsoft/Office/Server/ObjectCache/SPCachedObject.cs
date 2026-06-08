using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ObjectCache;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPCachedObject
{
	internal string m_id;

	internal DateTime m_expireAfter;

	internal string m_parentId;

	internal DateTime m_lastUpdateTime;

	internal uint m_hitCountRead;

	internal uint m_hitCountWrite;

	internal string m_objectTypeName;

	internal ulong m_size;

	internal object m_data;

	internal List<KeyValuePair> m_IndexValues;

	public ulong SizeBytes => m_size;

	public string Id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
		}
	}

	public DateTime ExpireAfter
	{
		get
		{
			return m_expireAfter;
		}
		set
		{
			m_expireAfter = value;
		}
	}

	public string ParentID
	{
		get
		{
			return m_parentId;
		}
		set
		{
			m_parentId = value;
		}
	}

	public List<KeyValuePair> IndexValues => m_IndexValues;

	public object Data
	{
		get
		{
			return m_data;
		}
		set
		{
			m_data = value;
		}
	}

	public DateTime LastUpdateTime => m_lastUpdateTime;

	public uint HitCountRead => m_hitCountRead;

	public uint HitCountWrite => m_hitCountWrite;

	public string ObjectTypeName => m_objectTypeName;

	public SPCachedObject()
	{
		m_expireAfter = DateTime.UtcNow.Add(new TimeSpan(8, 0, 0));
		m_size = GetSize(this);
		m_parentId = "";
		m_id = "";
		m_IndexValues = new List<KeyValuePair>();
	}

	public SPCachedObject(string id, object data, TimeSpan expireAfter)
	{
		m_expireAfter = DateTime.UtcNow.Add(expireAfter);
		m_id = id;
		m_size = GetSize(this);
		m_data = data;
		m_parentId = "";
	}

	public SPCachedObject(string id, object data, string parentId, TimeSpan expireAfter)
		: this(id, data, expireAfter)
	{
		m_parentId = parentId;
	}

	public SPCachedObject(string id, object data, List<KeyValuePair> indexValues, TimeSpan expireAfter)
		: this(id, data, expireAfter)
	{
		m_IndexValues = indexValues;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return m_id.ToString();
	}

	public SPCachedObject Copy()
	{
		SPCachedObject sPCachedObject = new SPCachedObject(m_id, Data, DateTime.UtcNow - ExpireAfter);
		sPCachedObject.ParentID = ParentID;
		sPCachedObject.m_lastUpdateTime = LastUpdateTime;
		sPCachedObject.m_hitCountRead = HitCountRead;
		sPCachedObject.m_hitCountWrite = HitCountWrite;
		sPCachedObject.m_size = SizeBytes;
		if (m_IndexValues != null)
		{
			sPCachedObject.m_IndexValues = new List<KeyValuePair>();
			foreach (KeyValuePair indexValue in m_IndexValues)
			{
				sPCachedObject.m_IndexValues.Add(new KeyValuePair(indexValue.PropertyName, indexValue.Value));
			}
		}
		return sPCachedObject;
	}

	internal ulong GetSize(object o)
	{
		if (o == null)
		{
			return 4uL;
		}
		Type type = o.GetType();
		ulong num = 16uL;
		FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		PropertyInfo[] properties = type.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		checked
		{
			if (fields.Length == 0 && properties.Length == 0)
			{
				num = (ulong)o.ToString().Length;
			}
			else
			{
				FieldInfo[] array = fields;
				foreach (FieldInfo fieldInfo in array)
				{
					if (fieldInfo.DeclaringType == type)
					{
						object value = fieldInfo.GetValue(o);
						if (value is ValueType)
						{
							num = ((!(value is DateTime)) ? ((!(value is Enum)) ? (num + (ulong)Marshal.SizeOf(value)) : (num + (ulong)Marshal.SizeOf(Enum.GetUnderlyingType(o.GetType())))) : (num + 8));
						}
						else if (value is string)
						{
							num += (ulong)((string)value).Length;
						}
						else if (value != null)
						{
							num += GetSize(value);
						}
					}
				}
				PropertyInfo[] array2 = properties;
				foreach (PropertyInfo propertyInfo in array2)
				{
					if (propertyInfo.DeclaringType == type)
					{
						object value2 = propertyInfo.GetValue(o, null);
						num = ((!(value2 is ValueType)) ? ((!(value2 is string)) ? (num + GetSize(value2)) : (num + (ulong)((string)value2).Length)) : ((!(value2 is DateTime)) ? ((!(value2 is Enum)) ? (num + (ulong)Marshal.SizeOf(value2)) : (num + (ulong)Marshal.SizeOf(Enum.GetUnderlyingType(o.GetType())))) : (num + 8)));
					}
				}
			}
			return num;
		}
	}
}
