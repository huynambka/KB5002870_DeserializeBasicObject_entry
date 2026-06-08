using System;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

internal class CheckedBaseDocumentValue
{
	public BaseDocument BaseDocument { get; set; }

	public DateTime CheckInfoTimeStamp { get; set; }

	public CheckedBaseDocumentValue(BaseDocument baseDoc)
	{
		BaseDocument = baseDoc;
	}
}
