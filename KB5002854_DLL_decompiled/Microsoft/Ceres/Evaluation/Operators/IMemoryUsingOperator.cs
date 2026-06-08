namespace Microsoft.Ceres.Evaluation.Operators;

public interface IMemoryUsingOperator
{
	long MaxMemoryInBytes { get; set; }

	long MaxMemoryInKilobytes { set; }

	long MaxMemoryInMegabytes { set; }
}
