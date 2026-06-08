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
public class ItemIdType : BaseItemIdType
{
	private string idField;

	private string changeKeyField;

	[XmlAttribute]
	public string Id
	{
		get
		{
			return idField;
		}
		set
		{
			idField = value;
		}
	}

	[XmlAttribute]
	public string ChangeKey
	{
		get
		{
			return changeKeyField;
		}
		set
		{
			changeKeyField = value;
		}
	}

	public override bool Equals(object obj)
	{
		if (!(obj is ItemIdType itemIdType))
		{
			return false;
		}
		if (itemIdType.idField == idField)
		{
			return itemIdType.changeKeyField == changeKeyField;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((changeKeyField != null) ? changeKeyField.GetHashCode() : 0) ^ ((idField != null) ? idField.GetHashCode() : 0);
	}
}
