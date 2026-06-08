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
