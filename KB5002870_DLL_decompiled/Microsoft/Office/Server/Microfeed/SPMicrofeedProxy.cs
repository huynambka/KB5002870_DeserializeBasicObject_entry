using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Microfeed;

namespace Microsoft.Office.Server.Microfeed;

internal class SPMicrofeedProxy : Microsoft.Office.Server.UserProfiles.IClientAppInterface
{
	protected ClientContext ClientContext
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal MicrofeedManager ClientMicrofeedManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	void Microsoft.Office.Server.UserProfiles.IClientAppInterface.SetContext(Microsoft.Office.Server.UserProfiles.SPS2SAppExecutionContextBase context)
	{
	}

	internal bool Execute(Microsoft.Office.Server.Microfeed.SPMicroFeedOperations op)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedThreadCollection GetMyPublishedFeed(SPMicrofeedRetrievalOptions feedOptions, SPMicrofeedRetrievalOptions.MicrofeedPublishedFeedType typeOfPubFeed, bool ShowPublicView)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedThreadCollection GetPublishedFeed(string feedOwner, SPMicrofeedRetrievalOptions feedOptions, SPMicrofeedRetrievalOptions.MicrofeedPublishedFeedType typeOfPubFeed)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedThreadCollection GetMyConsolidatedFeed(SPMicrofeedRetrievalOptions feedOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedThreadCollection GetMyCategoricalFeed(SPMicrofeedRetrievalOptions feedOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedThread Post(SPMicrofeedPostOptions postOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedThread PostReply(string threadID, SPMicrofeedPostOptions postReplyOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedThread DeleteById(string postIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedThread LockThreadById(string threadIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedThread UnLockThreadById(string threadIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedThread GetThread(string threadID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void UnsubscribeFromEMail(string threadIdentifier)
	{
	}

	internal SPMicrofeedThread Like(string postIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedThread UnLike(string postIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
