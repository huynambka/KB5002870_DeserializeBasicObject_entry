using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035EB RID: 13803
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class TypeDescriptor : AccessControlledMetadataObject
	{
		// Token: 0x06020192 RID: 131474 RVA: 0x00B1D600 File Offset: 0x00B1B800
		internal TypeDescriptor(TypeDescriptorStruct typeDescriptorStruct, AdministrationMetadataCatalog metadataCatalog)
			: this(typeDescriptorStruct.Id, typeDescriptorStruct.Name, typeDescriptorStruct.IsCached, typeDescriptorStruct.ObjectVersion, typeDescriptorStruct.ParameterId, typeDescriptorStruct.ParentTypeDescriptorId, typeDescriptorStruct.TypeName, typeDescriptorStruct.LobName, typeDescriptorStruct.ContainsIdentifier, Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor.ConstructIdentifierReference(typeDescriptorStruct, metadataCatalog), typeDescriptorStruct.ContainsFilterDescriptor, typeDescriptorStruct.FilterDescriptorId, typeDescriptorStruct.ContainsReadOnly, typeDescriptorStruct.Flags, Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor.ConstructAssociationReference(typeDescriptorStruct, metadataCatalog), metadataCatalog)
		{
		}

		// Token: 0x06020193 RID: 131475 RVA: 0x00B1D670 File Offset: 0x00B1B870
		internal TypeDescriptor(uint id, string name, bool isCached, int version, uint parameterId, uint parentTypeDescriptorId, string typeName, string lobName, bool containsIdentifier, IdentifierReference identifierReference, bool containsFilterDescriptor, uint filterDescriptorId, bool containsReadOnly, TypeDescriptorFlags flags, AssociationReference associationReference, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
			this.LobName = lobName;
			this.parameterId = parameterId;
			if (this.parameterId == 0U)
			{
				throw new ArgumentOutOfRangeException("parameterId");
			}
			if (((int)flags & 64512) > 0)
			{
				throw new ArgumentOutOfRangeException("flags");
			}
			this.flags = (short)flags;
			this.parentTypeDescriptorId = parentTypeDescriptorId;
			this.identifierReference = identifierReference;
			this.filterDescriptorId = filterDescriptorId;
			this.associationReference = associationReference;
			this.containsFilterDescriptor = containsFilterDescriptor;
			this.containsIdentifier = containsIdentifier;
			this.containsReadOnly = containsReadOnly;
			this.typeName = typeName;
			this.rules = new List<InterpretedRule>();
			this.typeDescriptorCollection = new TypeDescriptorCollection(this, metadataCatalog);
		}

		// Token: 0x1700A4A4 RID: 42148
		// (get) Token: 0x06020194 RID: 131476 RVA: 0x00B1D724 File Offset: 0x00B1B924
		internal ITypeReflector ParameterTypeReflector
		{
			[ReflectionPermission(SecurityAction.Assert, Unrestricted = true)]
			get
			{
				if (this.parameterTypeReflector == null)
				{
					this.parameterTypeReflector = (ITypeReflector)Activator.CreateInstance(this.Parameter.TypeReflectorType, true);
				}
				return this.parameterTypeReflector;
			}
		}

		// Token: 0x1700A4A5 RID: 42149
		// (get) Token: 0x06020195 RID: 131477 RVA: 0x00B1D750 File Offset: 0x00B1B950
		// (set) Token: 0x06020196 RID: 131478 RVA: 0x00B1D758 File Offset: 0x00B1B958
		public TypeDescriptorFlags Flags
		{
			get
			{
				return (TypeDescriptorFlags)this.flags;
			}
			set
			{
				this.flags = (short)value;
			}
		}

		// Token: 0x1700A4A6 RID: 42150
		// (get) Token: 0x06020197 RID: 131479 RVA: 0x00B1D761 File Offset: 0x00B1B961
		public Parameter Parameter
		{
			get
			{
				return Parameter.GetById(this.parameterId, this.MetadataCatalog);
			}
		}

		// Token: 0x1700A4A7 RID: 42151
		// (get) Token: 0x06020198 RID: 131480 RVA: 0x00B1D774 File Offset: 0x00B1B974
		// (set) Token: 0x06020199 RID: 131481 RVA: 0x00B1D791 File Offset: 0x00B1B991
		public Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor ParentTypeDescriptor
		{
			get
			{
				if (this.parentTypeDescriptorId != 0U)
				{
					return Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor.GetById(this.parentTypeDescriptorId, this.MetadataCatalog);
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					this.parentTypeDescriptorId = value.Id;
				}
				else
				{
					this.parentTypeDescriptorId = 0U;
				}
				this.Update();
			}
		}

		// Token: 0x1700A4A8 RID: 42152
		// (get) Token: 0x0602019A RID: 131482 RVA: 0x00B1D7B1 File Offset: 0x00B1B9B1
		// (set) Token: 0x0602019B RID: 131483 RVA: 0x00B1D7BC File Offset: 0x00B1B9BC
		public string TypeName
		{
			get
			{
				return this.typeName;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadTypeName"), "value");
				}
				if (value.Length > 255)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeNameTooLong"), "value");
				}
				try
				{
					ILobSystemStruct lobSystem = this.MetadataCatalog.ServiceApplicationProxy.GetDatabaseBackedMetadataCatalog().GetLobSystem(this.Parameter.Method.Entity.LobSystem.Name);
					this.ParameterTypeReflector.ResolveDotNetType(value, lobSystem);
				}
				catch (TypeLoadException ex)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeLoad"), "value", ex);
				}
				catch (FileNotFoundException ex2)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeFileNotFound"), "value", ex2);
				}
				catch (FileLoadException ex3)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeFileLoad"), "value", ex3);
				}
				this.typeName = value;
			}
		}

		// Token: 0x1700A4A9 RID: 42153
		// (get) Token: 0x0602019C RID: 131484 RVA: 0x00B1D8D8 File Offset: 0x00B1BAD8
		// (set) Token: 0x0602019D RID: 131485 RVA: 0x00B1D8E0 File Offset: 0x00B1BAE0
		public string LobName
		{
			get
			{
				return this.lobName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length == 0)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "MetadataObject" }), "value");
				}
				if (value.Length > 255)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "MetadataObject" }), "value");
				}
				this.lobName = value;
			}
		}

		// Token: 0x1700A4AA RID: 42154
		// (get) Token: 0x0602019E RID: 131486 RVA: 0x00B1D97F File Offset: 0x00B1BB7F
		public bool ContainsIdentifier
		{
			get
			{
				return this.containsIdentifier;
			}
		}

		// Token: 0x1700A4AB RID: 42155
		// (get) Token: 0x0602019F RID: 131487 RVA: 0x00B1D987 File Offset: 0x00B1BB87
		// (set) Token: 0x060201A0 RID: 131488 RVA: 0x00B1D98F File Offset: 0x00B1BB8F
		public IdentifierReference IdentifierReference
		{
			get
			{
				return this.identifierReference;
			}
			set
			{
				this.identifierReference = value;
				this.Update();
			}
		}

		// Token: 0x1700A4AC RID: 42156
		// (get) Token: 0x060201A1 RID: 131489 RVA: 0x00B1D99E File Offset: 0x00B1BB9E
		// (set) Token: 0x060201A2 RID: 131490 RVA: 0x00B1D9A6 File Offset: 0x00B1BBA6
		public AssociationReference AssociationReference
		{
			get
			{
				return this.associationReference;
			}
			set
			{
				this.associationReference = value;
			}
		}

		// Token: 0x1700A4AD RID: 42157
		// (get) Token: 0x060201A3 RID: 131491 RVA: 0x00B1D9AF File Offset: 0x00B1BBAF
		public bool ContainsFilterDescriptor
		{
			get
			{
				return this.containsFilterDescriptor;
			}
		}

		// Token: 0x1700A4AE RID: 42158
		// (get) Token: 0x060201A4 RID: 131492 RVA: 0x00B1D9B7 File Offset: 0x00B1BBB7
		public bool ContainsReadOnly
		{
			get
			{
				return this.containsReadOnly;
			}
		}

		// Token: 0x1700A4AF RID: 42159
		// (get) Token: 0x060201A5 RID: 131493 RVA: 0x00B1D9BF File Offset: 0x00B1BBBF
		internal bool IsIdentifierSet
		{
			get
			{
				return this.identifierReference != null;
			}
		}

		// Token: 0x1700A4B0 RID: 42160
		// (get) Token: 0x060201A6 RID: 131494 RVA: 0x00B1D9CD File Offset: 0x00B1BBCD
		internal bool IsAssociationSet
		{
			get
			{
				return this.associationReference != null;
			}
		}

		// Token: 0x1700A4B1 RID: 42161
		// (get) Token: 0x060201A7 RID: 131495 RVA: 0x00B1D9DB File Offset: 0x00B1BBDB
		// (set) Token: 0x060201A8 RID: 131496 RVA: 0x00B1D9F8 File Offset: 0x00B1BBF8
		public FilterDescriptor FilterDescriptor
		{
			get
			{
				if (this.filterDescriptorId != 0U)
				{
					return FilterDescriptor.GetById(this.filterDescriptorId, this.MetadataCatalog);
				}
				return null;
			}
			set
			{
				if (value != null && value.Method.Id != this.Parameter.Method.Id)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadFilterDescriptor"), new object[] { value.Name, value.Id }), "value");
				}
				uint num = ((value != null) ? value.Id : 0U);
				if (num != this.filterDescriptorId)
				{
					this.filterDescriptorId = num;
					this.Update();
				}
			}
		}

		// Token: 0x1700A4B2 RID: 42162
		// (get) Token: 0x060201A9 RID: 131497 RVA: 0x00B1DA8B File Offset: 0x00B1BC8B
		// (set) Token: 0x060201AA RID: 131498 RVA: 0x00B1DA98 File Offset: 0x00B1BC98
		public bool IsCollection
		{
			get
			{
				return (this.flags & 8) == 8;
			}
			set
			{
				if (value)
				{
					this.flags |= 8;
					return;
				}
				this.flags &= -9;
			}
		}

		// Token: 0x1700A4B3 RID: 42163
		// (get) Token: 0x060201AB RID: 131499 RVA: 0x00B1DABD File Offset: 0x00B1BCBD
		// (set) Token: 0x060201AC RID: 131500 RVA: 0x00B1DACC File Offset: 0x00B1BCCC
		public bool IsSortInput
		{
			get
			{
				return (this.flags & 64) == 64;
			}
			set
			{
				if (value)
				{
					this.flags |= 64;
					return;
				}
				this.flags &= -65;
			}
		}

		// Token: 0x060201AD RID: 131501 RVA: 0x00B1DAF4 File Offset: 0x00B1BCF4
		public uint GetLevel()
		{
			uint num = 0U;
			for (Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor typeDescriptor = this.ParentTypeDescriptor; typeDescriptor != null; typeDescriptor = typeDescriptor.ParentTypeDescriptor)
			{
				num += 1U;
			}
			return num;
		}

		// Token: 0x1700A4B4 RID: 42164
		// (get) Token: 0x060201AE RID: 131502 RVA: 0x00B1DB1B File Offset: 0x00B1BD1B
		public TypeDescriptorCollection ChildTypeDescriptors
		{
			get
			{
				return this.typeDescriptorCollection;
			}
		}

		// Token: 0x1700A4B5 RID: 42165
		// (get) Token: 0x060201AF RID: 131503 RVA: 0x00B1DB23 File Offset: 0x00B1BD23
		public IList<InterpretedRule> Interpretation
		{
			get
			{
				return new List<InterpretedRule>(this.rules);
			}
		}

		// Token: 0x060201B0 RID: 131504 RVA: 0x00B1DB30 File Offset: 0x00B1BD30
		public IList<InterpretedRule> SetAndFixupInterpretation(IList<InterpretedRule> inputRules)
		{
			string text = this.TypeName;
			string text2 = this.TypeName;
			ILobSystemStruct lobSystem = this.MetadataCatalog.ServiceApplicationProxy.GetDatabaseBackedMetadataCatalog().GetLobSystem(this.Parameter.Method.Entity.LobSystem.Name);
			Type type = this.ParameterTypeReflector.ResolveDotNetType(text2, lobSystem);
			int num = 0;
			bool flag = true;
			foreach (InterpretedRule interpretedRule in inputRules)
			{
				interpretedRule.Initialize(lobSystem);
			}
			do
			{
				if (flag && (type == typeof(DateTime) || type == typeof(DateTime?)))
				{
					if (inputRules.Count <= num || inputRules[num].GetType() != typeof(DateTimeNormalize))
					{
						inputRules.Insert(num, new DateTimeNormalize(DateTimeKind.Utc));
					}
					flag = false;
				}
				if (num < inputRules.Count)
				{
					text = text2;
					inputRules[num].ApplyToTypeName(ref text2);
					if (text != text2)
					{
						flag = true;
						type = Type.GetType(text2, true);
					}
				}
			}
			while (num++ < inputRules.Count);
			this.rules = new List<InterpretedRule>(inputRules);
			return this.rules;
		}

		// Token: 0x1700A4B6 RID: 42166
		// (get) Token: 0x060201B1 RID: 131505 RVA: 0x00B1DC88 File Offset: 0x00B1BE88
		internal string SerializedInterpretation
		{
			get
			{
				return InterpretedRule.SerializeAll(this.rules);
			}
		}

		// Token: 0x060201B2 RID: 131506 RVA: 0x00B1DC98 File Offset: 0x00B1BE98
		public object GetDefaultValue(uint methodInstanceId)
		{
			DefaultValueStruct[] defaultValuesForTypeDescriptor = this.MetadataCatalog.ServiceApplicationProxy.GetDefaultValuesForTypeDescriptor(base.Id, this.MetadataCatalog.PartitionId);
			foreach (DefaultValueStruct defaultValueStruct in defaultValuesForTypeDescriptor)
			{
				if (defaultValueStruct.MethodInstanceId == methodInstanceId)
				{
					return this.ExtractDefaultValue(defaultValueStruct, this.MetadataCatalog.ServiceApplicationProxy);
				}
			}
			return null;
		}

		// Token: 0x060201B3 RID: 131507 RVA: 0x00B1DD04 File Offset: 0x00B1BF04
		internal IDictionary<string, object> GetDefaultValues()
		{
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			DefaultValueStruct[] defaultValuesForTypeDescriptor = this.MetadataCatalog.ServiceApplicationProxy.GetDefaultValuesForTypeDescriptor(base.Id, this.MetadataCatalog.PartitionId);
			foreach (DefaultValueStruct defaultValueStruct in defaultValuesForTypeDescriptor)
			{
				dictionary[defaultValueStruct.MethodInstanceName] = this.ExtractDefaultValue(defaultValueStruct, this.MetadataCatalog.ServiceApplicationProxy);
			}
			return dictionary;
		}

		// Token: 0x060201B4 RID: 131508 RVA: 0x00B1DD71 File Offset: 0x00B1BF71
		public void SetDefaultValue(uint methodInstanceId, object defaultValue)
		{
			this.MetadataCatalog.ServiceApplicationProxy.SetDefaultValuesForTypeDescriptor(new DefaultValueStruct(base.Id, methodInstanceId, defaultValue), this.MetadataCatalog.PartitionId);
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x060201B5 RID: 131509 RVA: 0x00B1DDAB File Offset: 0x00B1BFAB
		public void DeleteDefaultValue(uint methodInstanceId)
		{
			this.MetadataCatalog.ServiceApplicationProxy.DeleteDefaultValueForTypeDescriptor(base.Id, methodInstanceId, this.MetadataCatalog.PartitionId);
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x060201B6 RID: 131510 RVA: 0x00B1DDE0 File Offset: 0x00B1BFE0
		public static Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			TypeDescriptorStruct typeDescriptorById = metadataCatalog.ServiceApplicationProxy.GetTypeDescriptorById(id, true, metadataCatalog.PartitionId);
			return Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor.CreateFrom(typeDescriptorById, metadataCatalog);
		}

		// Token: 0x060201B7 RID: 131511 RVA: 0x00B1DE18 File Offset: 0x00B1C018
		internal static Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor Create(string name, bool isCached, string typeName, string lobName, IdentifierReference identifierReference, FilterDescriptor filterDescriptor, TypeDescriptorFlags flags, AssociationReference associationReference, Parameter parameter, Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor parent, AdministrationMetadataCatalog metadataCatalog)
		{
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "TypeDescriptor" }), "name");
			}
			if (name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "TypeDescriptor" }), "name");
			}
			if (string.IsNullOrEmpty(typeName))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadTypeName"), "typeName");
			}
			if (typeName.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeNameTooLong"), "typeName");
			}
			if (lobName != null && lobName.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "Entity" }), "lobName");
			}
			if (parent != null && parent.Parameter.Id != parameter.Id)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_ParentFromSameParameter"), new object[]
				{
					parent.Name,
					parent.Id,
					name,
					Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown")
				}), "parent");
			}
			if (string.IsNullOrEmpty(lobName))
			{
				lobName = name;
			}
			uint num = 0U;
			string text = null;
			string text2 = null;
			string text3 = null;
			if (identifierReference != null)
			{
				text = identifierReference.Name;
				if (text != null)
				{
					EntityReference entityReference = identifierReference.EntityReference;
					text2 = entityReference.Name;
					text3 = entityReference.Namespace;
				}
				else
				{
					num = identifierReference.GetIdentifier().Id;
				}
			}
			uint num2 = 0U;
			string text4 = null;
			string text5 = null;
			string text6 = null;
			if (associationReference != null)
			{
				text4 = associationReference.Name;
				if (text4 != null)
				{
					EntityReference entityReference2 = associationReference.EntityReference;
					text5 = entityReference2.Name;
					text6 = entityReference2.Namespace;
				}
				else
				{
					num2 = associationReference.GetAssociation().Id;
				}
			}
			TypeDescriptorStruct typeDescriptorStruct = new TypeDescriptorStruct(0U, name, isCached, 0, typeName, lobName, flags, identifierReference != null, filterDescriptor != null, false, parameter.Id, (parent != null) ? parent.Id : 0U, (filterDescriptor != null) ? filterDescriptor.Id : 0U, num, num2, text4, text5, text6, text, text2, text3, metadataCatalog.PartitionId);
			TypeDescriptorStruct typeDescriptorStruct2 = metadataCatalog.ServiceApplicationProxy.Create(typeDescriptorStruct, (parent != null) ? ((TypeDescriptorStruct)parent.CreateStruct()) : null, (ParameterStruct)parameter.CreateStruct());
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor.CreateFrom(typeDescriptorStruct2, metadataCatalog);
		}

		// Token: 0x060201B8 RID: 131512 RVA: 0x00B1E0F0 File Offset: 0x00B1C2F0
		public override void Read()
		{
			TypeDescriptorStruct typeDescriptorById = this.MetadataCatalog.ServiceApplicationProxy.GetTypeDescriptorById(base.Id, true, this.MetadataCatalog.PartitionId);
			this.ReadCommon(typeDescriptorById);
		}

		// Token: 0x060201B9 RID: 131513 RVA: 0x00B1E128 File Offset: 0x00B1C328
		protected override void ReadCommon(MetadataObjectStruct metadataObjectStruct)
		{
			base.ReadCommon(metadataObjectStruct);
			TypeDescriptorStruct typeDescriptorStruct = metadataObjectStruct as TypeDescriptorStruct;
			this.flags = (short)typeDescriptorStruct.Flags;
			this.TypeName = typeDescriptorStruct.TypeName;
			this.filterDescriptorId = typeDescriptorStruct.FilterDescriptorId;
			this.parentTypeDescriptorId = typeDescriptorStruct.ParentTypeDescriptorId;
			this.containsFilterDescriptor = typeDescriptorStruct.ContainsFilterDescriptor;
			this.containsIdentifier = typeDescriptorStruct.ContainsIdentifier;
			this.containsReadOnly = typeDescriptorStruct.ContainsReadOnly;
			this.identifierReference = Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor.ConstructIdentifierReference(typeDescriptorStruct, this.MetadataCatalog);
			this.AssociationReference = Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor.ConstructAssociationReference(typeDescriptorStruct, this.MetadataCatalog);
			if (this.parameterId != typeDescriptorStruct.ParameterId)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[] { "Parameter", "TypeDescriptor" }));
			}
		}

		// Token: 0x060201BA RID: 131514 RVA: 0x00B1E200 File Offset: 0x00B1C400
		internal static IdentifierReference ConstructIdentifierReference(TypeDescriptorStruct rawValues, AdministrationMetadataCatalog metadataCatalog)
		{
			IdentifierReference identifierReference = null;
			if (rawValues.IdentifierId == 0U)
			{
				if (rawValues.IdentifierReferenceName != null && rawValues.IdentifierReferenceEntityName != null && rawValues.IdentifierReferenceEntityNamespace != null)
				{
					identifierReference = new IdentifierReference(rawValues.IdentifierReferenceName, new EntityReference(rawValues.IdentifierReferenceEntityNamespace, rawValues.IdentifierReferenceEntityName, metadataCatalog), metadataCatalog);
				}
			}
			else
			{
				identifierReference = new IdentifierReference(rawValues.IdentifierId, metadataCatalog);
			}
			return identifierReference;
		}

		// Token: 0x060201BB RID: 131515 RVA: 0x00B1E260 File Offset: 0x00B1C460
		internal static AssociationReference ConstructAssociationReference(TypeDescriptorStruct rawValues, AdministrationMetadataCatalog metadataCatalog)
		{
			AssociationReference associationReference = null;
			if (rawValues.AssociationId == 0U)
			{
				if (rawValues.AssociationReferenceName != null && rawValues.AssociationReferenceEntityName != null && rawValues.AssociationReferenceEntityNamespace != null)
				{
					associationReference = new AssociationReference(rawValues.AssociationReferenceName, new EntityReference(rawValues.AssociationReferenceEntityNamespace, rawValues.AssociationReferenceEntityName, metadataCatalog), metadataCatalog);
				}
			}
			else
			{
				associationReference = new AssociationReference(rawValues.AssociationId, metadataCatalog);
			}
			return associationReference;
		}

		// Token: 0x060201BC RID: 131516 RVA: 0x00B1E2C0 File Offset: 0x00B1C4C0
		[Obsolete("Use overload with settingId")]
		public static Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor MergeXml(string xml, out string[] errors, PackageContents packageContents, Parameter parameter, Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor parent)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			TypeDescriptorStruct typeDescriptorStruct = parameter.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, parameter.CreateStruct() as ParameterStruct, parent.CreateStruct() as TypeDescriptorStruct, string.Empty);
			parameter.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor.CreateFrom(typeDescriptorStruct, parameter.MetadataCatalog);
		}

		// Token: 0x060201BD RID: 131517 RVA: 0x00B1E358 File Offset: 0x00B1C558
		public static Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor MergeXml(string xml, out string[] errors, PackageContents packageContents, Parameter parameter, Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor parent, string settingId)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			ParameterStruct parameterStruct = parameter.CreateStruct() as ParameterStruct;
			TypeDescriptorStruct typeDescriptorStruct = ((parent == null) ? null : (parent.CreateStruct() as TypeDescriptorStruct));
			TypeDescriptorStruct typeDescriptorStruct2 = parameter.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, parameterStruct, typeDescriptorStruct, settingId);
			parameter.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor.CreateFrom(typeDescriptorStruct2, parameter.MetadataCatalog);
		}

		// Token: 0x060201BE RID: 131518 RVA: 0x00B1E3F8 File Offset: 0x00B1C5F8
		public static Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor ReadXml(string xml, out string[] errors, PackageContents packageContents, Parameter parameter, Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor parent)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			TypeDescriptorStruct typeDescriptorStruct = parameter.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, parameter.CreateStruct() as ParameterStruct, parent.CreateStruct() as TypeDescriptorStruct);
			parameter.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor.CreateFrom(typeDescriptorStruct, parameter.MetadataCatalog);
		}

		// Token: 0x060201BF RID: 131519 RVA: 0x00B1E488 File Offset: 0x00B1C688
		internal static Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor CreateFrom(TypeDescriptorStruct typeDescriptorStruct, AdministrationMetadataCatalog metadataCatalog)
		{
			Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor typeDescriptor = new Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor(typeDescriptorStruct.Id, typeDescriptorStruct.Name, typeDescriptorStruct.IsCached, typeDescriptorStruct.ObjectVersion, typeDescriptorStruct.ParameterId, typeDescriptorStruct.ParentTypeDescriptorId, typeDescriptorStruct.TypeName, typeDescriptorStruct.LobName, typeDescriptorStruct.ContainsIdentifier, Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor.ConstructIdentifierReference(typeDescriptorStruct, metadataCatalog), typeDescriptorStruct.ContainsFilterDescriptor, typeDescriptorStruct.FilterDescriptorId, typeDescriptorStruct.ContainsReadOnly, typeDescriptorStruct.Flags, Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor.ConstructAssociationReference(typeDescriptorStruct, metadataCatalog), metadataCatalog);
			InterpretedRule[] array = InterpretedRule.DeserializeAll(typeDescriptorStruct.SerializedRules);
			if (array != null)
			{
				typeDescriptor.rules = new List<InterpretedRule>(array);
			}
			return typeDescriptor;
		}

		// Token: 0x060201C0 RID: 131520 RVA: 0x00B1E514 File Offset: 0x00B1C714
		internal override MetadataObjectStruct CreateStruct()
		{
			return new TypeDescriptorStruct(this);
		}

		// Token: 0x060201C1 RID: 131521 RVA: 0x00B1E51C File Offset: 0x00B1C71C
		internal IList<Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor> GetTypeDescriptorsWithIdentifiers()
		{
			TypeDescriptorStruct[] childTypeDescriptorsWithIdentifiersForTypeDescriptor = this.MetadataCatalog.ServiceApplicationProxy.GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor((TypeDescriptorStruct)this.CreateStruct());
			IList<Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor> list = new List<Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor>(5);
			foreach (TypeDescriptorStruct typeDescriptorStruct in childTypeDescriptorsWithIdentifiersForTypeDescriptor)
			{
				list.Add(new Microsoft.SharePoint.BusinessData.Administration.TypeDescriptor(typeDescriptorStruct, this.MetadataCatalog));
			}
			return list;
		}

		// Token: 0x060201C2 RID: 131522 RVA: 0x00B1E578 File Offset: 0x00B1C778
		private object ExtractDefaultValue(DefaultValueStruct defaultValueStruct, BdcServiceApplicationProxy bdcServiceApplicationProxy)
		{
			Microsoft.SharePoint.BusinessData.MetadataModel.Static.TypeDescriptor typeDescriptor = (Microsoft.SharePoint.BusinessData.MetadataModel.Static.TypeDescriptor)bdcServiceApplicationProxy.GetDatabaseBackedMetadataCatalog().MaterializerFactory.CreateTypeDescriptorMaterializer().GetById(defaultValueStruct.TypeDescriptorId);
			return defaultValueStruct.GetValue(typeDescriptor.GetParameter().TypeReflector, typeDescriptor);
		}

		// Token: 0x0401A456 RID: 107606
		private uint parameterId;

		// Token: 0x0401A457 RID: 107607
		private uint parentTypeDescriptorId;

		// Token: 0x0401A458 RID: 107608
		private string typeName;

		// Token: 0x0401A459 RID: 107609
		private bool containsIdentifier;

		// Token: 0x0401A45A RID: 107610
		private IdentifierReference identifierReference;

		// Token: 0x0401A45B RID: 107611
		private bool containsFilterDescriptor;

		// Token: 0x0401A45C RID: 107612
		private uint filterDescriptorId;

		// Token: 0x0401A45D RID: 107613
		private AssociationReference associationReference;

		// Token: 0x0401A45E RID: 107614
		private bool containsReadOnly;

		// Token: 0x0401A45F RID: 107615
		private short flags;

		// Token: 0x0401A460 RID: 107616
		private string lobName;

		// Token: 0x0401A461 RID: 107617
		private ITypeReflector parameterTypeReflector;

		// Token: 0x0401A462 RID: 107618
		private TypeDescriptorCollection typeDescriptorCollection;

		// Token: 0x0401A463 RID: 107619
		private IList<InterpretedRule> rules;
	}
}
