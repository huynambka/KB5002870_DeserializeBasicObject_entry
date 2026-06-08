using System;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserActions;

internal class SPUserAction
{
	internal SPUserActionEntityType EntityType { get; private set; }

	internal SPUserActionType Type { get; private set; }

	internal SPListItem ListItem { get; private set; }

	internal SPComment Comment { get; private set; }

	internal DateTime Time { get; private set; }

	internal SPPrincipalInfo Principal { get; private set; }

	internal SPUserAction(SPListItem listItem, SPUserActionType type, DateTime time, SPPrincipalInfo principal)
		: this(type, time, principal)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		EntityType = SPUserActionEntityType.ListItem;
	}

	internal SPUserAction(SPComment comment, SPUserActionType type, DateTime time, SPPrincipalInfo principal)
		: this(type, time, principal)
	{
		if (comment == null)
		{
			throw new ArgumentNullException("comment");
		}
		EntityType = SPUserActionEntityType.Comment;
	}

	private SPUserAction(SPUserActionType type, DateTime time, SPPrincipalInfo principal)
	{
		Type = type;
		Time = time;
		Principal = principal;
	}
}
