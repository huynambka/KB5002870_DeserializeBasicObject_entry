using System;
using System.Data.SqlClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class AssociationBuilder : MethodInstanceBuilder
{
	internal AssociationBuilder()
	{
	}

	internal override void MaterializeInto(MetadataObject s, SqlDataReader sqlReader)
	{
		base.MaterializeInto(s, sqlReader);
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987440u, ULSCat.msoulscat_SPS_BusinessData, "Materialized Association fields");
		}
	}
}
