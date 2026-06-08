using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPIisModule
{
	private enum MarshalIndex
	{
		Attributes,
		Length
	}

	private Dictionary<string, string> m_Attributes;

	public SPIisModule(string name, string type, string precondition)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		m_Attributes = new Dictionary<string, string>();
		m_Attributes["name"] = name;
		if (type != null)
		{
			m_Attributes["type"] = type;
		}
		if (precondition != null)
		{
			m_Attributes["preCondition"] = precondition;
		}
	}

	public IEnumerable<string> GetAttributeNames()
	{
		return m_Attributes.Keys;
	}

	public string GetAttributeValue(string name)
	{
		return m_Attributes[name];
	}

	internal SPIisModule(object marshaledForAdminService)
	{
		if (marshaledForAdminService == null)
		{
			throw new ArgumentNullException("marshaledForAdminService");
		}
		object[] array = (object[])marshaledForAdminService;
		if (array == null || array.Length != 1)
		{
			throw new ArgumentOutOfRangeException("marshaledForAdminService");
		}
		m_Attributes = (Dictionary<string, string>)array[0];
	}

	internal static object MarshalForAdminService(SPIisModule toMarshal)
	{
		if (toMarshal == null)
		{
			return null;
		}
		return new object[1] { toMarshal.m_Attributes };
	}
}
