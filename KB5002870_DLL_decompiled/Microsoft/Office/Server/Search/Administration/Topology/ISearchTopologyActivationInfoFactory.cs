namespace Microsoft.Office.Server.Search.Administration.Topology;

internal interface ISearchTopologyActivationInfoFactory
{
	ISearchTopologyActivationInfo Create(string constellationName);
}
