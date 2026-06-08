using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("88C87C0A-0337-4452-A8C7-EA6611AE5508")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDelayedContentTypeActivationUsageProvider : SPUsageProvider
{
	private const string name = "DelayedContentTypeActivationUsage";

	private readonly Lazy<List<SPColumnDefinition>> columns = new Lazy<List<SPColumnDefinition>>(() => new List<SPColumnDefinition>(1)
	{
		new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier),
		new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier),
		new SPColumnDefinition("WebTemplate", SqlDbType.NVarChar, 128),
		new SPColumnDefinition("ClassType", SqlDbType.Bit),
		new SPColumnDefinition("ContentTypeId", SqlDbType.VarBinary, 1024),
		new SPColumnDefinition("Success", SqlDbType.Bit),
		new SPColumnDefinition("ErrorMessage", SqlDbType.NVarChar, 3800)
	});

	public override string TableName => "DelayedContentTypeActivationUsage";

	public override IList<SPColumnDefinition> Columns => columns.Value;

	public override Type UsageEntryType => typeof(SPDelayedContentTypeActivationUsageEntry);

	public override string Description => "Delayed Content Type Activation Usage";

	public SPDelayedContentTypeActivationUsageProvider()
	{
	}

	public SPDelayedContentTypeActivationUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPDelayedContentTypeActivationUsageEntry(value);
	}

	internal static void LogUsage(Guid siteId, Guid webId, string webTemplate, bool classType, byte[] contentTypeId, bool success, string errorMessage)
	{
		SPUsageManager local = SPUsageManager.Local;
		if (local != null)
		{
			SPDelayedContentTypeActivationUsageEntry sPDelayedContentTypeActivationUsageEntry = new SPDelayedContentTypeActivationUsageEntry();
			sPDelayedContentTypeActivationUsageEntry.SiteId = siteId;
			sPDelayedContentTypeActivationUsageEntry.WebId = webId;
			sPDelayedContentTypeActivationUsageEntry.WebTemplate = webTemplate;
			sPDelayedContentTypeActivationUsageEntry.ClassType = classType;
			sPDelayedContentTypeActivationUsageEntry.ContentTypeId = contentTypeId;
			sPDelayedContentTypeActivationUsageEntry.Success = success;
			sPDelayedContentTypeActivationUsageEntry.ErrorMessage = ((errorMessage == null) ? errorMessage : ((errorMessage.Length > 3800) ? errorMessage.Substring(0, 3800) : errorMessage));
			SPDelayedContentTypeActivationUsageEntry usageEntry = sPDelayedContentTypeActivationUsageEntry;
			local.LogUsage(usageEntry);
		}
	}
}
