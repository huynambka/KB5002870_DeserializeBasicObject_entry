namespace Microsoft.AnalysisServices.BackEnd;

internal interface ITokenSimilarityFunction
{
	double GetTokenSimilarity(string x, string y);
}
