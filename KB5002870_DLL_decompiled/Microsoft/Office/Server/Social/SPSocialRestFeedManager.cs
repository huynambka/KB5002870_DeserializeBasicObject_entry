using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Social;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSocialRestFeedManager
{
	public SPSocialFeedManager SocialFeedManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SPSocialRestFeedManager()
	{
	}

	public SPSocialRestFeedManager(SPSocialFeedManager socialFeedManager)
	{
	}

	public SPSocialRestActor My()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialRestActor Actor(string item)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialRestThread Post(string ID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
