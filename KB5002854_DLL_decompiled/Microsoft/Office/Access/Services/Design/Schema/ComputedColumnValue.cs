using System.Runtime.Serialization;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Expressions;

namespace Microsoft.Office.Access.Services.Design.Schema;

[DataContract]
public class ComputedColumnValue : ColumnValue
{
	internal override ExpressionContexts ExpressionParsingContext => ExpressionContexts.CalculatedColumn;

	public ComputedColumnValue(XElement axlValue)
		: this(axlValue, null)
	{
	}

	public ComputedColumnValue(Table table)
		: this(null, table)
	{
	}

	public ComputedColumnValue(XElement axlValue, Table table)
		: base(axlValue, table)
	{
	}
}
