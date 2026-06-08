using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DDC RID: 3548
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlInclude(typeof(TentativelyAcceptItemType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlInclude(typeof(DeclineItemType))]
	[DebuggerStepThrough]
	[XmlInclude(typeof(AcceptItemType))]
	[Serializable]
	public class WellKnownResponseObjectType : ResponseObjectType
	{
	}
}
