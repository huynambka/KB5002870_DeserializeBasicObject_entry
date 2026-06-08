using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.OData;

internal static class MediaTypeUtils
{
	private sealed class MediaTypeMatchInfo : IComparable<MediaTypeMatchInfo>
	{
		private const int DefaultQualityValue = 1000;

		private readonly int sourceIndex;

		private readonly int targetIndex;

		public int SourceTypeIndex => sourceIndex;

		public int TargetTypeIndex => targetIndex;

		public int MatchingTypeNamePartCount { get; private set; }

		public int MatchingParameterCount { get; private set; }

		public int QualityValue { get; private set; }

		public int SourceTypeParameterCountForMatching { get; private set; }

		public bool IsMatch
		{
			get
			{
				if (QualityValue == 0)
				{
					return false;
				}
				if (MatchingTypeNamePartCount < 0)
				{
					return false;
				}
				if (MatchingTypeNamePartCount > 1 && MatchingParameterCount != -1 && MatchingParameterCount < SourceTypeParameterCountForMatching)
				{
					return false;
				}
				return true;
			}
		}

		public MediaTypeMatchInfo(ODataMediaType sourceType, ODataMediaType targetType, int sourceIndex, int targetIndex)
		{
			this.sourceIndex = sourceIndex;
			this.targetIndex = targetIndex;
			MatchTypes(sourceType, targetType);
		}

		public int CompareTo(MediaTypeMatchInfo other)
		{
			ExceptionUtils.CheckArgumentNotNull(other, "other");
			if (MatchingTypeNamePartCount > other.MatchingTypeNamePartCount)
			{
				return 1;
			}
			if (MatchingTypeNamePartCount == other.MatchingTypeNamePartCount)
			{
				if (MatchingParameterCount > other.MatchingParameterCount)
				{
					return 1;
				}
				if (MatchingParameterCount == other.MatchingParameterCount)
				{
					int num = QualityValue.CompareTo(other.QualityValue);
					if (num == 0)
					{
						if (other.TargetTypeIndex >= TargetTypeIndex)
						{
							return 1;
						}
						return -1;
					}
					return num;
				}
			}
			return -1;
		}

		private static int ParseQualityValue(string qualityValueText)
		{
			int qualityValue = 1000;
			if (qualityValueText.Length > 0)
			{
				int textIndex = 0;
				HttpUtils.ReadQualityValue(qualityValueText, ref textIndex, out qualityValue);
			}
			return qualityValue;
		}

		private static bool TryFindMediaTypeParameter(IList<KeyValuePair<string, string>> parameters, string parameterName, out string parameterValue)
		{
			parameterValue = null;
			if (parameters != null)
			{
				for (int i = 0; i < parameters.Count; i++)
				{
					string key = parameters[i].Key;
					if (HttpUtils.CompareMediaTypeParameterNames(parameterName, key))
					{
						parameterValue = parameters[i].Value;
						return true;
					}
				}
			}
			return false;
		}

		private static bool IsQualityValueParameter(string parameterName)
		{
			return HttpUtils.CompareMediaTypeParameterNames("q", parameterName);
		}

		private void MatchTypes(ODataMediaType sourceType, ODataMediaType targetType)
		{
			MatchingTypeNamePartCount = -1;
			if (sourceType.Type == "*")
			{
				MatchingTypeNamePartCount = 0;
			}
			else if (HttpUtils.CompareMediaTypeNames(sourceType.Type, targetType.Type))
			{
				if (sourceType.SubType == "*")
				{
					MatchingTypeNamePartCount = 1;
				}
				else if (HttpUtils.CompareMediaTypeNames(sourceType.SubType, targetType.SubType))
				{
					MatchingTypeNamePartCount = 2;
				}
			}
			QualityValue = 1000;
			SourceTypeParameterCountForMatching = 0;
			MatchingParameterCount = 0;
			IList<KeyValuePair<string, string>> list = ((sourceType.Parameters != null) ? sourceType.Parameters.ToList() : null);
			IList<KeyValuePair<string, string>> list2 = ((targetType.Parameters != null) ? targetType.Parameters.ToList() : null);
			bool flag = list2 != null && list2.Count > 0;
			bool flag2 = list != null && list.Count > 0;
			if (flag2)
			{
				for (int i = 0; i < list.Count; i++)
				{
					string key = list[i].Key;
					if (IsQualityValueParameter(key))
					{
						QualityValue = ParseQualityValue(list[i].Value.Trim());
						break;
					}
					SourceTypeParameterCountForMatching = i + 1;
					if (flag && TryFindMediaTypeParameter(list2, key, out var parameterValue) && string.Compare(list[i].Value.Trim(), parameterValue.Trim(), StringComparison.OrdinalIgnoreCase) == 0)
					{
						MatchingParameterCount++;
					}
				}
			}
			if (!flag2 || SourceTypeParameterCountForMatching == 0 || MatchingParameterCount == SourceTypeParameterCountForMatching)
			{
				MatchingParameterCount = -1;
			}
		}
	}

