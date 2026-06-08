using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.Web.Administration;

namespace Microsoft.Office.Server.Upgrade;

internal abstract class IisWebSiteAction : SPAction
{
	private string m_ApplicationRootDirectoryPath;

	protected SPIisWebSite SPIisWebSite
	{
		get
		{
			object upgradableObject = ((SPAction)this).UpgradableObject;
			return (SPIisWebSite)((upgradableObject is SPIisWebSite) ? upgradableObject : null);
		}
	}

	protected IisWebSiteSequence IisWebSiteSequence => ((SPAction)this).SPSequence as IisWebSiteSequence;

	protected string ApplicationRootDirectoryPath
	{
		get
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected O, but got Unknown
			if (m_ApplicationRootDirectoryPath == null)
			{
				int iisInstanceId = SPIisWebSite.InstanceId;
				try
				{
					((SPAction)this).Log.InfoTag(2467522u, string.Format(CultureInfo.InvariantCulture, "Obtaining home directory path for IIS Instance id={0}", new object[1] { iisInstanceId }));
					ServerManager val = new ServerManager();
					try
					{
						Site val2 = ((IEnumerable<Site>)val.Sites).First((Site s) => s.Id == iisInstanceId);
						m_ApplicationRootDirectoryPath = ((ConfigurationElementCollectionBase<VirtualDirectory>)(object)val2.Applications["/"].VirtualDirectories)[0].PhysicalPath;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					((SPAction)this).Log.InfoTag(2467523u, string.Format(CultureInfo.InvariantCulture, "Home directory path for IIS Instance id={0} is {1}", new object[2] { iisInstanceId, m_ApplicationRootDirectoryPath }));
				}
				catch (Exception ex)
				{
					((SPAction)this).Log.InfoTag(2467524u, string.Format(CultureInfo.InvariantCulture, "Exception getting the path of the virtual root for IIS_InstanceId={0}. Exception={1}", new object[2]
					{
						iisInstanceId,
						ex.ToString()
					}));
					throw;
				}
			}
			return m_ApplicationRootDirectoryPath;
		}
	}

	protected string ApplicationWebConfigurationPath => Path.Combine(ApplicationRootDirectoryPath, "web.config");
}
