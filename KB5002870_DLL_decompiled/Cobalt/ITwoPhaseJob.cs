using System.Threading.Tasks;

namespace Cobalt;

public interface ITwoPhaseJob
{
	int Id { set; }

	Task<object> ExecutePhase1();

	void ExecutePhase2(object jobData);

	void CleanUp(object jobData);
}
