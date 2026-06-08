namespace Microsoft.SharePoint.ApplicationRuntime;

internal class InsertSharepointRegisterDirectiveCompatRecord : InsertTagCompatRecord
{
	internal InsertSharepointRegisterDirectiveCompatRecord(int startPos)
		: base(startPos, isDirective: true)
	{
	}

	internal override string GetText(CompatibilityParser compatParser)
	{
		return "<%@ Register Tagprefix=\"SharePoint\" Namespace=\"Microsoft.SharePoint.WebControls\" Assembly=\"" + compatParser._WSS12AssemblyNameString + "\" %>";
	}

	internal override bool WriteRecord(CompatibilityParser compatParser)
	{
		if (compatParser._pageContainsSharepointNamespace)
		{
			return null == compatParser.GetRegisterTagData("SharePoint");
		}
		return false;
	}
}
