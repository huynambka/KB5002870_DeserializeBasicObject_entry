using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM
{
	// Token: 0x0200367F RID: 13951
	[ClientCallableType(ServerTypeId = "D981A4B4-5FBD-4c46-9101-5C5E67D4AB3B", FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class TypeDescriptor : ITypeDescriptor, IMetadataObject, IMetadataStruct
	{
		// Token: 0x06020503 RID: 132355 RVA: 0x00B3004F File Offset: 0x00B2E24F
		internal TypeDescriptor(ITypeDescriptor typeDescriptor)
		{
			this.m_typeDescriptor = typeDescriptor;
		}

		// Token: 0x1700A562 RID: 42338
		// (get) Token: 0x06020504 RID: 132356 RVA: 0x00B3005E File Offset: 0x00B2E25E
		internal string CanonicalId
		{
			get
			{
				return BCSObjectFactory.GetTypeDescriptorCanonicalId(this.m_typeDescriptor);
			}
		}

		// Token: 0x1700A563 RID: 42339
		// (get) Token: 0x06020505 RID: 132357 RVA: 0x00B3006B File Offset: 0x00B2E26B
		[ClientCallable]
		internal string Name
		{
			get
			{
				return this.m_typeDescriptor.Name;
			}
		}

		// Token: 0x06020506 RID: 132358 RVA: 0x00B30078 File Offset: 0x00B2E278
		[ClientCallable]
		internal bool ContainsLocalizedDisplayName()
		{
			return this.m_typeDescriptor.ContainsLocalizedDisplayName();
		}

		// Token: 0x06020507 RID: 132359 RVA: 0x00B30085 File Offset: 0x00B2E285
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "invalidmetadataobject", ErrorType = typeof(InvalidMetadataObjectException), Condition = "Localized display name for the current locale doesn't exist.")]
		internal string GetLocalizedDisplayName()
		{
			return this.m_typeDescriptor.GetLocalizedDisplayName();
		}

		// Token: 0x06020508 RID: 132360 RVA: 0x00B30092 File Offset: 0x00B2E292
		[ClientCallable]
		internal string GetDefaultDisplayName()
		{
			return this.m_typeDescriptor.GetDefaultDisplayName();
		}

		// Token: 0x1700A564 RID: 42340
		// (get) Token: 0x06020509 RID: 132361 RVA: 0x00B3009F File Offset: 0x00B2E29F
		[ClientCallable]
		internal string TypeName
		{
			get
			{
				return this.m_typeDescriptor.TypeName;
			}
		}

		// Token: 0x1700A565 RID: 42341
		// (get) Token: 0x0602050A RID: 132362 RVA: 0x00B300AC File Offset: 0x00B2E2AC
		[ClientCallable]
		internal bool IsReadOnly
		{
			get
			{
				return this.m_typeDescriptor.IsReadOnly;
			}
		}

		// Token: 0x1700A566 RID: 42342
		// (get) Token: 0x0602050B RID: 132363 RVA: 0x00B300B9 File Offset: 0x00B2E2B9
		[ClientCallable]
		internal bool ContainsReadOnly
		{
			get
			{
				return this.m_typeDescriptor.ContainsReadOnly;
			}
		}

		// Token: 0x1700A567 RID: 42343
		// (get) Token: 0x0602050C RID: 132364 RVA: 0x00B300C6 File Offset: 0x00B2E2C6
		[ClientCallable]
		internal bool IsCollection
		{
			get
			{
				return this.m_typeDescriptor.IsCollection;
			}
		}

		// Token: 0x0602050D RID: 132365 RVA: 0x00B300D3 File Offset: 0x00B2E2D3
		[ClientCallable]
		internal bool IsRoot()
		{
			return this.m_typeDescriptor.IsRoot();
		}

		// Token: 0x0602050E RID: 132366 RVA: 0x00B300E0 File Offset: 0x00B2E2E0
		[ClientCallable]
		internal bool IsLeaf()
		{
			return this.m_typeDescriptor.IsLeaf();
		}

		// Token: 0x0602050F RID: 132367 RVA: 0x00B300F0 File Offset: 0x00B2E2F0
		[ClientCallableMethod]
		internal Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection GetChildTypeDescriptors()
		{
			ITypeDescriptorCollection childTypeDescriptors = this.m_typeDescriptor.GetChildTypeDescriptors();
			Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection typeDescriptorCollection = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection(childTypeDescriptors.Count);
			foreach (ITypeDescriptor typeDescriptor in childTypeDescriptors)
			{
				typeDescriptorCollection.Add(new TypeDescriptor(typeDescriptor));
			}
			return typeDescriptorCollection;
		}

		// Token: 0x06020510 RID: 132368 RVA: 0x00B30158 File Offset: 0x00B2E358
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "This type descriptor represents the root of a data structure.")]
		internal TypeDescriptor GetParentTypeDescriptor()
		{
			return new TypeDescriptor(this.m_typeDescriptor.GetParentTypeDescriptor());
		}

		// Token: 0x1700A568 RID: 42344
		// (get) Token: 0x06020511 RID: 132369 RVA: 0x00B3016A File Offset: 0x00B2E36A
		bool ITypeDescriptor.ContainsFilterDescriptor
		{
			get
			{
				return this.m_typeDescriptor.ContainsFilterDescriptor;
			}
		}

		// Token: 0x1700A569 RID: 42345
		// (get) Token: 0x06020512 RID: 132370 RVA: 0x00B30177 File Offset: 0x00B2E377
		bool ITypeDescriptor.ContainsIdentifier
		{
			get
			{
				return this.m_typeDescriptor.ContainsIdentifier;
			}
		}

		// Token: 0x1700A56A RID: 42346
		// (get) Token: 0x06020513 RID: 132371 RVA: 0x00B30184 File Offset: 0x00B2E384
		bool ITypeDescriptor.ContainsReadOnly
		{
			get
			{
				return this.m_typeDescriptor.ContainsReadOnly;
			}
		}

		// Token: 0x1700A56B RID: 42347
		// (get) Token: 0x06020514 RID: 132372 RVA: 0x00B30191 File Offset: 0x00B2E391
		TypeDescriptorFlags ITypeDescriptor.Flags
		{
			get
			{
				return this.m_typeDescriptor.Flags;
			}
		}

		// Token: 0x06020515 RID: 132373 RVA: 0x00B3019E File Offset: 0x00B2E39E
		IAssociation ITypeDescriptor.GetAssociation()
		{
			return this.m_typeDescriptor.GetAssociation();
		}

		// Token: 0x06020516 RID: 132374 RVA: 0x00B301AB File Offset: 0x00B2E3AB
		ITypeDescriptorCollection ITypeDescriptor.GetChildTypeDescriptors()
		{
			return this.m_typeDescriptor.GetChildTypeDescriptors();
		}

		// Token: 0x06020517 RID: 132375 RVA: 0x00B301B8 File Offset: 0x00B2E3B8
		IFilterDescriptor ITypeDescriptor.GetFilterDescriptor()
		{
			return this.m_typeDescriptor.GetFilterDescriptor();
		}

		// Token: 0x06020518 RID: 132376 RVA: 0x00B301C5 File Offset: 0x00B2E3C5
		IIdentifier ITypeDescriptor.GetIdentifier()
		{
			return this.m_typeDescriptor.GetIdentifier();
		}

		// Token: 0x06020519 RID: 132377 RVA: 0x00B301D2 File Offset: 0x00B2E3D2
		IParameter ITypeDescriptor.GetParameter()
		{
			return this.m_typeDescriptor.GetParameter();
		}

		// Token: 0x0602051A RID: 132378 RVA: 0x00B301DF File Offset: 0x00B2E3DF
		ITypeDescriptor ITypeDescriptor.GetParentTypeDescriptor()
		{
			return this.m_typeDescriptor.GetParentTypeDescriptor();
		}

		// Token: 0x1700A56C RID: 42348
		// (get) Token: 0x0602051B RID: 132379 RVA: 0x00B301EC File Offset: 0x00B2E3EC
		string ITypeDescriptor.InterpretedTypeName
		{
			get
			{
				return this.m_typeDescriptor.InterpretedTypeName;
			}
		}

		// Token: 0x1700A56D RID: 42349
		// (get) Token: 0x0602051C RID: 132380 RVA: 0x00B301F9 File Offset: 0x00B2E3F9
		bool ITypeDescriptor.IsAssociationSet
		{
			get
			{
				return this.m_typeDescriptor.IsAssociationSet;
			}
		}

		// Token: 0x1700A56E RID: 42350
		// (get) Token: 0x0602051D RID: 132381 RVA: 0x00B30206 File Offset: 0x00B2E406
		bool ITypeDescriptor.IsCollection
		{
			get
			{
				return this.m_typeDescriptor.IsCollection;
			}
		}

		// Token: 0x1700A56F RID: 42351
		// (get) Token: 0x0602051E RID: 132382 RVA: 0x00B30213 File Offset: 0x00B2E413
		bool ITypeDescriptor.IsFilterDescriptorSet
		{
			get
			{
				return this.m_typeDescriptor.IsFilterDescriptorSet;
			}
		}

		// Token: 0x1700A570 RID: 42352
		// (get) Token: 0x0602051F RID: 132383 RVA: 0x00B30220 File Offset: 0x00B2E420
		bool ITypeDescriptor.IsIdentifierSet
		{
			get
			{
				return this.m_typeDescriptor.IsIdentifierSet;
			}
		}

		// Token: 0x06020520 RID: 132384 RVA: 0x00B3022D File Offset: 0x00B2E42D
		bool ITypeDescriptor.IsLeaf()
		{
			return this.m_typeDescriptor.IsLeaf();
		}

		// Token: 0x1700A571 RID: 42353
		// (get) Token: 0x06020521 RID: 132385 RVA: 0x00B3023A File Offset: 0x00B2E43A
		bool ITypeDescriptor.IsReadOnly
		{
			get
			{
				return this.m_typeDescriptor.IsReadOnly;
			}
		}

		// Token: 0x06020522 RID: 132386 RVA: 0x00B30247 File Offset: 0x00B2E447
		bool ITypeDescriptor.IsRoot()
		{
			return this.m_typeDescriptor.IsRoot();
		}

		// Token: 0x1700A572 RID: 42354
		// (get) Token: 0x06020523 RID: 132387 RVA: 0x00B30254 File Offset: 0x00B2E454
		bool ITypeDescriptor.IsSortInput
		{
			get
			{
				return this.m_typeDescriptor.IsSortInput;
			}
		}

		// Token: 0x1700A573 RID: 42355
		// (get) Token: 0x06020524 RID: 132388 RVA: 0x00B30261 File Offset: 0x00B2E461
		string ITypeDescriptor.LobName
		{
			get
			{
				return this.m_typeDescriptor.LobName;
			}
		}

		// Token: 0x06020525 RID: 132389 RVA: 0x00B3026E File Offset: 0x00B2E46E
		bool ITypeDescriptor.TryGetDefaultValue(IMethodInstance forMethodInstance, out object value)
		{
			return this.m_typeDescriptor.TryGetDefaultValue(forMethodInstance, out value);
		}

		// Token: 0x1700A574 RID: 42356
		// (get) Token: 0x06020526 RID: 132390 RVA: 0x00B3027D File Offset: 0x00B2E47D
		string ITypeDescriptor.TypeName
		{
			get
			{
				return this.m_typeDescriptor.TypeName;
			}
		}

		// Token: 0x06020527 RID: 132391 RVA: 0x00B3028A File Offset: 0x00B2E48A
		bool IMetadataObject.ContainsLocalizedDisplayName()
		{
			return this.m_typeDescriptor.ContainsLocalizedDisplayName();
		}

		// Token: 0x06020528 RID: 132392 RVA: 0x00B30297 File Offset: 0x00B2E497
		string IMetadataObject.GetDefaultDisplayName()
		{
			return this.m_typeDescriptor.GetDefaultDisplayName();
		}

		// Token: 0x06020529 RID: 132393 RVA: 0x00B302A4 File Offset: 0x00B2E4A4
		string IMetadataObject.GetLocalizedDisplayName()
		{
			return this.m_typeDescriptor.GetLocalizedDisplayName();
		}

		// Token: 0x0602052A RID: 132394 RVA: 0x00B302B1 File Offset: 0x00B2E4B1
		ILocalizedNameDictionary IMetadataObject.GetLocalizedNames()
		{
			return this.m_typeDescriptor.GetLocalizedNames();
		}

		// Token: 0x0602052B RID: 132395 RVA: 0x00B302BE File Offset: 0x00B2E4BE
		INamedPropertyDictionary IMetadataObject.GetProperties()
		{
			return this.m_typeDescriptor.GetProperties();
		}

		// Token: 0x1700A575 RID: 42357
		// (get) Token: 0x0602052C RID: 132396 RVA: 0x00B302CB File Offset: 0x00B2E4CB
		long IMetadataStruct.Id
		{
			get
			{
				return this.m_typeDescriptor.Id;
			}
		}

		// Token: 0x1700A576 RID: 42358
		// (get) Token: 0x0602052D RID: 132397 RVA: 0x00B302D8 File Offset: 0x00B2E4D8
		bool IMetadataStruct.IsCached
		{
			get
			{
				return this.m_typeDescriptor.IsCached;
			}
		}

		// Token: 0x1700A577 RID: 42359
		// (get) Token: 0x0602052E RID: 132398 RVA: 0x00B302E5 File Offset: 0x00B2E4E5
		string IMetadataStruct.Name
		{
			get
			{
				return this.m_typeDescriptor.Name;
			}
		}

		// Token: 0x0401A854 RID: 108628
		private ITypeDescriptor m_typeDescriptor;
	}
}
