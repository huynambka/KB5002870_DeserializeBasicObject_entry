using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class ResourcesAttribute : Attribute
{
	public const string Undefined = "";

	private string name;

	private string cat;

	private string desc;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public string Category
	{
		get
		{
			return cat;
		}
		set
		{
			cat = value;
		}
	}

	public string Description
	{
		get
		{
			return desc;
		}
		set
		{
			desc = value;
		}
	}

	public ResourcesAttribute(string propName, string category, string description)
	{
		name = propName;
		cat = category;
		desc = description;
	}

	public ResourcesAttribute()
		: this("", "", "")
	{
	}
}
