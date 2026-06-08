using System.Xml;

namespace Microsoft.SharePoint.FileSync;

internal class CollabVectorClockXmlBuilder : XmlBuilderBase<CollabVectorClockResult>
{
	private readonly SyncXmlBuilder _syncXmlBuilder;

	internal CollabVectorClockXmlBuilder()
	{
		_syncXmlBuilder = new SyncXmlBuilder();
	}

	protected override XmlDocument BuildXml(CollabVectorClockResult collabVectorClockResult)
	{
		XmlDocument xmlDocument = _syncXmlBuilder.BuildXmlDocument(collabVectorClockResult);
		XmlElement parentElem = (XmlElement)xmlDocument.SelectSingleNode("Document");
		XmlElement parentElem2 = SyncUtils.AddChildElement(xmlDocument, parentElem, "officecollab.xschema.storage.live.com", null, isInnerXmlData: false);
		SyncUtils.AddChildElement(xmlDocument, parentElem2, "ClockVectorVersion", "1", isInnerXmlData: false);
		SyncUtils.AddChildElement(xmlDocument, parentElem2, "ClockVector", collabVectorClockResult.CollabVectorClock, isInnerXmlData: false);
		return xmlDocument;
	}
}
