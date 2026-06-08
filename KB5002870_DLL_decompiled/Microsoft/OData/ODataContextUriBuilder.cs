using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.OData;

internal sealed class ODataContextUriBuilder
{
	private readonly Uri baseContextUrl;

	private readonly bool throwIfMissingInfo;

	private static readonly Dictionary<ODataPayloadKind, Action<ODataContextUrlInfo>> ValidationDictionary = new Dictionary<ODataPayloadKind, Action<ODataContextUrlInfo>>(EqualityComparer<ODataPayloadKind>.Default)
	{
		{
			ODataPayloadKind.ServiceDocument,
			null
		},
		{
			ODataPayloadKind.EntityReferenceLink,
			null
		},
		{
			ODataPayloadKind.EntityReferenceLinks,
			null
		},
		{
			ODataPayloadKind.IndividualProperty,
			ValidateResourcePath
		},
		{
			ODataPayloadKind.Collection,
			ValidateCollectionType
		},
		{
			ODataPayloadKind.Property,
			ValidateType
		},
		{
			ODataPayloadKind.Resource,
			ValidateNavigationSource
		},
		{
			ODataPayloadKind.ResourceSet,
			ValidateNavigationSource
		},
		{
			ODataPayloadKind.Delta,
			ValidateDelta
		}
	};

	private ODataContextUriBuilder(Uri baseContextUrl, bool throwIfMissingInfo)
	{
		this.baseContextUrl = baseContextUrl;
		this.throwIfMissingInfo = throwIfMissingInfo;
	}

	internal static ODataContextUriBuilder Create(Uri baseContextUrl, bool throwIfMissingInfo)
	{
		if (baseContextUrl == null && throwIfMissingInfo)
		{
			throw new ODataException(Strings.ODataOutputContext_MetadataDocumentUriMissing);
		}
		return new ODataContextUriBuilder(baseContextUrl, throwIfMissingInfo);
	}

	internal Uri BuildContextUri(ODataPayloadKind payloadKind, ODataContextUrlInfo contextInfo = null)
	{
		if (baseContextUrl == null)
		{
			return null;
		}
		if (ValidationDictionary.TryGetValue(payloadKind, out var value))
		{
			if (value != null && throwIfMissingInfo)
			{
				value(contextInfo);
			}
			return payloadKind switch
			{
				ODataPayloadKind.ServiceDocument => baseContextUrl, 
				ODataPayloadKind.EntityReferenceLink => new Uri(baseContextUrl, "#$ref"), 
				ODataPayloadKind.EntityReferenceLinks => new Uri(baseContextUrl, "#Collection($ref)"), 
				_ => CreateFromContextUrlInfo(contextInfo), 
			};
		}
		throw new ODataException(Strings.ODataContextUriBuilder_UnsupportedPayloadKind(payloadKind.ToString()));
	}

	private Uri CreateFromContextUrlInfo(ODataContextUrlInfo info)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('#');
		if (!string.IsNullOrEmpty(info.ResourcePath))
		{
			stringBuilder.Append(info.ResourcePath);
			if (info.DeltaKind == ODataDeltaKind.None)
			{
				AppendTypeCastAndQueryClause(stringBuilder, info);
			}
		}
		else if (!string.IsNullOrEmpty(info.NavigationPath))
		{
			stringBuilder.Append(info.NavigationPath);
			if (info.DeltaKind == ODataDeltaKind.None || info.DeltaKind == ODataDeltaKind.ResourceSet || info.DeltaKind == ODataDeltaKind.Resource)
			{
				AppendTypeCastAndQueryClause(stringBuilder, info);
			}
			switch (info.DeltaKind)
			{
			case ODataDeltaKind.None:
			case ODataDeltaKind.Resource:
				if (info.IncludeFragmentItemSelector)
				{
					stringBuilder.Append("/$entity");
				}
				break;
			case ODataDeltaKind.ResourceSet:
				stringBuilder.Append("/$delta");
				break;
			case ODataDeltaKind.DeletedEntry:
				stringBuilder.Append("/$deletedEntity");
				break;
			case ODataDeltaKind.Link:
				stringBuilder.Append("/$link");
				break;
			case ODataDeltaKind.DeletedLink:
				stringBuilder.Append("/$deletedLink");
				break;
			}
		}
		else
		{
			if (string.IsNullOrEmpty(info.TypeName))
			{
				return null;
			}
			stringBuilder.Append(info.TypeName);
		}
		return new Uri(baseContextUrl, stringBuilder.ToString());
	}

	private static void AppendTypeCastAndQueryClause(StringBuilder builder, ODataContextUrlInfo info)
	{
		if (!string.IsNullOrEmpty(info.TypeCast))
		{
			builder.Append('/');
			builder.Append(info.TypeCast);
		}
		if (!string.IsNullOrEmpty(info.QueryClause))
		{
			builder.Append(info.QueryClause);
		}
	}

	private static void ValidateType(ODataContextUrlInfo contextUrlInfo)
	{
		if (string.IsNullOrEmpty(contextUrlInfo.TypeName))
		{
			throw new ODataException(Strings.ODataContextUriBuilder_TypeNameMissingForProperty);
		}
	}

	private static void ValidateCollectionType(ODataContextUrlInfo contextUrlInfo)
	{
		if (string.IsNullOrEmpty(contextUrlInfo.TypeName))
		{
			throw new ODataException(Strings.ODataContextUriBuilder_TypeNameMissingForTopLevelCollection);
		}
	}

	private static void ValidateNavigationSource(ODataContextUrlInfo contextUrlInfo)
	{
		if (!contextUrlInfo.HasNavigationSourceInfo)
		{
			if (string.IsNullOrEmpty(contextUrlInfo.TypeName))
			{
				throw new ODataException(Strings.ODataContextUriBuilder_NavigationSourceOrTypeNameMissingForResourceOrResourceSet);
			}
		}
		else if ((!contextUrlInfo.IsUnknownEntitySet && string.IsNullOrEmpty(contextUrlInfo.NavigationPath)) || (contextUrlInfo.IsUnknownEntitySet && string.IsNullOrEmpty(contextUrlInfo.NavigationSource) && string.IsNullOrEmpty(contextUrlInfo.TypeName)))
		{
			throw new ODataException(Strings.ODataContextUriBuilder_NavigationSourceOrTypeNameMissingForResourceOrResourceSet);
		}
	}

	private static void ValidateResourcePath(ODataContextUrlInfo contextUrlInfo)
	{
		if (string.IsNullOrEmpty(contextUrlInfo.ResourcePath))
		{
			throw new ODataException(Strings.ODataContextUriBuilder_ODataUriMissingForIndividualProperty);
		}
	}

	private static void ValidateDelta(ODataContextUrlInfo contextUrlInfo)
	{
	}
}
