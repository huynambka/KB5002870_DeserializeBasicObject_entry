namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal interface IDataAdapterInformation
{
	string Name { get; }

	DataAdapterKind Kind { get; }

	bool IsDcl { get; }

	string UdcLocation { get; }

	string SubmitErrorMessage { get; }

	string DisplayValue { get; }
}
