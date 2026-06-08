using System;
using System.Globalization;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal static class DbSystemPropertyParser
{
	public const string SqlAuthenticationModePropertyName = "AuthenticationMode";

	internal static DbAuthenticationMode GetDbAuthenticationMode(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		DbAuthenticationMode dbAuthenticationMode = DbAuthenticationMode.RevertToSelf;
		if (lobSystemInstanceProperties.ContainsKey("AuthenticationMode"))
		{
			object obj = lobSystemInstanceProperties["AuthenticationMode"];
			if (obj == null || !(obj is DbAuthenticationMode))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8842), new object[2] { "AuthenticationMode", obj }));
			}
			dbAuthenticationMode = (DbAuthenticationMode)obj;
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(926507893u, ULSCat.msoulscat_SPS_BusinessData, "Chose " + dbAuthenticationMode.ToString() + " auth mode");
		}
		return dbAuthenticationMode;
	}
}