	private sealed class MatchInfoCacheKey
	{
		private ODataMediaTypeResolver MediaTypeResolver { get; set; }

		private ODataPayloadKind PayloadKind { get; set; }

		private string ContentTypeName { get; set; }

		public MatchInfoCacheKey(ODataMediaTypeResolver resolver, ODataPayloadKind payloadKind, string contentTypeName)
		{
			MediaTypeResolver = resolver;
			PayloadKind = payloadKind;
			ContentTypeName = contentTypeName;
		}

		public override bool Equals(object obj)
		{
			if (obj is MatchInfoCacheKey matchInfoCacheKey && MediaTypeResolver == matchInfoCacheKey.MediaTypeResolver && PayloadKind == matchInfoCacheKey.PayloadKind)
			{
				return ContentTypeName == matchInfoCacheKey.ContentTypeName;
			}
			return false;
		}

		public override int GetHashCode()
		{
			int num = MediaTypeResolver.GetHashCode() ^ PayloadKind.GetHashCode();
			if (ContentTypeName == null)
			{
				return num;
			}
			return num ^ ContentTypeName.GetHashCode();
		}
	}

	private sealed class MatchInfoConcurrentCache
	{
		private readonly int maxSize;

		private IDictionary<MatchInfoCacheKey, MediaTypeMatchInfo> dict;

		public MatchInfoConcurrentCache(int maxSize)
		{
			this.maxSize = maxSize;
			dict = new Dictionary<MatchInfoCacheKey, MediaTypeMatchInfo>(maxSize + 1);
		}

		public bool TryGetValue(MatchInfoCacheKey key, out MediaTypeMatchInfo value)
		{
			lock (dict)
			{
				return dict.TryGetValue(key, out value);
			}
		}

		public void Add(MatchInfoCacheKey key, MediaTypeMatchInfo value)
		{
			lock (dict)
			{
				if (!dict.ContainsKey(key))
				{
					if (dict.Count == maxSize)
					{
						dict.Clear();
					}
					dict.Add(key, value);
				}
			}
		}
	}

	private const int MatchInfoCacheMaxSize = 1024;

	private static readonly ODataPayloadKind[] allSupportedPayloadKinds = new ODataPayloadKind[16]
	{
		ODataPayloadKind.ResourceSet,
		ODataPayloadKind.Resource,
		ODataPayloadKind.Property,
		ODataPayloadKind.MetadataDocument,
		ODataPayloadKind.ServiceDocument,
		ODataPayloadKind.Value,
		ODataPayloadKind.BinaryValue,
		ODataPayloadKind.Collection,
		ODataPayloadKind.EntityReferenceLinks,
		ODataPayloadKind.EntityReferenceLink,
		ODataPayloadKind.Batch,
		ODataPayloadKind.Error,
		ODataPayloadKind.Parameter,
		ODataPayloadKind.IndividualProperty,
		ODataPayloadKind.Delta,
		ODataPayloadKind.Asynchronous
	};

	private static readonly UTF8Encoding encodingUtf8NoPreamble = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

	private static MatchInfoConcurrentCache MatchInfoCache = new MatchInfoConcurrentCache(1024);

	internal static UTF8Encoding EncodingUtf8NoPreamble => encodingUtf8NoPreamble;

	internal static Encoding FallbackEncoding => EncodingUtf8NoPreamble;

	internal static Encoding MissingEncoding => Encoding.UTF8;

