using System;
using System.Globalization;
using Microsoft.SharePoint.BusinessData.Administration;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

internal class DisplayParameter
{
	private string name;

	private string displayName;

	private int idOrdinal;

	private bool isIdentifier;

	internal string ParameterName => name;

	internal int IdOrdinal => idOrdinal;

	internal string ParameterDisplayName => displayName;

	internal bool IsIdentifier => isIdentifier;

	internal DisplayParameter(TypeDescriptor td, bool useIdOrdinal)
	{
		if (td == null)
		{
			throw new ArgumentNullException("td");
		}
		name = ((MetadataObject)td).Name;
		displayName = ((MetadataObject)td).Name;
		idOrdinal = -1;
		isIdentifier = false;
		if (useIdOrdinal && td.IsIdentifierSet)
		{
			idOrdinal = td.IdentifierReference.GetIdentifier().OrdinalNumber;
		}
		if (idOrdinal >= 0)
		{
			displayName = ActionParameter.ConstructParameterName(name, (byte)idOrdinal);
		}
		else
		{
			displayName = name;
		}
	}

	internal DisplayParameter(Identifier id)
	{
		if (id == null)
		{
			throw new ArgumentNullException("id");
		}
		name = ActionParameter.ConstructParameterName(((MetadataObject)id).Name, id.OrdinalNumber);
		displayName = string.Format(CultureInfo.CurrentUICulture, "{0} [{1}]", new object[2]
		{
			((MetadataObject)id).Name,
			SPResource.GetString("BDC_Identifier", new object[0])
		});
		idOrdinal = id.OrdinalNumber;
		isIdentifier = true;
	}
}
