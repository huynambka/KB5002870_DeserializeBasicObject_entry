using System;

namespace Microsoft.PerformancePoint.Scorecards;

public interface IFirstClassObjectDao
{
	int GetVersion(Guid guid, FirstClassObjectType fcoObjectType);

	void Create(FirstClassElement element, FirstClassObjectType fcoObjectType);

	void Delete(Guid guid, FirstClassObjectType fcoObjectType);

	ElementLinkCollection GetAllCurrent(FirstClassObjectType fcoObjectType);

	string GetId();

	object Get(Guid guid, int version, FirstClassObjectType fcoObjectType);
}
