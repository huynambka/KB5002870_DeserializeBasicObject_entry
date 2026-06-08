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
public class FindFolderResponseMessageType : ResponseMessageType
{
	private FindFolderParentType rootFolderField;

	[XmlElement(Order = 0)]
	public FindFolderParentType RootFolder
	{
		get
		{
			return rootFolderField;
		}
		set
		{
			rootFolderField = value;
		}
	}
}
