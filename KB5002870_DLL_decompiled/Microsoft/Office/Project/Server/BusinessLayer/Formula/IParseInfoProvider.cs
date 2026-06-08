namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal interface IParseInfoProvider
{
	char ListSeparator { get; }

	bool IsConstant(string name);

	ConstantParseInfo GetConstant(string name);

	bool IsFunction(string name);

	PredefinedFunction GetFunction(string name);
}
