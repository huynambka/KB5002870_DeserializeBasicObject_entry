using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client.Analytics;

[ScriptType("SP.Analytics.AnalyticsUsageEntry", ServerTypeId = "{47228df5-e073-47ca-97a8-a0537b77a1df}")]
public sealed class AnalyticsUsageEntry : ClientObject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public AnalyticsUsageEntry(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public static void LogAnalyticsEvent(ClientRuntimeContext context, int eventTypeId, string itemId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{47228df5-e073-47ca-97a8-a0537b77a1df}", "LogAnalyticsEvent", new object[2] { eventTypeId, itemId });
		context.AddQuery(val);
	}

	[Remote]
	public static void LogAnalyticsEvent2(ClientRuntimeContext context, int eventTypeId, string itemId, Guid rollupScopeId, Guid siteId, string userId)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{47228df5-e073-47ca-97a8-a0537b77a1df}", "LogAnalyticsEvent2", new object[5] { eventTypeId, itemId, rollupScopeId, siteId, userId });
		context.AddQuery(val);
	}

	[Remote]
	public static void LogAnalyticsAppEvent(ClientRuntimeContext context, Guid appEventTypeId, string itemId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{47228df5-e073-47ca-97a8-a0537b77a1df}", "LogAnalyticsAppEvent", new object[2] { appEventTypeId, itemId });
		context.AddQuery(val);
	}

	[Remote]
	public static void LogAnalyticsAppEvent2(ClientRuntimeContext context, Guid appEventTypeId, string itemId, Guid rollupScopeId, Guid siteId, string userId)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{47228df5-e073-47ca-97a8-a0537b77a1df}", "LogAnalyticsAppEvent2", new object[5] { appEventTypeId, itemId, rollupScopeId, siteId, userId });
		context.AddQuery(val);
	}
}
