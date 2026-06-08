using System.IO;

namespace Microsoft.SharePoint.FileSync;

internal abstract class SyncQueryResponseBuilder : SyncResponseBuilderBase<SyncQueryResults>
{
	protected override Stream GetResponseContentStream(SyncQueryResults responseData)
	{
		Stream result = null;
		if (responseData != null)
		{
			IXmlBuilder<SyncQueryResults> xmlBuilder = new SyncXmlBuilder();
			result = xmlBuilder.BuildXmlStream(responseData);
		}
		return result;
	}
}
