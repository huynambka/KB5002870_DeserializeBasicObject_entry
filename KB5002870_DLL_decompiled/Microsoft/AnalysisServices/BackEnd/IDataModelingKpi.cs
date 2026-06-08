namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataModelingKpi : IDataModelingObject, ITranslatableObject
{
	string ValueMeasureName { get; }

	string GoalMeasureName { get; }

	string StatusMeasureName { get; }

	string TrendMeasureName { get; }

	IKpiGraphicSet StatusGraphicSet { get; }

	IKpiGraphicSet TrendGraphicSet { get; }
}
