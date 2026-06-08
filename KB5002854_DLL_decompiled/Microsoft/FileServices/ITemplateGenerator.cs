using System.Collections.Generic;

namespace Microsoft.FileServices;

internal interface ITemplateGenerator
{
	string AddTemplateValue(TemplateKeys keyPrefix, string value);

	string GetJsonKeyValuePairOutput(bool includePinnedTemplateValues = false);

	string GetPinnedTemplateValue(PinnedTemplateKeys key);

	IDictionary<string, string> GetTemplateValues(bool includePinnedTemplateValues = false);
}
