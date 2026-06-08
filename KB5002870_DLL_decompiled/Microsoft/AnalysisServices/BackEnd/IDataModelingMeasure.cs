namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataModelingMeasure : IDataModelingObject, ITranslatableObject
{
	string Formula { get; }
}
