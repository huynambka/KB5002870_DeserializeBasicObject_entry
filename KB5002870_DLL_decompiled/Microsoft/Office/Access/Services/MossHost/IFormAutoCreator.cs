using System.Collections.Specialized;
using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.MossHost;

internal interface IFormAutoCreator
{
	XElement AutoCreateForm(string formName, StringCollection fields);
}
