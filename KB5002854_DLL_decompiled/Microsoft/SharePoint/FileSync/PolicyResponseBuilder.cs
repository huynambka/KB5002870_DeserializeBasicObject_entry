using System.IO;

namespace Microsoft.SharePoint.FileSync;

internal class PolicyResponseBuilder : SyncResponseBuilderBase<SyncPolicy>
{
	protected override Stream GetResponseContentStream(SyncPolicy responseData)
	{
		Stream result = null;
		if (responseData != null)
		{
			IXmlBuilder<SyncPolicy> xmlBuilder = new PolicyXmlBuilder();
			result = xmlBuilder.BuildXmlStream(responseData);
		}
		return result;
	}

	protected override string GetContentType()
	{
		return "Application/Xml";
	}
}
