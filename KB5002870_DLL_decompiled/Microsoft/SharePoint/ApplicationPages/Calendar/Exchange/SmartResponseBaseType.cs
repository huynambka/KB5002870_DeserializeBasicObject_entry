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
[XmlInclude(typeof(CancelCalendarItemType))]
[XmlInclude(typeof(ForwardItemType))]
[XmlInclude(typeof(ReplyAllToItemType))]
[XmlInclude(typeof(ReplyToItemType))]
[XmlInclude(typeof(SmartResponseType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class SmartResponseBaseType : ResponseObjectType
{
}
