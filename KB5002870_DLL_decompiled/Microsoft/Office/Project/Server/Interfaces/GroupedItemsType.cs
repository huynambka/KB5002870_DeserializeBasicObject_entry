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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class GroupedItemsType
{
	private string groupIndexField;

	private ArrayOfRealItemsType itemsField;

	[XmlElement(Order = 0)]
	public string GroupIndex
	{
		get
		{
			return groupIndexField;
		}
		set
		{
			groupIndexField = value;
		}
	}

	[XmlElement(Order = 1)]
	public ArrayOfRealItemsType Items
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
