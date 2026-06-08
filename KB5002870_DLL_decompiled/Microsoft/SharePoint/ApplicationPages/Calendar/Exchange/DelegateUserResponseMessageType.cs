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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class DelegateUserResponseMessageType : ResponseMessageType
{
	private DelegateUserType delegateUserField;

	[XmlElement(Order = 0)]
	public DelegateUserType DelegateUser
	{
		get
		{
			return delegateUserField;
		}
		set
		{
			delegateUserField = value;
		}
	}
}
