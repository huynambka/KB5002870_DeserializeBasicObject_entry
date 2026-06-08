using System.IO;

namespace Microsoft.SharePoint.FileSync;

internal class CollabVectorClockReponseBuilder : SyncResponseBuilderBase<CollabVectorClockResult>
{
	protected override Stream GetResponseContentStream(CollabVectorClockResult responseData)
	{
		Stream result = null;
		if (responseData != null)
		{
			IXmlBuilder<CollabVectorClockResult> xmlBuilder = new CollabVectorClockXmlBuilder();
			result = xmlBuilder.BuildXmlStream(responseData);
		}
		return result;
	}

	protected override string GetContentType()
	{
		return "Application/Xml";
	}
}
