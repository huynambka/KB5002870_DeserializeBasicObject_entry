using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Deployment;

internal class MetaInfoProperty
{
	private string m_String;

	private string m_Name;

	private object m_Value;

	private MetaInfoAccess m_Access;

	private MetaInfoValueType m_Type;

	private Guid m_Id;

	public string TheString
	{
		get
		{
			if (m_String == null)
			{
				m_String = string.Concat(Name, ":", MetaInfoHandler.ConvertTypeToChar(Type), MetaInfoHandler.ConvertAccessToChar(Access), "|", Value, "\r\n");
			}
			return m_String;
		}
		internal set
		{
			m_String = value;
		}
	}

	public string Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			m_Name = value;
		}
	}

	public object Value
	{
		get
		{
			return m_Value;
		}
		set
		{
			m_Value = value;
		}
	}

	public object ValueForWebProperties
	{
		get
		{
			if (Value == null)
			{
				return Value;
			}
			Type type = Value.GetType();
			if (type != typeof(string) && type != typeof(DateTime) && type != typeof(int) && type != typeof(bool))
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { Value });
			}
			if (type == typeof(string) && Type == MetaInfoValueType.Boolean)
			{
				return bool.Parse((string)Value);
			}
			return Value;
		}
	}

	public Guid Id
	{
		get
		{
			return m_Id;
		}
		set
		{
			m_Id = value;
		}
	}

	public MetaInfoValueType Type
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

	public MetaInfoAccess Access
	{
		get
		{
			return m_Access;
		}
		set
		{
			m_Access = value;
		}
	}

	public MetaInfoProperty()
	{
		Access = MetaInfoAccess.ReadWrite;
		Type = MetaInfoValueType.String;
		Id = Guid.Empty;
	}

	public MetaInfoProperty(string name, object value)
	{
		Access = MetaInfoAccess.ReadWrite;
		Id = Guid.Empty;
		Name = name;
		Type = MetaInfoHandler.ConvertObjectTypeToMataInfoType(value);
		Value = value;
	}

	public MetaInfoProperty(XmlElement element)
	{
		Name = element.GetAttribute("Name");
		if (element.HasAttribute("Access"))
		{
			Access = (MetaInfoAccess)Enum.Parse(typeof(MetaInfoAccess), element.GetAttribute("Access"));
		}
		else
		{
			Access = MetaInfoAccess.ReadWrite;
		}
		if (element.HasAttribute("Type"))
		{
			Type = (MetaInfoValueType)Enum.Parse(typeof(MetaInfoValueType), element.GetAttribute("Type"));
		}
		else
		{
			Type = MetaInfoValueType.String;
		}
		if (element.HasAttribute("Id"))
		{
			try
			{
				Id = new Guid(element.GetAttribute("Id"));
			}
			catch
			{
				Id = Guid.Empty;
			}
		}
		if (element.HasAttribute("Value"))
		{
			switch (Type)
			{
			case MetaInfoValueType.Integer:
				Value = int.Parse(element.GetAttribute("Value"), CultureInfo.InvariantCulture);
				break;
			case MetaInfoValueType.Time:
			case MetaInfoValueType.FileSystemTime:
				Value = DateTime.Parse(element.GetAttribute("Value"), CultureInfo.InvariantCulture);
				break;
			case MetaInfoValueType.Empty:
				Value = string.Empty;
				break;
			default:
				Value = element.GetAttribute("Value");
				break;
			}
		}
	}

	public MetaInfoProperty(SerializationInfoHelper infoHelper)
	{
		SerializationInfo info = infoHelper.Info;
		Name = info.GetString("Name");
		if (infoHelper.Contains("Access"))
		{
			Access = (MetaInfoAccess)Enum.Parse(typeof(MetaInfoAccess), info.GetString("Access"));
		}
		else
		{
			Access = MetaInfoAccess.ReadWrite;
		}
		if (infoHelper.Contains("Type"))
		{
			Type = (MetaInfoValueType)Enum.Parse(typeof(MetaInfoValueType), info.GetString("Type"));
		}
		else
		{
			Type = MetaInfoValueType.String;
		}
		if (infoHelper.Contains("Id"))
		{
			try
			{
				Id = new Guid(info.GetString("Id"));
			}
			catch
			{
				Id = Guid.Empty;
			}
		}
		if (!infoHelper.Contains("Value"))
		{
			return;
		}
		switch (Type)
		{
		case MetaInfoValueType.Integer:
			Value = info.GetInt32("Value");
			break;
		case MetaInfoValueType.Time:
		case MetaInfoValueType.FileSystemTime:
			try
			{
				Value = info.GetDateTime("Value");
				break;
			}
			catch (FormatException)
			{
				string text = info.GetString("Value");
				if (text.EndsWith(" -0000"))
				{
					ULS.SendTraceTag(51385927u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FormatException on DateTime Parse {0}. Trim Ending ' -0000' to avoid timezone influence.", text);
					Value = DateTime.Parse(text.Substring(0, text.Length - 6), CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal);
					break;
				}
				throw;
			}
		case MetaInfoValueType.Empty:
			Value = string.Empty;
			break;
		default:
			Value = info.GetString("Value");
			break;
		}
	}

	public void Serialize(SerializationInfo info)
	{
		if (Access != MetaInfoAccess.NoAccess)
		{
			info.AddValue("Name", Name);
			info.AddValue("Type", Type.ToString());
			info.AddValue("Access", Access.ToString());
			info.AddValue("Value", Value);
			if (Id != Guid.Empty)
			{
				info.AddValue("Id", Id);
			}
		}
	}
}
