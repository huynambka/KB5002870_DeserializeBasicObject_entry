using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002151 RID: 8529
	[Guid("BDEADF3C-C265-11d0-BCED-00A0C90AB50F")]
	internal sealed class ConverterForPostProcessor : MarshalByRefObject, IConverterForPostProcessor
	{
		// Token: 0x06014DDD RID: 85469 RVA: 0x0080A1A8 File Offset: 0x008083A8
		public void ConvertAndProcess(IFileDialogPostProcessor2 postProcessor, Guid siteId, Guid webId, Guid listId, byte[] userToken, WffRequestType type, string location, string url, bool largeListThrottled, int lcid, string userAgent, object webPropertyArray, string defaultPresentation, ref string alternatePresentation)
		{
			string tempPresentation = alternatePresentation;
			SPUserToken spuserToken = new SPUserToken(userToken);
			SPSecurity.RunAsUser(spuserToken, delegate
			{
				Hashtable hashtable = SPUtility.HashtableFromArray(webPropertyArray);
				postProcessor.Process(siteId, webId, listId, type, location, url, largeListThrottled, lcid, userAgent, hashtable, defaultPresentation, ref tempPresentation);
			});
			alternatePresentation = tempPresentation;
		}
	}
}
