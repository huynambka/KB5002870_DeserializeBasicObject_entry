using System;
using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSType
{
	private RDMSDBType type;

	private int size = -1;

	private int precision = -1;

	private int scale = -1;

	public RDMSDBType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	public int Size
	{
		get
		{
			return size;
		}
		set
		{
			size = value;
		}
	}

	public int Precision
	{
		get
		{
			return precision;
		}
		set
		{
			precision = value;
		}
	}

	public int Scale
	{
		get
		{
			return scale;
		}
		set
		{
			scale = value;
		}
	}

	public RDMSType(RDMSDBType type)
	{
		this.type = type;
	}

	public RDMSType(Type type)
	{
		this.type = ConvertSystemTypeToRDMSDBType(type);
	}

	public XmlNode GetXmlNode(XmlDocument xmlDoc)
	{
		XmlNode xmlNode = xmlDoc.CreateElement("Type");
		xmlNode.InnerText = type.ToString();
		if (size != -1)
		{
			XmlNode xmlNode2 = xmlDoc.CreateElement("Size");
			xmlNode2.InnerText = size.ToString();
			xmlNode.AppendChild(xmlNode2);
		}
		if (precision != -1)
		{
			XmlNode xmlNode3 = xmlDoc.CreateElement("Precision");
			xmlNode3.InnerText = precision.ToString();
			xmlNode.AppendChild(xmlNode3);
		}
		if (scale != -1)
		{
			XmlNode xmlNode4 = xmlDoc.CreateElement("Scale");
			xmlNode4.InnerText = scale.ToString();
			xmlNode.AppendChild(xmlNode4);
		}
		return xmlNode;
	}

	private RDMSDBType ConvertSystemTypeToRDMSDBType(Type systemType)
	{
		if (systemType == typeof(byte[]))
		{
			return RDMSDBType.DBTYPE_ByteArray;
		}
		if (systemType == typeof(bool))
		{
			return RDMSDBType.DBTYPE_BOOL;
		}
		if (systemType == typeof(string))
		{
			return RDMSDBType.DBTYPE_BSTR;
		}
		if (systemType == typeof(DateTime))
		{
			return RDMSDBType.DBTYPE_DBTIMESTAMP;
		}
		if (systemType == typeof(decimal))
		{
			return RDMSDBType.DBTYPE_DECIMAL;
		}
		if (systemType == typeof(sbyte))
		{
			return RDMSDBType.DBTYPE_I1;
		}
		if (systemType == typeof(short))
		{
			return RDMSDBType.DBTYPE_I2;
		}
		if (systemType == typeof(int))
		{
			return RDMSDBType.DBTYPE_I4;
		}
		if (systemType == typeof(long))
		{
			return RDMSDBType.DBTYPE_I8;
		}
		if (systemType == typeof(byte))
		{
			return RDMSDBType.DBTYPE_I1;
		}
		if (systemType == typeof(ushort))
		{
			return RDMSDBType.DBTYPE_UI2;
		}
		if (systemType == typeof(uint))
		{
			return RDMSDBType.DBTYPE_I4;
		}
		if (systemType == typeof(ulong))
		{
			return RDMSDBType.DBTYPE_I8;
		}
		if (systemType == typeof(float))
		{
			return RDMSDBType.DBTYPE_R4;
		}
		if (systemType == typeof(double))
		{
			return RDMSDBType.DBTYPE_R8;
		}
		if (systemType == typeof(Guid))
		{
			return RDMSDBType.DBTYPE_GUID;
		}
		if (systemType == typeof(object))
		{
			return RDMSDBType.DBTYPE_VARIANT;
		}
		throw new ApplicationException(StorageSR.SystemTypeNotSupported(systemType.Name));
	}
}
