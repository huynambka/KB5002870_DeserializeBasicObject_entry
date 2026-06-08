using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileFieldMetaData : SPMobileComponent
{
	private string m_InternalName;

	private string m_DisplayName;

	public virtual string InternalName
	{
		get
		{
			if (m_InternalName == null && Field != null)
			{
				m_InternalName = Field.InternalName;
			}
			return m_InternalName;
		}
	}

	public virtual string DisplayName
	{
		get
		{
			if (m_DisplayName == null && Field != null)
			{
				m_DisplayName = Field.Title;
			}
			return m_DisplayName;
		}
	}

	protected bool Required
	{
		get
		{
			if (Field == null)
			{
				throw new SPException(SPResource.GetString("FieldNotFound", base.FieldName));
			}
			return Field.Required;
		}
	}
}
