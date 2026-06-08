using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

internal class SPMetadataServiceProxyCmdletPipeBind : SPCmdletPipeBind<MetadataWebServiceApplicationProxy>
{
	private MetadataWebServiceApplicationProxy currentObject;

	private string currentStringId;

	public SPMetadataServiceProxyCmdletPipeBind(string nameOrId)
	{
		currentStringId = nameOrId;
	}

	public SPMetadataServiceProxyCmdletPipeBind(MetadataWebServiceApplicationProxy pipedObject)
		: base(pipedObject)
	{
	}

	protected override void Discover(MetadataWebServiceApplicationProxy instance)
	{
		CommonUtilities.ConfirmNotNull(instance, "instance");
		currentObject = instance;
	}

	public override MetadataWebServiceApplicationProxy Read()
	{
		MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = null;
		if ((SPPersistedObject)(object)currentObject != (SPPersistedObject)null)
		{
			return currentObject;
		}
		return GetMetadataProxy(currentStringId);
	}

	internal static MetadataWebServiceApplicationProxy GetMetadataProxy(string nameOrId)
	{
		MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = null;
		if (!string.IsNullOrEmpty(nameOrId))
		{
			return MetadataWebServiceApplicationProxy.GetProxyByNameOrId(nameOrId);
		}
		throw new ArgumentException(Resources.GetString("ErrorCmdletUnknownIdentity"), "Identity");
	}
}
