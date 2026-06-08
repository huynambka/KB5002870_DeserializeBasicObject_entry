using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Calculation;

internal interface IAbstractSyntaxTreeCalculationContext
{
	bool RequestIndividualProperties { get; }

	bool RethrowPropertyFunctionValueException { get; }

	SPUser CurrentUser { get; }

	object GetCollectionItem(string name);

	object GetPropertyValue(string name);
}
