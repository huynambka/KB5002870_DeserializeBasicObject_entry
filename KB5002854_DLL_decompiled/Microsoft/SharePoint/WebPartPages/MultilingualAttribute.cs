using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class MultilingualAttribute : Attribute
{
	private bool m_multilingual;

	public bool Multilingual
	{
		get
		{
			return m_multilingual;
		}
		set
		{
			m_multilingual = value;
		}
	}

	public MultilingualAttribute()
	{
		m_multilingual = true;
	}
}
