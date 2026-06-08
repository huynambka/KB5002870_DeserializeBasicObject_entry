using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPPrefix : SPAutoSerializingObject
{
	public const int MaxPrefixLength = 55;

	[Persisted]
	private string m_Name;

	[Persisted]
	private SPPrefixType m_Type;

	private int m_hashValue;

	public string Name => m_Name;

	public SPPrefixType PrefixType => m_Type;

	internal SPPrefix(string name, SPPrefixType type)
	{
		m_Name = name;
		m_Type = type;
	}

	public SPPrefix()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		if (m_hashValue == 0)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(Name))
			{
				text = Name;
			}
			m_hashValue = (int)PrefixType ^ text.GetHashCode();
		}
		return m_hashValue;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object o)
	{
		if (o == null)
		{
			return false;
		}
		if (!(o is SPPrefix sPPrefix))
		{
			return false;
		}
		string text = Name;
		if (string.IsNullOrEmpty(text))
		{
			text = string.Empty;
		}
		string text2 = sPPrefix.Name;
		if (string.IsNullOrEmpty(text2))
		{
			text2 = string.Empty;
		}
		if (PrefixType == sPPrefix.PrefixType)
		{
			return string.Equals(text, text2, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
