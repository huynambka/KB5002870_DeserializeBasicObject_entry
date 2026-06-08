using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class PermissionType : BasePermissionType
{
	private PermissionReadAccessType readItemsField;

	private bool readItemsFieldSpecified;

	private PermissionLevelType permissionLevelField;

	public PermissionReadAccessType ReadItems
	{
		get
		{
			return readItemsField;
		}
		set
		{
			readItemsField = value;
		}
	}

	[XmlIgnore]
	public bool ReadItemsSpecified
	{
		get
		{
			return readItemsFieldSpecified;
		}
		set
		{
			readItemsFieldSpecified = value;
		}
	}

	public PermissionLevelType PermissionLevel
	{
		get
		{
			return permissionLevelField;
		}
		set
		{
			permissionLevelField = value;
		}
	}
}
