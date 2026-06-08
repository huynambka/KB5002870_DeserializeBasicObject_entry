using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Utilities;

[Guid("BDEADF3C-C265-11d0-BCED-00A0C90AB50F")]
internal sealed class ConverterForPostProcessor : MarshalByRefObject, IConverterForPostProcessor
{
	public void ConvertAndProcess(IFileDialogPostProcessor2 postProcessor, Guid siteId, Guid webId, Guid listId, byte[] userToken, WffRequestType type, string location, string url, bool largeListThrottled, int lcid, string userAgent, object webPropertyArray, string defaultPresentation, ref string alternatePresentation)
	{
		string tempPresentation = alternatePresentation;
		SPUserToken userToken2 = new SPUserToken(userToken);
		SPSecurity.RunAsUser(userToken2, delegate
		{
			Hashtable webProperties = SPUtility.HashtableFromArray(webPropertyArray);
			postProcessor.Process(siteId, webId, listId, type, location, url, largeListThrottled, lcid, userAgent, webProperties, defaultPresentation, ref tempPresentation);
		});
		alternatePresentation = tempPresentation;
	}
}
