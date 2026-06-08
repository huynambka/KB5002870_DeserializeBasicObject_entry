namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public interface IPropertyLookup
{
	PropertyInformation GetPropertyInformation(string name);
}
