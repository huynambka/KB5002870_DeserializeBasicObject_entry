using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Interfaces;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.2152")]
[Serializable]
[XmlInclude(typeof(AttachmentIdType))]
[XmlInclude(typeof(ItemIdType))]
[XmlInclude(typeof(OccurrenceItemIdType))]
[XmlInclude(typeof(RecurringMasterItemIdType))]
[XmlInclude(typeof(RequestAttachmentIdType))]
[XmlInclude(typeof(RootItemIdType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class BaseItemIdType
{
}
