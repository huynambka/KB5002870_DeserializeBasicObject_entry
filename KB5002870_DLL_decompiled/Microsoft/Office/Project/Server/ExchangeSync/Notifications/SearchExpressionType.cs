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
[XmlInclude(typeof(ContainsExpressionType))]
[XmlInclude(typeof(ExcludesType))]
[XmlInclude(typeof(ExistsType))]
[XmlInclude(typeof(IsEqualToType))]
[XmlInclude(typeof(IsGreaterThanOrEqualToType))]
[XmlInclude(typeof(IsGreaterThanType))]
[XmlInclude(typeof(IsLessThanOrEqualToType))]
[XmlInclude(typeof(IsLessThanType))]
[XmlInclude(typeof(IsNotEqualToType))]
[XmlInclude(typeof(MultipleOperandBooleanExpressionType))]
[XmlInclude(typeof(NotType))]
[XmlInclude(typeof(OrType))]
[XmlInclude(typeof(TwoOperandExpressionType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class SearchExpressionType
{
}
