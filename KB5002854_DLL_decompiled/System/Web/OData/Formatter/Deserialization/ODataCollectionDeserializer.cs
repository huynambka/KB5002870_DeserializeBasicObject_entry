using System.Collections;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Deserialization;

public class ODataCollectionDeserializer : ODataEdmTypeDeserializer
{
	private static readonly MethodInfo _castMethodInfo = typeof(Enumerable).GetMethod("Cast");

	public ODataCollectionDeserializer(ODataDeserializerProvider deserializerProvider)
		: base((ODataPayloadKind)7, deserializerProvider)
	{
	}

	public override object Read(ODataMessageReader messageReader, Type type, ODataDeserializerContext readContext)
	{
		if (messageReader == null)
		{
			throw Error.ArgumentNull("messageReader");
		}
		IEdmTypeReference edmType = readContext.GetEdmType(type);
		if (!EdmTypeSemantics.IsCollection(edmType))
		{
			throw Error.Argument("type", SRResources.ArgumentMustBeOfType, (object)(EdmTypeKind)4);
		}
		IEdmCollectionTypeReference val = EdmTypeSemantics.AsCollection(edmType);
		IEdmTypeReference val2 = ExtensionMethods.ElementType(val);
		ODataCollectionReader reader = messageReader.CreateODataCollectionReader(val2);
		return ReadInline(ReadCollection(reader), edmType, readContext);
	}

	public sealed override object ReadInline(object item, IEdmTypeReference edmType, ODataDeserializerContext readContext)
	{
		if (item == null)
		{
			return null;
		}
		if (edmType == null)
		{
			throw Error.ArgumentNull("edmType");
		}
		if (!EdmTypeSemantics.IsCollection(edmType))
		{
			throw new SerializationException(Error.Format(SRResources.TypeCannotBeDeserialized, ToTraceStringExtensionMethods.ToTraceString(edmType), typeof(ODataMediaTypeFormatter)));
		}
		IEdmCollectionTypeReference val = EdmTypeSemantics.AsCollection(edmType);
		IEdmTypeReference val2 = ExtensionMethods.ElementType(val);
		ODataCollectionValue val3 = (ODataCollectionValue)((item is ODataCollectionValue) ? item : null);
		if (val3 == null)
		{
			throw Error.Argument("item", SRResources.ArgumentMustBeOfType, typeof(ODataCollectionValue).Name);
		}
		RuntimeHelpers.EnsureSufficientExecutionStack();
		IEnumerable enumerable = ReadCollectionValue(val3, val2, readContext);
		if (enumerable != null)
		{
			if (readContext.IsUntyped && EdmTypeSemantics.IsEnum(val2))
			{
				return enumerable.ConvertToEdmObject(val);
			}
			Type clrType = EdmLibHelpers.GetClrType(val2, readContext.Model);
			return _castMethodInfo.MakeGenericMethod(clrType).Invoke(null, new object[1] { enumerable }) as IEnumerable;
		}
		return null;
	}

	public virtual IEnumerable ReadCollectionValue(ODataCollectionValue collectionValue, IEdmTypeReference elementType, ODataDeserializerContext readContext)
	{
		if (collectionValue == null)
		{
			throw Error.ArgumentNull("collectionValue");
		}
		if (elementType == null)
		{
			throw Error.ArgumentNull("elementType");
		}
		ODataEdmTypeDeserializer deserializer = base.DeserializerProvider.GetEdmTypeDeserializer(elementType);
		if (deserializer == null)
		{
			throw new SerializationException(Error.Format(SRResources.TypeCannotBeDeserialized, ExtensionMethods.FullName(elementType), typeof(ODataMediaTypeFormatter).Name));
		}
		foreach (object item in collectionValue.Items)
		{
			if (EdmTypeSemantics.IsPrimitive(elementType))
			{
				yield return item;
			}
			else
			{
				yield return deserializer.ReadInline(item, elementType, readContext);
			}
		}
	}

	internal static ODataCollectionValue ReadCollection(ODataCollectionReader reader)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between I4 and Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between I4 and Unknown
		ArrayList arrayList = new ArrayList();
		string typeName = null;
		while (reader.Read())
		{
			if (2 == (int)reader.State)
			{
				arrayList.Add(reader.Item);
			}
			else if (1 == (int)reader.State)
			{
				typeName = reader.Item.ToString();
			}
		}
		ODataCollectionValue val = new ODataCollectionValue();
		val.Items = arrayList.Cast<object>();
		val.TypeName = typeName;
		return val;
	}
}
