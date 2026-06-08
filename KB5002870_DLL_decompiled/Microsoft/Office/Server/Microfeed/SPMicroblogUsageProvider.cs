using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Microfeed;

[Guid("BE07220B-CF5D-4BBC-9B83-2BD9B1DB0670")]
internal class SPMicroblogUsageProvider : SPUsageProvider
{
	internal const string MicroblogUsageTelemetryTableName = "MicroblogUsageTelemetry";

	internal const int NVarCharSize = 256;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string Description
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override bool Hidden
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public static Microsoft.Office.Server.Microfeed.SPMicroblogUsageProvider Local
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override bool ProvisionSchema
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string TableName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override Type UsageEntryType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPMicroblogUsageProvider()
	{
	}

	public SPMicroblogUsageProvider(SPFarm farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static void RegisterUsageDefinition(Microsoft.Office.Server.Administration.UserProfileApplication upa)
	{
	}

	public static void UnregisterUsageDefinition(Microsoft.Office.Server.Administration.UserProfileApplication upa)
	{
	}
}
