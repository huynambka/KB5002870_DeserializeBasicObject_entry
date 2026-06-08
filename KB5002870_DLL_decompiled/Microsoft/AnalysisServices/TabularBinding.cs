using System;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("2D3C7FA2-4F08-4f97-A3A5-C9E61015FC96")]
[XmlInclude(typeof(DsvTableBinding))]
[XmlInclude(typeof(QueryBinding))]
[XmlInclude(typeof(TableBinding))]
[XmlRoot("Source", Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public abstract class TabularBinding : Binding, ICloneable
{
	object ICloneable.Clone()
	{
		return Clone();
	}

	protected TabularBinding CopyTo(TabularBinding obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		return obj;
	}
}
