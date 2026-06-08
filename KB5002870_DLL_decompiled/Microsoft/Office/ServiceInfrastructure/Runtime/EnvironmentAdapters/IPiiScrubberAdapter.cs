namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IPiiScrubberAdapter
{
	string Scrub(string piiFormattedString, params object[] formatItems);
}
