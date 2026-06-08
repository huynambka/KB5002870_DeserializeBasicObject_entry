using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ModifyWebPartsNode : ConsoleNode
{
	private bool childrenPopulated;

	public override AuthoringStates RequiredStates
	{
		get
		{
			return base.RequiredStates;
		}
		set
		{
			base.RequiredStates = value;
		}
	}

	public override ConsoleNodeCollection ChildConsoleNodes
	{
		get
		{
			if (childrenPopulated)
			{
				return base.ChildConsoleNodes;
			}
			EnsureChildNodes();
			return base.ChildConsoleNodes;
		}
	}

	public ModifyWebPartsNode()
	{
		childrenPopulated = false;
	}

	public ModifyWebPartsNode(ConsoleNode node)
		: base(node)
	{
		childrenPopulated = false;
	}

	private void EnsureChildNodes()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		if (!base.ReadyToCreateChildNodes || !ConsoleNode.IsValidStateForNode(RequiredStates, ConsoleNode.CurrentState(base.Page)))
		{
			return;
		}
		base.ChildConsoleNodes.Clear();
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ICachedPage pageForCurrentItem = managerForContextSite.ObjectFactory.GetPageForCurrentItem();
		if (pageForCurrentItem == null && ConsoleUtilities.ContextualFile == null)
		{
			return;
		}
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(base.Page);
		SPWebPartManager val = (SPWebPartManager)(object)((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null);
		WebPartCollection webPartCollection = ((WebPartManager)(object)val)?.WebParts;
		if (webPartCollection == null)
		{
			return;
		}
		foreach (WebPart item in webPartCollection)
		{
			if (!item.IsClosed && item.Zone != null)
			{
				WebPart val2 = (WebPart)(object)((item is WebPart) ? item : null);
				if (val2 == null || (val != null && (int)val.GetPermissions((WebPart)(object)val2) != 2 && val2.IsIncluded))
				{
					AddNewNodeForPart(base.Page, item);
				}
			}
		}
	}

	private void AddNewNodeForPart(Page page, WebPart webPart)
	{
		ConsoleNode consoleNode = new ConsoleNode(this);
		ModifyWebPartAction modifyWebPartAction = new ModifyWebPartAction(webPart);
		modifyWebPartAction.Page = base.Page;
		consoleNode.Action = modifyWebPartAction;
		base.ChildConsoleNodes.Add(consoleNode);
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		EnsureChildNodes();
		if (base.HasChildNodes)
		{
			return base.IsCurrentlyEnabled(currentState);
		}
		return false;
	}
}
