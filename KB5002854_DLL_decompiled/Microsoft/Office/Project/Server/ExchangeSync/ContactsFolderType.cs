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
public class ContactsFolderType : BaseFolderType
{
	private PermissionReadAccessType sharingEffectiveRightsField;

	private bool sharingEffectiveRightsFieldSpecified;

	private PermissionSetType permissionSetField;

	public PermissionReadAccessType SharingEffectiveRights
	{
		get
		{
			return sharingEffectiveRightsField;
		}
		set
		{
			sharingEffectiveRightsField = value;
		}
	}

	[XmlIgnore]
	public bool SharingEffectiveRightsSpecified
	{
		get
		{
			return sharingEffectiveRightsFieldSpecified;
		}
		set
		{
			sharingEffectiveRightsFieldSpecified = value;
		}
	}

	public PermissionSetType PermissionSet
	{
		get
		{
			return permissionSetField;
		}
		set
		{
			permissionSetField = value;
		}
	}
}
