namespace Microsoft.BusinessData.Offlining;

public interface IProgressSummary
{
	int Total { get; }

	int Pending { get; }

	int Failed { get; }
}
