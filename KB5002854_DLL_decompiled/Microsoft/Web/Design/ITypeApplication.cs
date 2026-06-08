using System;

namespace Microsoft.Web.Design;

internal interface ITypeApplication
{
	bool IsTypeAllowRemoteDesigner(Type type);

	bool IsUserControlAllowRemoteDesigner(string path);
}
