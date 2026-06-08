namespace Cobalt.ProgressReporting;

public interface IWorkValue
{
	uint GetAbsoluteValue();

	AbsoluteWorkValue GetAbsolute();

	PercentageWorkValue GetPercentage();
}
