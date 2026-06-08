using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Microfeed;

internal class SPMicrofeedPostIdentifier
{
	internal Uri AuthorityUrl;

	internal MicroBlogEntityType EntityType;

	internal Guid EntityUniqueId;

	internal string Identifier;

	internal Guid PartitionId;

	internal int PostId;

	internal Guid PostUniqueId;

	internal int RootPostId;

	internal Guid SiteId;

	internal SPMicrofeedStatusCode Status;

	internal string ThreadOwnerId;

	internal string ThreadOwnerSid;

	internal Guid WebId;

	internal bool IsRootPostIdentifier
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static Microsoft.Office.Server.Microfeed.SPMicrofeedPostIdentifier FromString(string identifier, MicroBlogEntity currentUser, Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail onFail = Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail.Yes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.Microfeed.SPMicrofeedPostIdentifier FromListItemUrl(Uri listItemUrl, MicroBlogEntity currentUser, Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail onFail = Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail.Yes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.Microfeed.SPMicrofeedPostIdentifier FromListItem(SPListItem listItem, MicroBlogEntity currentUser, Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail onFail = Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail.Yes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsValid(string postIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
