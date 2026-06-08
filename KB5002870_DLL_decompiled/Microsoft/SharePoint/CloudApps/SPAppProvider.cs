using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CloudApps;

[Guid("77025284-E39F-48D0-9670-FEA5B4F30F73")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPAppProvider : SPPersistedObject
{
	private static SPAppProvider s_local;

	internal static SPAppProvider Local => s_local;

	public SPAppProvider()
		: base(string.Empty, SPFarm.Local)
	{
	}

	static SPAppProvider()
	{
		s_local = GetSPAppProviderFromConfigDB();
		if (s_local == null)
		{
			ULS.SendTraceTag(6145942u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Setting SPAppProvider.Local to SPAppProvider instance");
			s_local = new SPAppProvider();
		}
	}

	private static SPAppProvider GetSPAppProviderFromConfigDB()
	{
		SPAppProvider sPAppProvider = null;
		SPFarm local = SPFarm.Local;
		if (local == null)
		{
			ULS.SendTraceTag(6145943u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to get SPAppProvider from config database since SPFarm.Local is null");
			return null;
		}
		SPPersistedTypeCollection<SPAppProvider> source = new SPPersistedTypeCollection<SPAppProvider>(local);
		source.Count();
		_ = SPGlobal.IsSPO;
		sPAppProvider = source.ElementAtOrDefault(0);
		_ = SPGlobal.IsSPO;
		return sPAppProvider;
	}

	protected internal virtual string GetAddIns(string addInType)
	{
		return null;
	}

	protected internal virtual string GetAddIns(string addInType, string userPrincipalName)
	{
		return null;
	}

	protected internal virtual SPFileHandlerWOPIProperties GetFileHandlerWOPIProperties(string fileUrl, string appId)
	{
		return null;
	}

	protected internal virtual void CreateApplicationObject(string appId)
	{
	}

	protected internal virtual void LinkServicePrincipalToDevTenant(SPAppPrincipal appPrincipal)
	{
	}
}
