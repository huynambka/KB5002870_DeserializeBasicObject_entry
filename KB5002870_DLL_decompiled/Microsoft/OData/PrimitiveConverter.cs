using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.OData.Json;
using Microsoft.Spatial;

namespace Microsoft.OData;

internal sealed class PrimitiveConverter
{
	private static readonly IPrimitiveTypeConverter geographyTypeConverter = new GeographyTypeConverter();

	private static readonly IPrimitiveTypeConverter geometryTypeConverter = new GeometryTypeConverter();

	private static readonly PrimitiveConverter primitiveConverter = new PrimitiveConverter(new KeyValuePair<Type, IPrimitiveTypeConverter>[16]
	{
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeographyPoint), geographyTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeographyLineString), geographyTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeographyPolygon), geographyTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeographyCollection), geographyTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeographyMultiPoint), geographyTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeographyMultiLineString), geographyTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeographyMultiPolygon), geographyTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(Geography), geographyTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeometryPoint), geometryTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeometryLineString), geometryTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeometryPolygon), geometryTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeometryCollection), geometryTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeometryMultiPoint), geometryTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeometryMultiLineString), geometryTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(GeometryMultiPolygon), geometryTypeConverter),
		new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(Geometry), geometryTypeConverter)
	});

	private readonly Dictionary<Type, IPrimitiveTypeConverter> spatialPrimitiveTypeConverters;

	internal static PrimitiveConverter Instance => primitiveConverter;

	internal PrimitiveConverter(KeyValuePair<Type, IPrimitiveTypeConverter>[] spatialPrimitiveTypeConverters)
	{
		this.spatialPrimitiveTypeConverters = new Dictionary<Type, IPrimitiveTypeConverter>(EqualityComparer<Type>.Default);
		for (int i = 0; i < spatialPrimitiveTypeConverters.Length; i++)
		{
			KeyValuePair<Type, IPrimitiveTypeConverter> keyValuePair = spatialPrimitiveTypeConverters[i];
			this.spatialPrimitiveTypeConverters.Add(keyValuePair.Key, keyValuePair.Value);
		}
	}

	internal bool TryTokenizeFromXml(XmlReader reader, Type targetType, out object tokenizedPropertyValue)
	{
		tokenizedPropertyValue = null;
		if (TryGetConverter(targetType, out var primitiveTypeConverter))
		{
			tokenizedPropertyValue = primitiveTypeConverter.TokenizeFromXml(reader);
			return true;
		}
		return false;
	}

	internal bool TryWriteAtom(object instance, XmlWriter writer)
	{
		return TryWriteValue(instance, delegate(IPrimitiveTypeConverter ptc)
		{
			ptc.WriteAtom(instance, writer);
		});
	}

	internal bool TryWriteAtom(object instance, TextWriter writer)
	{
		return TryWriteValue(instance, delegate(IPrimitiveTypeConverter ptc)
		{
			ptc.WriteAtom(instance, writer);
		});
	}

	internal void WriteJsonLight(object instance, IJsonWriter jsonWriter)
	{
		Type type = instance.GetType();
		TryGetConverter(type, out var primitiveTypeConverter);
		primitiveTypeConverter.WriteJsonLight(instance, jsonWriter);
	}

	private bool TryWriteValue(object instance, Action<IPrimitiveTypeConverter> writeMethod)
	{
		Type type = instance.GetType();
		if (TryGetConverter(type, out var primitiveTypeConverter))
		{
			writeMethod(primitiveTypeConverter);
			return true;
		}
		return false;
	}

	private bool TryGetConverter(Type type, out IPrimitiveTypeConverter primitiveTypeConverter)
	{
		if (PlatformHelper.IsAssignableFrom(typeof(ISpatial), type))
		{
			KeyValuePair<Type, IPrimitiveTypeConverter> keyValuePair = new KeyValuePair<Type, IPrimitiveTypeConverter>(typeof(object), null);
			foreach (KeyValuePair<Type, IPrimitiveTypeConverter> spatialPrimitiveTypeConverter in spatialPrimitiveTypeConverters)
			{
				if (PlatformHelper.IsAssignableFrom(spatialPrimitiveTypeConverter.Key, type) && PlatformHelper.IsAssignableFrom(keyValuePair.Key, spatialPrimitiveTypeConverter.Key))
				{
					keyValuePair = spatialPrimitiveTypeConverter;
				}
			}
			primitiveTypeConverter = keyValuePair.Value;
			return keyValuePair.Value != null;
		}
		primitiveTypeConverter = null;
		return false;
	}
}
