using System;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal class ODataTypeReflector : DotNetTypeReflector
{
	private static Lazy<ODataTypeReflector> instance = new Lazy<ODataTypeReflector>(() => new ODataTypeReflector());

	public new static ITypeReflector Instance => (ITypeReflector)(object)instance.Value;

	protected ODataTypeReflector()
	{
	}

	public override Type ResolveDotNetType(string abstractTypeName, ILobSystemStruct lobSystemStruct)
	{
		bool flag = ODataConnectionHelper.IsAppScopedRequest(lobSystemStruct);
		Type type = null;
		if (!flag)
		{
			type = ProxyAssemblyCache.Value.GetProxyAssembly(lobSystemStruct).GetType(abstractTypeName);
		}
		if (type == null)
		{
			type = base.ResolveDotNetType(abstractTypeName, lobSystemStruct);
		}
		return type;
	}
}
