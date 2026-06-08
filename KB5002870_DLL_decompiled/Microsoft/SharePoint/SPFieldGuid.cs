using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldGuid", ServerTypeId = "{768B27AA-A4E0-4cfb-9956-1F7F0E93FB42}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldGuid : SPField
{
	private Guid m_previewValueTyped = Guid.Empty;

	public override Type FieldValueType => typeof(Guid);

	public override object PreviewValueTyped
	{
		get
		{
			if (m_previewValueTyped.Equals(Guid.Empty))
			{
				m_previewValueTyped = Guid.NewGuid();
			}
			return m_previewValueTyped;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			GuidField guidField = new GuidField();
			guidField.FieldName = base.InternalName;
			return guidField;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl => new Microsoft.SharePoint.MobileControls.SPMobileGuidField();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl => new Microsoft.SharePoint.Mobile.WebControls.SPMobileGuidField();

	public SPFieldGuid(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldGuid(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldGuid(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	internal SPFieldGuid(SPFieldCollection fields, int index, string typeName)
		: base(fields, index, typeName)
	{
	}
}
