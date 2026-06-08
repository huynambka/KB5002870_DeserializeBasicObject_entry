using System;
using Microsoft.SharePoint.Client.Microfeed;

namespace Microsoft.Office.Server.Microfeed;

[Obsolete("Please use SPSocialAttachmentAction instead", false)]
public class SPMicrofeedLinkAction
{
	public Uri ActionUri
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public uint Height
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SPMicrofeedLinkActionKind Kind
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public uint Width
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal SPMicrofeedLinkAction()
	{
	}

	internal SPMicrofeedLinkAction(SPMicrofeedLinkActionKind kind, string uri, uint width, uint height)
	{
	}

	internal static MicrofeedLinkAction ToClient(SPMicrofeedLinkAction srvrObj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPMicrofeedLinkAction ToServer(MicrofeedLinkAction clientObj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPMicrofeedLinkAction Clone(SPMicrofeedLinkAction source)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
