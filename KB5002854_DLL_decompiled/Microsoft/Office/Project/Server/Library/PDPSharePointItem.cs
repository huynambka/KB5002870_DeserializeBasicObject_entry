using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.Library;

internal class PDPSharePointItem
{
	private const string displayNameProperty = "TitlePDP";

	private SPListItem sharePointItem;

	protected SPListItem SharePointListItem => sharePointItem;

	public virtual string DisplayName
	{
		get
		{
			return GetDisplayName(SharePointListItem);
		}
		set
		{
			SharePointListItem.Properties["TitlePDP"] = value;
			SharePointListItem.SystemUpdate(false);
		}
	}

	public virtual ProjectDetailPages.PageType PageType
	{
		get
		{
			if (SharePointListItem == null)
			{
				return ProjectDetailPages.PageType.None;
			}
			string text = Convert.ToString(((SPItem)SharePointListItem)["PageType"], CultureInfo.InvariantCulture);
			string[] array = text.Split('(', ')');
			try
			{
				return (ProjectDetailPages.PageType)int.Parse(array[1], CultureInfo.InvariantCulture.NumberFormat);
			}
			catch (IndexOutOfRangeException)
			{
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
			return ProjectDetailPages.PageType.None;
		}
	}

	public virtual string UrlName => SharePointListItem.Name;

	public virtual string Url => SharePointListItem.Url;

	public virtual Guid PDPUniqueId => SharePointListItem.UniqueId;

	public virtual int ID => ((SPItem)SharePointListItem).ID;

	internal PDPSharePointItem(SPListItem pdpListItem)
	{
		sharePointItem = pdpListItem;
	}

	public static string GetDisplayName(SPListItem item)
	{
		if (HasDisplayName(item))
		{
			return Convert.ToString(((SPItem)item)["TitlePDP"], CultureInfo.InvariantCulture);
		}
		return Path.GetFileNameWithoutExtension(item.Name);
	}

	internal static bool HasDisplayName(SPListItem item)
	{
		try
		{
			object obj = ((SPItem)item)["TitlePDP"];
			return obj != null && !string.IsNullOrEmpty(Convert.ToString(obj, CultureInfo.InvariantCulture));
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	internal virtual bool HasDisplayName()
	{
		return HasDisplayName(SharePointListItem);
	}
}
