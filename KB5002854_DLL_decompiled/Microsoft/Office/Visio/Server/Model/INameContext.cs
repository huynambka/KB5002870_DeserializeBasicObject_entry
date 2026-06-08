namespace Microsoft.Office.Visio.Server.Model;

internal interface INameContext
{
	ILookupTable LookupTable { get; }

	ILookupTable EnsureLookupTable();
}
