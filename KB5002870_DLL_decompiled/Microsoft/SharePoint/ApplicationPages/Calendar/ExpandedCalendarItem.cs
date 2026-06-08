using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ExpandedCalendarItem : SPItem
{
	private SPItem m_item;

	private IDictionary<string, object> m_fields;

	public override object this[string fieldName]
	{
		get
		{
			object obj = null;
			if (m_fields.ContainsKey(fieldName))
			{
				return m_fields[fieldName];
			}
			return m_item[fieldName];
		}
		set
		{
			m_fields[fieldName] = value;
		}
	}

	public override int ID { get; set; }

	public override object this[int index]
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	internal override SPSecurableObjectImpl SecurableObjectImpl
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override SPBasePermissions EffectiveBasePermissions
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override SPReusableAcl ReusableAcl
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override SPSecurableObject FirstUniqueAncestorSecurableObject
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public ExpandedCalendarItem()
	{
		m_fields = new Dictionary<string, object>();
	}

	public ExpandedCalendarItem(SPItem item)
	{
		ID = item.ID;
		m_item = item;
		m_fields = new Dictionary<string, object>();
	}

	internal string GetFieldValueAsText(string fieldName)
	{
		if (m_fields.ContainsKey(fieldName))
		{
			return m_fields[fieldName].ToString();
		}
		return SafeFieldAccessor.GetFieldValueAsText(m_item, fieldName);
	}

	public override void Delete()
	{
		throw new NotSupportedException();
	}

	public override void Update()
	{
		throw new NotSupportedException();
	}

	public override SPBasePermissions GetUserEffectivePermissions(string userName)
	{
		throw new NotSupportedException();
	}

	public override SPPermissionInfo GetUserEffectivePermissionInfo(string userName)
	{
		throw new NotSupportedException();
	}
}
