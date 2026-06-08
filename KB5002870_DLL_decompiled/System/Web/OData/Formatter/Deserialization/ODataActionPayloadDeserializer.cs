using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Web.Http;
using System.Web.OData.Properties;
using System.Web.OData.Routing;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Formatter.Deserialization;

public class ODataActionPayloadDeserializer : ODataDeserializer
{
	private static readonly MethodInfo _castMethodInfo = typeof(Enumerable).GetMethod("Cast");

	public ODataDeserializerProvider DeserializerProvider { get; private set; }

	public ODataActionPayloadDeserializer(ODataDeserializerProvider deserializerProvider)
		: base((ODataPayloadKind)12)
	{
		if (deserializerProvider == null)
		{
			throw Error.ArgumentNull("deserializerProvider");
		}
		DeserializerProvider = deserializerProvider;
	}

	public override object Read(ODataMessageReader messageReader, Type type, ODataDeserializerContext readContext)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected I4, but got Unknown
		if (messageReader == null)
		{
			throw Error.ArgumentNull("messageReader");
		}
		IEdmAction action = GetAction(readContext);
		Dictionary<string, object> dictionary = ((!(type == typeof(ODataActionParameters))) ? ((Dictionary<string, object>)new ODataUntypedActionParameters(action)) : ((Dictionary<string, object>)new ODataActionParameters()));
		ODataParameterReader val = messageReader.CreateODataParameterReader((IEdmOperation)(object)action);
		while (val.Read())
		{
			string parameterName = null;
			IEdmOperationParameter val2 = null;
			ODataParameterReaderState state = val.State;
			switch (state - 1)
			{
			case 0:
			{
				parameterName = val.Name;
				val2 = ((IEdmOperation)action).Parameters.SingleOrDefault((IEdmOperationParameter p) => ((IEdmNamedElement)p).Name == parameterName);
				if (EdmTypeSemantics.IsPrimitive(val2.Type))
				{
					dictionary[parameterName] = val.Value;
					break;
				}
				ODataEdmTypeDeserializer edmTypeDeserializer = DeserializerProvider.GetEdmTypeDeserializer(val2.Type);
				dictionary[parameterName] = edmTypeDeserializer.ReadInline(val.Value, val2.Type, readContext);
				break;
			}
			case 1:
			{
				parameterName = val.Name;
				val2 = ((IEdmOperation)action).Parameters.SingleOrDefault((IEdmOperationParameter p) => ((IEdmNamedElement)p).Name == parameterName);
				IEdmTypeReference type3 = val2.Type;
				IEdmCollectionTypeReference edmType = (IEdmCollectionTypeReference)(object)((type3 is IEdmCollectionTypeReference) ? type3 : null);
				ODataCollectionValue item2 = ODataCollectionDeserializer.ReadCollection(val.CreateCollectionReader());
				ODataCollectionDeserializer oDataCollectionDeserializer = (ODataCollectionDeserializer)DeserializerProvider.GetEdmTypeDeserializer((IEdmTypeReference)(object)edmType);
				dictionary[parameterName] = oDataCollectionDeserializer.ReadInline(item2, (IEdmTypeReference)(object)edmType, readContext);
				break;
			}
			case 4:
			{
				parameterName = val.Name;
				val2 = ((IEdmOperation)action).Parameters.SingleOrDefault((IEdmOperationParameter p) => ((IEdmNamedElement)p).Name == parameterName);
				ODataReader reader2 = val.CreateResourceReader();
				object item3 = reader2.ReadResourceOrResourceSet();
				ODataResourceDeserializer oDataResourceDeserializer = (ODataResourceDeserializer)DeserializerProvider.GetEdmTypeDeserializer(val2.Type);
				dictionary[parameterName] = oDataResourceDeserializer.ReadInline(item3, val2.Type, readContext);
				break;
			}
			case 5:
			{
				parameterName = val.Name;
				val2 = ((IEdmOperation)action).Parameters.SingleOrDefault((IEdmOperationParameter p) => ((IEdmNamedElement)p).Name == parameterName);
				IEdmTypeReference type2 = val2.Type;
				IEdmCollectionTypeReference val3 = (IEdmCollectionTypeReference)(object)((type2 is IEdmCollectionTypeReference) ? type2 : null);
				ODataReader reader = val.CreateResourceSetReader();
				object item = reader.ReadResourceOrResourceSet();
				ODataResourceSetDeserializer oDataResourceSetDeserializer = (ODataResourceSetDeserializer)DeserializerProvider.GetEdmTypeDeserializer((IEdmTypeReference)(object)val3);
				object obj = oDataResourceSetDeserializer.ReadInline(item, (IEdmTypeReference)(object)val3, readContext);
				IEdmTypeReference edmTypeReference = ExtensionMethods.ElementType(val3);
				if (obj is IEnumerable enumerable)
				{
					if (readContext.IsUntyped)
					{
						dictionary[parameterName] = enumerable.ConvertToEdmObject(val3);
						break;
					}
					Type clrType = EdmLibHelpers.GetClrType(edmTypeReference, readContext.Model);
					IEnumerable value = _castMethodInfo.MakeGenericMethod(clrType).Invoke(null, new object[1] { obj }) as IEnumerable;
					dictionary[parameterName] = value;
				}
				break;
			}
			}
		}
		return dictionary;
	}

	internal static IEdmAction GetAction(ODataDeserializerContext readContext)
	{
		if (readContext == null)
		{
			throw Error.ArgumentNull("readContext");
		}
		ODataPath path = readContext.Path;
		if (path == null || path.Segments.Count == 0)
		{
			throw new SerializationException(SRResources.ODataPathMissing);
		}
		IEdmAction val = null;
		if (path.PathTemplate == "~/unboundaction")
		{
			ODataPathSegment obj = path.Segments.Last();
			OperationImportSegment val2 = (OperationImportSegment)(object)((obj is OperationImportSegment) ? obj : null);
			if (val2 != null)
			{
				IEdmOperationImport obj2 = val2.OperationImports.First();
				IEdmActionImport val3 = (IEdmActionImport)(object)((obj2 is IEdmActionImport) ? obj2 : null);
				if (val3 != null)
				{
					val = val3.Action;
				}
			}
		}
		else
		{
			ODataPathSegment obj3 = path.Segments.Last();
			OperationSegment val4 = (OperationSegment)(object)((obj3 is OperationSegment) ? obj3 : null);
			if (val4 != null)
			{
				IEdmOperation obj4 = val4.Operations.First();
				val = (IEdmAction)(object)((obj4 is IEdmAction) ? obj4 : null);
			}
		}
		if (val == null)
		{
			string message = Error.Format(SRResources.RequestNotActionInvocation, path.ToString());
			throw new SerializationException(message);
		}
		return val;
	}
}