	internal static ODataFormat GetContentTypeFromSettings(ODataMessageWriterSettings settings, ODataPayloadKind payloadKind, ODataMediaTypeResolver mediaTypeResolver, out ODataMediaType mediaType, out Encoding encoding)
	{
		IList<ODataMediaTypeFormat> list = mediaTypeResolver.GetMediaTypeFormats(payloadKind).ToList();
		if (list == null || list.Count == 0)
		{
			throw new ODataContentTypeException(Strings.MediaTypeUtils_DidNotFindMatchingMediaType(null, settings.AcceptableMediaTypes));
		}
		ODataFormat actualFormat;
		if (settings.UseFormat == true)
		{
			mediaType = GetDefaultMediaType(list, settings.Format, out actualFormat);
			encoding = mediaType.SelectEncoding();
		}
		else
		{
			IList<KeyValuePair<ODataMediaType, string>> list2 = HttpUtils.MediaTypesFromString(settings.AcceptableMediaTypes);
			ConvertApplicationJsonInAcceptableMediaTypes(list2);
			string text = null;
			ODataMediaTypeFormat oDataMediaTypeFormat;
			if (list2 == null || list2.Count == 0)
			{
				oDataMediaTypeFormat = list[0];
			}
			else
			{
				MediaTypeMatchInfo mediaTypeMatchInfo = MatchMediaTypes(list2.Select((KeyValuePair<ODataMediaType, string> kvp) => kvp.Key), list.Select((ODataMediaTypeFormat smt) => smt.MediaType).ToArray());
				if (mediaTypeMatchInfo == null)
				{
					string p = string.Join(", ", list.Select((ODataMediaTypeFormat mt) => mt.MediaType.ToText()).ToArray());
					throw new ODataContentTypeException(Strings.MediaTypeUtils_DidNotFindMatchingMediaType(p, settings.AcceptableMediaTypes));
				}
				oDataMediaTypeFormat = list[mediaTypeMatchInfo.TargetTypeIndex];
				text = list2[mediaTypeMatchInfo.SourceTypeIndex].Value;
			}
			actualFormat = oDataMediaTypeFormat.Format;
			mediaType = oDataMediaTypeFormat.MediaType;
			string text2 = settings.AcceptableCharsets;
			if (text != null)
			{
				text2 = ((text2 == null) ? text : (text + "," + text2));
			}
			encoding = GetEncoding(text2, payloadKind, mediaType, useDefaultEncoding: true);
		}
		return actualFormat;
	}

	internal static ODataFormat GetFormatFromContentType(string contentTypeHeader, ODataPayloadKind[] supportedPayloadKinds, ODataMediaTypeResolver mediaTypeResolver, out ODataMediaType mediaType, out Encoding encoding, out ODataPayloadKind selectedPayloadKind, out string batchBoundary)
	{
		ODataFormat formatFromContentType = GetFormatFromContentType(contentTypeHeader, supportedPayloadKinds, mediaTypeResolver, out mediaType, out encoding, out selectedPayloadKind);
		if (selectedPayloadKind == ODataPayloadKind.Batch)
		{
			KeyValuePair<string, string> keyValuePair = default(KeyValuePair<string, string>);
			IEnumerable<KeyValuePair<string, string>> parameters = mediaType.Parameters;
			if (parameters != null)
			{
				bool flag = false;
				foreach (KeyValuePair<string, string> item in parameters.Where((KeyValuePair<string, string> p) => HttpUtils.CompareMediaTypeParameterNames("boundary", p.Key)))
				{
					if (flag)
					{
						throw new ODataException(Strings.MediaTypeUtils_BoundaryMustBeSpecifiedForBatchPayloads(contentTypeHeader, "boundary"));
					}
					keyValuePair = item;
					flag = true;
				}
			}
			if (keyValuePair.Key == null)
			{
				throw new ODataException(Strings.MediaTypeUtils_BoundaryMustBeSpecifiedForBatchPayloads(contentTypeHeader, "boundary"));
			}
			batchBoundary = keyValuePair.Value;
			ValidationUtils.ValidateBoundaryString(batchBoundary);
		}
		else
		{
			batchBoundary = null;
		}
		return formatFromContentType;
	}

	internal static IList<ODataPayloadKindDetectionResult> GetPayloadKindsForContentType(string contentTypeHeader, ODataMediaTypeResolver mediaTypeResolver, out ODataMediaType contentType, out Encoding encoding)
	{
		encoding = null;
		contentType = ParseContentType(contentTypeHeader, out var charset);
		ODataMediaType[] targetTypes = new ODataMediaType[1] { contentType };
		List<ODataPayloadKindDetectionResult> list = new List<ODataPayloadKindDetectionResult>();
		IList<ODataMediaTypeFormat> list2 = null;
		for (int i = 0; i < allSupportedPayloadKinds.Length; i++)
		{
			ODataPayloadKind payloadKind = allSupportedPayloadKinds[i];
			list2 = mediaTypeResolver.GetMediaTypeFormats(payloadKind).ToList();
			MediaTypeMatchInfo mediaTypeMatchInfo = MatchMediaTypes(list2.Select((ODataMediaTypeFormat smt) => smt.MediaType), targetTypes);
			if (mediaTypeMatchInfo != null)
			{
				list.Add(new ODataPayloadKindDetectionResult(payloadKind, list2[mediaTypeMatchInfo.SourceTypeIndex].Format));
			}
		}
		if (!string.IsNullOrEmpty(charset))
		{
			encoding = HttpUtils.GetEncodingFromCharsetName(charset);
		}
		return list;
	}

