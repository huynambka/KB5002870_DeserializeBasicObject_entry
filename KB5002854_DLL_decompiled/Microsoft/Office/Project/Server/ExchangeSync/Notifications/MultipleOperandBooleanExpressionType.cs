using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlInclude(typeof(AndType))]
[XmlInclude(typeof(OrType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class MultipleOperandBooleanExpressionType : SearchExpressionType
{
	private SearchExpressionType[] itemsField;

	[XmlElement("And", typeof(AndType))]
	[XmlElement("Contains", typeof(ContainsExpressionType))]
	[XmlElement("Excludes", typeof(ExcludesType))]
	[XmlElement("Exists", typeof(ExistsType))]
	[XmlElement("IsEqualTo", typeof(IsEqualToType))]
	[XmlElement("IsGreaterThan", typeof(IsGreaterThanType))]
	[XmlElement("IsGreaterThanOrEqualTo", typeof(IsGreaterThanOrEqualToType))]
	[XmlElement("IsLessThan", typeof(IsLessThanType))]
	[XmlElement("IsLessThanOrEqualTo", typeof(IsLessThanOrEqualToType))]
	[XmlElement("IsNotEqualTo", typeof(IsNotEqualToType))]
	[XmlElement("Not", typeof(NotType))]
	[XmlElement("Or", typeof(OrType))]
	[XmlElement("SearchExpression", typeof(SearchExpressionType))]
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
