using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal static class ODataUtilsInternal
{
	internal static void SetODataVersion(ODataMessage message, ODataMessageWriterSettings settings)
	{
		string headerValue = ODataUtils.ODataVersionToString(settings.Version.Value);
		message.SetHeader("OData-Version", headerValue);
	}

	internal static ODataVersion GetODataVersion(ODataMessage message, ODataVersion defaultVersion)
	{
		string header = message.GetHeader("OData-Version");
		string text = header;
		if (!string.IsNullOrEmpty(text))
		{
			return ODataUtils.StringToODataVersion(text);
		}
		return defaultVersion;
	}

	internal static bool IsPayloadKindSupported(ODataPayloadKind payloadKind, bool inRequest)
	{
		switch (payloadKind)
		{
		case ODataPayloadKind.Resource:
		case ODataPayloadKind.Property:
		case ODataPayloadKind.EntityReferenceLink:
		case ODataPayloadKind.Value:
		case ODataPayloadKind.BinaryValue:
		case ODataPayloadKind.Batch:
			return true;
		case ODataPayloadKind.ResourceSet:
		case ODataPayloadKind.EntityReferenceLinks:
		case ODataPayloadKind.Collection:
		case ODataPayloadKind.ServiceDocument:
		case ODataPayloadKind.MetadataDocument:
		case ODataPayloadKind.Error:
		case ODataPayloadKind.IndividualProperty:
		case ODataPayloadKind.Delta:
		case ODataPayloadKind.Asynchronous:
			return !inRequest;
		case ODataPayloadKind.Parameter:
			return inRequest;
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataUtilsInternal_IsPayloadKindSupported_UnreachableCodePath));
		}
	}

	internal static IEnumerable<T> ConcatEnumerables<T>(IEnumerable<T> enumerable1, IEnumerable<T> enumerable2)
	{
		if (enumerable1 == null)
		{
			return enumerable2;
		}
		if (enumerable2 == null)
		{
			return enumerable1;
		}
		return enumerable1.Concat(enumerable2);
	}

	internal static bool IsNullable(this IEdmTypeReference type)
	{
		if (type != null)
		{
			return type.IsNullable;
		}
		return true;
	}
}
