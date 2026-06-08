using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("2BE8CC87-138D-4A5F-96A7-A842D6364FA4")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWebConfigModification : SPAutoSerializingObject
{
	public enum SPWebConfigModificationType
	{
		EnsureChildNode,
		EnsureAttribute,
		EnsureSection
	}

	[Persisted]
	private string m_Name;

	[Persisted]
	private uint m_Sequence = 65536u;

	[Persisted]
	private string m_XPath;

	[Persisted]
	private string m_Owner = string.Empty;

	[Persisted]
	private string m_Value = string.Empty;

	[Persisted]
	private SPWebConfigModificationType m_Type;

	[Persisted]
	internal string m_PreviousAttrValue = string.Empty;

	public string Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(SPResource.GetString("WebConfigEmptyValue", "Name"));
			}
			m_Name = value;
		}
	}

	public string Path
	{
		get
		{
			return m_XPath;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(SPResource.GetString("WebConfigEmptyValue", "Path"));
			}
			m_XPath = value;
		}
	}

	public uint Sequence
	{
		get
		{
			return m_Sequence;
		}
		set
		{
			m_Sequence = value;
		}
	}

	public string Owner
	{
		get
		{
			return m_Owner;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			m_Owner = value;
		}
	}

	public string Value
	{
		get
		{
			return m_Value;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.Length == 0 && Type != SPWebConfigModificationType.EnsureChildNode)
			{
				throw new ArgumentException(SPResource.GetString("WebConfigEmptyValue", "Value"));
			}
			m_Value = value;
		}
	}

	public SPWebConfigModificationType Type
	{
		get
		{
			return m_Type;
		}
		set
		{
			m_Type = value;
		}
	}

	internal string PreviousAttrValue
	{
		get
		{
			return m_PreviousAttrValue;
		}
		set
		{
			if (value != null)
			{
				m_PreviousAttrValue = value;
			}
		}
	}

	public SPWebConfigModification()
	{
	}

	public SPWebConfigModification(string name, string xpath)
	{
		Name = name;
		Path = xpath;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		if (obj is SPWebConfigModification sPWebConfigModification && Name.Equals(sPWebConfigModification.Name) && Path.Equals(sPWebConfigModification.Path) && Value.Equals(sPWebConfigModification.Value) && Type.Equals(sPWebConfigModification.Type) && Owner.Equals(sPWebConfigModification.Owner))
		{
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		string text = Name + Path;
		return text.GetHashCode();
	}
}
