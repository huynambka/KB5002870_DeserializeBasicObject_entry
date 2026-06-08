using System;

namespace Microsoft.OData.Json;

internal interface IODataJsonOperationsDeserializerContext
{
	IJsonReader JsonReader { get; }

	Uri ProcessUriFromPayload(string uriFromPayload);

	void AddActionToResource(ODataAction action);

	void AddFunctionToResource(ODataFunction function);
}
