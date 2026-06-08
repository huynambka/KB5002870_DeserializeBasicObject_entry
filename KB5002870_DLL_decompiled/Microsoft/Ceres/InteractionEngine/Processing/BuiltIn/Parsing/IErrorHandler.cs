namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;

public interface IErrorHandler
{
	void AddError(string format, params object[] args);
}
