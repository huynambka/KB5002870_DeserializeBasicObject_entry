using Microsoft.Ceres.Evaluation.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal class InputField
{
	internal string Name { get; private set; }

	internal ITypeDescriptor Type { get; private set; }

	internal InputField(string name, ITypeDescriptor type)
	{
		Name = name;
		Type = type;
	}
}
