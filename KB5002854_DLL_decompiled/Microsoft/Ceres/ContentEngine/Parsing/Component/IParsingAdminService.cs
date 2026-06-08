using System.Collections.Generic;
using Microsoft.Ceres.DocParsing.Runtime.Client;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

public interface IParsingAdminService
{
	IList<IFormatDescriptor> ListSupportedFormats();

	IList<IFormatDescriptor> ListFormats();

	IFormatDescriptor GetFormat(string formatId);

	void AddFilterBasedFormat(string id, string name, string mime, string extension);

	void RemoveFormat(string formatId);

	void EnableParsing(string formatId, bool enable);

	void SwitchParsing(string formatId, bool enable, bool parseWithIfilter);
}
