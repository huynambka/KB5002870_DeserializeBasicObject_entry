using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.WebService;

namespace Microsoft.Office.Access.Services.DataServer.WebService;

internal class AccessObjectDefinitionUpdater : IAccessObjectUpdater
{
	private XElement m_definition;

	public AccessObjectDefinitionUpdater(XElement definition)
	{
		m_definition = definition;
	}

	public XElement GetDefinition()
	{
		return m_definition;
	}

	public UpdateResult UpdateDefinition(XElement definition)
	{
		m_definition = definition;
		return new UpdateResult();
	}
}
