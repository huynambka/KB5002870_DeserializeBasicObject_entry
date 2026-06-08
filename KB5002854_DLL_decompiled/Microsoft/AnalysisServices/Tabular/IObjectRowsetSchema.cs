using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Tabular;

internal interface IObjectRowsetSchema
{
	XElement XmlSchema { get; }

	IList<string> OrderedPropertyList { get; }
}
