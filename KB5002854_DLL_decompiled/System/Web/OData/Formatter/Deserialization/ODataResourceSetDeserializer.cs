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

public class ODataResourceSetDeserializer : ODataEdmTypeDeserializer
{
	private static readonly MethodInfo CastMethodInfo = typeof(Enumerable).GetMethod("Cast");

	public ODataResourceSetDeserializer(ODataDeserializerProvider deserializerProvider)
		: base((ODataPayloadKind)0, deserializerProvider)
	{
	}

	public override object Read(ODataMessageReader messageReader, Type type, ODataDeserializerContext readContext)
	{
		if (messageReader == null)
		{
			throw Error.ArgumentNull("messageReader");
		}
		IEdmTypeReference edmType = readContext.GetEdmType(type);
		if (!EdmTypeSemantics.IsCollection(edmType) || !EdmTypeSemantics.IsStructured(ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(edmType))))
		{
			throw Error.Argument("edmType", SRResources.ArgumentMustBeOfType, string.Concat((object)(EdmTypeKind)3, " or ", (object)(EdmTypeKind)2));
		}
		ODataReader reader = messageReader.CreateODataResourceSetReader();
		object item = reader.ReadResourceOrResourceSet();
		return ReadInline(item, edmType, readContext);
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
		if (!EdmTypeSemantics.IsCollection(edmType) || !EdmTypeSemantics.IsStructured(ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(edmType))))
		{
			throw Error.Argument("edmType", SRResources.TypeMustBeResourceSet, ToTraceStringExtensionMethods.ToTraceString(edmType));
		}
		if (!(item is ODataResourceSetWrapper resourceSet))
		{
			throw Error.Argument("item", SRResources.ArgumentMustBeOfType, typeof(ODataResourceSetWrapper).Name);
		}
		RuntimeHelpers.EnsureSufficientExecutionStack();
		IEdmStructuredTypeReference val = EdmTypeSemantics.AsStructured(ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(edmType)));
		IEnumerable enumerable = ReadResourceSet(resourceSet, val, readContext);
		if (enumerable != null && EdmTypeSemantics.IsComplex((IEdmTypeReference)(object)val))
		{
			if (readContext.IsUntyped)
			{
				EdmComplexObjectCollection edmComplexObjectCollection = new EdmComplexObjectCollection(EdmTypeSemantics.AsCollection(edmType));
				{
					foreach (EdmComplexObject item2 in enumerable)
					{
						edmComplexObjectCollection.Add(item2);
					}
					return edmComplexObjectCollection;
				}
			}
			Type clrType = EdmLibHelpers.GetClrType((IEdmTypeReference)(object)val, readContext.Model);
			return CastMethodInfo.MakeGenericMethod(clrType).Invoke(null, new object[1] { enumerable }) as IEnumerable;
		}
		return enumerable;
	}

	public virtual IEnumerable ReadResourceSet(ODataResourceSetWrapper resourceSet, IEdmStructuredTypeReference elementType, ODataDeserializerContext readContext)
	{
		ODataEdmTypeDeserializer deserializer = base.DeserializerProvider.GetEdmTypeDeserializer((IEdmTypeReference)(object)elementType);
		if (deserializer == null)
		{
			throw new SerializationException(Error.Format(SRResources.TypeCannotBeDeserialized, ExtensionMethods.FullName((IEdmTypeReference)(object)elementType), typeof(ODataMediaTypeFormatter).Name));
		}
		foreach (ODataResourceWrapper resourceWrapper in resourceSet.Resources)
		{
			yield return deserializer.ReadInline(resourceWrapper, (IEdmTypeReference)(object)elementType, readContext);
		}
	}
}
