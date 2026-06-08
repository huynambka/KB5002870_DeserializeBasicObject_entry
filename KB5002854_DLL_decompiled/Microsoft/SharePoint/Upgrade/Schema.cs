using System;
using System.Globalization;
using System.Reflection;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class Schema
{
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class PropertyAttribute : Attribute
	{
	}

	public enum SetType
	{
		Same,
		Super,
		Sub
	}

	private SPLog m_log;

	protected Schema m_schParent;

	protected string m_strName;

	private string m_strFullName;

	private EquatableDictionary<string, PropertyInfo> m_dictProperties;

	private SetType m_set;

	public SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType().Name);
			}
			return m_log;
		}
	}

	private EquatableDictionary<string, PropertyInfo> Properties
	{
		get
		{
			if (m_dictProperties == null)
			{
				m_dictProperties = new EquatableDictionary<string, PropertyInfo>(this);
				BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
				PropertyInfo[] properties = GetType().GetProperties(bindingAttr);
				PropertyInfo[] array = properties;
				foreach (PropertyInfo propertyInfo in array)
				{
					if (Attribute.GetCustomAttribute(propertyInfo, typeof(PropertyAttribute), inherit: true) != null)
					{
						m_dictProperties.Add(propertyInfo.Name, propertyInfo);
					}
				}
			}
			return m_dictProperties;
		}
	}

	public virtual string Name => m_strName;

	public virtual string FullName
	{
		get
		{
			if (m_strFullName == null)
			{
				string text = ((m_schParent != null) ? (m_schParent.FullName + ".") : string.Empty);
				m_strFullName = string.Format(CultureInfo.InvariantCulture, "{0}[{1}]", new object[2] { text, Name });
			}
			return m_strFullName;
		}
	}

	public SetType Set
	{
		get
		{
			return m_set;
		}
		set
		{
			m_set = value;
		}
	}

	public Schema(string strName)
		: this(strName, null)
	{
	}

	public Schema(string strName, Schema sch)
	{
		m_strName = strName;
		m_schParent = sch;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!obj.GetType().Equals(GetType()))
		{
			throw new ArgumentException();
		}
		return Properties.Equals((obj as Schema).Properties);
	}

	public override int GetHashCode()
	{
		throw new NotImplementedException();
	}
}