	internal static bool MediaTypeAndSubtypeAreEqual(string firstTypeAndSubtype, string secondTypeAndSubtype)
	{
		ExceptionUtils.CheckArgumentNotNull(firstTypeAndSubtype, "firstTypeAndSubtype");
		ExceptionUtils.CheckArgumentNotNull(secondTypeAndSubtype, "secondTypeAndSubtype");
		return HttpUtils.CompareMediaTypeNames(firstTypeAndSubtype, secondTypeAndSubtype);
	}

	internal static bool MediaTypeStartsWithTypeAndSubtype(string mediaType, string typeAndSubtype)
	{
		ExceptionUtils.CheckArgumentNotNull(mediaType, "mediaType");
		ExceptionUtils.CheckArgumentNotNull(typeAndSubtype, "typeAndSubtype");
		return mediaType.StartsWith(typeAndSubtype, StringComparison.OrdinalIgnoreCase);
	}

	internal static bool MediaTypeHasParameterWithValue(this ODataMediaType mediaType, string parameterName, string parameterValue)
	{
		if (mediaType.Parameters == null)
		{
			return false;
		}
		return mediaType.Parameters.Any((KeyValuePair<string, string> p) => HttpUtils.CompareMediaTypeParameterNames(p.Key, parameterName) && string.Compare(p.Value, parameterValue, StringComparison.OrdinalIgnoreCase) == 0);
	}

	internal static bool HasStreamingSetToTrue(this ODataMediaType mediaType)
	{
		return mediaType.MediaTypeHasParameterWithValue("odata.streaming", "true");
	}

	internal static bool HasIeee754CompatibleSetToTrue(this ODataMediaType mediaType)
	{
		return mediaType.MediaTypeHasParameterWithValue("IEEE754Compatible", "true");
	}

	internal static void CheckMediaTypeForWildCards(ODataMediaType mediaType)
	{
		if (HttpUtils.CompareMediaTypeNames("*", mediaType.Type) || HttpUtils.CompareMediaTypeNames("*", mediaType.SubType))
		{
			throw new ODataContentTypeException(Strings.ODataMessageReader_WildcardInContentType(mediaType.FullTypeName));
		}
	}

