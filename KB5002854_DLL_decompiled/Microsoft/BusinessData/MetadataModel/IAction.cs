using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.MetadataModel;

public interface IAction : IMetadataObject, IMetadataStruct
{
	byte Position { get; }

	bool IsOpenedInNewWindow { get; }

	string Url { get; }

	string ImageUrl { get; }

	IDataClass GetDataClass();

	INamedActionParameterDictionary GetActionParameters();

	string GetParameterizedUrl(IInstance instance);

	bool DoesWorkWith(IView view);
}
