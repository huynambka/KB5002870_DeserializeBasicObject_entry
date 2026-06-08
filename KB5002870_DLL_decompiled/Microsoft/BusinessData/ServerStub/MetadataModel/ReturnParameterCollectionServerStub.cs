using System;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.ServerStub.MetadataModel;

[ServerStub(typeof(ReturnParameterCollection), TargetTypeId = "{48264c2b-6775-458b-88de-0c2a11938a03}")]
internal class ReturnParameterCollectionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{48264c2b-6775-458b-88de-0c2a11938a03}");

	protected override Type TargetType => typeof(ReturnParameterCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.BusinessData.ReturnParameterCollection";

	protected override Type CollectionChildItemType => typeof(FieldValueDictionary);

	protected override bool IsClientObjectCollection => true;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override bool IsMethodBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsMethodBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsMethodBlocked(name, proxyContext);
	}

	protected override bool IsGetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsGetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsGetPropertyBlocked(name, proxyContext);
	}

	protected override bool IsSetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsSetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsSetPropertyBlocked(name, proxyContext);
	}
}
