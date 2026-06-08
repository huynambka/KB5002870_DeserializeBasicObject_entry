using System;
using System.Reflection;

namespace Microsoft.Office.Server.Search.ClickPredict;

public class TypeLookupEventArgs : EventArgs
{
	public Assembly Assembly { get; private set; }

	public string TypeName { get; private set; }

	public Type Type { get; set; }

	public TypeLookupEventArgs(Assembly assembly, string typeName)
	{
		Assembly = assembly;
		TypeName = typeName;
	}
}
