using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class ManagedLinkAttribute : Attribute
{
	private bool m_fixup;

	private bool m_convertServerLinksToRelative;

	public bool Fixup
	{
		get
		{
			return m_fixup;
		}
		set
		{
			m_fixup = value;
		}
	}

	public bool ConvertServerLinksToRelative
	{
		get
		{
			return m_convertServerLinksToRelative;
		}
		set
		{
			m_convertServerLinksToRelative = value;
		}
	}

	public ManagedLinkAttribute()
	{
		m_fixup = true;
		m_convertServerLinksToRelative = true;
	}
}
