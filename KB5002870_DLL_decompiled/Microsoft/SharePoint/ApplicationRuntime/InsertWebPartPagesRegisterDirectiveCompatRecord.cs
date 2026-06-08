namespace Microsoft.SharePoint.ApplicationRuntime;

internal class InsertWebPartPagesRegisterDirectiveCompatRecord : InsertTagCompatRecord
{
	internal InsertWebPartPagesRegisterDirectiveCompatRecord(int startPos)
		: base(startPos, isDirective: true)
	{
	}

	internal override string GetText(CompatibilityParser compatParser)
	{
		return "<%@ Register Tagprefix=\"WebPartPages\" Namespace=\"Microsoft.SharePoint.WebPartPages\" Assembly=\"" + compatParser._WSS12AssemblyNameString + "\" %>";
	}

	internal override bool WriteRecord(CompatibilityParser compatParser)
	{
		bool result = false;
		if (compatParser._pageContainsWebPartPagesNamespace && compatParser.GetRegisterTagData("WebPartPages") == null)
		{
			result = true;
		}
		return result;
	}
}
