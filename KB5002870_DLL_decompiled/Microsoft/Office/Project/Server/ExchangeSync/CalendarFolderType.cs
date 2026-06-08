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
public class CalendarFolderType : BaseFolderType
{
	private CalendarPermissionReadAccessType sharingEffectiveRightsField;

	private bool sharingEffectiveRightsFieldSpecified;

	private CalendarPermissionSetType permissionSetField;

	public CalendarPermissionReadAccessType SharingEffectiveRights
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

	public CalendarPermissionSetType PermissionSet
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
