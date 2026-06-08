using System;

namespace Microsoft.Office.Project.PWA;

public static class RibbonEnumHelper
{
	public static string GetId(this RibbonTab ribbonTab)
	{
		return ribbonTab switch
		{
			RibbonTab.SPRibbon_ReadTabId => "Ribbon.Read", 
			RibbonTab.SPRibbon_FormatTextTabId => "Ribbon.FormatText", 
			RibbonTab.SPRibbon_TimelineTabId => "Ribbon.Timeline", 
			_ => GetRibbonItemId(ribbonTab), 
		};
	}

	public static string GetId(this RibbonContextualGroupId ribbonContextualGroupId)
	{
		return GetRibbonItemId(ribbonContextualGroupId);
	}

	public static string GetId(this RibbonContextualGroupCommand ribbonContextualGroupCommand)
	{
		return GetRibbonItemId(ribbonContextualGroupCommand);
	}

	public static string GetId(this RibbonItem ribbonItem)
	{
		return GetRibbonItemId(ribbonItem);
	}

	private static string GetRibbonItemId(Enum ribbonItem)
	{
		return ribbonItem.ToString().Replace("_", ".");
	}
}
