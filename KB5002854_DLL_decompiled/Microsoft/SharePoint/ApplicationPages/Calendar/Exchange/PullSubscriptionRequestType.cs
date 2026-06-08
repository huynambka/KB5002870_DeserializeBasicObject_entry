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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class PullSubscriptionRequestType : BaseSubscriptionRequestType
{
	private int timeoutField;

	[XmlElement(Order = 0)]
	public int Timeout
	{
		get
		{
			return timeoutField;
		}
		set
		{
			timeoutField = value;
		}
	}
}
