using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

public interface INamedPlugInFactory
{
	Type OutputType { get; }

	NamedPlugIn CreatePlugIn(string name);

	NamedPlugIn CreatePlugIn(string name, string namespaceValue);

	IEnumerator<string> GetAllRegisteredPlugIns();

	IEnumerable<Type> GetAllResolvingTypes();
}
