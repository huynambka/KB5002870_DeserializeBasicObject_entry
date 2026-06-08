namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public interface IErrorHandler
{
	void AddError(string format, params object[] args);
}
