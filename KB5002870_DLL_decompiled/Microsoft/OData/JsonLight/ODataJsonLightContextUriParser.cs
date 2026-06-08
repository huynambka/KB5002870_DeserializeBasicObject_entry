using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;
using Microsoft.OData.UriParser;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightContextUriParser
{
	private static readonly Regex KeyPattern = new Regex("^(?:-{0,1}\\d+?|\\w*'.+?'|[A-F0-9]{8}(?:-[A-F0-9]{4}){3}-[A-F0-9]{12}|.+?=.+?)$", RegexOptions.IgnoreCase);

	private readonly IEdmModel model;

	private readonly ODataJsonLightContextUriParseResult parseResult;

	private ODataJsonLightContextUriParser(IEdmModel model, Uri contextUriFromPayload)
	{
		if (!model.IsUserModel())
		{
			throw new ODataException(Strings.ODataJsonLightContextUriParser_NoModel);
		}
		this.model = model;
		parseResult = new ODataJsonLightContextUriParseResult(contextUriFromPayload);
	}

	internal static ODataJsonLightContextUriParseResult Parse(IEdmModel model, string contextUriFromPayload, ODataPayloadKind payloadKind, Func<IEdmType, string, IEdmType> clientCustomTypeResolver, bool needParseFragment)
	{
		if (contextUriFromPayload == null)
		{
			throw new ODataException(Strings.ODataJsonLightContextUriParser_NullMetadataDocumentUri);
		}
		if (!Uri.TryCreate(contextUriFromPayload, UriKind.Absolute, out var result))
		{
			throw new ODataException(Strings.ODataJsonLightContextUriParser_TopLevelContextUrlShouldBeAbsolute(contextUriFromPayload));
		}
		ODataJsonLightContextUriParser oDataJsonLightContextUriParser = new ODataJsonLightContextUriParser(model, result);
		oDataJsonLightContextUriParser.TokenizeContextUri();
		if (needParseFragment)
		{
			oDataJsonLightContextUriParser.ParseContextUri(payloadKind, clientCustomTypeResolver);
		}
		return oDataJsonLightContextUriParser.parseResult;
	}

	private static string ExtractSelectQueryOption(string fragment)
	{
		return fragment;
	}

	private void TokenizeContextUri()
	{
		Uri contextUri = parseResult.ContextUri;
		UriBuilder uriBuilder = new UriBuilder(contextUri);
		uriBuilder.Fragment = null;
		UriBuilder uriBuilder2 = uriBuilder;
		parseResult.MetadataDocumentUri = uriBuilder2.Uri;
		parseResult.Fragment = contextUri.GetComponents(UriComponents.Fragment, UriFormat.Unescaped);
	}

	private void ParseContextUri(ODataPayloadKind expectedPayloadKind, Func<IEdmType, string, IEdmType> clientCustomTypeResolver)
	{
		bool isUndeclared = false;
		ODataPayloadKind oDataPayloadKind = ParseContextUriFragment(parseResult.Fragment, clientCustomTypeResolver, out isUndeclared);
		bool flag = oDataPayloadKind == expectedPayloadKind || expectedPayloadKind == ODataPayloadKind.Unsupported;
		if (oDataPayloadKind == ODataPayloadKind.ResourceSet && parseResult.EdmType.IsODataComplexTypeKind())
		{
			parseResult.DetectedPayloadKinds = new ODataPayloadKind[3]
			{
				ODataPayloadKind.ResourceSet,
				ODataPayloadKind.Property,
				ODataPayloadKind.Collection
			};
			if (expectedPayloadKind == ODataPayloadKind.Property || expectedPayloadKind == ODataPayloadKind.Collection)
			{
				flag = true;
			}
		}
		else if (oDataPayloadKind == ODataPayloadKind.Resource && parseResult.EdmType.IsODataComplexTypeKind())
		{
			parseResult.DetectedPayloadKinds = new ODataPayloadKind[2]
			{
				ODataPayloadKind.Resource,
				ODataPayloadKind.Property
			};
			if (expectedPayloadKind == ODataPayloadKind.Property)
			{
				flag = true;
			}
		}
		else if (oDataPayloadKind == ODataPayloadKind.Collection)
		{
			parseResult.DetectedPayloadKinds = new ODataPayloadKind[2]
			{
				ODataPayloadKind.Collection,
				ODataPayloadKind.Property
			};
			if (expectedPayloadKind == ODataPayloadKind.Property)
			{
				flag = true;
			}
		}
		else if (oDataPayloadKind == ODataPayloadKind.Resource)
		{
			parseResult.DetectedPayloadKinds = new ODataPayloadKind[2]
			{
				ODataPayloadKind.Resource,
				ODataPayloadKind.Delta
			};
			if (expectedPayloadKind == ODataPayloadKind.Delta)
			{
				parseResult.DeltaKind = ODataDeltaKind.Resource;
				flag = true;
			}
		}
		else if (oDataPayloadKind == ODataPayloadKind.Property && isUndeclared && (expectedPayloadKind == ODataPayloadKind.Resource || expectedPayloadKind == ODataPayloadKind.ResourceSet))
		{
			parseResult.DetectedPayloadKinds = new ODataPayloadKind[2]
			{
				expectedPayloadKind,
				ODataPayloadKind.Property
			};
			flag = true;
		}
		else
		{
			parseResult.DetectedPayloadKinds = new ODataPayloadKind[1] { oDataPayloadKind };
		}
		if (!flag)
		{
			throw new ODataException(Strings.ODataJsonLightContextUriParser_ContextUriDoesNotMatchExpectedPayloadKind(UriUtils.UriToString(parseResult.ContextUri), expectedPayloadKind.ToString()));
		}
		string selectQueryOption = parseResult.SelectQueryOption;
		if (selectQueryOption != null && oDataPayloadKind != ODataPayloadKind.ResourceSet && oDataPayloadKind != ODataPayloadKind.Resource && oDataPayloadKind != ODataPayloadKind.Delta)
		{
			throw new ODataException(Strings.ODataJsonLightContextUriParser_InvalidPayloadKindWithSelectQueryOption(expectedPayloadKind.ToString()));
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502", Justification = "Will be moving to non case statements later, no point in investing in reducing this now")]
	private ODataPayloadKind ParseContextUriFragment(string fragment, Func<IEdmType, string, IEdmType> clientCustomTypeResolver, out bool isUndeclared)
	{
		bool flag = false;
		ODataDeltaKind oDataDeltaKind = ODataDeltaKind.None;
		isUndeclared = false;
		if (fragment.EndsWith("/$entity", StringComparison.Ordinal))
		{
			flag = true;
			fragment = fragment.Substring(0, fragment.Length - "/$entity".Length);
		}
		else if (fragment.EndsWith("/$delta", StringComparison.Ordinal))
		{
			oDataDeltaKind = ODataDeltaKind.ResourceSet;
			fragment = fragment.Substring(0, fragment.Length - "/$delta".Length);
		}
		else if (fragment.EndsWith("/$deletedEntity", StringComparison.Ordinal))
		{
			oDataDeltaKind = ODataDeltaKind.DeletedEntry;
			fragment = fragment.Substring(0, fragment.Length - "/$deletedEntity".Length);
		}
		else if (fragment.EndsWith("/$link", StringComparison.Ordinal))
		{
			oDataDeltaKind = ODataDeltaKind.Link;
			fragment = fragment.Substring(0, fragment.Length - "/$link".Length);
		}
		else if (fragment.EndsWith("/$deletedLink", StringComparison.Ordinal))
		{
			oDataDeltaKind = ODataDeltaKind.DeletedLink;
			fragment = fragment.Substring(0, fragment.Length - "/$deletedLink".Length);
		}
		parseResult.DeltaKind = oDataDeltaKind;
		if (fragment.EndsWith(")", StringComparison.Ordinal))
		{
			int num = fragment.Length - 2;
			int num2 = 1;
			while (num2 > 0 && num > 0)
			{
				switch (fragment[num])
				{
				case '(':
					num2--;
					break;
				case ')':
					num2++;
					break;
				}
				num--;
			}
			if (num == 0)
			{
				throw new ODataException(Strings.ODataJsonLightContextUriParser_InvalidContextUrl(UriUtils.UriToString(parseResult.ContextUri)));
			}
			string text = fragment.Substring(0, num + 1);
			if (!text.Equals("Collection"))
			{
				string text2 = fragment.Substring(num + 2);
				text2 = text2.Substring(0, text2.Length - 1);
				if (KeyPattern.IsMatch(text2))
				{
					throw new ODataException(Strings.ODataJsonLightContextUriParser_LastSegmentIsKeySegment(UriUtils.UriToString(parseResult.ContextUri)));
				}
				parseResult.SelectQueryOption = ExtractSelectQueryOption(text2);
				fragment = text;
			}
		}
		ODataPayloadKind oDataPayloadKind = ODataPayloadKind.Unsupported;
		EdmTypeResolver edmTypeResolver = new EdmTypeReaderResolver(model, clientCustomTypeResolver);
		if (!fragment.Contains("/") && !flag && oDataDeltaKind == ODataDeltaKind.None)
		{
			if (fragment.Length == 0)
			{
				oDataPayloadKind = ODataPayloadKind.ServiceDocument;
			}
			else if (fragment.Equals("Collection($ref)"))
			{
				oDataPayloadKind = ODataPayloadKind.EntityReferenceLinks;
			}
			else if (fragment.Equals("$ref"))
			{
				oDataPayloadKind = ODataPayloadKind.EntityReferenceLink;
			}
			else
			{
				IEdmNavigationSource val = ExtensionMethods.FindDeclaredNavigationSource(model, fragment);
				if (val != null)
				{
					parseResult.NavigationSource = val;
					parseResult.EdmType = (IEdmType)(object)edmTypeResolver.GetElementType(val);
					oDataPayloadKind = ((val is IEdmSingleton) ? ODataPayloadKind.Resource : ODataPayloadKind.ResourceSet);
				}
				else
				{
					oDataPayloadKind = ResolveType(fragment, clientCustomTypeResolver);
				}
			}
		}
		else
		{
			string text3 = UriUtils.UriToString(parseResult.MetadataDocumentUri);
			if (!text3.EndsWith("$metadata", StringComparison.Ordinal))
			{
				throw new ODataException(Strings.ODataJsonLightContextUriParser_InvalidContextUrl(UriUtils.UriToString(parseResult.ContextUri)));
			}
			Uri uri = new Uri(text3.Substring(0, text3.Length - "$metadata".Length));
			ODataUriParser oDataUriParser = new ODataUriParser(model, uri, new Uri(uri, fragment));
			ODataPath oDataPath;
			try
			{
				oDataPath = oDataUriParser.ParsePath();
			}
			catch (ODataException)
			{
				throw new ODataException(Strings.ODataJsonLightContextUriParser_InvalidContextUrl(UriUtils.UriToString(parseResult.ContextUri)));
			}
			if (oDataPath.Count == 0)
			{
				throw new ODataException(Strings.ODataJsonLightContextUriParser_InvalidContextUrl(UriUtils.UriToString(parseResult.ContextUri)));
			}
			parseResult.Path = oDataPath;
			parseResult.NavigationSource = oDataPath.NavigationSource();
			parseResult.EdmType = oDataPath.LastSegment.EdmType;
			ODataPathSegment lastSegment = oDataPath.TrimEndingTypeSegment().LastSegment;
			if (lastSegment is EntitySetSegment || lastSegment is NavigationPropertySegment)
			{
				oDataPayloadKind = ((oDataDeltaKind == ODataDeltaKind.None) ? (flag ? ODataPayloadKind.Resource : ODataPayloadKind.ResourceSet) : ODataPayloadKind.Delta);
				if (parseResult.EdmType is IEdmCollectionType)
				{
					IEdmCollectionTypeReference val2 = EdmTypeSemantics.AsCollection(parseResult.EdmType.ToTypeReference());
					if (val2 != null)
					{
						parseResult.EdmType = ExtensionMethods.ElementType(val2).Definition;
					}
				}
			}
			else if (lastSegment is SingletonSegment)
			{
				oDataPayloadKind = ODataPayloadKind.Resource;
			}
			else
			{
				if (!oDataPath.IsIndividualProperty())
				{
					throw new ODataException(Strings.ODataJsonLightContextUriParser_InvalidContextUrl(UriUtils.UriToString(parseResult.ContextUri)));
				}
				isUndeclared = oDataPath.IsUndeclared();
				oDataPayloadKind = ODataPayloadKind.Property;
				IEdmType edmType = parseResult.EdmType;
				IEdmComplexType val3 = (IEdmComplexType)(object)((edmType is IEdmComplexType) ? edmType : null);
				if (val3 != null)
				{
					oDataPayloadKind = ODataPayloadKind.Resource;
				}
				else
				{
					IEdmType edmType2 = parseResult.EdmType;
					IEdmCollectionType val4 = (IEdmCollectionType)(object)((edmType2 is IEdmCollectionType) ? edmType2 : null);
					if (val4 != null)
					{
						if (EdmTypeSemantics.IsComplex(val4.ElementType))
						{
							parseResult.EdmType = val4.ElementType.Definition;
							oDataPayloadKind = ODataPayloadKind.ResourceSet;
						}
						else
						{
							oDataPayloadKind = ODataPayloadKind.Collection;
						}
					}
				}
			}
		}
		return oDataPayloadKind;
	}

	private ODataPayloadKind ResolveType(string typeName, Func<IEdmType, string, IEdmType> clientCustomTypeResolver)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Invalid comparison between Unknown and I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		string text = EdmLibraryExtensions.GetCollectionItemTypeName(typeName) ?? typeName;
		bool flag = text != typeName;
		IEdmType val = MetadataUtils.ResolveTypeNameForRead(model, null, text, clientCustomTypeResolver, out var _);
		if (val == null || ((int)val.TypeKind != 1 && (int)val.TypeKind != 6 && (int)val.TypeKind != 3 && (int)val.TypeKind != 2 && (int)val.TypeKind != 7))
		{
			throw new ODataException(Strings.ODataJsonLightContextUriParser_InvalidEntitySetNameOrTypeName(UriUtils.UriToString(parseResult.ContextUri), typeName));
		}
		if ((int)val.TypeKind == 2 || (int)val.TypeKind == 3)
		{
			parseResult.EdmType = val;
			if (!flag)
			{
				return ODataPayloadKind.Resource;
			}
			return ODataPayloadKind.ResourceSet;
		}
		val = (IEdmType)(flag ? ((object)EdmLibraryExtensions.GetCollectionType(val.ToTypeReference(nullable: true))) : ((object)val));
		parseResult.EdmType = val;
		if (!flag)
		{
			return ODataPayloadKind.Property;
		}
		return ODataPayloadKind.Collection;
	}
}
