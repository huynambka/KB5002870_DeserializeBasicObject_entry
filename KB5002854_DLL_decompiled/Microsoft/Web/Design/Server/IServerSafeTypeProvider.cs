using System;

namespace Microsoft.Web.Design.Server;

public interface IServerSafeTypeProvider
{
	bool IsSafeType(Type type);
}
