using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlInclude(typeof(AndType))]
[XmlInclude(typeof(OrType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class MultipleOperandBooleanExpressionType : SearchExpressionType
{
	private SearchExpressionType[] itemsField;

	[XmlElement("And", typeof(AndType), Order = 0)]
	[XmlElement("Contains", typeof(ContainsExpressionType), Order = 0)]
	[XmlElement("Excludes", typeof(ExcludesType), Order = 0)]
	[XmlElement("Exists", typeof(ExistsType), Order = 0)]
	[XmlElement("IsEqualTo", typeof(IsEqualToType), Order = 0)]
	[XmlElement("IsGreaterThan", typeof(IsGreaterThanType), Order = 0)]
	[XmlElement("IsGreaterThanOrEqualTo", typeof(IsGreaterThanOrEqualToType), Order = 0)]
	[XmlElement("IsLessThan", typeof(IsLessThanType), Order = 0)]
	[XmlElement("IsLessThanOrEqualTo", typeof(IsLessThanOrEqualToType), Order = 0)]
	[XmlElement("IsNotEqualTo", typeof(IsNotEqualToType), Order = 0)]
	[XmlElement("Not", typeof(NotType), Order = 0)]
	[XmlElement("Or", typeof(OrType), Order = 0)]
	[XmlElement("SearchExpression", typeof(SearchExpressionType), Order = 0)]
	public SearchExpressionType[] Items
	{
		get
		{
			return itemsField;
		}
		set
		{
			itemsField = value;
		}
	}
}
