using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Portal.WebControls;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class ResolveNamesType : BaseRequestType
{
	private string unresolvedEntryField;

	private bool returnFullContactDataField;

	public string UnresolvedEntry
	{
		get
		{
			return unresolvedEntryField;
		}
		set
		{
			unresolvedEntryField = value;
		}
	}

	[XmlAttribute]
	public bool ReturnFullContactData
	{
		get
		{
			return returnFullContactDataField;
		}
		set
		{
			returnFullContactDataField = value;
		}
	}
}
