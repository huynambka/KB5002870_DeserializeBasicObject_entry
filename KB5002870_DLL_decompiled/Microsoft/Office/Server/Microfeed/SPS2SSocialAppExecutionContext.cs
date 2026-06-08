using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.Office.Server.Microfeed;

internal class SPS2SSocialAppExecutionContext : Microsoft.Office.Server.UserProfiles.SPS2SAppExecutionContextBase
{
	internal enum ForceExecutionContext
	{
		Default,
		Local,
		Remote
	}

	public SPS2SSocialAppExecutionContext(Microsoft.Office.Server.Microfeed.SPMicrofeedStoreIdentifier storeIdentifier, ForceExecutionContext forceExecutionContext = ForceExecutionContext.Default)
	{
	}

	public static Microsoft.Office.Server.Microfeed.SPS2SSocialAppExecutionContext FromEntity(MicroBlogEntity mbEntity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static Microsoft.Office.Server.Microfeed.SPS2SSocialAppExecutionContext FromPostIdentifier(Microsoft.Office.Server.Microfeed.SPMicrofeedPostIdentifier postIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static Microsoft.Office.Server.Microfeed.SPS2SSocialAppExecutionContext FromPostIdentifier(string postIdentifier, MicroBlogEntity currentUser)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void EnsureInitialized()
	{
	}

	public override void Dispose()
	{
	}
}
