using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MdsCompliantAttribute : Attribute
{
	private bool isCompliant;

	public bool IsCompliant
	{
		get
		{
			return isCompliant;
		}
		set
		{
			isCompliant = value;
		}
	}

	public MdsCompliantAttribute()
	{
	}

	public MdsCompliantAttribute(bool isCompliant)
	{
		this.isCompliant = isCompliant;
	}
}
