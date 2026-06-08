using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM
{
	// Token: 0x02003678 RID: 13944
	[ClientCallableType(ServerTypeId = "86B6671B-E6E1-4f99-AA9D-D7A3FFBD6C16", Name = "EntityIdentifier", FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class Identifier : IIdentifier, IMetadataObject, IMetadataStruct
	{
		// Token: 0x060204A5 RID: 132261 RVA: 0x00B2F2A0 File Offset: 0x00B2D4A0
		internal Identifier(IIdentifier identifier)
		{
			this.m_identifier = identifier;
		}

		// Token: 0x1700A540 RID: 42304
		// (get) Token: 0x060204A6 RID: 132262 RVA: 0x00B2F2AF File Offset: 0x00B2D4AF
		internal string CanonicalId
		{
			get
			{
				return BCSObjectFactory.GetIdentifierCanonicalId(this.m_identifier);
			}
		}

		// Token: 0x1700A541 RID: 42305
		// (get) Token: 0x060204A7 RID: 132263 RVA: 0x00B2F2BC File Offset: 0x00B2D4BC
		[ClientCallable]
		internal string IdentifierType
		{
			get
			{
				Type identifierType = this.m_identifier.IdentifierType;
				return identifierType.ToString();
			}
		}

		// Token: 0x1700A542 RID: 42306
		// (get) Token: 0x060204A8 RID: 132264 RVA: 0x00B2F2DB File Offset: 0x00B2D4DB
		[ClientCallable]
		internal string Name
		{
			get
			{
				return this.m_identifier.Name;
			}
		}

		// Token: 0x060204A9 RID: 132265 RVA: 0x00B2F2E8 File Offset: 0x00B2D4E8
		[ClientCallable]
		internal string GetDefaultDisplayName()
		{
			return this.m_identifier.GetDefaultDisplayName();
		}

		// Token: 0x060204AA RID: 132266 RVA: 0x00B2F2F5 File Offset: 0x00B2D4F5
		[ClientCallable]
		internal bool ContainsLocalizedDisplayName()
		{
			return this.m_identifier.ContainsLocalizedDisplayName();
		}

		// Token: 0x060204AB RID: 132267 RVA: 0x00B2F302 File Offset: 0x00B2D502
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "invalidmetadataobject", ErrorType = typeof(InvalidMetadataObjectException), Condition = "Localized display name for current locale does not exist.")]
		internal string GetLocalizedDisplayName()
		{
			return this.m_identifier.GetLocalizedDisplayName();
		}

		// Token: 0x060204AC RID: 132268 RVA: 0x00B2F30F File Offset: 0x00B2D50F
		IEntity IIdentifier.GetEntity()
		{
			return this.m_identifier.GetEntity();
		}

		// Token: 0x1700A543 RID: 42307
		// (get) Token: 0x060204AD RID: 132269 RVA: 0x00B2F31C File Offset: 0x00B2D51C
		Type IIdentifier.IdentifierType
		{
			get
			{
				return this.m_identifier.IdentifierType;
			}
		}

		// Token: 0x1700A544 RID: 42308
		// (get) Token: 0x060204AE RID: 132270 RVA: 0x00B2F329 File Offset: 0x00B2D529
		byte IIdentifier.OrdinalNumber
		{
			get
			{
				return this.m_identifier.OrdinalNumber;
			}
		}

		// Token: 0x060204AF RID: 132271 RVA: 0x00B2F336 File Offset: 0x00B2D536
		bool IMetadataObject.ContainsLocalizedDisplayName()
		{
			return this.m_identifier.ContainsLocalizedDisplayName();
		}

		// Token: 0x060204B0 RID: 132272 RVA: 0x00B2F343 File Offset: 0x00B2D543
		string IMetadataObject.GetDefaultDisplayName()
		{
			return this.m_identifier.GetDefaultDisplayName();
		}

		// Token: 0x060204B1 RID: 132273 RVA: 0x00B2F350 File Offset: 0x00B2D550
		string IMetadataObject.GetLocalizedDisplayName()
		{
			return this.m_identifier.GetLocalizedDisplayName();
		}

		// Token: 0x060204B2 RID: 132274 RVA: 0x00B2F35D File Offset: 0x00B2D55D
		ILocalizedNameDictionary IMetadataObject.GetLocalizedNames()
		{
			return this.m_identifier.GetLocalizedNames();
		}

		// Token: 0x060204B3 RID: 132275 RVA: 0x00B2F36A File Offset: 0x00B2D56A
		INamedPropertyDictionary IMetadataObject.GetProperties()
		{
			return this.m_identifier.GetProperties();
		}

		// Token: 0x1700A545 RID: 42309
		// (get) Token: 0x060204B4 RID: 132276 RVA: 0x00B2F377 File Offset: 0x00B2D577
		long IMetadataStruct.Id
		{
			get
			{
				return this.m_identifier.Id;
			}
		}

		// Token: 0x1700A546 RID: 42310
		// (get) Token: 0x060204B5 RID: 132277 RVA: 0x00B2F384 File Offset: 0x00B2D584
		bool IMetadataStruct.IsCached
		{
			get
			{
				return this.m_identifier.IsCached;
			}
		}

		// Token: 0x1700A547 RID: 42311
		// (get) Token: 0x060204B6 RID: 132278 RVA: 0x00B2F391 File Offset: 0x00B2D591
		string IMetadataStruct.Name
		{
			get
			{
				return this.m_identifier.Name;
			}
		}

		// Token: 0x0401A84E RID: 108622
		private IIdentifier m_identifier;
	}
}
