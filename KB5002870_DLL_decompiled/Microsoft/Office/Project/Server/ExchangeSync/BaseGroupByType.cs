using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlInclude(typeof(DistinguishedGroupByType))]
[XmlInclude(typeof(GroupByType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class BaseGroupByType
{
	private SortDirectionType orderField;

	[XmlAttribute]
	public SortDirectionType Order
	{
		get
		{
			return orderField;
		}
		set
		{
			orderField = value;
		}
	}
}
