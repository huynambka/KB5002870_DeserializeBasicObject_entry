using System;
using System.Collections;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

internal class ActivityHelper
{
	internal static void DoCorrectUpdateMethod(WorkflowContext theContext, int item, Guid listId, Hashtable properties, IListItemService hostInterface)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		DoCorrectUpdateMethod(theContext, new SPItemKey(item), listId, properties, hostInterface);
	}

	internal static void DoCorrectUpdateMethod(WorkflowContext theContext, SPItemKey item, Guid listId, Hashtable properties, IListItemService hostInterface)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		if (properties != null)
		{
			if (theContext == null)
			{
				throw new ArgumentNullException("theContext");
			}
			if (hostInterface == null)
			{
				throw new ArgumentNullException("hostInterface");
			}
			SPWeb web = theContext.Web;
			if (web == null)
			{
				throw new InvalidOperationException();
			}
			SPList val = web.Lists[listId];
			if (val == null)
			{
				throw new ArgumentException("listId");
			}
			if ((int)val.BaseType == 1)
			{
				hostInterface.UpdateDocument(Guid.Empty, listId, item.Id, properties, false, (byte[])null);
				return;
			}
			IListItemByKeyService val2 = (IListItemByKeyService)hostInterface;
			val2.UpdateListItem(Guid.Empty, listId, item, properties);
		}
	}
}
