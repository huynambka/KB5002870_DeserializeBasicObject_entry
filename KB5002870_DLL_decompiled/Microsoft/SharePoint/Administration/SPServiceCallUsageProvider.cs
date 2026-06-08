using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("788BF20F-03F0-4d59-BE51-F6707DD69188")]
internal sealed class SPServiceCallUsageProvider : SPUsageProvider
{
	internal const string s_TableName = "ServiceCalls";

	public override IList<SPColumnDefinition> Columns => SPServiceCallUsageFields.BuildColumnDefinitionList();

	public override string TableName => "ServiceCalls";

	public override bool ProvisionSchema => true;

	public override Type UsageEntryType => typeof(SPServiceCallUsageEntry);

	public override bool Hidden => false;

	public override string Description => "Definition of usage fields for service calls";

	public SPServiceCallUsageProvider()
	{
	}

	public SPServiceCallUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPServiceCallUsageEntry(value);
	}

	public static void RegisterUsageProvider()
	{
		SPServiceCallUsageProvider local = SPUsageDefinition.GetLocal<SPServiceCallUsageProvider>();
		if (null != local)
		{
			local.Enabled = true;
			local.Update();
		}
	}
}
