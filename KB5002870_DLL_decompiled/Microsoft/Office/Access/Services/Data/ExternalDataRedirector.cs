using System;
using System.Threading;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Data;

internal static class ExternalDataRedirector
{
	private const string localDBInstanceName = "Access";

	private static readonly bool s_externalDataEnabled = InitExternalDataEnabled();

	private static readonly Lazy<ExternalDataProvider> s_externalDataProvider = new Lazy<ExternalDataProvider>(() => new ExternalDataProvider("Access"), LazyThreadSafetyMode.ExecutionAndPublication);

	private static bool ExternalDataEnabled => s_externalDataEnabled;

	private static ExternalDataProvider ExternalDataProviderInstance => s_externalDataProvider.Value;

	public static IReadOnlyDataProvider GetProviderIfExternal(AccessObjectSchema objectSchema)
	{
		if (RedirectToExternalDataProvider(objectSchema))
		{
			return ExternalDataProviderInstance;
		}
		return null;
	}

	public static bool IsExternalProvider(IReadOnlyDataProvider dataProvider)
	{
		return dataProvider is ExternalDataProvider;
	}

	private static bool RedirectToExternalDataProvider(AccessObjectSchema objectSchema)
	{
		if (!ExternalDataEnabled)
		{
			return false;
		}
		if (objectSchema.RemotedSchemaTable.Rows.Count == 0)
		{
			ULS.SendTraceTag(840138u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Verbose, "ExternalDataRedirector.GetData: No supporting External Links found for object '{0}', falling back to local execution.", objectSchema.ObjectName);
			return false;
		}
		return true;
	}

	private static bool InitExternalDataEnabled()
	{
		bool productRegKeyFlag = RegUtil.GetProductRegKeyFlag(RegUtil.KeyName.EnableExternalData, defaultValue: true);
		ULS.SendTraceTag(840140u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "External data is {0}.", productRegKeyFlag ? "enabled" : "disabled");
		return productRegKeyFlag;
	}
}
