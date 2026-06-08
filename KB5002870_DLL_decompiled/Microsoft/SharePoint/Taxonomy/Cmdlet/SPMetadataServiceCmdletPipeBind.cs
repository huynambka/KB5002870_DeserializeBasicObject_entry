using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

internal class SPMetadataServiceCmdletPipeBind : SPCmdletPipeBind<MetadataWebServiceApplication>
{
	private MetadataWebServiceApplication currentObject;

	private string currentStringId;

	public SPMetadataServiceCmdletPipeBind(string nameOrId)
	{
		currentStringId = nameOrId;
	}

	public SPMetadataServiceCmdletPipeBind(MetadataWebServiceApplication pipedObject)
		: base(pipedObject)
	{
	}

	protected override void Discover(MetadataWebServiceApplication instance)
	{
		CommonUtilities.ConfirmNotNull(instance, "instance");
		currentObject = instance;
	}

	public override MetadataWebServiceApplication Read()
	{
		MetadataWebServiceApplication metadataWebServiceApplication = null;
		if ((SPPersistedObject)(object)currentObject != (SPPersistedObject)null)
		{
			return currentObject;
		}
		return GetMetadataService(currentStringId);
	}

	internal static MetadataWebServiceApplication GetMetadataService(string nameOrId)
	{
		MetadataWebServiceApplication metadataWebServiceApplication = null;
		if (!string.IsNullOrEmpty(nameOrId))
		{
			try
			{
				Guid applicationId = new Guid(nameOrId);
				return MetadataWebServiceApplication.GetApplicationById(applicationId);
			}
			catch (FormatException)
			{
				return MetadataWebServiceApplication.GetApplicationByName(nameOrId);
			}
		}
		throw new ArgumentException(Resources.GetString("ErrorCmdletUnknownIdentity"), "Identity");
	}
}
