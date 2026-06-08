using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.CommandUI;

namespace Microsoft.Office.Project.PWA;

public class RibbonInitializer
{
	private Page _Page;

	private bool _HideBrowseTab;

	private RibbonTab _InitialTab;

	private RibbonTab[] _VisibleTabs;

	private RibbonContextualGroup[] _ContextualGroups;

	private RibbonItem[] _TrimmedItems;

	private bool _CanOverWriteInitialTab;

	private bool _ServerRendered;

	public bool HideBrowseTab
	{
		get
		{
			return _HideBrowseTab;
		}
		set
		{
			_HideBrowseTab = value;
		}
	}

	public RibbonTab InitialTab
	{
		get
		{
			return _InitialTab;
		}
		set
		{
			_InitialTab = value;
		}
	}

	public RibbonTab[] VisibleTabs
	{
		get
		{
			return _VisibleTabs;
		}
		set
		{
			_VisibleTabs = value;
		}
	}

	public RibbonContextualGroup[] ContextualGroups
	{
		get
		{
			return _ContextualGroups;
		}
		set
		{
			_ContextualGroups = value;
		}
	}

	public RibbonItem[] TrimmedItems
	{
		get
		{
			return _TrimmedItems;
		}
		set
		{
			_TrimmedItems = value;
		}
	}

	public bool CanOverWriteInitialTab
	{
		get
		{
			return _CanOverWriteInitialTab;
		}
		set
		{
			_CanOverWriteInitialTab = value;
		}
	}

	public bool ServerRendered
	{
		get
		{
			return _ServerRendered;
		}
		set
		{
			_ServerRendered = value;
		}
	}

	public bool MinimizeRibbon { get; set; }

	public RibbonInitializer(Page page)
	{
		_Page = page;
		_ServerRendered = true;
	}

	internal bool Initialize(PJContext pjContext)
	{
		ScriptLink.RegisterScriptAfterUI(_Page, PJUtility.PWAResxFile(new string[1] { "RibbonPage" }), false);
		pjContext.RibbonScriptManager.RegisterStartupScript(_Page, pjContext);
		SPRibbon current = SPRibbon.GetCurrent(_Page);
		if (current == null)
		{
			return false;
		}
		((Ribbon)(object)current).CommandUIVisible = true;
		((Ribbon)(object)current).Minimized = MinimizeRibbon;
		if (((Ribbon)(object)current).ServerRendered)
		{
			((Ribbon)(object)current).ServerRendered = _ServerRendered;
		}
		if (CanOverWriteInitialTab || string.IsNullOrEmpty(((WebControl)(object)current).Attributes["InitialTabHasBeenSet"]))
		{
			((Ribbon)(object)current).InitialTabId = _InitialTab.GetId();
			((WebControl)(object)current).Attributes.Add("InitialTabHasBeenSet", "1");
		}
		if (!_HideBrowseTab)
		{
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.Read");
		}
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(_Page);
		SPWebPartManager val = (SPWebPartManager)(object)((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null);
		if (val == null || ((WebPartManager)(object)val).DisplayMode == WebPartManager.BrowseDisplayMode)
		{
			((Ribbon)(object)current).DisableVisibilityContext("WSSPageStateVisibilityContext");
			((Ribbon)(object)current).DisableVisibilityContext("WSSWebPartPage");
		}
		if (_VisibleTabs != null)
		{
			RibbonTab[] visibleTabs = _VisibleTabs;
			foreach (RibbonTab ribbonTab in visibleTabs)
			{
				((Ribbon)(object)current).MakeTabAvailable(ribbonTab.GetId());
			}
		}
		if (_ContextualGroups != null)
		{
			RibbonContextualGroup[] contextualGroups = _ContextualGroups;
			foreach (RibbonContextualGroup ribbonContextualGroup in contextualGroups)
			{
				if (ribbonContextualGroup.NormalizeGroup)
				{
					((Ribbon)(object)current).NormalizeContextualGroup(ribbonContextualGroup.GetId(), (string)null);
				}
			}
		}
		if (!IsPageInEditMode() && !PDPFeature.IsPageInPDPContext(_Page))
		{
			((Ribbon)(object)current).TrimById("Ribbon.WebPartPage");
		}
		if (_TrimmedItems != null)
		{
			RibbonItem[] trimmedItems = _TrimmedItems;
			foreach (RibbonItem ribbonItem in trimmedItems)
			{
				((Ribbon)(object)current).TrimById(ribbonItem.GetId());
			}
		}
		return true;
	}

	private bool IsPageInEditMode()
	{
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(_Page);
		return ((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null).DisplayMode != WebPartManager.BrowseDisplayMode;
	}
}
