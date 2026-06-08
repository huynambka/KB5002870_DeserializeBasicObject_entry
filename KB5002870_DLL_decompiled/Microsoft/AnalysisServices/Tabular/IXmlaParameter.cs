using System.Xml;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Tabular;

internal abstract class IXmlaParameter
{
	public readonly string Name;

	protected IXmlaParameter(string name)
	{
		Name = name;
	}

	public abstract void WriteValue(XmlWriter xmlWriter);

	public abstract XElement ValueAsXElement();
}
