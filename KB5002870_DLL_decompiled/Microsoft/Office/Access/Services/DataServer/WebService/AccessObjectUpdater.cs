using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.WebService;

namespace Microsoft.Office.Access.Services.DataServer.WebService;

internal class AccessObjectUpdater : IAccessObjectUpdater
{
	private readonly AccessObject m_accessObject;

	public AccessObjectUpdater(string objectName, AccessObjectType objectType)
	{
		m_accessObject = AccessServiceSoap.FindAccessObject(objectName, objectType);
	}

	public XElement GetDefinition()
	{
		return XElement.Parse(m_accessObject.Definition);
	}

	public UpdateResult UpdateDefinition(XElement definition)
	{
		return AccessServiceSoap.UpdateAccessObjectImpl(new UpdateParameters(ServerVersion.ServerProtocolVersion.ToString(), m_accessObject.ID, m_accessObject.Version, m_accessObject.Description, definition.ConvertToXmlNode(), null, null));
	}
}
