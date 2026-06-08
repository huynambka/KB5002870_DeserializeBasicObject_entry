using System.Runtime.InteropServices;
using System.Security;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("bff32055-4896-4ad1-b222-73aeba0bbea8")]
public sealed class SPCertificateThumbprints : SPPersistedObject
{
	[Persisted]
	private string m_resourceProviderThumbprint;

	public static SPCertificateThumbprints Local
	{
		get
		{
			ULS.SendTraceTag(18650180u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Start retrieving Local certificate thumbprints persisted object.");
			SPCertificateThumbprints sPCertificateThumbprints = SPFarm.Local.GetChild<SPCertificateThumbprints>(string.Empty);
			if (sPCertificateThumbprints == null)
			{
				ULS.SendTraceTag(18650181u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "No existing certificate thumbprints persisted object found. Creating a new one.");
				sPCertificateThumbprints = new SPCertificateThumbprints(string.Empty, SPFarm.Local);
				ULS.SendTraceTag(18650182u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Certificate thumbprints persisted object successfully created.");
			}
			ULS.SendTraceTag(18650183u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "End retrieving Local certificate thumbprints persisted object.");
			return sPCertificateThumbprints;
		}
	}

	public string ResourceProviderThumbprint
	{
		get
		{
			ULS.SendTraceTag(18650184u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Current ResourceProvider thumbprint: " + m_resourceProviderThumbprint);
			return m_resourceProviderThumbprint;
		}
		set
		{
			ULS.SendTraceTag(18650185u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Start updating ResourceProvider thumbprint from: " + m_resourceProviderThumbprint);
			CheckWritePerms();
			ULS.SendTraceTag(18650186u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Passed security check. Updating ResourceProvider thumbprint to: " + value);
			m_resourceProviderThumbprint = value;
			ULS.SendTraceTag(18650187u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Done updating ResourceProvider thumbprint");
		}
	}

	public SPCertificateThumbprints()
	{
	}

	private SPCertificateThumbprints(string name, SPFarm parentFarm)
		: base(name, parentFarm)
	{
	}

	private void CheckWritePerms()
	{
		SPFarm farm = base.Farm;
		if (!farm.CurrentUserIsAdministrator())
		{
			SecurityException ex = new SecurityException(SPResource.GetString("AccessDenied"));
			ULS.SendExceptionTag(18650188u, ULSCat.msoulscat_WSS_General, ex);
			throw ex;
		}
	}
}
