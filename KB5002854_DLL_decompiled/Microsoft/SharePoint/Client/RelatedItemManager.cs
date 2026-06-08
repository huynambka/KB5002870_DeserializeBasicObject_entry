using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RelatedItemManager", ServerTypeId = "{23af17db-2585-4d17-82a7-aa9e3fba099d}")]
public class RelatedItemManager : ClientObject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public RelatedItemManager(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public static ClientResult<RelatedItem[]> GetRelatedItems(ClientRuntimeContext context, string SourceListName, int SourceItemID)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{23af17db-2585-4d17-82a7-aa9e3fba099d}", "GetRelatedItems", new object[2] { SourceListName, SourceItemID });
		context.AddQuery(val);
		ClientResult<RelatedItem[]> val2 = new ClientResult<RelatedItem[]>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<RelatedItem[]> GetPageOneRelatedItems(ClientRuntimeContext context, string SourceListName, int SourceItemID)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{23af17db-2585-4d17-82a7-aa9e3fba099d}", "GetPageOneRelatedItems", new object[2] { SourceListName, SourceItemID });
		context.AddQuery(val);
		ClientResult<RelatedItem[]> val2 = new ClientResult<RelatedItem[]>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static void AddSingleLink(ClientRuntimeContext context, string SourceListName, int SourceItemID, string SourceWebUrl, string TargetListName, int TargetItemID, string TargetWebUrl, bool TryAddReverseLink)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{23af17db-2585-4d17-82a7-aa9e3fba099d}", "AddSingleLink", new object[7] { SourceListName, SourceItemID, SourceWebUrl, TargetListName, TargetItemID, TargetWebUrl, TryAddReverseLink });
		context.AddQuery(val);
	}

	[Remote]
	public static void AddSingleLinkToUrl(ClientRuntimeContext context, string SourceListName, int SourceItemID, string TargetItemUrl, bool TryAddReverseLink)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{23af17db-2585-4d17-82a7-aa9e3fba099d}", "AddSingleLinkToUrl", new object[4] { SourceListName, SourceItemID, TargetItemUrl, TryAddReverseLink });
		context.AddQuery(val);
	}

	[Remote]
	public static void AddSingleLinkFromUrl(ClientRuntimeContext context, string SourceItemUrl, string TargetListName, int TargetItemID, bool TryAddReverseLink)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{23af17db-2585-4d17-82a7-aa9e3fba099d}", "AddSingleLinkFromUrl", new object[4] { SourceItemUrl, TargetListName, TargetItemID, TryAddReverseLink });
		context.AddQuery(val);
	}

	[Remote]
	public static void DeleteSingleLink(ClientRuntimeContext context, string SourceListName, int SourceItemID, string SourceWebUrl, string TargetListName, int TargetItemID, string TargetWebUrl, bool TryDeleteReverseLink)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{23af17db-2585-4d17-82a7-aa9e3fba099d}", "DeleteSingleLink", new object[7] { SourceListName, SourceItemID, SourceWebUrl, TargetListName, TargetItemID, TargetWebUrl, TryDeleteReverseLink });
		context.AddQuery(val);
	}
}
