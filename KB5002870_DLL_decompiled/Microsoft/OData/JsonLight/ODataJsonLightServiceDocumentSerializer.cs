using System;
using System.Collections.Generic;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightServiceDocumentSerializer : ODataJsonLightSerializer
{
	internal ODataJsonLightServiceDocumentSerializer(ODataJsonLightOutputContext jsonLightOutputContext)
		: base(jsonLightOutputContext, initContextUriBuilder: true)
	{
	}

	internal void WriteServiceDocument(ODataServiceDocument serviceDocument)
	{
		WriteTopLevelPayload(delegate
		{
			base.JsonWriter.StartObjectScope();
			WriteContextUriProperty(ODataPayloadKind.ServiceDocument);
			base.JsonWriter.WriteValuePropertyName();
			base.JsonWriter.StartArrayScope();
			if (serviceDocument.EntitySets != null)
			{
				foreach (ODataEntitySetInfo entitySet in serviceDocument.EntitySets)
				{
					WriteServiceDocumentElement(entitySet, "EntitySet");
				}
			}
			if (serviceDocument.Singletons != null)
			{
				foreach (ODataSingletonInfo singleton in serviceDocument.Singletons)
				{
					WriteServiceDocumentElement(singleton, "Singleton");
				}
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			if (serviceDocument.FunctionImports != null)
			{
				foreach (ODataFunctionImportInfo functionImport in serviceDocument.FunctionImports)
				{
					if (functionImport == null)
					{
						throw new ODataException(Strings.ValidationUtils_WorkspaceResourceMustNotContainNullItem);
					}
					if (!hashSet.Contains(functionImport.Name))
					{
						hashSet.Add(functionImport.Name);
						WriteServiceDocumentElement(functionImport, "FunctionImport");
					}
				}
			}
			base.JsonWriter.EndArrayScope();
			base.JsonWriter.EndObjectScope();
		});
	}

	private void WriteServiceDocumentElement(ODataServiceDocumentElement serviceDocumentElement, string kind)
	{
		ValidationUtils.ValidateServiceDocumentElement(serviceDocumentElement, ODataFormat.Json);
		base.JsonWriter.StartObjectScope();
		base.JsonWriter.WriteName("name");
		base.JsonWriter.WriteValue(serviceDocumentElement.Name);
		if (!string.IsNullOrEmpty(serviceDocumentElement.Title) && !serviceDocumentElement.Title.Equals(serviceDocumentElement.Name, StringComparison.Ordinal))
		{
			base.JsonWriter.WriteName("title");
			base.JsonWriter.WriteValue(serviceDocumentElement.Title);
		}
		if (kind != null)
		{
			base.JsonWriter.WriteName("kind");
			base.JsonWriter.WriteValue(kind);
		}
		base.JsonWriter.WriteName("url");
		base.JsonWriter.WriteValue(UriToString(serviceDocumentElement.Url));
		base.JsonWriter.EndObjectScope();
	}
}
