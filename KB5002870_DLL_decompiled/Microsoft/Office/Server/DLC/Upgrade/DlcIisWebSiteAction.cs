using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.Web.Administration;

namespace Microsoft.Office.Server.DLC.Upgrade;

internal abstract class DlcIisWebSiteAction : SPAction
{
	private string appWebConfigPath;

	protected SPIisWebSite SPIisWebSite => (SPIisWebSite)((SPAction)this).UpgradableObject;

	protected DlcIisWebSiteSequence DlcIisWebSiteSequence => ((SPAction)this).SPSequence as DlcIisWebSiteSequence;

	protected string AppWebConfigPath
	{
		get
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected O, but got Unknown
			if (appWebConfigPath == null)
			{
				int iisInstanceId = SPIisWebSite.InstanceId;
				try
				{
					((SPAction)this).Log.DebugTag(2467460u, string.Format(CultureInfo.CurrentCulture, "Obtaining VrPath for IIS Instance id={0}", new object[1] { iisInstanceId }));
					ServerManager val = new ServerManager();
					try
					{
						Site val2 = ((IEnumerable<Site>)val.Sites).First((Site s) => s.Id == iisInstanceId);
						appWebConfigPath = ((ConfigurationElementCollectionBase<VirtualDirectory>)(object)val2.Applications["/"].VirtualDirectories)[0].PhysicalPath;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					((SPAction)this).Log.DebugTag(2467461u, string.Format(CultureInfo.CurrentCulture, "VrPath for IIS Instance id={0} is {1}", new object[2] { iisInstanceId, appWebConfigPath }));
				}
				catch (Exception ex)
				{
					string text = string.Format(CultureInfo.CurrentCulture, "Exception getting the path of the virtual root for IIS_InstanceId={0}. Exception={1}", new object[2]
					{
						iisInstanceId,
						ex.ToString()
					});
					((SPAction)this).Log.DebugTag(2467462u, text);
				}
			}
			return appWebConfigPath;
		}
	}

	public override void Commit()
	{
	}

	public override void Rollback()
	{
	}
}
