using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003705 RID: 14085
	[ClientCallableType(ServerTypeId = "5BC2B16A-0BEE-449A-9EF0-8A504CA2AD22", Name = "EntityFieldValueDictionary", ExpandoFieldsPropertyName = "fieldNames_Client", GetExpandoFieldValueMethodName = "GetFieldValue_Client")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class FieldValueDictionary : MarshalByRefObject, IFieldValueDictionaryInternal, IFieldValueDictionary
	{
		// Token: 0x06020938 RID: 133432 RVA: 0x00B4E0EC File Offset: 0x00B4C2EC
		public FieldValueDictionary(Microsoft.SharePoint.BusinessData.MetadataModel.View view)
			: this(view, false)
		{
		}

		// Token: 0x06020939 RID: 133433 RVA: 0x00B4E0F6 File Offset: 0x00B4C2F6
		internal FieldValueDictionary(Microsoft.SharePoint.BusinessData.MetadataModel.View view, object adapterObject)
			: this(view, adapterObject, new Dictionary<string, IList<FieldValueHelpers.DotNotationAction>>())
		{
		}

		// Token: 0x0602093A RID: 133434 RVA: 0x00B4E105 File Offset: 0x00B4C305
		internal FieldValueDictionary(Microsoft.SharePoint.BusinessData.MetadataModel.View view, List<string> fieldDotNotations, object adapterObject)
			: this(view, adapterObject, new Dictionary<string, IList<FieldValueHelpers.DotNotationAction>>())
		{
			this.isFdnSpecified = true;
			this.allFieldsDotNotations = new List<string>(fieldDotNotations);
		}

		// Token: 0x0602093B RID: 133435 RVA: 0x00B4E128 File Offset: 0x00B4C328
		internal FieldValueDictionary(Microsoft.SharePoint.BusinessData.MetadataModel.View view, object adapterObject, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> sharedCache)
		{
			if (view == null)
			{
				throw new ArgumentNullException("view");
			}
			this.view = view;
			this.hasRootTd = !view.IsOfParameters;
			this.rootTypeDescriptors = new List<ITypeDescriptor>(view.RootTypeDescriptors);
			this.dataSources = new object[] { adapterObject };
			this.honorReadOnly = true;
			if (sharedCache == null)
			{
				sharedCache = new Dictionary<string, IList<FieldValueHelpers.DotNotationAction>>();
			}
			this.sharedCachePointer = sharedCache;
			view.CacheStructureToUse = sharedCache;
		}

		// Token: 0x0602093C RID: 133436 RVA: 0x00B4E1A4 File Offset: 0x00B4C3A4
		internal FieldValueDictionary(Microsoft.SharePoint.BusinessData.MetadataModel.View view, bool ignoreReadOnly)
		{
			if (view == null)
			{
				throw new ArgumentNullException("view");
			}
			this.view = view;
			this.hasRootTd = !view.IsOfParameters;
			this.rootTypeDescriptors = new List<ITypeDescriptor>(view.RootTypeDescriptors);
			this.honorReadOnly = !ignoreReadOnly;
			this.sharedCachePointer = view.CacheStructureToUse;
			this.InitializeDefaultValues();
		}

		// Token: 0x1700A613 RID: 42515
		// (get) Token: 0x0602093D RID: 133437 RVA: 0x00B4E208 File Offset: 0x00B4C408
		internal string[] fieldNames_Client
		{
			get
			{
				if (!this.isFdnSpecified && this.allFieldsDotNotations == null)
				{
					this.allFieldsDotNotations = FieldValueHelpers.GetAllFieldsDotNotation(this.ViewDefinition, this.dataSources);
				}
				return this.allFieldsDotNotations.ToArray();
			}
		}

		// Token: 0x0602093E RID: 133438 RVA: 0x00B4E23C File Offset: 0x00B4C43C
		private void InitializeDefaultValues()
		{
			if (this.hasRootTd)
			{
				ITypeReflector typeReflector = this.rootTypeDescriptors[0].GetParameter().TypeReflector;
				RuleInterpretingTypeReflector ruleInterpretingTypeReflector = typeReflector as RuleInterpretingTypeReflector;
				object obj;
				if (ruleInterpretingTypeReflector != null)
				{
					obj = ruleInterpretingTypeReflector.InternalTypeReflector.Instantiate(this.rootTypeDescriptors[0], this.view.MethodInstance);
				}
				else
				{
					obj = typeReflector.Instantiate(this.rootTypeDescriptors[0], this.view.MethodInstance);
				}
				this.dataSources = new object[] { obj };
			}
			else
			{
				this.dataSources = new object[this.rootTypeDescriptors.Count];
				int num = 0;
				foreach (ITypeDescriptor typeDescriptor in this.rootTypeDescriptors)
				{
					ITypeReflector typeReflector = typeDescriptor.GetParameter().TypeReflector;
					RuleInterpretingTypeReflector ruleInterpretingTypeReflector2 = typeReflector as RuleInterpretingTypeReflector;
					object obj2;
					if (ruleInterpretingTypeReflector2 != null)
					{
						obj2 = ruleInterpretingTypeReflector2.InternalTypeReflector.Instantiate(typeDescriptor, this.view.MethodInstance);
					}
					else
					{
						obj2 = typeReflector.Instantiate(typeDescriptor, this.view.MethodInstance);
					}
					this.dataSources[num] = obj2;
					num++;
				}
			}
			this.originalHash = this.CalculateHashCode();
		}

		// Token: 0x0602093F RID: 133439 RVA: 0x00B4E390 File Offset: 0x00B4C590
		public HashCode CalculateHashCode()
		{
			if (this.currentHash == null)
			{
				byte[] array = FieldValueHelpers.CalculateHashCode(this.ViewDefinition, this.dataSources);
				this.currentHash = new HashCode(array);
				if (this.originalHash == null)
				{
					this.originalHash = this.currentHash;
				}
			}
			return this.currentHash;
		}

		// Token: 0x06020940 RID: 133440 RVA: 0x00B4E3EC File Offset: 0x00B4C5EC
		public void FromXml(string xml)
		{
			if (string.IsNullOrEmpty(xml))
			{
				throw new ArgumentNullException("xml");
			}
			if (this.originalHash == null)
			{
				this.originalHash = this.CalculateHashCode();
			}
			this.dataSources = FieldValueHelpers.Deserialize(this.ViewDefinition, xml, this.dataSources);
			this.SetDirty();
		}

		// Token: 0x06020941 RID: 133441 RVA: 0x00B4E444 File Offset: 0x00B4C644
		[ClientCallableMethod(Name = "FromXml")]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Input xml is null or empty")]
		internal void FromXml_Client([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] string xml)
		{
			this.FromXml(xml);
		}

		// Token: 0x06020942 RID: 133442 RVA: 0x00B4E44D File Offset: 0x00B4C64D
		public string ToXml()
		{
			return FieldValueHelpers.Serialize(this.ViewDefinition, this.dataSources);
		}

		// Token: 0x06020943 RID: 133443 RVA: 0x00B4E460 File Offset: 0x00B4C660
		[ClientCallableMethod(Name = "ToXml")]
		internal string ToXml_Client()
		{
			return this.ToXml();
		}

		// Token: 0x1700A614 RID: 42516
		// (get) Token: 0x06020944 RID: 133444 RVA: 0x00B4E468 File Offset: 0x00B4C668
		public IView ViewDefinition
		{
			get
			{
				return this.view;
			}
		}

		// Token: 0x1700A615 RID: 42517
		public object this[IField field]
		{
			get
			{
				if (field == null)
				{
					throw new ArgumentNullException("field");
				}
				if (this.hasRootTd)
				{
					ITypeDescriptor typeDescriptor = this.rootTypeDescriptors[0];
					ITypeReflector typeReflector = typeDescriptor.GetParameter().TypeReflector;
					if (this.originalHash == null && Microsoft.SharePoint.BusinessData.Infrastructure.Util.IsMutable(typeReflector.GetDotNetType(typeDescriptor)))
					{
						this.originalHash = this.CalculateHashCode();
					}
					return typeReflector.Get(field.TypeDescriptor, typeDescriptor, this.dataSources[0]);
				}
				int num = 0;
				foreach (ITypeDescriptor typeDescriptor2 in this.rootTypeDescriptors)
				{
					if (typeDescriptor2.Id == field.TypeDescriptor.Id)
					{
						if (this.originalHash == null && Microsoft.SharePoint.BusinessData.Infrastructure.Util.IsMutable(typeDescriptor2.GetParameter().TypeReflector.GetDotNetType(typeDescriptor2)))
						{
							this.originalHash = this.CalculateHashCode();
						}
						return RuleInterpretingTypeReflector.GetParameterRootValue(typeDescriptor2, this.dataSources[num]);
					}
					num++;
				}
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_FieldNotFound"), new object[]
				{
					field.Name,
					field.TypeDescriptor.GetParameter().Name,
					field.TypeDescriptor.GetParameter().GetMethod(),
					field.TypeDescriptor.GetParameter().GetMethod().GetDataClass()
						.Namespace,
					field.TypeDescriptor.GetParameter().GetMethod().GetDataClass()
						.Name
				}));
			}
			set
			{
				if (field == null)
				{
					throw new ArgumentNullException("field");
				}
				if (this.honorReadOnly && field.TypeDescriptor.ContainsReadOnly)
				{
					throw new InvalidOperationException("Value is read-only.");
				}
				if (this.originalHash == null)
				{
					this.originalHash = this.CalculateHashCode();
				}
				if (this.hasRootTd)
				{
					ITypeDescriptor typeDescriptor = this.rootTypeDescriptors[0];
					typeDescriptor.GetParameter().TypeReflector.Set(field.TypeDescriptor, typeDescriptor, ref this.dataSources[0], value);
				}
				else
				{
					if (Microsoft.SharePoint.BusinessData.Infrastructure.Util.AreTypesIncompatible(field.TypeDescriptor, value, field.TypeDescriptor.GetParameter().TypeReflector))
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetTypeReflector_TypeOfValueCannotBeCastToTypeDescriptorType"), new object[]
						{
							field.TypeDescriptor.Name,
							(value == null) ? "<null>" : value.GetType().FullName,
							field.TypeDescriptor.TypeName,
							field.TypeDescriptor.GetParameter().TypeReflector.GetDotNetType(field.TypeDescriptor).FullName,
							field.TypeDescriptor.GetParameter().Name,
							field.TypeDescriptor.GetParameter().GetMethod(),
							field.TypeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Namespace,
							field.TypeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Name
						}));
					}
					int num = 0;
					bool flag = false;
					foreach (ITypeDescriptor typeDescriptor2 in this.rootTypeDescriptors)
					{
						if (typeDescriptor2.Id == field.TypeDescriptor.Id)
						{
							this.dataSources[num] = RuleInterpretingTypeReflector.SetParameterRootValue(typeDescriptor2, value);
							flag = true;
							break;
						}
						num++;
					}
					if (!flag)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_FieldNotFound"), new object[]
						{
							field.Name,
							field.TypeDescriptor.GetParameter().Name,
							field.TypeDescriptor.GetParameter().GetMethod(),
							field.TypeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Namespace,
							field.TypeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Name
						}));
					}
				}
				this.SetDirty();
			}
		}

		// Token: 0x1700A616 RID: 42518
		public object this[string fieldDotNotation]
		{
			get
			{
				if (string.IsNullOrEmpty(fieldDotNotation))
				{
					throw new ArgumentNullException("fieldDotNotation");
				}
				if (this.isFdnSpecified)
				{
					DynamicType dynamicType = this.dataSources[0] as DynamicType;
					if (dynamicType == null || !dynamicType.ContainsKey(fieldDotNotation))
					{
						return null;
					}
					return dynamicType[fieldDotNotation];
				}
				else
				{
					if (this.originalHash == null && Microsoft.SharePoint.BusinessData.Infrastructure.Util.IsMutable(FieldValueHelpers.GetTypeByDotNotation(this.ViewDefinition, fieldDotNotation, this.sharedCachePointer)))
					{
						this.originalHash = this.CalculateHashCode();
					}
					if (this.hasRootTd)
					{
						return FieldValueHelpers.GetValue(this.dataSources[0], this.rootTypeDescriptors[0], fieldDotNotation, this.sharedCachePointer);
					}
					return FieldValueHelpers.GetValue(this.dataSources, this.rootTypeDescriptors, fieldDotNotation, this.sharedCachePointer);
				}
			}
			set
			{
				if (string.IsNullOrEmpty(fieldDotNotation))
				{
					throw new ArgumentNullException("fieldDotNotation");
				}
				if (this.originalHash == null)
				{
					this.originalHash = this.CalculateHashCode();
				}
				if (this.hasRootTd)
				{
					FieldValueHelpers.SetValue(this.dataSources[0], this.rootTypeDescriptors[0], fieldDotNotation, value, this.honorReadOnly, this.sharedCachePointer);
				}
				else
				{
					FieldValueHelpers.SetValue(this.dataSources, this.rootTypeDescriptors, fieldDotNotation, value, this.honorReadOnly, this.sharedCachePointer);
				}
				this.SetDirty();
			}
		}

		// Token: 0x06020949 RID: 133449 RVA: 0x00B4EA20 File Offset: 0x00B4CC20
		void IFieldValueDictionaryInternal.InstantiateAndSet(string fieldDotNotation, object value)
		{
			if (fieldDotNotation == null)
			{
				throw new ArgumentNullException("fieldDotNotation");
			}
			if (this.originalHash == null)
			{
				this.originalHash = this.CalculateHashCode();
			}
			FieldValueHelpers.InstantiatePath(this.dataSources[0], this.rootTypeDescriptors[0], fieldDotNotation, this.view.MethodInstance, this.honorReadOnly, this.sharedCachePointer);
			FieldValueHelpers.SetValue(this.dataSources[0], this.rootTypeDescriptors[0], fieldDotNotation, value, this.honorReadOnly, this.sharedCachePointer);
			this.SetDirty();
		}

		// Token: 0x0602094A RID: 133450 RVA: 0x00B4EAB4 File Offset: 0x00B4CCB4
		public object CreateInstance(string fieldDotNotation)
		{
			if (string.IsNullOrEmpty(fieldDotNotation))
			{
				throw new ArgumentNullException("fieldDotNotation");
			}
			ITypeDescriptor typeDescriptorByDotNotation = FieldValueHelpers.GetTypeDescriptorByDotNotation(this.ViewDefinition, fieldDotNotation, this.sharedCachePointer);
			return typeDescriptorByDotNotation.GetParameter().TypeReflector.Instantiate(typeDescriptorByDotNotation);
		}

		// Token: 0x0602094B RID: 133451 RVA: 0x00B4EAF8 File Offset: 0x00B4CCF8
		public object CreateCollectionInstance(string fieldDotNotation, int size)
		{
			if (string.IsNullOrEmpty(fieldDotNotation))
			{
				throw new ArgumentNullException("fieldDotNotation");
			}
			ITypeDescriptor typeDescriptorByDotNotation = FieldValueHelpers.GetTypeDescriptorByDotNotation(this.ViewDefinition, fieldDotNotation, this.sharedCachePointer);
			return typeDescriptorByDotNotation.GetParameter().TypeReflector.Instantiate(typeDescriptorByDotNotation, size);
		}

		// Token: 0x0602094C RID: 133452 RVA: 0x00B4EB3D File Offset: 0x00B4CD3D
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the given field dot notations is null or empty")]
		[ClientCallableMethod(Name = "CreateInstance")]
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation does not exist")]
		internal void CreateInstance_Client([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string fieldInstanceDotNotation, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.NotEmpty)] string fieldDotNotation)
		{
			if (string.IsNullOrEmpty(fieldInstanceDotNotation))
			{
				throw new ArgumentNullException("fieldInstanceDotNotation");
			}
			if (string.IsNullOrEmpty(fieldDotNotation))
			{
				throw new ArgumentNullException("fieldDotNotation");
			}
			this.SetFieldValue_Client(fieldInstanceDotNotation, this.CreateInstance(fieldDotNotation));
		}

		// Token: 0x0602094D RID: 133453 RVA: 0x00B4EB73 File Offset: 0x00B4CD73
		[ClientCallableMethod(Name = "CreateCollectionInstance")]
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation does not exist")]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Field dot notation is null or empty")]
		internal void CreateCollectionInstance_Client([ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] string fieldDotNotation, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.MinValue, Value = 0)] int size)
		{
			if (string.IsNullOrEmpty(fieldDotNotation))
			{
				throw new ArgumentNullException("fieldDotNotation");
			}
			this.SetFieldValue_Client(fieldDotNotation, this.CreateCollectionInstance(fieldDotNotation, size));
		}

		// Token: 0x0602094E RID: 133454 RVA: 0x00B4EB98 File Offset: 0x00B4CD98
		public int GetCollectionSize(string fieldDotNotation)
		{
			if (string.IsNullOrEmpty(fieldDotNotation))
			{
				throw new ArgumentNullException("fieldDotNotation");
			}
			object obj = this[fieldDotNotation];
			ITypeDescriptor typeDescriptorByDotNotation = FieldValueHelpers.GetTypeDescriptorByDotNotation(this.ViewDefinition, fieldDotNotation, this.sharedCachePointer);
			return typeDescriptorByDotNotation.GetParameter().TypeReflector.GetCollectionSize(typeDescriptorByDotNotation, obj);
		}

		// Token: 0x0602094F RID: 133455 RVA: 0x00B4EBE5 File Offset: 0x00B4CDE5
		[ClientCallableMethod(Name = "GetCollectionSize")]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Field dot notation is null or empty")]
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation doesn't exist.")]
		internal int GetCollectionSize_Client(string fieldDotNotation)
		{
			return this.GetCollectionSize(fieldDotNotation);
		}

		// Token: 0x06020950 RID: 133456 RVA: 0x00B4EBEE File Offset: 0x00B4CDEE
		internal object GetFieldValue_Client(string fieldDotNotation)
		{
			return this[fieldDotNotation];
		}

		// Token: 0x06020951 RID: 133457 RVA: 0x00B4EBF8 File Offset: 0x00B4CDF8
		[ClientCallableMethod(Name = "SetFieldValue", SetExpandoFieldValueIndexer = true)]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Field dot notation is null or empty")]
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation does not exist.")]
		internal void SetFieldValue_Client(string fieldDotNotation, object value)
		{
			object obj = value;
			try
			{
				if (value != null)
				{
					Type typeByDotNotation = FieldValueHelpers.GetTypeByDotNotation(this.view, fieldDotNotation);
					obj = FieldValueHelpers.ChangeCsomDataType(value, typeByDotNotation);
				}
				this[fieldDotNotation] = obj;
			}
			catch (FormatException ex)
			{
				throw new RuntimeException(ex.Message);
			}
			catch (InvalidCastException ex2)
			{
				throw new RuntimeException(ex2.Message);
			}
			catch (NullReferenceException ex3)
			{
				throw new RuntimeException(ex3.Message);
			}
			catch (OverflowException ex4)
			{
				throw new RuntimeException(ex4.Message);
			}
		}

		// Token: 0x06020952 RID: 133458 RVA: 0x00B4EC98 File Offset: 0x00B4CE98
		internal void SetDirty()
		{
			this.isDirty = true;
			if (this.originalHash == null)
			{
				this.originalHash = this.CalculateHashCode();
			}
			this.currentHash = null;
		}

		// Token: 0x1700A617 RID: 42519
		// (get) Token: 0x06020953 RID: 133459 RVA: 0x00B4ECC2 File Offset: 0x00B4CEC2
		internal bool IsDirty
		{
			get
			{
				return this.isDirty;
			}
		}

		// Token: 0x1700A618 RID: 42520
		// (get) Token: 0x06020954 RID: 133460 RVA: 0x00B4ECCA File Offset: 0x00B4CECA
		internal HashCode PreviousHash
		{
			get
			{
				if (this.originalHash == null)
				{
					this.originalHash = this.CalculateHashCode();
				}
				return this.originalHash;
			}
		}

		// Token: 0x06020955 RID: 133461 RVA: 0x00B4ECEC File Offset: 0x00B4CEEC
		internal void AcceptChangesAsOriginal()
		{
			this.currentHash = null;
			this.originalHash = null;
			this.isDirty = false;
		}

		// Token: 0x06020956 RID: 133462 RVA: 0x00B4ED04 File Offset: 0x00B4CF04
		void IFieldValueDictionaryInternal.SetBypassingReadOnly(string fieldDotNotation, object value)
		{
			if (string.IsNullOrEmpty(fieldDotNotation))
			{
				throw new ArgumentNullException("fieldDotNotation");
			}
			if (this.originalHash == null)
			{
				this.originalHash = this.CalculateHashCode();
			}
			if (this.hasRootTd)
			{
				FieldValueHelpers.SetValue(this.dataSources[0], this.rootTypeDescriptors[0], fieldDotNotation, value, false, this.sharedCachePointer);
			}
			else
			{
				FieldValueHelpers.SetValue(this.dataSources, this.rootTypeDescriptors, fieldDotNotation, value, false, this.sharedCachePointer);
			}
			this.SetDirty();
		}

		// Token: 0x06020957 RID: 133463 RVA: 0x00B4ED8C File Offset: 0x00B4CF8C
		void IFieldValueDictionaryInternal.SetIgnoringReadOnly(IField field, object value)
		{
			if (this.originalHash == null)
			{
				this.originalHash = this.CalculateHashCode();
			}
			ITypeDescriptor typeDescriptor = this.rootTypeDescriptors[0];
			this.SetRecursiveIgnoringReadOnly(typeDescriptor, field.TypeDescriptor, ref this.dataSources[0], value);
			this.SetDirty();
		}

		// Token: 0x06020958 RID: 133464 RVA: 0x00B4EDE0 File Offset: 0x00B4CFE0
		private void SetRecursiveIgnoringReadOnly(ITypeDescriptor root, ITypeDescriptor child, ref object adapter, object value)
		{
			if (this.originalHash == null)
			{
				this.originalHash = this.CalculateHashCode();
			}
			if (child.ContainsReadOnly)
			{
				if (child.IsReadOnly)
				{
					return;
				}
				ITypeReflector typeReflector = root.GetParameter().TypeReflector;
				object obj = typeReflector.Get(child, root, adapter);
				using (IEnumerator<ITypeDescriptor> enumerator = child.GetChildTypeDescriptors().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ITypeDescriptor typeDescriptor = enumerator.Current;
						object obj2 = typeReflector.Get(typeDescriptor, child, value);
						this.SetRecursiveIgnoringReadOnly(child, typeDescriptor, ref obj, obj2);
					}
					return;
				}
			}
			root.GetParameter().TypeReflector.Set(child, root, ref adapter, value);
			this.SetDirty();
		}

		// Token: 0x1700A619 RID: 42521
		// (get) Token: 0x06020959 RID: 133465 RVA: 0x00B4EEA0 File Offset: 0x00B4D0A0
		internal object AdapterObject
		{
			get
			{
				return this.dataSources[0];
			}
		}

		// Token: 0x0401A9C3 RID: 108995
		private Microsoft.SharePoint.BusinessData.MetadataModel.View view;

		// Token: 0x0401A9C4 RID: 108996
		private object[] dataSources;

		// Token: 0x0401A9C5 RID: 108997
		private HashCode originalHash;

		// Token: 0x0401A9C6 RID: 108998
		private HashCode currentHash;

		// Token: 0x0401A9C7 RID: 108999
		private IList<ITypeDescriptor> rootTypeDescriptors;

		// Token: 0x0401A9C8 RID: 109000
		private bool hasRootTd;

		// Token: 0x0401A9C9 RID: 109001
		private bool isDirty;

		// Token: 0x0401A9CA RID: 109002
		private bool honorReadOnly;

		// Token: 0x0401A9CB RID: 109003
		private IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> sharedCachePointer;

		// Token: 0x0401A9CC RID: 109004
		private bool isFdnSpecified;

		// Token: 0x0401A9CD RID: 109005
		private List<string> allFieldsDotNotations;
	}
}
