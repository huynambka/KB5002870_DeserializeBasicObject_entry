using System.Collections.Generic;

namespace Microsoft.Office.Server.OpenXml;

internal interface IOfficePartEnumerator : IEnumerator<OfficePart>
{
	string CurrentPartName { get; }
}
