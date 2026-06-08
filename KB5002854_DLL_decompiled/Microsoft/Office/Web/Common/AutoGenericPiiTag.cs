namespace Microsoft.Office.Web.Common;

public class AutoGenericPiiTag : PiiTag
{
	public PiiSelectionType PiiSelection { get; private set; }

	public AutoGenericPiiTag(string data, PiiSelectionType piiSelection)
		: base(PiiType.AutoGeneric, data)
	{
		PiiSelection = piiSelection;
	}
}
