using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[XmlType(Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200/200")]
public sealed class RowNumberBinding : Binding
{
	public override Binding Clone()
	{
		return new RowNumberBinding();
	}
}
