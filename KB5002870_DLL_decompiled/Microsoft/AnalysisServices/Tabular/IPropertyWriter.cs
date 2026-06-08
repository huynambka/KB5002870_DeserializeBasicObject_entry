using System;

namespace Microsoft.AnalysisServices.Tabular;

internal interface IPropertyWriter
{
	void WriteProperty<T>(string propName, T propValue);

	void WriteProperty(string propName, Type propType, object propValue);
}
