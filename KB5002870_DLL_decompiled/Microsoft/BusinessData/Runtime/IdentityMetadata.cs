using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.BusinessData;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.Runtime;

[ClientCallableMetadataType(ServerTypeId = "36C08DBD-02E6-493E-99F5-DF3F18342F85", Name = "EntityIdentity", MetadataTypeFor = typeof(Identity), ExpandoFieldsPropertyName = "Microsoft.BusinessData.Runtime.IdentityMetadata.GetIdentifierIndexes", GetExpandoFieldValueMethodName = "Microsoft.BusinessData.Runtime.IdentityMetadata.GetIdentifierValue", FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "Microsoft.SharePoint.BusinessData.BCSObjectFactory.GetIdentityCanonicalId", ScriptClientNamespace = "SP.BusinessData.Runtime")]
internal class IdentityMetadata
{
	[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.MinValue, Value = 0)]
	[ClientCallable]
	internal int IdentifierCount => 0;

	[ClientCallable]
	internal IdentityMetadata(object[] identifierValues)
	{
	}

	internal static string[] GetIdentifierIndexes(Identity identity)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < identity.IdentifierCount; i++)
		{
			list.Add(i.ToString(CultureInfo.InvariantCulture));
		}
		return list.ToArray();
	}

	internal static object GetIdentifierValue(Identity identity, string identifierIndex)
	{
		object result = null;
		if (int.TryParse(identifierIndex, NumberStyles.None, CultureInfo.InvariantCulture, out var result2))
		{
			result = identity[result2];
		}
		return result;
	}
}
