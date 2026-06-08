using System;
using System.Collections;
using System.Globalization;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;

namespace Microsoft.AnalysisServices.BackEnd;

internal static class DataSourceUtil
{
	private const string SSPI_TEXT = "sspi";

	private const string TRUE_TEXT = "true";

	internal static void UpdateDMConnections(DataModelingSandbox sandbox, bool IsAzure, out ArrayList warnings)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		TabularNotImplementedException.ThrowIfTabular(sandbox, "Not implemented: UpdateDMConnections");
		warnings = new ArrayList();
		foreach (DataSource item in ((DataModelingSandboxAmo)sandbox.Impl).DataSourceConnections())
		{
			if (IsAzure)
			{
				if ((int)item.ImpersonationInfo.ImpersonationMode != 5 && (int)item.ImpersonationInfo.ImpersonationMode != 1)
				{
					sandbox.SetDataSourceImpersonationMode(item, (ImpersonationMode)5);
					warnings.Add(StorageSR.TargetServerPlatform_Warning_UnsupportedImpersonationMode(((NamedComponent)item).Name));
				}
				ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(Convert.ToString(item.ConnectionString, CultureInfo.InvariantCulture));
				if (connectionStringBuilder.ContainsParameter("Integrated Security"))
				{
					string a = connectionStringBuilder["Integrated Security"];
					if (string.Equals(a, "sspi", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "true", StringComparison.OrdinalIgnoreCase))
					{
						warnings.Add(StorageSR.TargetServerPlatform_Warning_UnsupportedConnectionStringAuthentication(((NamedComponent)item).Name));
					}
				}
				connectionStringBuilder = null;
			}
			else if ((int)item.ImpersonationInfo.ImpersonationMode == 5)
			{
				sandbox.SetDataSourceImpersonationMode(item, (ImpersonationMode)1);
				warnings.Add(StorageSR.TargetServerPlatform_Warning_UnsupportedImpersonationMode(((NamedComponent)item).Name));
			}
		}
	}
}
