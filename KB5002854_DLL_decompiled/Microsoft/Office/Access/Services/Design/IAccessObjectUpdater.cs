using System.Xml.Linq;
using Microsoft.Office.Access.Services.WebService;

namespace Microsoft.Office.Access.Services.Design;

internal interface IAccessObjectUpdater
{
	XElement GetDefinition();

	UpdateResult UpdateDefinition(XElement definition);
}
