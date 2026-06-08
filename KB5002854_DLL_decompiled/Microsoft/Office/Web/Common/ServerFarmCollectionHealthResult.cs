using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Web.Common;

public class ServerFarmCollectionHealthResult : IServerFarmHealthResult, IEnumerable<IServerFarmHealthResult>, IEnumerable
{
	private readonly List<IServerFarmHealthResult> _listOfFarmHealthResults;

	public OfficeServiceType ServiceType { get; set; }

	public int CountOfHealtyMachines => _listOfFarmHealthResults.Sum((IServerFarmHealthResult r) => r.CountOfHealtyMachines);

	public int CountOfMachines => _listOfFarmHealthResults.Sum((IServerFarmHealthResult r) => r.CountOfMachines);

	public bool HasMachineMissing => _listOfFarmHealthResults.Any((IServerFarmHealthResult r) => r.HasMachineMissing);

	public ServerFarmCollectionHealthResult()
	{
		_listOfFarmHealthResults = new List<IServerFarmHealthResult>();
	}

	public void AddFarmResult(IServerFarmHealthResult serverFarmHealthResult)
	{
		_listOfFarmHealthResults.Add(serverFarmHealthResult);
	}

	public void Add(IServerFarmHealthResult result)
	{
		_listOfFarmHealthResults.Add(result);
	}

	public bool AreThereAnyUnhealthyFarms()
	{
		return _listOfFarmHealthResults.Any((IServerFarmHealthResult r) => r.CountOfMachines > 0 && r.CountOfHealtyMachines == 0);
	}

	public bool AreThereAnyHealthyFarms()
	{
		return _listOfFarmHealthResults.Any((IServerFarmHealthResult r) => r.CountOfHealtyMachines > 0);
	}

	public IEnumerator<IServerFarmHealthResult> GetEnumerator()
	{
		return _listOfFarmHealthResults.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
