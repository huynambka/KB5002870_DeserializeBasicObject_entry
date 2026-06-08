using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Common;

internal class CustomClassificationDbAccess
{
	private static CustomClassificationDbAccess singleton = new CustomClassificationDbAccess();

	public static CustomClassificationDbAccess Singleton
	{
		get
		{
			return singleton;
		}
		protected set
		{
			singleton = value;
		}
	}

	protected CustomClassificationDbAccess()
	{
	}

	public virtual string GetCustomSensitiveTypeDefinition(Guid tenantId)
	{
		SearchServiceApplication searchServiceApplication = DLPUtilities.GetSearchServiceApplication();
		return CustomClassificationOM.GetCustomSensitiveTypeDefinition(searchServiceApplication, tenantId);
	}

	public virtual bool GetChangedCustomSensitiveTypeDefinition(Guid tenantId, string fileId, out string definitionContent)
	{
		SearchServiceApplication searchServiceApplication = DLPUtilities.GetSearchServiceApplication();
		return CustomClassificationOM.GetChangedCustomSensitiveTypeDefinition(searchServiceApplication, tenantId, fileId, out definitionContent);
	}
}