	internal static string AlterContentTypeForJsonPadding(string contentType)
	{
		if (contentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase))
		{
			return contentType.Remove(0, "application/json".Length).Insert(0, "text/javascript");
		}
		if (contentType.StartsWith("text/plain", StringComparison.OrdinalIgnoreCase))
		{
			return contentType.Remove(0, "text/plain".Length).Insert(0, "text/javascript");
		}
		throw new ODataException(Strings.ODataMessageWriter_JsonPaddingOnInvalidContentType(contentType));
	}

	private static ODataFormat GetFormatFromContentType(string contentTypeName, ODataPayloadKind[] supportedPayloadKinds, ODataMediaTypeResolver mediaTypeResolver, out ODataMediaType mediaType, out Encoding encoding, out ODataPayloadKind selectedPayloadKind)
	{
		mediaType = ParseContentType(contentTypeName, out var charset);
		IList<ODataMediaTypeFormat> list = null;
		foreach (ODataPayloadKind oDataPayloadKind in supportedPayloadKinds)
		{
			list = mediaTypeResolver.GetMediaTypeFormats(oDataPayloadKind).ToList();
			MatchInfoCacheKey key = new MatchInfoCacheKey(mediaTypeResolver, oDataPayloadKind, contentTypeName);
			if (!MatchInfoCache.TryGetValue(key, out var value))
			{
				value = MatchMediaTypes(list.Select((ODataMediaTypeFormat smt) => smt.MediaType), new ODataMediaType[1] { mediaType });
				MatchInfoCache.Add(key, value);
			}
			if (value != null)
			{
				selectedPayloadKind = oDataPayloadKind;
				encoding = GetEncoding(charset, selectedPayloadKind, mediaType, useDefaultEncoding: false);
				return list[value.SourceTypeIndex].Format;
			}
		}
		string p = string.Join(", ", supportedPayloadKinds.SelectMany((ODataPayloadKind pk) => from mt in mediaTypeResolver.GetMediaTypeFormats(pk)
			select mt.MediaType.ToText()).ToArray());
		throw new ODataContentTypeException(Strings.MediaTypeUtils_CannotDetermineFormatFromContentType(p, contentTypeName));
	}

	private static ODataMediaType ParseContentType(string contentTypeHeader, out string charset)
	{
		IList<KeyValuePair<ODataMediaType, string>> list = HttpUtils.MediaTypesFromString(contentTypeHeader);
		if (list.Count != 1)
		{
			throw new ODataContentTypeException(Strings.MediaTypeUtils_NoOrMoreThanOneContentTypeSpecified(contentTypeHeader));
		}
		ODataMediaType key = list[0].Key;
		CheckMediaTypeForWildCards(key);
		charset = list[0].Value;
		return key;
	}

	private static ODataMediaType GetDefaultMediaType(IList<ODataMediaTypeFormat> supportedMediaTypes, ODataFormat specifiedFormat, out ODataFormat actualFormat)
	{
		for (int i = 0; i < supportedMediaTypes.Count; i++)
		{
			ODataMediaTypeFormat oDataMediaTypeFormat = supportedMediaTypes[i];
			if (specifiedFormat == null || oDataMediaTypeFormat.Format == specifiedFormat)
			{
				actualFormat = oDataMediaTypeFormat.Format;
				return oDataMediaTypeFormat.MediaType;
			}
		}
		throw new ODataException(Strings.ODataUtils_DidNotFindDefaultMediaType(specifiedFormat));
	}

	private static Encoding GetEncoding(string acceptCharsetHeader, ODataPayloadKind payloadKind, ODataMediaType mediaType, bool useDefaultEncoding)
	{
		if (payloadKind == ODataPayloadKind.BinaryValue)
		{
			return null;
		}
		return HttpUtils.EncodingFromAcceptableCharsets(acceptCharsetHeader, mediaType, encodingUtf8NoPreamble, useDefaultEncoding ? encodingUtf8NoPreamble : null);
	}

	private static MediaTypeMatchInfo MatchMediaTypes(IEnumerable<ODataMediaType> sourceTypes, ODataMediaType[] targetTypes)
	{
		MediaTypeMatchInfo mediaTypeMatchInfo = null;
		int num = 0;
		if (sourceTypes != null)
		{
			foreach (ODataMediaType sourceType in sourceTypes)
			{
				int num2 = 0;
				foreach (ODataMediaType targetType in targetTypes)
				{
					MediaTypeMatchInfo mediaTypeMatchInfo2 = new MediaTypeMatchInfo(sourceType, targetType, num, num2);
					if (!mediaTypeMatchInfo2.IsMatch)
					{
						num2++;
						continue;
					}
					if (mediaTypeMatchInfo == null)
					{
						mediaTypeMatchInfo = mediaTypeMatchInfo2;
					}
					else
					{
						int num3 = mediaTypeMatchInfo.CompareTo(mediaTypeMatchInfo2);
						if (num3 < 0)
						{
							mediaTypeMatchInfo = mediaTypeMatchInfo2;
						}
					}
					num2++;
				}
				num++;
			}
		}
		if (mediaTypeMatchInfo == null)
		{
			return null;
		}
		return mediaTypeMatchInfo;
	}

	private static void ConvertApplicationJsonInAcceptableMediaTypes(IList<KeyValuePair<ODataMediaType, string>> specifiedTypes)
	{
		if (specifiedTypes == null)
		{
			return;
		}
		for (int i = 0; i < specifiedTypes.Count; i++)
		{
			ODataMediaType key = specifiedTypes[i].Key;
			if (HttpUtils.CompareMediaTypeNames(key.SubType, "json") && HttpUtils.CompareMediaTypeNames(key.Type, "application") && (key.Parameters == null || !key.Parameters.Any((KeyValuePair<string, string> p) => HttpUtils.CompareMediaTypeParameterNames(p.Key, "odata.metadata"))))
			{
				IList<KeyValuePair<string, string>> list = ((key.Parameters != null) ? key.Parameters.ToList() : null);
				int capacity = ((list == null) ? 1 : (list.Count + 1));
				List<KeyValuePair<string, string>> list2 = new List<KeyValuePair<string, string>>(capacity);
				list2.Add(new KeyValuePair<string, string>("odata.metadata", "minimal"));
				if (list != null)
				{
					list2.AddRange(list);
				}
				specifiedTypes[i] = new KeyValuePair<ODataMediaType, string>(new ODataMediaType(key.Type, key.SubType, list2), specifiedTypes[i].Value);
			}
		}
	}
}
