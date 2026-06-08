using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.BusinessData;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.Runtime
{
	// Token: 0x02003709 RID: 14089
	[ClientCallableMetadataType(ServerTypeId = "36C08DBD-02E6-493E-99F5-DF3F18342F85", Name = "EntityIdentity", MetadataTypeFor = typeof(Identity), ExpandoFieldsPropertyName = "Microsoft.BusinessData.Runtime.IdentityMetadata.GetIdentifierIndexes", GetExpandoFieldValueMethodName = "Microsoft.BusinessData.Runtime.IdentityMetadata.GetIdentifierValue", FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "Microsoft.SharePoint.BusinessData.BCSObjectFactory.GetIdentityCanonicalId", ScriptClientNamespace = "SP.BusinessData.Runtime")]
	internal class IdentityMetadata
	{
		// Token: 0x0602099C RID: 133532 RVA: 0x00B52605 File Offset: 0x00B50805
		[ClientCallable]
		internal IdentityMetadata(object[] identifierValues)
		{
		}

		// Token: 0x1700A61D RID: 42525
		// (get) Token: 0x0602099D RID: 133533 RVA: 0x00B5260D File Offset: 0x00B5080D
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.MinValue, Value = 0)]
		internal int IdentifierCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0602099E RID: 133534 RVA: 0x00B52610 File Offset: 0x00B50810
		internal static string[] GetIdentifierIndexes(Identity identity)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < identity.IdentifierCount; i++)
			{
				list.Add(i.ToString(CultureInfo.InvariantCulture));
			}
			return list.ToArray();
		}

		// Token: 0x0602099F RID: 133535 RVA: 0x00B5264C File Offset: 0x00B5084C
		internal static object GetIdentifierValue(Identity identity, string identifierIndex)
		{
			object obj = null;
			int num;
			if (int.TryParse(identifierIndex, NumberStyles.None, CultureInfo.InvariantCulture, out num))
			{
				obj = identity[num];
			}
			return obj;
		}
	}
}
