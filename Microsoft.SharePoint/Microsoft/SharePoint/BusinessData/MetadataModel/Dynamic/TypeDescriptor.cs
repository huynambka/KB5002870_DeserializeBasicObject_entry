using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x02003697 RID: 13975
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class TypeDescriptor : MetadataObject, ITypeDescriptor, IMetadataObject, IMetadataStruct, ITypeDescriptorInternal, IParseContextTypeDescriptor, IParseContextMetadataObject
	{
		// Token: 0x06020664 RID: 132708 RVA: 0x00B379F4 File Offset: 0x00B35BF4
		internal TypeDescriptor(string name, IDynamicMetadataProvider provider, string typeName, string lobName, TypeDescriptorFlags flags, Parameter parameter, TypeDescriptor parent, FilterDescriptor filterDescriptor, IIdentifierReference unboundIdentifierReference, IAssociationReference associationUnion)
			: base(name, provider)
		{
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			if (string.IsNullOrEmpty(typeName))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadTypeName"), "typeName");
			}
			if (((int)flags & 64512) > 0)
			{
				throw new ArgumentOutOfRangeException("flags");
			}
			if (associationUnion != null && !(associationUnion is IAssociation) && !(associationUnion is UnboundAssociationReference))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadAssociationUnion"), new object[0]), "associationUnion");
			}
			this.typeName = string.Intern(typeName);
			if (lobName != null)
			{
				this.lobName = string.Intern(lobName);
			}
			else
			{
				this.lobName = string.Intern(name);
			}
			this.flags = (short)flags;
			this.parameter = parameter;
			this.parent = parent;
			this.filterDescriptor = filterDescriptor;
			this.identifierUnion = unboundIdentifierReference;
			this.associationUnion = associationUnion;
			this.Initialize(parameter);
		}

		// Token: 0x1700A5B0 RID: 42416
		// (get) Token: 0x06020665 RID: 132709 RVA: 0x00B37AFE File Offset: 0x00B35CFE
		public string TypeName
		{
			get
			{
				return this.typeName;
			}
		}

		// Token: 0x1700A5B1 RID: 42417
		// (get) Token: 0x06020666 RID: 132710 RVA: 0x00B37B06 File Offset: 0x00B35D06
		public string InterpretedTypeName
		{
			get
			{
				return this.typeName;
			}
		}

		// Token: 0x1700A5B2 RID: 42418
		// (get) Token: 0x06020667 RID: 132711 RVA: 0x00B37B0E File Offset: 0x00B35D0E
		public string LobName
		{
			get
			{
				return this.lobName;
			}
		}

		// Token: 0x1700A5B3 RID: 42419
		// (get) Token: 0x06020668 RID: 132712 RVA: 0x00B37B16 File Offset: 0x00B35D16
		public bool IsReadOnly
		{
			get
			{
				return (short)(this.Flags & TypeDescriptorFlags.ReadOnly) == 16;
			}
		}

		// Token: 0x1700A5B4 RID: 42420
		// (get) Token: 0x06020669 RID: 132713 RVA: 0x00B37B26 File Offset: 0x00B35D26
		public bool ContainsReadOnly
		{
			get
			{
				return (this.flags & 4096) == 4096;
			}
		}

		// Token: 0x1700A5B5 RID: 42421
		// (get) Token: 0x0602066A RID: 132714 RVA: 0x00B37B3C File Offset: 0x00B35D3C
		public TypeDescriptorFlags Flags
		{
			get
			{
				return (TypeDescriptorFlags)this.flags;
			}
		}

		// Token: 0x1700A5B6 RID: 42422
		// (get) Token: 0x0602066B RID: 132715 RVA: 0x00B37B44 File Offset: 0x00B35D44
		public bool IsCollection
		{
			get
			{
				return (this.flags & 8) == 8;
			}
		}

		// Token: 0x1700A5B7 RID: 42423
		// (get) Token: 0x0602066C RID: 132716 RVA: 0x00B37B52 File Offset: 0x00B35D52
		public bool IsSortInput
		{
			get
			{
				return (this.flags & 64) == 64;
			}
		}

		// Token: 0x1700A5B8 RID: 42424
		// (get) Token: 0x0602066D RID: 132717 RVA: 0x00B37B62 File Offset: 0x00B35D62
		public bool ContainsIdentifier
		{
			get
			{
				return (this.flags & 16384) == 16384;
			}
		}

		// Token: 0x1700A5B9 RID: 42425
		// (get) Token: 0x0602066E RID: 132718 RVA: 0x00B37B78 File Offset: 0x00B35D78
		public bool ContainsFilterDescriptor
		{
			get
			{
				return (this.flags & 8192) == 8192;
			}
		}

		// Token: 0x0602066F RID: 132719 RVA: 0x00B37B8E File Offset: 0x00B35D8E
		public IParameter GetParameter()
		{
			return this.parameter;
		}

		// Token: 0x06020670 RID: 132720 RVA: 0x00B37B96 File Offset: 0x00B35D96
		public ITypeDescriptorCollection GetChildTypeDescriptors()
		{
			if (this.childTypeDescriptors == null)
			{
				if (base.DynamicMetadataProvider != null)
				{
					this.childTypeDescriptors = base.DynamicMetadataProvider.GetChildTypeDescriptors(this);
				}
				else
				{
					this.childTypeDescriptors = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection();
				}
			}
			return this.childTypeDescriptors;
		}

		// Token: 0x06020671 RID: 132721 RVA: 0x00B37BD0 File Offset: 0x00B35DD0
		public IIdentifier GetIdentifier()
		{
			if (this.identifierUnion == null)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_TypeDescriptor_cs0"));
			}
			IIdentifier identifier = this.identifierUnion as IIdentifier;
			if (identifier != null)
			{
				return identifier;
			}
			lock (this.syncRoot)
			{
				UnboundIdentifierReference unboundIdentifierReference = this.identifierUnion as UnboundIdentifierReference;
				if (unboundIdentifierReference != null)
				{
					IIdentifier identifier2 = unboundIdentifierReference.Bind(this.GetParameter().GetMethod().GetDataClass()
						.Catalog);
					this.CheckIdentifierType(identifier2);
					this.identifierUnion = (IIdentifierReference)identifier2;
					return identifier2;
				}
				identifier = this.identifierUnion as IIdentifier;
				if (identifier != null)
				{
					return identifier;
				}
			}
			throw new InvalidProgramException();
		}

		// Token: 0x06020672 RID: 132722 RVA: 0x00B37C9C File Offset: 0x00B35E9C
		private void CheckIdentifierType(IIdentifier resolvedId)
		{
			Type dotNetType = this.parameter.TypeReflector.GetDotNetType(this);
			if (!resolvedId.IdentifierType.IsAssignableFrom(dotNetType) && (!dotNetType.IsGenericType || !dotNetType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)) || !resolvedId.IdentifierType.IsAssignableFrom(dotNetType.GetGenericArguments()[0])))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IdentifierTypeDoesNotMatchTypeDescriptorType2"), new object[]
				{
					base.Name,
					this.parameter.Name,
					this.parameter.GetMethod().Name,
					this.parameter.GetMethod().GetDataClass().Name,
					this.parameter.GetMethod().GetDataClass().Namespace,
					resolvedId.IdentifierType.FullName,
					dotNetType.FullName
				}), "typeName");
			}
		}

		// Token: 0x06020673 RID: 132723 RVA: 0x00B37DA0 File Offset: 0x00B35FA0
		public IFilterDescriptor GetFilterDescriptor()
		{
			if (this.filterDescriptor != null)
			{
				return this.filterDescriptor;
			}
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_TypeDescriptor_cs1"));
		}

		// Token: 0x06020674 RID: 132724 RVA: 0x00B37DC8 File Offset: 0x00B35FC8
		public IAssociation GetAssociation()
		{
			if (this.associationUnion == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_NoAssociation"), new object[]
				{
					base.Name,
					this.GetParameter().Name,
					this.GetParameter().GetMethod().Name
				}));
			}
			IAssociation association = this.associationUnion as IAssociation;
			if (association != null)
			{
				return association;
			}
			lock (this.syncRoot)
			{
				UnboundAssociationReference unboundAssociationReference = this.associationUnion as UnboundAssociationReference;
				if (unboundAssociationReference != null)
				{
					IAssociation association2 = unboundAssociationReference.Bind(this.GetParameter().GetMethod().GetDataClass()
						.Catalog);
					this.associationUnion = (IAssociationReference)association2;
					return association2;
				}
				association = this.associationUnion as IAssociation;
				if (association != null)
				{
					return association;
				}
			}
			throw new InvalidProgramException();
		}

		// Token: 0x06020675 RID: 132725 RVA: 0x00B37ED0 File Offset: 0x00B360D0
		public ITypeDescriptor GetParentTypeDescriptor()
		{
			if (this.parent != null)
			{
				return this.parent;
			}
			throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), "ParentTypeDescriptor", ExceptionHelper.Instance);
		}

		// Token: 0x06020676 RID: 132726 RVA: 0x00B37EFA File Offset: 0x00B360FA
		public bool IsRoot()
		{
			return this.parent == null;
		}

		// Token: 0x06020677 RID: 132727 RVA: 0x00B37F05 File Offset: 0x00B36105
		public bool IsLeaf()
		{
			return this.childTypeDescriptors == null || this.childTypeDescriptors.Count == 0;
		}

		// Token: 0x1700A5BA RID: 42426
		// (get) Token: 0x06020678 RID: 132728 RVA: 0x00B37F20 File Offset: 0x00B36120
		public bool IsIdentifierSet
		{
			get
			{
				if (this.identifierUnion == null)
				{
					return false;
				}
				if (this.associationUnion != null && !this.IsAssociationSet)
				{
					return false;
				}
				if (this.identifierUnion is IIdentifier)
				{
					return true;
				}
				lock (this.syncRoot)
				{
					UnboundIdentifierReference unboundIdentifierReference = this.identifierUnion as UnboundIdentifierReference;
					if (unboundIdentifierReference != null)
					{
						IIdentifier identifier;
						if (unboundIdentifierReference.TryBind(this.GetParameter().GetMethod().GetDataClass()
							.Catalog, out identifier))
						{
							this.CheckIdentifierType(identifier);
							this.identifierUnion = (IIdentifierReference)identifier;
							return true;
						}
						return false;
					}
				}
				return this.identifierUnion is IIdentifier;
			}
		}

		// Token: 0x1700A5BB RID: 42427
		// (get) Token: 0x06020679 RID: 132729 RVA: 0x00B37FE4 File Offset: 0x00B361E4
		public bool IsFilterDescriptorSet
		{
			get
			{
				return this.filterDescriptor != null;
			}
		}

		// Token: 0x1700A5BC RID: 42428
		// (get) Token: 0x0602067A RID: 132730 RVA: 0x00B37FF4 File Offset: 0x00B361F4
		public bool IsAssociationSet
		{
			get
			{
				if (this.associationUnion == null)
				{
					return false;
				}
				if (this.associationUnion is IAssociation)
				{
					return true;
				}
				lock (this.syncRoot)
				{
					UnboundAssociationReference unboundAssociationReference = this.associationUnion as UnboundAssociationReference;
					if (unboundAssociationReference != null)
					{
						IAssociation association;
						if (unboundAssociationReference.TryBind(this.GetParameter().GetMethod().GetDataClass()
							.Catalog, out association))
						{
							this.associationUnion = (IAssociationReference)association;
							return true;
						}
						return false;
					}
				}
				return this.associationUnion is IAssociation;
			}
		}

		// Token: 0x0602067B RID: 132731 RVA: 0x00B3809C File Offset: 0x00B3629C
		public bool TryGetDefaultValue(IMethodInstance forMethodInstance, out object value)
		{
			if (forMethodInstance == null)
			{
				throw new ArgumentNullException("forMethodInstance");
			}
			if (this.defaultValuesByMethodInstanceId == null && base.DynamicMetadataProvider != null)
			{
				this.defaultValuesByMethodInstanceId = base.DynamicMetadataProvider.GetDefaultValues(this);
			}
			if (this.defaultValuesByMethodInstanceId != null)
			{
				return this.defaultValuesByMethodInstanceId.TryGetValue((long)((ulong)((uint)forMethodInstance.Id)), out value);
			}
			value = null;
			return false;
		}

		// Token: 0x0602067C RID: 132732 RVA: 0x00B380FC File Offset: 0x00B362FC
		internal void SetDefaultValue(IMethodInstance forMethodInstance, object value)
		{
			if (this.defaultValuesByMethodInstanceId == null && base.DynamicMetadataProvider != null)
			{
				this.defaultValuesByMethodInstanceId = base.DynamicMetadataProvider.GetDefaultValues(this);
			}
			if (this.defaultValuesByMethodInstanceId == null)
			{
				this.defaultValuesByMethodInstanceId = new Dictionary<long, object>();
			}
			this.defaultValuesByMethodInstanceId[(long)((ulong)((uint)forMethodInstance.Id))] = value;
		}

		// Token: 0x0602067D RID: 132733 RVA: 0x00B38152 File Offset: 0x00B36352
		ITypeDescriptorCollection ITypeDescriptorInternal.GetTypeDescriptorsWithIdentifiers()
		{
			return TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(this);
		}

		// Token: 0x0602067E RID: 132734 RVA: 0x00B3815F File Offset: 0x00B3635F
		ITypeDescriptorCollection ITypeDescriptorInternal.GetTypeDescriptorsRecursive()
		{
			return TypeDescriptorRuntime.Instance.GetTypeDescriptorsRecursive(this);
		}

		// Token: 0x0602067F RID: 132735 RVA: 0x00B3816C File Offset: 0x00B3636C
		ITypeDescriptorCollection ITypeDescriptorInternal.GetTypeDescriptorsRecursive(Filter filterDelegate)
		{
			return TypeDescriptorRuntime.Instance.GetTypeDescriptorsRecursive(this, filterDelegate);
		}

		// Token: 0x06020680 RID: 132736 RVA: 0x00B38192 File Offset: 0x00B36392
		ITypeDescriptorCollection ITypeDescriptorInternal.GetLeaves()
		{
			return TypeDescriptorRuntime.Instance.GetTypeDescriptorsRecursive(this, (ITypeDescriptor candidate) => base.Id == candidate.Id || candidate.IsLeaf());
		}

		// Token: 0x1700A5BD RID: 42429
		// (get) Token: 0x06020681 RID: 132737 RVA: 0x00B381AB File Offset: 0x00B363AB
		// (set) Token: 0x06020682 RID: 132738 RVA: 0x00B381B3 File Offset: 0x00B363B3
		MemberInfo ITypeDescriptorInternal.ReflectionMemberInfo
		{
			get
			{
				return this.memberInfo;
			}
			set
			{
				this.memberInfo = value;
			}
		}

		// Token: 0x1700A5BE RID: 42430
		// (get) Token: 0x06020683 RID: 132739 RVA: 0x00B381BC File Offset: 0x00B363BC
		// (set) Token: 0x06020684 RID: 132740 RVA: 0x00B381C4 File Offset: 0x00B363C4
		Type ITypeDescriptorInternal.ResolvedType
		{
			get
			{
				return this.resolvedType;
			}
			set
			{
				this.resolvedType = value;
			}
		}

		// Token: 0x1700A5BF RID: 42431
		// (get) Token: 0x06020685 RID: 132741 RVA: 0x00B381CD File Offset: 0x00B363CD
		// (set) Token: 0x06020686 RID: 132742 RVA: 0x00B381D5 File Offset: 0x00B363D5
		InterpretedRule[] ITypeDescriptorInternal.Rules
		{
			get
			{
				return this.rules;
			}
			set
			{
				this.rules = value;
			}
		}

		// Token: 0x1700A5C0 RID: 42432
		// (get) Token: 0x06020687 RID: 132743 RVA: 0x00B381DE File Offset: 0x00B363DE
		bool ITypeDescriptorInternal.DoesChildrenContainRules
		{
			get
			{
				return (this.flags & 2048) == 2048;
			}
		}

		// Token: 0x06020688 RID: 132744 RVA: 0x00B381F4 File Offset: 0x00B363F4
		internal void SetDefaultValue(uint methodInstanceId, object value)
		{
			if (this.defaultValuesByMethodInstanceId == null && base.DynamicMetadataProvider != null)
			{
				this.defaultValuesByMethodInstanceId = base.DynamicMetadataProvider.GetDefaultValues(this);
			}
			if (this.defaultValuesByMethodInstanceId == null)
			{
				this.defaultValuesByMethodInstanceId = new Dictionary<long, object>();
			}
			this.defaultValuesByMethodInstanceId[(long)((ulong)methodInstanceId)] = value;
		}

		// Token: 0x06020689 RID: 132745 RVA: 0x00B38758 File Offset: 0x00B36958
		internal static TypeDescriptor ReadXml(XmlReader xmlReader, ParseContext parseContext, Parameter parameter, TypeDescriptor parent, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			return TypeDescriptorParser.ReadXml<Parameter, TypeDescriptor, UnboundIdentifierReference, FilterDescriptor, IAssociationReference, IEntityReference>(xmlReader, parseContext, packageContents, parameter, parent, (string identifierEntityNamespace, string identifierEntityName) => TypeDescriptor.BuildEntityReference(identifierEntityNamespace, identifierEntityName, parameter), delegate(string identifierName, IEntityReference entity)
			{
				Entity entity2 = entity as Entity;
				if (entity2 != null)
				{
					return new UnboundIdentifierReference(identifierName, entity2);
				}
				UnboundEntityReference unboundEntityReference = entity as UnboundEntityReference;
				if (unboundEntityReference != null)
				{
					return new UnboundIdentifierReference(identifierName, unboundEntityReference);
				}
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadIdentifierName"), new object[]
				{
					identifierName,
					parameter.Name,
					parameter.GetMethod().Name,
					parameter.GetMethod().GetDataClass().Name,
					parameter.GetMethod().GetDataClass().Namespace
				}));
			}, delegate(string filterDescriptorName, Parameter parameter3)
			{
				IMethodInternal methodInternal = parameter3.GetMethod() as IMethodInternal;
				foreach (IFilterDescriptor filterDescriptor2 in methodInternal.GetAllFilterDescriptors())
				{
					if (filterDescriptor2.Name.Equals(filterDescriptorName))
					{
						return (FilterDescriptor)filterDescriptor2;
					}
				}
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadFilterDescriptorName"), new object[]
				{
					filterDescriptorName,
					parameter3.Name,
					parameter.GetMethod().Name,
					parameter.GetMethod().GetDataClass().Name
				}));
			}, (string associationEntityNamespace, string associationEntityName) => TypeDescriptor.BuildEntityReference(associationEntityNamespace, associationEntityName, parameter), delegate(string foreignIdentifierAssociationName, IEntityReference associationEntity)
			{
				IEntity entity3 = associationEntity as IEntity;
				if (entity3 != null)
				{
					return new UnboundAssociationReference(foreignIdentifierAssociationName, new UnboundEntityReference(entity3.Namespace, entity3.Name));
				}
				UnboundEntityReference unboundEntityReference2 = associationEntity as UnboundEntityReference;
				return new UnboundAssociationReference(foreignIdentifierAssociationName, unboundEntityReference2);
			}, delegate(string name, string displayName, bool isCached, string typeName, string accessorName, TypeDescriptorFlags flags, UnboundIdentifierReference identifier, FilterDescriptor filterDescriptor, IAssociationReference association)
			{
				TypeDescriptor typeDescriptor2 = new TypeDescriptor(name, null, typeName, accessorName, flags, parameter, parent, filterDescriptor, identifier, association);
				typeDescriptor2.SetDefaultDisplayName((displayName != null) ? displayName : name);
				return typeDescriptor2;
			}, delegate(TypeDescriptor typeDescriptor, IList<InterpretedRule> rules)
			{
				typeDescriptor.ReadResources(xmlReader, parseContext, packageContents);
				typeDescriptor.ReadXmlInterpreation(xmlReader, parseContext, packageContents, rules);
				typeDescriptor.ReadXmlDefaultValues(xmlReader, parseContext, packageContents);
			}, delegate(Parameter parameter3, TypeDescriptor parent3)
			{
				TypeDescriptor typeDescriptor3 = TypeDescriptor.ReadXml(xmlReader, parseContext, parameter3, parent3, packageContents, metadataCatalog);
				parent3.AddTypeDescriptor(typeDescriptor3);
				return typeDescriptor3;
			}, delegate(IList<InterpretedRule> rules, TypeDescriptor td)
			{
				Type type = null;
				type = td.GetParameter().TypeReflector.ResolveDotNetType(td.TypeName, td.GetParameter().GetMethod().GetDataClass()
					.GetLobSystem());
				if (type != null)
				{
					int num = 0;
					bool flag = false;
					bool flag2 = true;
					do
					{
						if (flag2 && (type == typeof(DateTime) || type == typeof(DateTime?)))
						{
							if (rules.Count <= num || rules[num].GetType() != typeof(DateTimeNormalize))
							{
								rules.Insert(num, new DateTimeNormalize(DateTimeKind.Utc));
								flag = true;
							}
							flag2 = false;
						}
						if (num < rules.Count)
						{
							Type type2 = type;
							if (!rules[num].CanApplyToType(type))
							{
								parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_RuleTypeMismatch"), new object[]
								{
									td.Name,
									td.GetParameter().Name,
									td.GetParameter().GetMethod().Name,
									td.GetParameter().GetMethod().GetDataClass()
										.Name,
									td.GetParameter().GetMethod().GetDataClass()
										.Namespace,
									num,
									type.FullName
								}));
							}
							rules[num].ApplyToType(ref type);
							if (type2 != type)
							{
								flag2 = true;
							}
						}
					}
					while (num++ < rules.Count);
					if (flag)
					{
						parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_DateTimeHasNoRules"), new object[]
						{
							td.Name,
							td.GetParameter().Name,
							td.GetParameter().GetMethod().Name,
							td.GetParameter().GetMethod().GetDataClass()
								.Name,
							td.GetParameter().GetMethod().GetDataClass()
								.Namespace
						}));
					}
				}
				if (rules.Count > 0)
				{
					InterpretedRule[] array = new InterpretedRule[rules.Count];
					rules.CopyTo(array, 0);
					((ITypeDescriptorInternal)td).Rules = array;
					td.InitializeRules();
				}
				return td;
			});
		}

		// Token: 0x0602068A RID: 132746 RVA: 0x00B38980 File Offset: 0x00B36B80
		internal static TypeDescriptor MergeXml(XmlReader xmlReader, ParseContext parseContext, Parameter parameter, TypeDescriptor parent, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			return TypeDescriptorParser.MergeXml<Parameter, TypeDescriptor>(xmlReader, parseContext, packageContents, parameter, parent, (string name) => (TypeDescriptor)parameter.GetRootTypeDescriptor(), delegate(string name)
			{
				foreach (ITypeDescriptor typeDescriptor2 in parent.GetChildTypeDescriptors())
				{
					if (typeDescriptor2.Name.Equals(name))
					{
						return (TypeDescriptor)typeDescriptor2;
					}
				}
				return null;
			}, delegate(TypeDescriptor typeDescriptor, IList<InterpretedRule> rules)
			{
				typeDescriptor.ReadResources(xmlReader, parseContext, packageContents);
				typeDescriptor.ReadXmlDefaultValues(xmlReader, parseContext, packageContents);
			}, (Parameter parameter3, TypeDescriptor parent3) => TypeDescriptor.MergeXml(xmlReader, parseContext, parameter3, parent3, packageContents, metadataCatalog));
		}

		// Token: 0x0602068B RID: 132747 RVA: 0x00B38AAB File Offset: 0x00B36CAB
		internal void ReadXmlDefaultValues(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents)
		{
			TypeDescriptorParser.ReadXmlDefaultValues<TypeDescriptor>(xmlReader, parseContext, this, (string typeName, TypeDescriptor typeDescriptor) => typeDescriptor.GetParameter().TypeReflector.ResolveDotNetType(typeName, typeDescriptor.GetParameter().GetMethod().GetDataClass()
				.GetLobSystem()), packageContents);
		}

		// Token: 0x0602068C RID: 132748 RVA: 0x00B38AD3 File Offset: 0x00B36CD3
		internal void ReadXmlInterpreation(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, IList<InterpretedRule> inputRules)
		{
			TypeDescriptorParser.ReadXmlInterpretation<TypeDescriptor>(xmlReader, parseContext, this, this.GetParameter().GetMethod().GetDataClass()
				.GetLobSystem(), inputRules, packageContents);
		}

		// Token: 0x0602068D RID: 132749 RVA: 0x00B38AF8 File Offset: 0x00B36CF8
		internal override void ReadXmlProperties(XmlReader xmlReader, ParseContext context, bool commit)
		{
			base.ReadXmlProperties(xmlReader, context, commit);
			if (this.identifierUnion != null)
			{
				ITypeDescriptor typeDescriptor = this;
				while (typeDescriptor != null && (short)(typeDescriptor.Flags & TypeDescriptorFlags.IsCollection) != 8)
				{
					foreach (KeyValuePair<string, object> keyValuePair in typeDescriptor.GetProperties())
					{
						if (keyValuePair.Key.Equals("FormatString", StringComparison.Ordinal) || keyValuePair.Key.Equals("RendererDefinition", StringComparison.Ordinal))
						{
							context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IdTdWithComplexFormatting"), new object[]
							{
								base.Name,
								this.GetParameter().Name,
								this.GetParameter().GetMethod().Name,
								this.GetParameter().GetMethod().GetDataClass()
									.Name
							}));
						}
					}
					if (typeDescriptor.IsRoot())
					{
						return;
					}
					typeDescriptor = typeDescriptor.GetParentTypeDescriptor();
				}
			}
		}

		// Token: 0x0602068E RID: 132750 RVA: 0x00B38C14 File Offset: 0x00B36E14
		private void AddTypeDescriptor(TypeDescriptor typeDescriptor)
		{
			Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection typeDescriptorCollection = this.GetChildTypeDescriptors() as Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection;
			if (typeDescriptorCollection == null)
			{
				if (this.childTypeDescriptors != null)
				{
					typeDescriptorCollection = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection(this.childTypeDescriptors.Count);
					using (IEnumerator<ITypeDescriptor> enumerator = this.childTypeDescriptors.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							ITypeDescriptor typeDescriptor2 = enumerator.Current;
							TypeDescriptor typeDescriptor3 = (TypeDescriptor)typeDescriptor2;
							typeDescriptorCollection.Add(typeDescriptor3);
						}
						goto IL_0064;
					}
				}
				typeDescriptorCollection = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection(5);
				IL_0064:
				this.childTypeDescriptors = typeDescriptorCollection;
			}
			typeDescriptorCollection.Add(typeDescriptor);
		}

		// Token: 0x0602068F RID: 132751 RVA: 0x00B38CA4 File Offset: 0x00B36EA4
		private static IEntityReference BuildEntityReference(string @namespace, string name, IParameter parameter)
		{
			if (name != null && @namespace != null)
			{
				return new UnboundEntityReference(@namespace, name);
			}
			return (Entity)parameter.GetMethod().GetDataClass();
		}

		// Token: 0x06020690 RID: 132752 RVA: 0x00B38CC4 File Offset: 0x00B36EC4
		private void Initialize(IParameter parameterInput)
		{
			TypeDescriptor typeDescriptor = this;
			TypeDescriptor typeDescriptor2 = this;
			while (typeDescriptor2 != null)
			{
				TypeDescriptor typeDescriptor3 = typeDescriptor2;
				typeDescriptor3.flags |= ((typeDescriptor.filterDescriptor != null || typeDescriptor.ContainsFilterDescriptor) ? 8192 : 0);
				TypeDescriptor typeDescriptor4 = typeDescriptor2;
				typeDescriptor4.flags |= ((typeDescriptor.identifierUnion != null || typeDescriptor.ContainsIdentifier) ? 16384 : 0);
				TypeDescriptor typeDescriptor5 = typeDescriptor2;
				typeDescriptor5.flags |= (((typeDescriptor.flags & 16) == 16 || (typeDescriptor.flags & 4096) == 4096) ? 4096 : 0);
				if (typeDescriptor2.IsRoot())
				{
					break;
				}
				typeDescriptor = typeDescriptor2;
				typeDescriptor2 = typeDescriptor2.GetParentTypeDescriptor() as TypeDescriptor;
				if (typeDescriptor2 == null)
				{
					ULS.SendTraceTag(2471649U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The parent of TypeDescriptor '{0}', for Parameter '{1}' of  Method '{2}' for Entity '{3}' in Namespace '{4}', has a foreign implementation. Implementations cannot be mixed.", new object[]
					{
						base.Name,
						parameterInput.Name,
						parameterInput.GetMethod().Name,
						parameterInput.GetMethod().GetDataClass().Name,
						parameterInput.GetMethod().GetDataClass().Namespace
					}));
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityParentWithForeignImplementation"), new object[]
					{
						base.Name,
						parameterInput.Name,
						parameterInput.GetMethod().Name,
						parameterInput.GetMethod().GetDataClass().Name,
						parameterInput.GetMethod().GetDataClass().Namespace
					}), typeDescriptor, "Parent", ExceptionHelper.Instance);
				}
			}
			if (this.IsFilterDescriptorSet)
			{
				FilterDescriptor filterDescriptor = this.GetFilterDescriptor() as FilterDescriptor;
				if (filterDescriptor != null)
				{
					filterDescriptor.AddTypeDescriptor(this);
				}
			}
		}

		// Token: 0x06020691 RID: 132753 RVA: 0x00B38E90 File Offset: 0x00B37090
		private void InitializeRules()
		{
			TypeDescriptor typeDescriptor = this;
			TypeDescriptor typeDescriptor2 = this;
			while (typeDescriptor2 != null)
			{
				TypeDescriptor typeDescriptor3 = typeDescriptor2;
				typeDescriptor3.flags |= ((((ITypeDescriptorInternal)typeDescriptor).Rules != null || (typeDescriptor.flags & 2048) == 2048) ? 2048 : 0);
				if (typeDescriptor2.IsRoot())
				{
					return;
				}
				typeDescriptor = typeDescriptor2;
				typeDescriptor2 = typeDescriptor2.GetParentTypeDescriptor() as TypeDescriptor;
				if (typeDescriptor2 == null)
				{
					ULS.SendTraceTag(2471650U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The parent of TypeDescriptor '{0}', for Parameter '{1}' of  Method '{2}' for Entity '{3}' in Namespace '{4}', has a foreign implementation. Implementations cannot be mixed.", new object[]
					{
						base.Name,
						this.parameter.Name,
						this.parameter.GetMethod().Name,
						this.parameter.GetMethod().GetDataClass().Name,
						this.parameter.GetMethod().GetDataClass().Namespace
					}));
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityParentWithForeignImplementation"), new object[]
					{
						base.Name,
						this.parameter.Name,
						this.parameter.GetMethod().Name,
						this.parameter.GetMethod().GetDataClass().Name,
						this.parameter.GetMethod().GetDataClass().Namespace
					}), typeDescriptor, "Parent", ExceptionHelper.Instance);
				}
			}
		}

		// Token: 0x0401A8AD RID: 108717
		private string typeName;

		// Token: 0x0401A8AE RID: 108718
		private string lobName;

		// Token: 0x0401A8AF RID: 108719
		private short flags;

		// Token: 0x0401A8B0 RID: 108720
		private Parameter parameter;

		// Token: 0x0401A8B1 RID: 108721
		private TypeDescriptor parent;

		// Token: 0x0401A8B2 RID: 108722
		private FilterDescriptor filterDescriptor;

		// Token: 0x0401A8B3 RID: 108723
		private IIdentifierReference identifierUnion;

		// Token: 0x0401A8B4 RID: 108724
		private IAssociationReference associationUnion;

		// Token: 0x0401A8B5 RID: 108725
		private Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection childTypeDescriptors;

		// Token: 0x0401A8B6 RID: 108726
		private IDictionary<long, object> defaultValuesByMethodInstanceId;

		// Token: 0x0401A8B7 RID: 108727
		private MemberInfo memberInfo;

		// Token: 0x0401A8B8 RID: 108728
		private Type resolvedType;

		// Token: 0x0401A8B9 RID: 108729
		private InterpretedRule[] rules;

		// Token: 0x0401A8BA RID: 108730
		private object syncRoot = new object();
	}
}
