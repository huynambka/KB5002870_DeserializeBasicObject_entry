using System;
using Microsoft.Office.Server.Search.DelveApi.DataModel;

namespace Microsoft.Office.Server.Search.DelveApi.Utils;

internal class StubVersionedDataStorageManager : IVersionedDataStorageManager
{
	public DelveCultureData GetCulture()
	{
		throw new NotImplementedException("This method should not be invoked in SPO.");
	}

	public string GetPersonMruString()
	{
		throw new NotImplementedException("This method should not be invoked in SPO.");
	}

	public int GetDelveFlags()
	{
		throw new NotImplementedException("This method should not be invoked in SPO.");
	}

	public void SetDelveFlags(int value)
	{
		throw new NotImplementedException("This method should not be invoked in SPO.");
	}

	public void SetCulture(DelveCultureData cultureData)
	{
		throw new NotImplementedException("This method should not be invoked in SPO.");
	}

	public void AddToPersonMru(PersonMru person)
	{
		throw new NotImplementedException("This method should not be invoked in SPO.");
	}

	public void RemoveFromPersonMru(PersonMru person)
	{
		throw new NotImplementedException("This method should not be invoked in SPO.");
	}

	public bool? GetYammerEnabled()
	{
		throw new NotImplementedException("This method should not be invoked in SPO.");
	}

	public void SetYammerEnabled(bool isEnabled)
	{
		throw new NotImplementedException("This method should not be invoked in SPO.");
	}
}
