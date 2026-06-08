namespace Microsoft.AnalysisServices.BackEnd;

public interface IKpiGraphicSetProvider
{
	IKpiGraphicSet GetGraphicSet(string serverDescriptor);

	IKpiGraphicSet GetDefaultStatusGraphicSet();

	IKpiGraphicSet GetDefaultTrendGraphicSet();
}
