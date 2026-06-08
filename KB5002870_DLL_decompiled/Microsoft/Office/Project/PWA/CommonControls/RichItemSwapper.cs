using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RichItemSwapper : PJUserControl
{
	protected const string ITEM_LEFT_ARROW = "&lt;";

	protected const string ITEM_RIGHT_ARROW = "&gt;";

	protected const string ALL_LEFT_ARROW = "&lt;&lt;";

	protected const string ALL_RIGHT_ARROW = "&gt;&gt;";

	private Unit _SourceListWidth = new Unit("300px");

	private Unit _TargetListWidth = new Unit("300px");

	private Unit _ListHeight = new Unit("400px");

	private int _TargetListSoftLimit;

	private int _TargetListHardLimit;

	private bool _ShowMoveItemToTargetButton = true;

	private bool _ShowMoveAllToTargetButton = true;

	private bool _ShowMoveItemToSourceButton = true;

	private bool _ShowMoveAllToSourceButton = true;

	private bool _alphaItemsAreRequired;

	private bool _betaItemsAreRequired;

	private string _SourceListLabel = PJUtility.GetLocalizedString("LIBRARY_RICHITEMSWAPPER_SOURCE_LIST_LABEL");

	private string _TargetListLabel = PJUtility.GetLocalizedString("LIBRARY_RICHITEMSWAPPER_TARGET_LIST_LABEL");

	private string _MoveItemToTargetTooltip = PJUtility.GetLocalizedString("LIBRARY_RICHITEMSWAPPER_MOVE_ITEM_TO_TARGET_TOOLTIP");

	private string _MoveAllToTargetTooltip = PJUtility.GetLocalizedString("LIBRARY_RICHITEMSWAPPER_MOVE_ALL_TO_TARGET_TOOLTIP");

	private string _MoveItemToSourceTooltip = PJUtility.GetLocalizedString("LIBRARY_RICHITEMSWAPPER_MOVE_ITEM_TO_SOURCE_TOOLTIP");

	private string _MoveAllToSourceTooltip = PJUtility.GetLocalizedString("LIBRARY_RICHITEMSWAPPER_MOVE_ALL_TO_SOURCE_TOOLTIP");

	private string _ReorderUpTooltip = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BETA_UP_BTN_TOOLTIP");

	private string _ReorderDownTooltip = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BETA_DOWN_BTN_TOOLTIP");

	private IList<object> _TargetListKeys = new List<object>();

	public Panel SourcePanelContainer { get; set; }

	public Panel TargetPanelContainer { get; set; }

	public Unit SourceListWidth
	{
		get
		{
			return _SourceListWidth;
		}
		set
		{
			_SourceListWidth = value;
		}
	}

	public Unit TargetListWidth
	{
		get
		{
			return _TargetListWidth;
		}
		set
		{
			_TargetListWidth = value;
		}
	}

	public Unit ListHeight
	{
		get
		{
			return _ListHeight;
		}
		set
		{
			_ListHeight = value;
		}
	}

	public int TargetListSoftLimit
	{
		get
		{
			return _TargetListSoftLimit;
		}
		set
		{
			_TargetListSoftLimit = value;
		}
	}

	public int TargetListHardLimit
	{
		get
		{
			return _TargetListHardLimit;
		}
		set
		{
			_TargetListHardLimit = value;
		}
	}

	public bool ShowMoveItemToTargetButton
	{
		get
		{
			return _ShowMoveItemToTargetButton;
		}
		set
		{
			_ShowMoveItemToTargetButton = value;
		}
	}

	public bool ShowMoveAllToTargetButton
	{
		get
		{
			return _ShowMoveAllToTargetButton;
		}
		set
		{
			_ShowMoveAllToTargetButton = value;
		}
	}

	public bool ShowMoveItemToSourceButton
	{
		get
		{
			return _ShowMoveItemToSourceButton;
		}
		set
		{
			_ShowMoveItemToSourceButton = value;
		}
	}

	public bool ShowMoveAllToSourceButton
	{
		get
		{
			return _ShowMoveAllToSourceButton;
		}
		set
		{
			_ShowMoveAllToSourceButton = value;
		}
	}

	public bool AlphaItemsAreRequired
	{
		get
		{
			return _alphaItemsAreRequired;
		}
		set
		{
			_alphaItemsAreRequired = value;
		}
	}

	public bool BetaItemsAreRequired
	{
		get
		{
			return _betaItemsAreRequired;
		}
		set
		{
			_betaItemsAreRequired = value;
		}
	}

	public string SourceListLabel
	{
		get
		{
			string result = _SourceListLabel;
			if (AlphaItemsAreRequired)
			{
				result = PJUtility.GetLocalizedString("SHARED_REQUIRED_FIELD_INDICATOR") + _SourceListLabel;
			}
			return result;
		}
		set
		{
			_SourceListLabel = value;
		}
	}

	public string TargetListLabel
	{
		get
		{
			string result = _TargetListLabel;
			if (BetaItemsAreRequired)
			{
				result = PJUtility.GetLocalizedString("SHARED_REQUIRED_FIELD_INDICATOR") + _TargetListLabel;
			}
			return result;
		}
		set
		{
			_TargetListLabel = value;
		}
	}

	public string MoveItemToTargetTooltip
	{
		get
		{
			return _MoveItemToTargetTooltip;
		}
		set
		{
			_MoveItemToTargetTooltip = value;
		}
	}

	public string MoveAllToTargetTooltip
	{
		get
		{
			return _MoveAllToTargetTooltip;
		}
		set
		{
			_MoveAllToTargetTooltip = value;
		}
	}

	public string MoveItemToSourceTooltip
	{
		get
		{
			return _MoveItemToSourceTooltip;
		}
		set
		{
			_MoveItemToSourceTooltip = value;
		}
	}

	public string MoveAllToSourceTooltip
	{
		get
		{
			return _MoveAllToSourceTooltip;
		}
		set
		{
			_MoveAllToSourceTooltip = value;
		}
	}

	public string ReorderUpTooltip
	{
		get
		{
			return _ReorderUpTooltip;
		}
		set
		{
			_ReorderUpTooltip = value;
		}
	}

	public string ReorderDownTooltip
	{
		get
		{
			return _ReorderDownTooltip;
		}
		set
		{
			_ReorderDownTooltip = value;
		}
	}

	public string MoveItemToTargetSymbol => "&gt;";

	public string MoveItemToSourceSymbol => "&lt;";

	public string MoveAllToTargetSymbol => "&gt;&gt;";

	public string MoveAllToSourceSymbol => "&lt;&lt;";

	public string TargetListKeysClientVariable => PJUtility.FormatString("g_{0}_TargetListKeys", ID);

	public string GetHeightAndWidth()
	{
		return PJUtility.FormatString("height: {0};", ListHeight.ToString());
	}

	public void SetTargetListKeys(IList<int> keys)
	{
		_TargetListKeys.Clear();
		foreach (int key in keys)
		{
			_TargetListKeys.Add(key);
		}
	}

	public void SetTargetListKeys(IList<string> keys)
	{
		_TargetListKeys.Clear();
		foreach (string key in keys)
		{
			_TargetListKeys.Add(key);
		}
	}

	public void SetTargetListKeys(IList<Guid> keys)
	{
		_TargetListKeys.Clear();
		foreach (Guid key in keys)
		{
			_TargetListKeys.Add(key);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (Page is IPJWebPage)
		{
			IPJWebPage iPJWebPage = Page as IPJWebPage;
			iPJWebPage.AddClientIDReference(this);
		}
		base.OnLoad(e);
		SetTargetListKeysClientScript();
		ScriptLink.RegisterScriptAfterUI(Page, "SP.UI.ComboBox.js", false, false);
		ScriptLink.RegisterScriptAfterUI(Page, "jsgrid.js", false, false);
		ScriptLink.RegisterScriptAfterUI(Page, PJUtility.PWALibraryPath("RichItemSwapper.js"), false);
	}

	private void SetTargetListKeysClientScript()
	{
		string text = PJUtility.FormatString("\r\nvar {0} = {1};\r\n", TargetListKeysClientVariable, GetTargetListKeys());
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), PJUtility.FormatString("{0}_TargetListScriptKey", ID), text);
	}

	private string GetTargetListKeys()
	{
		return Serializer.Shared.SerializeToJson((object)_TargetListKeys);
	}
}
