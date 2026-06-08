using System.Data.Linq;
using System.Web.Http;
using System.Web.OData.Properties;
using System.Xml.Linq;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Serialization;

public class ODataPrimitiveSerializer : ODataEdmTypeSerializer
{
	public ODataPrimitiveSerializer()
		: base((ODataPayloadKind)2)
	{
	}

	public override void WriteObject(object graph, Type type, ODataMessageWriter messageWriter, ODataSerializerContext writeContext)
	{
		if (messageWriter == null)
		{
			throw Error.ArgumentNull("messageWriter");
		}
		if (writeContext == null)
		{
			throw Error.ArgumentNull("writeContext");
		}
		if (writeContext.RootElementName == null)
		{
			throw Error.Argument("writeContext", SRResources.RootElementNameMissing, typeof(ODataSerializerContext).Name);
		}
		IEdmTypeReference edmType = writeContext.GetEdmType(graph, type);
		messageWriter.WriteProperty(CreateProperty(graph, edmType, writeContext.RootElementName, writeContext));
	}

	public sealed override ODataValue CreateODataValue(object graph, IEdmTypeReference expectedType, ODataSerializerContext writeContext)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		if (!EdmTypeSemantics.IsPrimitive(expectedType))
		{
			throw Error.InvalidOperation(SRResources.CannotWriteType, typeof(ODataPrimitiveSerializer), ExtensionMethods.FullName(expectedType));
		}
		ODataPrimitiveValue val = CreateODataPrimitiveValue(graph, EdmTypeSemantics.AsPrimitive(expectedType), writeContext);
		if (val == null)
		{
			return (ODataValue)new ODataNullValue();
		}
		return (ODataValue)(object)val;
	}

	public virtual ODataPrimitiveValue CreateODataPrimitiveValue(object graph, IEdmPrimitiveTypeReference primitiveType, ODataSerializerContext writeContext)
	{
		return CreatePrimitive(graph, primitiveType, writeContext);
	}

	internal static void AddTypeNameAnnotationAsNeeded(ODataPrimitiveValue primitive, IEdmPrimitiveTypeReference primitiveType, ODataMetadataLevel metadataLevel)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		object value = primitive.Value;
		string text = null;
		if (!ShouldSuppressTypeNameSerialization(value, metadataLevel))
		{
			text = ExtensionMethods.FullName((IEdmTypeReference)(object)primitiveType);
		}
		((ODataAnnotatable)primitive).TypeAnnotation = new ODataTypeAnnotation(text);
	}

	internal static ODataPrimitiveValue CreatePrimitive(object value, IEdmPrimitiveTypeReference primitiveType, ODataSerializerContext writeContext)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (value == null)
		{
			return null;
		}
		object obj = ConvertPrimitiveValue(value, primitiveType);
		ODataPrimitiveValue val = new ODataPrimitiveValue(obj);
		if (writeContext != null)
		{
			AddTypeNameAnnotationAsNeeded(val, primitiveType, writeContext.MetadataLevel);
		}
		return val;
	}

	internal static object ConvertPrimitiveValue(object value, IEdmPrimitiveTypeReference primitiveType)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (value == null)
		{
			return null;
		}
		Type type = value.GetType();
		if (primitiveType != null && EdmTypeSemantics.IsDate((IEdmTypeReference)(object)primitiveType) && TypeHelper.IsDateTime(type))
		{
			Date val = Date.op_Implicit((DateTime)value);
			return val;
		}
		if (primitiveType != null && EdmTypeSemantics.IsTimeOfDay((IEdmTypeReference)(object)primitiveType) && TypeHelper.IsTimeSpan(type))
		{
			TimeOfDay val2 = TimeOfDay.op_Implicit((TimeSpan)value);
			return val2;
		}
		return ConvertUnsupportedPrimitives(value);
	}

	internal static object ConvertUnsupportedPrimitives(object value)
	{
		if (value != null)
		{
			Type type = value.GetType();
			switch (Type.GetTypeCode(type))
			{
			case TypeCode.Char:
				return new string((char)value, 1);
			case TypeCode.UInt16:
				return (int)(ushort)value;
			case TypeCode.UInt32:
				return (long)(uint)value;
			case TypeCode.UInt64:
				return checked((long)(ulong)value);
			case TypeCode.DateTime:
			{
				DateTime dateTime = (DateTime)value;
				TimeZoneInfo timeZone = TimeZoneInfoHelper.TimeZone;
				TimeSpan utcOffset = timeZone.GetUtcOffset(dateTime);
				if (utcOffset >= TimeSpan.Zero)
				{
					if (dateTime <= DateTime.MinValue + utcOffset)
					{
						return DateTimeOffset.MinValue;
					}
				}
				else if (dateTime >= DateTime.MaxValue + utcOffset)
				{
					return DateTimeOffset.MaxValue;
				}
				if (dateTime.Kind == DateTimeKind.Local)
				{
					TimeZoneInfo local = TimeZoneInfo.Local;
					TimeSpan utcOffset2 = local.GetUtcOffset(dateTime);
					if (utcOffset2 < TimeSpan.Zero)
					{
						if (dateTime >= DateTime.MaxValue + utcOffset2)
						{
							return DateTimeOffset.MaxValue;
						}
					}
					else if (dateTime <= DateTime.MinValue + utcOffset2)
					{
						return DateTimeOffset.MinValue;
					}
					return TimeZoneInfo.ConvertTime(new DateTimeOffset(dateTime), timeZone);
				}
				if (dateTime.Kind == DateTimeKind.Utc)
				{
					return TimeZoneInfo.ConvertTime(new DateTimeOffset(dateTime), timeZone);
				}
				return new DateTimeOffset(dateTime, timeZone.GetUtcOffset(dateTime));
			}
			}
			if (type == typeof(char[]))
			{
				return new string(value as char[]);
			}
			if (type == typeof(XElement))
			{
				return ((XElement)value).ToString();
			}
			if (type == typeof(Binary))
			{
				return ((Binary)value).ToArray();
			}
		}
		return value;
	}

	internal static bool CanTypeBeInferredInJson(object value)
	{
		switch (Type.GetTypeCode(value.GetType()))
		{
		case TypeCode.Boolean:
		case TypeCode.Int32:
		case TypeCode.String:
			return true;
		case TypeCode.Double:
		{
			double d = (double)value;
			if (double.IsNaN(d) || double.IsInfinity(d))
			{
				return false;
			}
			return true;
		}
		default:
			return false;
		}
	}

	internal static bool ShouldSuppressTypeNameSerialization(object value, ODataMetadataLevel metadataLevel)
	{
		if (metadataLevel != ODataMetadataLevel.FullMetadata)
		{
			return true;
		}
		return CanTypeBeInferredInJson(value);
	}
}
