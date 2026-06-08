using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPIisHandler
{
	private enum MarshalIndex
	{
		Attributes,
		Length
	}

	private Dictionary<string, string> m_Attributes;

	public SPIisHandler(string name, string path, string verb, string type, string precondition)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrEmpty(path))
		{
			throw new ArgumentNullException("path");
		}
		if (string.IsNullOrEmpty(verb))
		{
			throw new ArgumentNullException("verb");
		}
		m_Attributes = new Dictionary<string, string>();
		m_Attributes["name"] = name;
		m_Attributes["path"] = path;
		m_Attributes["verb"] = verb;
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

	internal SPIisHandler(object marshaledForAdminService)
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

	internal static object MarshalForAdminService(SPIisHandler toMarshal)
	{
		if (toMarshal == null)
		{
			return null;
		}
		return new object[1] { toMarshal.m_Attributes };
	}
}
