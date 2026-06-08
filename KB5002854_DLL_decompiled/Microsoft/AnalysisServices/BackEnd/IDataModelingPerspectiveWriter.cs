namespace Microsoft.AnalysisServices.BackEnd;

internal interface IDataModelingPerspectiveWriter
{
	void Write(DataModelingSandbox sandbox);
}
