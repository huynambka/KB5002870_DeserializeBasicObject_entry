namespace Microsoft.SharePoint.ApplicationRuntime;

internal class InsertPageDirectiveCompatRecord : InsertTagCompatRecord
{
	internal InsertPageDirectiveCompatRecord(int startPos)
		: base(startPos, isDirective: true)
	{
	}

	internal override string GetText(CompatibilityParser compatParser)
	{
		return "<%@ Page Inherits=\"" + compatParser._WSS12WebPartPageTypeAssemblyQualifiedName + "\" %>";
	}

	internal override bool WriteRecord(CompatibilityParser compatParser)
	{
		return !compatParser._havePageDirective;
	}
}
