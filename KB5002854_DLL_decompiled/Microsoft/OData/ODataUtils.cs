using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

public static class ODataUtils
{
	private const string Version4NumberString = "4.0";

	public static ODataFormat SetHeadersForPayload(ODataMessageWriter messageWriter, ODataPayloadKind payloadKind)
	{
		ExceptionUtils.CheckArgumentNotNull(messageWriter, "messageWriter");
		if (payloadKind == ODataPayloadKind.Unsupported)
		{
			throw new ArgumentException(Strings.ODataMessageWriter_CannotSetHeadersWithInvalidPayloadKind(payloadKind), "payloadKind");
		}
		return messageWriter.SetHeaders(payloadKind);
	}

	public static ODataFormat GetReadFormat(ODataMessageReader messageReader)
	{
		ExceptionUtils.CheckArgumentNotNull(messageReader, "messageReader");
		return messageReader.GetFormat();
	}

	public static ODataNullValueBehaviorKind NullValueReadBehaviorKind(this IEdmModel model, IEdmProperty property)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
		ExceptionUtils.CheckArgumentNotNull<IEdmProperty>(property, "property");
		return ExtensionMethods.GetAnnotationValue<ODataEdmPropertyAnnotation>(model, (IEdmElement)(object)property)?.NullValueReadBehaviorKind ?? ODataNullValueBehaviorKind.Default;
	}

	public static void SetNullValueReaderBehavior(this IEdmModel model, IEdmProperty property, ODataNullValueBehaviorKind nullValueReadBehaviorKind)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
		ExceptionUtils.CheckArgumentNotNull<IEdmProperty>(property, "property");
		ODataEdmPropertyAnnotation annotationValue = ExtensionMethods.GetAnnotationValue<ODataEdmPropertyAnnotation>(model, (IEdmElement)(object)property);
		if (annotationValue == null)
		{
			if (nullValueReadBehaviorKind != ODataNullValueBehaviorKind.Default)
			{
				ODataEdmPropertyAnnotation oDataEdmPropertyAnnotation = new ODataEdmPropertyAnnotation();
				oDataEdmPropertyAnnotation.NullValueReadBehaviorKind = nullValueReadBehaviorKind;
				annotationValue = oDataEdmPropertyAnnotation;
				ExtensionMethods.SetAnnotationValue<ODataEdmPropertyAnnotation>(model, (IEdmElement)(object)property, annotationValue);
			}
		}
		else
		{
			annotationValue.NullValueReadBehaviorKind = nullValueReadBehaviorKind;
		}
	}

	public static string ODataVersionToString(ODataVersion version)
	{
		if (version == ODataVersion.V4)
		{
			return "4.0";
		}
		throw new ODataException(Strings.ODataUtils_UnsupportedVersionNumber);
	}

	public static ODataVersion StringToODataVersion(string version)
	{
		string text = version;
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(version, "version");
		int num = text.IndexOf(';');
		if (num >= 0)
		{
			text = text.Substring(0, num);
		}
		string text2;
		if ((text2 = text.Trim()) != null && text2 == "4.0")
		{
			return ODataVersion.V4;
		}
		throw new ODataException(Strings.ODataUtils_UnsupportedVersionHeader(version));
	}

	public static Func<string, bool> CreateAnnotationFilter(string annotationFilter)
	{
		AnnotationFilter annotationFilter2 = AnnotationFilter.Create(annotationFilter);
		return annotationFilter2.Matches;
	}

	public static ODataServiceDocument GenerateServiceDocument(this IEdmModel model)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
		if (model.EntityContainer == null)
		{
			throw new ODataException(Strings.ODataUtils_ModelDoesNotHaveContainer);
		}
		ODataServiceDocument oDataServiceDocument = new ODataServiceDocument();
		oDataServiceDocument.EntitySets = (from entitySet in ExtensionMethods.EntitySets(model.EntityContainer)
			select new ODataEntitySetInfo
			{
				Name = ((IEdmNamedElement)entitySet).Name,
				Title = ((IEdmNamedElement)entitySet).Name,
				Url = new Uri(((IEdmNamedElement)entitySet).Name, UriKind.RelativeOrAbsolute)
			}).ToList();
		oDataServiceDocument.Singletons = (from singleton in ExtensionMethods.Singletons(model.EntityContainer)
			select new ODataSingletonInfo
			{
				Name = ((IEdmNamedElement)singleton).Name,
				Title = ((IEdmNamedElement)singleton).Name,
				Url = new Uri(((IEdmNamedElement)singleton).Name, UriKind.RelativeOrAbsolute)
			}).ToList();
		oDataServiceDocument.FunctionImports = (from functionImport in ExtensionMethods.OperationImports(model.EntityContainer).OfType<IEdmFunctionImport>()
			where functionImport.IncludeInServiceDocument && !((IEdmOperation)functionImport.Function).Parameters.Any()
			select new ODataFunctionImportInfo
			{
				Name = ((IEdmNamedElement)functionImport).Name,
				Title = ((IEdmNamedElement)functionImport).Name,
				Url = new Uri(((IEdmNamedElement)functionImport).Name, UriKind.RelativeOrAbsolute)
			}).ToList();
		return oDataServiceDocument;
	}

	public static string AppendDefaultHeaderValue(string headerName, string headerValue)
	{
		if (string.CompareOrdinal(headerName, "Content-Type") != 0)
		{
			return headerValue;
		}
		if (headerValue == null)
		{
			return null;
		}
		IList<KeyValuePair<ODataMediaType, string>> source = HttpUtils.MediaTypesFromString(headerValue);
		ODataMediaType key = source.Single().Key;
		Encoding encodingFromCharsetName = HttpUtils.GetEncodingFromCharsetName(source.Single().Value);
		if (string.CompareOrdinal(key.FullTypeName, "application/json") != 0)
		{
			return headerValue;
		}
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		ODataMediaType oDataMediaType = new ODataMediaType(key.Type, key.SubType, list);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (key.Parameters != null)
		{
			foreach (KeyValuePair<string, string> parameter in key.Parameters)
			{
				list.Add(parameter);
				if (string.CompareOrdinal(parameter.Key, "odata.metadata") == 0)
				{
					flag = true;
				}
				if (string.CompareOrdinal(parameter.Key, "odata.streaming") == 0)
				{
					flag2 = true;
				}
				if (string.CompareOrdinal(parameter.Key, "IEEE754Compatible") == 0)
				{
					flag3 = true;
				}
			}
		}
		if (!flag)
		{
			list.Add(new KeyValuePair<string, string>("odata.metadata", "minimal"));
		}
		if (!flag2)
		{
			list.Add(new KeyValuePair<string, string>("odata.streaming", "true"));
		}
		if (!flag3)
		{
			list.Add(new KeyValuePair<string, string>("IEEE754Compatible", "false"));
		}
		return oDataMediaType.ToText(encodingFromCharsetName);
	}
}
