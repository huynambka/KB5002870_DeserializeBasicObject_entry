using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Internal.Charting.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WizardStepControl : UserControl, IHasLocalResources
{
	protected ImageTabList tablistMain;

	internal virtual int CurrentSubStep
	{
		get
		{
			if (tablistMain == null)
			{
				return -1;
			}
			return tablistMain.SelectedIndex;
		}
		set
		{
			if (tablistMain != null && value > -1 && value < tablistMain.Items.Count)
			{
				tablistMain.SelectedIndex = value;
			}
		}
	}

	internal virtual ChartPreview ChartPreview => null;

	public virtual void LoadFromModel()
	{
	}

	public virtual void SaveToModel()
	{
	}

	[CLSCompliant(false)]
	public static SPLimitedWebPartManager GetWebPartManager(string url)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPSite val = new SPSite(url);
		SPWeb val2 = val.OpenWeb();
		return val2.GetLimitedWebPartManager(url, PersonalizationScope.Shared);
	}
}
