using System;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Administration;

internal sealed class SettingSqmAttribute : Attribute
{
	private SQMDP m_dataPoint = SQMDP.DATAID_MAX;

	internal SQMDP DataPoint => m_dataPoint;

	internal SettingSqmAttribute()
	{
	}

	internal SettingSqmAttribute(SQMDP dataPoint)
	{
		m_dataPoint = dataPoint;
	}

	internal static bool TryGetAttribute(Enum enumValue, out SettingSqmAttribute attribute)
	{
		attribute = null;
		MemberInfo[] member = enumValue.GetType().GetMember(enumValue.ToString());
		if (member == null || member.Length != 1)
		{
			return false;
		}
		object[] customAttributes = member[0].GetCustomAttributes(typeof(SettingSqmAttribute), inherit: true);
		if (customAttributes == null || customAttributes.Length != 1)
		{
			return false;
		}
		attribute = customAttributes[0] as SettingSqmAttribute;
		return attribute != null;
	}
}
