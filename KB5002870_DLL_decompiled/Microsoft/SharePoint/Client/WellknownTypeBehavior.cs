using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Client;

internal class WellknownTypeBehavior
{
	internal static Dictionary<Type, WellknownTypeBehavior> s_wellknownTypeBehaviors;

	internal static Dictionary<string, GetObjectHandler> s_wellknownTypeGetObjectHandler;

	public GetObjectHandler GetObjectFromXmlNodeFunc;

	public WriteObjectAsJsonHandler WriteObjectAsJsonFunc;

	static WellknownTypeBehavior()
	{
		s_wellknownTypeBehaviors = new Dictionary<Type, WellknownTypeBehavior>();
		s_wellknownTypeGetObjectHandler = new Dictionary<string, GetObjectHandler>();
		WellknownTypeBehavior wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Boolean,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_Boolean
		};
		s_wellknownTypeBehaviors[typeof(bool)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["Boolean"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Char,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_Char
		};
		s_wellknownTypeBehaviors[typeof(char)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["Char"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Byte,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_Byte
		};
		s_wellknownTypeBehaviors[typeof(byte)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["Byte"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_SByte,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_SByte
		};
		s_wellknownTypeBehaviors[typeof(sbyte)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["SByte"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Int16,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_Int16
		};
		s_wellknownTypeBehaviors[typeof(short)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["Int16"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_UInt16,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_UInt16
		};
		s_wellknownTypeBehaviors[typeof(ushort)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["UInt16"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Int32,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_Int32
		};
		s_wellknownTypeBehaviors[typeof(int)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["Int32"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_UInt32,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_UInt32
		};
		s_wellknownTypeBehaviors[typeof(uint)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["UInt32"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Int64,
			WriteObjectAsJsonFunc = DataConverter.WriteAsJson_Int64
		};
		s_wellknownTypeBehaviors[typeof(long)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["Int64"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_UInt64,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_UInt64
		};
		s_wellknownTypeBehaviors[typeof(ulong)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["UInt64"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Single,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_Single
		};
		s_wellknownTypeBehaviors[typeof(float)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["Single"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Double,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_Double
		};
		s_wellknownTypeBehaviors[typeof(double)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["Double"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Decimal,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_Decimal
		};
		s_wellknownTypeBehaviors[typeof(decimal)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["Decimal"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_TimeSpan,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_TimeSpan
		};
		s_wellknownTypeBehaviors[typeof(TimeSpan)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["TimeSpan"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Uri,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_Uri
		};
		s_wellknownTypeBehaviors[typeof(Uri)] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_DateTime,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_DateTime
		};
		s_wellknownTypeBehaviors[typeof(DateTime)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["DateTime"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Guid,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_Guid
		};
		s_wellknownTypeBehaviors[typeof(Guid)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["Guid"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_String,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_String
		};
		s_wellknownTypeBehaviors[typeof(string)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["String"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_ByteArray,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_ByteArray
		};
		s_wellknownTypeBehaviors[typeof(byte[])] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["Base64Binary"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_BooleanArray,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_BooleanArray
		};
		s_wellknownTypeBehaviors[typeof(bool[])] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Int16Array,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_Int16Array
		};
		s_wellknownTypeBehaviors[typeof(short[])] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_UInt16Array,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_UInt16Array
		};
		s_wellknownTypeBehaviors[typeof(ushort[])] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Int32Array,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_Int32Array
		};
		s_wellknownTypeBehaviors[typeof(int[])] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_UInt32Array,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_UInt32Array
		};
		s_wellknownTypeBehaviors[typeof(uint[])] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Int64Array,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_Int64Array
		};
		s_wellknownTypeBehaviors[typeof(long[])] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_UInt64Array,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_UInt64Array
		};
		s_wellknownTypeBehaviors[typeof(ulong[])] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_SingleArray,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_SingleArray
		};
		s_wellknownTypeBehaviors[typeof(float[])] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_DoubleArray,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_DoubleArray
		};
		s_wellknownTypeBehaviors[typeof(double[])] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_DecimalArray,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_DecimalArray
		};
		s_wellknownTypeBehaviors[typeof(decimal[])] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_TimeSpanArray,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_TimeSpanArray
		};
		s_wellknownTypeBehaviors[typeof(TimeSpan[])] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_DateTimeArray,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_DateTimeArray
		};
		s_wellknownTypeBehaviors[typeof(DateTime[])] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_GuidArray,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_GuidArray
		};
		s_wellknownTypeBehaviors[typeof(Guid[])] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_StringArray,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_StringArray
		};
		s_wellknownTypeBehaviors[typeof(string[])] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_StringCollection,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_StringCollection
		};
		s_wellknownTypeBehaviors[typeof(StringCollection)] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_Stream,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_Stream
		};
		s_wellknownTypeBehaviors[typeof(Stream)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["Binary"] = wellknownTypeBehavior.GetObjectFromXmlNodeFunc;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_XmlElement,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_XmlElement
		};
		s_wellknownTypeBehaviors[typeof(XmlElement)] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_XElement,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_XElement
		};
		s_wellknownTypeBehaviors[typeof(XElement)] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_XmlDocument,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_XmlDocument
		};
		s_wellknownTypeBehaviors[typeof(XmlDocument)] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_XDocument,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_XDocument
		};
		s_wellknownTypeBehaviors[typeof(XDocument)] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_DataRow,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_DataRow
		};
		s_wellknownTypeBehaviors[typeof(DataRow)] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_DataRowCollection,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_DataRowCollection
		};
		s_wellknownTypeBehaviors[typeof(DataRowCollection)] = wellknownTypeBehavior;
		wellknownTypeBehavior = new WellknownTypeBehavior
		{
			GetObjectFromXmlNodeFunc = DataConverter.GetObject_DataTable,
			WriteObjectAsJsonFunc = DataConverter.WriteObject_DataTable
		};
		s_wellknownTypeBehaviors[typeof(DataTable)] = wellknownTypeBehavior;
		s_wellknownTypeGetObjectHandler["Null"] = DataConverter.GetObject_Null;
		s_wellknownTypeGetObjectHandler["Dictionary"] = DataConverter.GetObject_Dictionary;
		s_wellknownTypeGetObjectHandler["Array"] = DataConverter.GetObject_Array;
		s_wellknownTypeGetObjectHandler["Number"] = DataConverter.GetObject_Number;
		s_wellknownTypeGetObjectHandler["Unspecified"] = DataConverter.GetObject_Unspecified;
		s_wellknownTypeGetObjectHandler["Enum"] = DataConverter.GetObject_Enum;
	}
}
