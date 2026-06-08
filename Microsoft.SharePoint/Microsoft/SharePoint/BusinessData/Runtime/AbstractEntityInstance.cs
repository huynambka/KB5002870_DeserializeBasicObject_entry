using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036E4 RID: 14052
	[ClientCallableType(ServerTypeId = "C75B5D2D-1E0C-41E2-89D1-A3B6016AC9CE", Name = "EntityInstance", ExpandoFieldsPropertyName = "fieldNames_Client", GetExpandoFieldValueMethodName = "GetFieldValue_Client", FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
	internal class AbstractEntityInstance : AbstractInstance, IEntityInstance, IInstance, IFieldValueDictionary, IDataRowProvider
	{
		// Token: 0x060207E8 RID: 133096 RVA: 0x00B40968 File Offset: 0x00B3EB68
		public AbstractEntityInstance(IMethodInstance methodInstance, object adapterObject, ILobSystemInstance lobSystemInstance)
			: base(methodInstance, adapterObject)
		{
			if (methodInstance == null)
			{
				throw new ArgumentNullException("methodInstance");
			}
			IAssociation association = methodInstance as IAssociation;
			IEntity entity;
			if (association == null)
			{
				entity = methodInstance.GetMethod().GetDataClass() as IEntity;
			}
			else
			{
				entity = association.GetDestination();
			}
			this.sharedEntityState = new SharedEntityState(entity, methodInstance, lobSystemInstance);
			OperationMode defaultOperationMode = entity.GetDefaultOperationMode();
			this.instanceOperationMode = new OperationMode(CacheUsage.Online, TimeSpan.Zero, false, defaultOperationMode.DoNotDetectConflicts);
		}

		// Token: 0x060207E9 RID: 133097 RVA: 0x00B409DC File Offset: 0x00B3EBDC
		internal AbstractEntityInstance(SharedEntityState sharedEntityState, object adapterObject)
			: base(sharedEntityState, adapterObject)
		{
			this.sharedEntityState = sharedEntityState;
			OperationMode defaultOperationMode = sharedEntityState.TargetEntity.GetDefaultOperationMode();
			this.instanceOperationMode = new OperationMode(CacheUsage.Online, TimeSpan.Zero, false, defaultOperationMode.DoNotDetectConflicts);
		}

		// Token: 0x060207EA RID: 133098 RVA: 0x00B40A1C File Offset: 0x00B3EC1C
		public AbstractEntityInstance(IMethodInstance methodInstance, object[] identifierValues, ILobSystemInstance lobSystemInstance)
			: base(methodInstance, lobSystemInstance)
		{
			if (methodInstance == null)
			{
				throw new ArgumentNullException("methodInstance");
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (identifierValues == null)
			{
				throw new ArgumentNullException("identifierValues");
			}
			IAssociation association = methodInstance as IAssociation;
			IEntity entity;
			if (association == null)
			{
				entity = methodInstance.GetMethod().GetDataClass() as IEntity;
			}
			else
			{
				entity = association.GetDestination();
			}
			if (entity == null)
			{
				throw new ArgumentException("methodInstance");
			}
			this.sharedEntityState = new SharedEntityState(entity, methodInstance, lobSystemInstance);
			object adapterObject = base.AdapterObject;
			ITypeReflector typeReflector = base.TypeDescriptor.GetParameter().TypeReflector;
			foreach (ITypeDescriptor typeDescriptor in ((ITypeDescriptorInternal)base.TypeDescriptor).GetTypeDescriptorsWithIdentifiers())
			{
				IIdentifier identifier = typeDescriptor.GetIdentifier();
				if (identifier.GetEntity().Id == entity.Id)
				{
					typeReflector.Set(typeDescriptor, base.TypeDescriptor, ref adapterObject, identifierValues[(int)identifier.OrdinalNumber]);
				}
			}
			OperationMode defaultOperationMode = entity.GetDefaultOperationMode();
			this.instanceOperationMode = new OperationMode(CacheUsage.Online, TimeSpan.Zero, false, defaultOperationMode.DoNotDetectConflicts);
		}

		// Token: 0x1700A5D7 RID: 42455
		// (get) Token: 0x060207EB RID: 133099 RVA: 0x00B40B54 File Offset: 0x00B3ED54
		internal string[] fieldNames_Client
		{
			get
			{
				return base.InternalFieldValueDictionary.fieldNames_Client;
			}
		}

		// Token: 0x1700A5D8 RID: 42456
		// (get) Token: 0x060207EC RID: 133100 RVA: 0x00B40B61 File Offset: 0x00B3ED61
		internal string CanonicalId
		{
			get
			{
				return BCSObjectFactory.GetEntityInstanceCanonicalId(this);
			}
		}

		// Token: 0x1700A5D9 RID: 42457
		// (get) Token: 0x060207ED RID: 133101 RVA: 0x00B40B69 File Offset: 0x00B3ED69
		public virtual OperationMode InstanceOperationMode
		{
			get
			{
				this.VerifyDisposition();
				return this.instanceOperationMode;
			}
		}

		// Token: 0x1700A5DA RID: 42458
		// (get) Token: 0x060207EE RID: 133102 RVA: 0x00B40B77 File Offset: 0x00B3ED77
		public virtual bool IsPublished
		{
			get
			{
				this.VerifyDisposition();
				return true;
			}
		}

		// Token: 0x1700A5DB RID: 42459
		// (get) Token: 0x060207EF RID: 133103 RVA: 0x00B40B80 File Offset: 0x00B3ED80
		public ILobSystemInstance LobSystemInstance
		{
			get
			{
				this.VerifyDisposition();
				return this.sharedEntityState.LobSystemInstance;
			}
		}

		// Token: 0x1700A5DC RID: 42460
		// (get) Token: 0x060207F0 RID: 133104 RVA: 0x00B40B93 File Offset: 0x00B3ED93
		public string RelatedSpecificFinderName
		{
			get
			{
				this.VerifyDisposition();
				return this.ViewDefinition.RelatedSpecificFinderName;
			}
		}

		// Token: 0x060207F1 RID: 133105 RVA: 0x00B40BA8 File Offset: 0x00B3EDA8
		public object GetFormatted(IField field)
		{
			this.VerifyDisposition();
			if (field == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_AbstractInstance_FieldIsNull"), new object[] { "field" }));
			}
			if (field.Name == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_AbstractInstance_FieldNameIsNull"), new object[] { "field" }));
			}
			return this.GetFormatted(field.Name);
		}

		// Token: 0x060207F2 RID: 133106 RVA: 0x00B40C30 File Offset: 0x00B3EE30
		public object GetFormatted(string fieldName)
		{
			this.VerifyDisposition();
			if (fieldName == null)
			{
				throw new ArgumentNullException("fieldName");
			}
			ITypeDescriptorCollection typeDescriptorCollection = null;
			object obj = null;
			if (this.SharedEntityState.IsComplexFormattingEnabled)
			{
				ITypeDescriptor typeDescriptor = this.ViewDefinition.GetTypeDescriptor(fieldName);
				this.SharedEntityState.GetFormatter(typeDescriptor, fieldName, out obj, out typeDescriptorCollection);
			}
			if (obj != null && typeDescriptorCollection != null && typeDescriptorCollection.Count > 1)
			{
				try
				{
					object obj2 = this.SharedEntityState.RootTypeDescriptorParameter.TypeReflector.Get(typeDescriptorCollection[0], this.SharedEntityState.RootTypeDescriptor, base.AdapterObject);
					object[] array = new object[typeDescriptorCollection.Count - 1];
					for (int i = 1; i < typeDescriptorCollection.Count; i++)
					{
						array[i - 1] = this.SharedEntityState.RootTypeDescriptorParameter.TypeReflector.Get(typeDescriptorCollection[i], typeDescriptorCollection[0], obj2);
						if (array[i - 1] == null)
						{
							array[i - 1] = string.Empty;
						}
					}
					string text = obj as string;
					MethodInfo methodInfo = obj as MethodInfo;
					if (text != null)
					{
						return string.Format(CultureInfo.CurrentCulture, text.Trim(), array);
					}
					if (methodInfo != null)
					{
						return methodInfo.Invoke(null, new object[] { array });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1920363620U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Exception during complex format rendering: " + ex.ToString());
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Entity_FieldRenderingError"), new object[] { fieldName, ex.Message }), ex);
				}
			}
			return base[fieldName];
		}

		// Token: 0x060207F3 RID: 133107 RVA: 0x00B40DFC File Offset: 0x00B3EFFC
		internal object GetFieldValue_Client(string fieldDotNotation)
		{
			return base.InternalFieldValueDictionary.GetFieldValue_Client(fieldDotNotation);
		}

		// Token: 0x060207F4 RID: 133108 RVA: 0x00B40E0A File Offset: 0x00B3F00A
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation does not exist")]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Field dot notation is null or empty")]
		[ClientCallableMethod(Name = "SetFieldValue", SetExpandoFieldValueIndexer = true)]
		internal void SetFieldValue_Client(string fieldDotNotation, object value)
		{
			base.InternalFieldValueDictionary.SetFieldValue_Client(fieldDotNotation, value);
		}

		// Token: 0x060207F5 RID: 133109 RVA: 0x00B40E19 File Offset: 0x00B3F019
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation does not exist")]
		[ClientCallableMethod(Name = "CreateInstance")]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the given field dot notations is null or empty")]
		internal void CreateInstance_Client(string fieldInstanceDotNotation, string fieldDotNotation)
		{
			base.InternalFieldValueDictionary.CreateInstance_Client(fieldInstanceDotNotation, fieldDotNotation);
		}

		// Token: 0x060207F6 RID: 133110 RVA: 0x00B40E28 File Offset: 0x00B3F028
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Field dot notation is null or empty")]
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation does not exist")]
		[ClientCallableMethod(Name = "CreateCollectionInstance")]
		internal void CreateCollectionInstance_Client(string fieldDotNotation, int size)
		{
			base.InternalFieldValueDictionary.CreateCollectionInstance_Client(fieldDotNotation, size);
		}

		// Token: 0x060207F7 RID: 133111 RVA: 0x00B40E38 File Offset: 0x00B3F038
		[ClientCallable]
		public virtual Identity GetIdentity()
		{
			this.VerifyDisposition();
			if (this.identifierValues == null)
			{
				IParameter parameter = this.SharedEntityState.MethodInstance.GetReturnTypeDescriptor().GetParameter();
				object[] array = new object[(int)(parameter.OrdinalNumber + 1)];
				array[(int)parameter.OrdinalNumber] = base.AdapterObject;
				IdentifierProvider identifierProvider = new IdentifierProvider(array, parameter, this.Entity);
				this.identifierValues = identifierProvider.GetPrimaryIdentifierForMethodInstanceReturnTypeDescriptor(this.SharedEntityState.MethodInstance).GetIdentity().GetIdentifierValues();
			}
			return new Identity(this.identifierValues);
		}

		// Token: 0x1700A5DD RID: 42461
		// (get) Token: 0x060207F8 RID: 133112 RVA: 0x00B40EBF File Offset: 0x00B3F0BF
		public IEntity Entity
		{
			get
			{
				this.VerifyDisposition();
				return (IEntity)base.DataClass;
			}
		}

		// Token: 0x060207F9 RID: 133113 RVA: 0x00B40ED2 File Offset: 0x00B3F0D2
		public virtual DataRow EntityAsDataRow(DataTable tableToAddRowTo)
		{
			this.VerifyDisposition();
			return this.EntityAsDataRow(tableToAddRowTo, false);
		}

		// Token: 0x060207FA RID: 133114 RVA: 0x00B40EE2 File Offset: 0x00B3F0E2
		public virtual DataRow EntityAsFormattedDataRow(DataTable tableToAddRowTo)
		{
			this.VerifyDisposition();
			return this.EntityAsDataRow(tableToAddRowTo, true);
		}

		// Token: 0x1700A5DE RID: 42462
		// (get) Token: 0x060207FB RID: 133115 RVA: 0x00B40EF2 File Offset: 0x00B3F0F2
		public virtual DataTable EntityAsDataTable
		{
			get
			{
				this.VerifyDisposition();
				return this.GetEntityAsDataTable(false);
			}
		}

		// Token: 0x1700A5DF RID: 42463
		// (get) Token: 0x060207FC RID: 133116 RVA: 0x00B40F01 File Offset: 0x00B3F101
		public virtual DataTable EntityAsFormattedDataTable
		{
			get
			{
				this.VerifyDisposition();
				return this.GetEntityAsDataTable(true);
			}
		}

		// Token: 0x060207FD RID: 133117 RVA: 0x00B40F10 File Offset: 0x00B3F110
		public virtual IEntityInstance SwitchView(string specificFinderName)
		{
			return this.SwitchView(specificFinderName, true);
		}

		// Token: 0x060207FE RID: 133118 RVA: 0x00B40F1C File Offset: 0x00B3F11C
		public virtual IEntityInstance SwitchView(string specificFinderName, bool readNow)
		{
			this.VerifyDisposition();
			if (readNow)
			{
				return this.Entity.FindSpecific(this.GetIdentity(), specificFinderName, this.LobSystemInstance, this.InstanceOperationMode);
			}
			return new ReadOnAccessEntityInstance(this.Entity, this.GetIdentity(), specificFinderName, this.LobSystemInstance, this.InstanceOperationMode);
		}

		// Token: 0x060207FF RID: 133119 RVA: 0x00B40F70 File Offset: 0x00B3F170
		public override object Execute(IMethodInstance methodInstanceToExecute)
		{
			this.VerifyDisposition();
			if (methodInstanceToExecute == null)
			{
				throw new ArgumentNullException("methodInstanceToExecute");
			}
			IMethod method = methodInstanceToExecute.GetMethod();
			IMethodInternal methodInternal = method as IMethodInternal;
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			object[] array = methodInternal.CreateDefaultParameterInstancesInternal(methodInstanceToExecute, nonReturnParameters);
			return EntityRuntime.Instance.ExecuteWithInstance(this, methodInstanceToExecute, ref array);
		}

		// Token: 0x06020800 RID: 133120 RVA: 0x00B40FBD File Offset: 0x00B3F1BD
		public override object Execute(IMethodInstance methodInstanceToExecute, ref object[] overrideArgs)
		{
			this.VerifyDisposition();
			return EntityRuntime.Instance.ExecuteWithInstance(this, methodInstanceToExecute, ref overrideArgs);
		}

		// Token: 0x06020801 RID: 133121 RVA: 0x00B40FD2 File Offset: 0x00B3F1D2
		public virtual void Associate(Microsoft.BusinessData.Runtime.EntityInstanceCollection instances, IAssociation association)
		{
			this.VerifyDisposition();
			this.AssociateInternal(instances, association, true);
		}

		// Token: 0x06020802 RID: 133122 RVA: 0x00B40FE4 File Offset: 0x00B3F1E4
		internal void AssociateInternal(Microsoft.BusinessData.Runtime.EntityInstanceCollection instances, IAssociation association, bool throwOnTemporary)
		{
			if (instances == null)
			{
				throw new ArgumentNullException("instances");
			}
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			if (throwOnTemporary)
			{
				foreach (IEntityInstance entityInstance in instances)
				{
					if (entityInstance.GetIdentity().IsTemporary)
					{
						ULS.SendTraceTag(2471680U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Online instances cannot be associated to instances with temporary identities.");
						throw new InvalidOperationException(Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_OnlineInstanceAssociationError"));
					}
				}
			}
			IParameter parameter = this.SharedEntityState.MethodInstance.GetReturnTypeDescriptor().GetParameter();
			object[] array = new object[(int)(parameter.OrdinalNumber + 1)];
			array[(int)parameter.OrdinalNumber] = base.AdapterObject;
			IdentifierProvider identifierProvider = new IdentifierProvider(array, parameter, this.Entity);
			IDictionary<IEntity, CompositeIdentifier> foreignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor = identifierProvider.GetForeignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor(((Microsoft.SharePoint.BusinessData.MetadataModel.View)this.ViewDefinition).MethodInstance, instances, association);
			IDictionary<IEntity, object> dictionary = new Dictionary<IEntity, object>();
			foreach (IEntityInstance entityInstance2 in instances)
			{
				IEntity entity = entityInstance2.Entity;
				if (!foreignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor.ContainsKey(entity))
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs23"), new object[] { entity.Name, entity.Namespace, association.Name }), "instances");
				}
				if (dictionary.ContainsKey(entity))
				{
					throw new InvalidOperationException(Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Association_DuplicateSourceEntity"));
				}
				dictionary.Add(entity, null);
			}
			if (dictionary.Count != foreignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor.Count)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs12"), new object[] { association.Name, foreignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor, dictionary.Count }));
			}
			base.InternalFieldValueDictionary.SetDirty();
			foreach (IEntityInstance entityInstance3 in instances)
			{
				CompositeIdentifier compositeIdentifier = foreignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor[entityInstance3.Entity];
				Identity identity = entityInstance3.GetIdentity();
				if (!identity.IsTemporary)
				{
					compositeIdentifier.SetIdentity(identity);
				}
			}
		}

		// Token: 0x06020803 RID: 133123 RVA: 0x00B41278 File Offset: 0x00B3F478
		public void Associate(IEntityInstance instance, IAssociation association)
		{
			this.VerifyDisposition();
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			this.Associate(new Microsoft.BusinessData.Runtime.EntityInstanceCollection(1) { instance }, association);
		}

		// Token: 0x06020804 RID: 133124 RVA: 0x00B412B0 File Offset: 0x00B3F4B0
		public virtual void Disassociate(Microsoft.BusinessData.Runtime.EntityInstanceCollection instances, IAssociation association)
		{
			this.VerifyDisposition();
			if (instances == null)
			{
				throw new ArgumentNullException("instances");
			}
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			IParameter parameter = this.SharedEntityState.MethodInstance.GetReturnTypeDescriptor().GetParameter();
			object[] array = new object[(int)(parameter.OrdinalNumber + 1)];
			array[(int)parameter.OrdinalNumber] = base.AdapterObject;
			IdentifierProvider identifierProvider = new IdentifierProvider(array, parameter, this.Entity);
			IDictionary<IEntity, CompositeIdentifier> foreignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor = identifierProvider.GetForeignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor(((Microsoft.SharePoint.BusinessData.MetadataModel.View)this.ViewDefinition).MethodInstance, instances, association);
			base.InternalFieldValueDictionary.SetDirty();
			foreach (IEntityInstance entityInstance in instances)
			{
				CompositeIdentifier compositeIdentifier = foreignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor[entityInstance.Entity];
				compositeIdentifier.ClearIdentity();
			}
		}

		// Token: 0x06020805 RID: 133125 RVA: 0x00B41398 File Offset: 0x00B3F598
		public void Disassociate(IEntityInstance instance, IAssociation association)
		{
			this.VerifyDisposition();
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			this.Disassociate(new Microsoft.BusinessData.Runtime.EntityInstanceCollection(1) { instance }, association);
		}

		// Token: 0x06020806 RID: 133126 RVA: 0x00B413CF File Offset: 0x00B3F5CF
		public virtual Identity GetAssociatedInstanceIdentity(IAssociation association, IEntity entity)
		{
			this.VerifyDisposition();
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			return RuntimeHelper.Instance.ExtractIdentity(this, association, entity);
		}

		// Token: 0x06020807 RID: 133127 RVA: 0x00B41400 File Offset: 0x00B3F600
		public IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, OperationMode mode)
		{
			this.VerifyDisposition();
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			IEntity destination = association.GetDestination();
			return destination.FindAssociated(new Microsoft.BusinessData.Runtime.EntityInstanceCollection { this }, association, this.sharedEntityState.LobSystemInstance, mode);
		}

		// Token: 0x06020808 RID: 133128 RVA: 0x00B4144C File Offset: 0x00B3F64C
		public IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, IFilterCollection filters, OperationMode mode)
		{
			this.VerifyDisposition();
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			if (filters == null)
			{
				throw new ArgumentNullException("filters");
			}
			IEntity destination = association.GetDestination();
			return destination.FindAssociated(new Microsoft.BusinessData.Runtime.EntityInstanceCollection { this }, association, filters, this.sharedEntityState.LobSystemInstance, mode);
		}

		// Token: 0x06020809 RID: 133129 RVA: 0x00B414A6 File Offset: 0x00B3F6A6
		public virtual IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association)
		{
			this.VerifyDisposition();
			return this.GetAssociatedInstances(association, this.InstanceOperationMode);
		}

		// Token: 0x0602080A RID: 133130 RVA: 0x00B414BB File Offset: 0x00B3F6BB
		public virtual IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, IFilterCollection filters)
		{
			this.VerifyDisposition();
			return this.GetAssociatedInstances(association, filters, this.InstanceOperationMode);
		}

		// Token: 0x0602080B RID: 133131 RVA: 0x00B414D1 File Offset: 0x00B3F6D1
		public byte[] GetSecurityDescriptor()
		{
			this.VerifyDisposition();
			return EntityRuntime.Instance.GetSecurityDescriptor(this.Entity, this.GetIdentity(), this.LobSystemInstance);
		}

		// Token: 0x0602080C RID: 133132 RVA: 0x00B414F5 File Offset: 0x00B3F6F5
		public virtual void Publish()
		{
			this.VerifyDisposition();
		}

		// Token: 0x0602080D RID: 133133 RVA: 0x00B414FD File Offset: 0x00B3F6FD
		[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "The item to delete does not exist anymore.")]
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permission to delete the external item.")]
		[ClientCallableMethod(Name = "DeleteObject")]
		public virtual void Delete()
		{
			this.DeleteInternal();
		}

		// Token: 0x0602080E RID: 133134 RVA: 0x00B41505 File Offset: 0x00B3F705
		internal void DeleteInternal()
		{
			this.VerifyDisposition();
			EntityRuntime.Instance.Delete(this);
			this.disposed = true;
		}

		// Token: 0x0602080F RID: 133135 RVA: 0x00B41520 File Offset: 0x00B3F720
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permission to update the external item.")]
		[ClientCallableMethod(ReturnThisObjectState = true)]
		[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "The item to update does not exist anymore.")]
		public virtual void Update()
		{
			this.VerifyDisposition();
			HashCode previousHash = base.InternalFieldValueDictionary.PreviousHash;
			HashCode hashCode = base.InternalFieldValueDictionary.CalculateHashCode();
			if (!previousHash.Equals(hashCode))
			{
				this.Update(!this.InstanceOperationMode.DoNotDetectConflicts);
			}
		}

		// Token: 0x06020810 RID: 133136 RVA: 0x00B41568 File Offset: 0x00B3F768
		internal void ReadlessUpdate(IFieldValueDictionary previousValues)
		{
			this.VerifyDisposition();
			this.UpdateReadlessInternal(previousValues);
		}

		// Token: 0x06020811 RID: 133137 RVA: 0x00B41577 File Offset: 0x00B3F777
		internal void UpdateFromPreviousState(IFieldValueDictionary previousValues)
		{
			this.VerifyDisposition();
			this.UpdateReadlessInternal(previousValues);
		}

		// Token: 0x06020812 RID: 133138 RVA: 0x00B41588 File Offset: 0x00B3F788
		private void UpdateReadlessInternal(IFieldValueDictionary previousValues)
		{
			IMethodInstance first = EntityRuntime.Instance.FindUpdaterMethodInstances(this, this.Entity).First;
			IDictionary<string, IField> fieldDictionary = ((Microsoft.SharePoint.BusinessData.MetadataModel.View)this.ViewDefinition).FieldDictionary;
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			if (previousValues != null)
			{
				foreach (IField field in fieldDictionary.Values)
				{
					dictionary[field.Name] = previousValues[Microsoft.BusinessData.Infrastructure.Util.EscapeDotNotationPath(field.Name)];
				}
			}
			this.UpdateInternal(first, this, dictionary);
		}

		// Token: 0x06020813 RID: 133139 RVA: 0x00B41638 File Offset: 0x00B3F838
		private void Update(bool compareHash)
		{
			Pair<IMethodInstance, IMethodInstance> pair = EntityRuntime.Instance.FindUpdaterMethodInstances(this, this.Entity);
			IMethodInstance first = pair.First;
			IMethodInstance second = pair.Second;
			IEntityInstance entityInstance = this;
			IDictionary<string, IField> fieldDictionary = ((Microsoft.SharePoint.BusinessData.MetadataModel.View)this.ViewDefinition).FieldDictionary;
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			if (compareHash)
			{
				IEntityInstance entityInstance2 = this.Entity.FindSpecific(this.GetIdentity(), second.Name, this.LobSystemInstance, this.InstanceOperationMode);
				IFieldCollection fields = entityInstance2.ViewDefinition.Fields;
				Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection typeDescriptorCollection = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection(fieldDictionary.Count);
				object[] array = new object[fieldDictionary.Count];
				int num = 0;
				foreach (IField field in fields)
				{
					if (fieldDictionary.ContainsKey(field.Name))
					{
						typeDescriptorCollection.Add(field.TypeDescriptor);
						array[num++] = entityInstance2[field];
					}
				}
				HashCode hashCode = new HashCode(FieldValueHelpers.CalculateHashCode(typeDescriptorCollection, array, this.ViewDefinition));
				if (!base.InternalFieldValueDictionary.PreviousHash.Equals(hashCode))
				{
					throw new InvalidOperationException(Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractEntityInstance_UpdateConflictDetected"));
				}
				IFieldValueDictionaryInternal fieldValueDictionaryInternal = entityInstance2 as IFieldValueDictionaryInternal;
				IDictionary<string, IField> dictionary2 = new Dictionary<string, IField>();
				foreach (IField field2 in entityInstance2.ViewDefinition.Fields)
				{
					dictionary2.Add(field2.Name, field2);
				}
				foreach (IField field3 in fieldDictionary.Values)
				{
					string text = FieldValueHelpers.Escape(field3.Name);
					dictionary[text] = fieldValueDictionaryInternal[text];
					if (field3.TypeDescriptor.ContainsReadOnly)
					{
						if (!field3.TypeDescriptor.IsReadOnly)
						{
							fieldValueDictionaryInternal.SetIgnoringReadOnly(dictionary2[text], this[field3]);
						}
					}
					else
					{
						fieldValueDictionaryInternal[text] = this[field3];
					}
				}
				entityInstance = entityInstance2;
			}
			this.UpdateInternal(first, entityInstance, dictionary);
			base.InternalFieldValueDictionary.AcceptChangesAsOriginal();
		}

		// Token: 0x06020814 RID: 133140 RVA: 0x00B418A4 File Offset: 0x00B3FAA4
		private void UpdateInternal(IMethodInstance updater, IEntityInstance instanceToUpdate, IDictionary<string, object> preValues)
		{
			IParameterCollection nonReturnParameters = ((IMethodInternal)updater.GetMethod()).GetNonReturnParameters();
			object[] array = ((IMethodInternal)updater.GetMethod()).CreateDefaultParameterInstancesInternal(updater, nonReturnParameters);
			AbstractEntityInstance.FillInFields(ref array, nonReturnParameters, instanceToUpdate, preValues);
			EntityRuntime.Instance.ExecuteInternal(this.Entity, this.LobSystemInstance, this.LobSystemInstance.GetLobSystem(), updater, updater.GetMethod(), nonReturnParameters, ref array, updater.GetFilters());
		}

		// Token: 0x06020815 RID: 133141 RVA: 0x00B41930 File Offset: 0x00B3FB30
		private static void FillInFields(ref object[] args, IParameterCollection parameters, IFieldValueDictionary fieldValues, IDictionary<string, object> preValues)
		{
			IDictionary<string, Pair<ITypeDescriptor, ITypeDescriptor>> dictionary = new Dictionary<string, Pair<ITypeDescriptor, ITypeDescriptor>>();
			IDictionary<string, Pair<ITypeDescriptor, ITypeDescriptor>> dictionary2 = new Dictionary<string, Pair<ITypeDescriptor, ITypeDescriptor>>();
			foreach (IField field in fieldValues.ViewDefinition.Fields)
			{
				if (dictionary.ContainsKey(field.Name))
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs24"), new object[]
					{
						field.Name,
						((Microsoft.SharePoint.BusinessData.MetadataModel.View)fieldValues.ViewDefinition).MethodInstance.Name,
						((Microsoft.SharePoint.BusinessData.MetadataModel.View)fieldValues.ViewDefinition).MethodInstance.GetMethod().GetDataClass().Name,
						((Microsoft.SharePoint.BusinessData.MetadataModel.View)fieldValues.ViewDefinition).MethodInstance.GetMethod().GetDataClass().Namespace
					}), field.TypeDescriptor, "Name", ExceptionHelper.Instance);
				}
				dictionary[field.Name] = default(Pair<ITypeDescriptor, ITypeDescriptor>);
				dictionary2[field.Name] = default(Pair<ITypeDescriptor, ITypeDescriptor>);
			}
			foreach (IParameter parameter in parameters)
			{
				ITypeDescriptorCollection typeDescriptorCollection = ((ITypeDescriptorInternal)parameter.GetRootTypeDescriptor()).GetTypeDescriptorsRecursive((ITypeDescriptor candidate) => (short)(candidate.Flags & TypeDescriptorFlags.UpdaterField) == 2);
				foreach (ITypeDescriptor typeDescriptor in typeDescriptorCollection)
				{
					if (!dictionary.ContainsKey(typeDescriptor.Name))
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_CreatorUpdaterMismatch"), new object[]
						{
							typeDescriptor.Name,
							typeDescriptor.GetParameter().GetMethod(),
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Namespace,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Name,
							"UpdaterField"
						}), typeDescriptor, "UpdaterField", ExceptionHelper.Instance);
					}
					Pair<ITypeDescriptor, ITypeDescriptor> pair = dictionary[typeDescriptor.Name];
					if (pair.First != null || pair.Second != null)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs25"), new object[]
						{
							typeDescriptor.Name,
							typeDescriptor.GetParameter().GetMethod(),
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Namespace,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Name,
							"UpdaterField"
						}), typeDescriptor, "UpdaterField", ExceptionHelper.Instance);
					}
					dictionary[typeDescriptor.Name] = new Pair<ITypeDescriptor, ITypeDescriptor>(parameter.GetRootTypeDescriptor(), typeDescriptor);
				}
				typeDescriptorCollection = ((ITypeDescriptorInternal)parameter.GetRootTypeDescriptor()).GetTypeDescriptorsRecursive((ITypeDescriptor candidate) => (short)(candidate.Flags & TypeDescriptorFlags.PreUpdaterField) == 4);
				foreach (ITypeDescriptor typeDescriptor2 in typeDescriptorCollection)
				{
					if (!dictionary.ContainsKey(typeDescriptor2.Name))
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_CreatorUpdaterMismatch"), new object[]
						{
							typeDescriptor2.Name,
							typeDescriptor2.GetParameter().GetMethod(),
							typeDescriptor2.GetParameter().GetMethod().GetDataClass()
								.Namespace,
							typeDescriptor2.GetParameter().GetMethod().GetDataClass()
								.Name,
							"PreUpdaterField"
						}), typeDescriptor2, "PreUpdaterField", ExceptionHelper.Instance);
					}
					Pair<ITypeDescriptor, ITypeDescriptor> pair2 = dictionary2[typeDescriptor2.Name];
					dictionary2[typeDescriptor2.Name] = new Pair<ITypeDescriptor, ITypeDescriptor>(parameter.GetRootTypeDescriptor(), typeDescriptor2);
				}
			}
			foreach (IField field2 in fieldValues.ViewDefinition.Fields)
			{
				if (dictionary.ContainsKey(field2.Name))
				{
					Pair<ITypeDescriptor, ITypeDescriptor> pair3 = dictionary[field2.Name];
					if (pair3.First != null && pair3.Second != null)
					{
						ITypeDescriptor first = pair3.First;
						ITypeDescriptor second = pair3.Second;
						ITypeReflector typeReflector = second.GetParameter().TypeReflector;
						if (Microsoft.SharePoint.BusinessData.Infrastructure.Util.AreTypesIncompatible(second, fieldValues[field2], typeReflector))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs27"), new object[]
							{
								(fieldValues[field2] != null) ? fieldValues[field2] : "null",
								(fieldValues[field2] != null) ? fieldValues[field2].GetType().FullName : Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
								typeReflector.GetDotNetType(second).FullName,
								second.Name,
								second.GetParameter().Name,
								second.GetParameter().GetMethod().Name,
								second.GetParameter().GetMethod().GetDataClass()
									.Name,
								second.GetParameter().GetMethod().GetDataClass()
									.Namespace
							}));
						}
						if (first.Id == second.Id)
						{
							args[(int)first.GetParameter().OrdinalNumber] = RuleInterpretingTypeReflector.SetParameterRootValue(first, fieldValues[field2]);
						}
						else
						{
							typeReflector.Set(second, first, ref args[(int)first.GetParameter().OrdinalNumber], fieldValues[field2]);
						}
					}
					else if (!field2.TypeDescriptor.IsReadOnly)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs26"), new object[]
						{
							field2.Name,
							parameters[0].GetMethod().Name,
							parameters[0].GetMethod().GetDataClass().Name,
							parameters[0].GetMethod().GetDataClass().Namespace,
							"Updater"
						}));
					}
				}
				if (dictionary2.ContainsKey(field2.Name))
				{
					Pair<ITypeDescriptor, ITypeDescriptor> pair4 = dictionary2[field2.Name];
					if (pair4.First != null && pair4.Second != null)
					{
						ITypeDescriptor first2 = pair4.First;
						ITypeDescriptor second2 = pair4.Second;
						ITypeReflector typeReflector2 = second2.GetParameter().TypeReflector;
						if (Microsoft.SharePoint.BusinessData.Infrastructure.Util.AreTypesIncompatible(second2, preValues[field2.Name], typeReflector2))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs27"), new object[]
							{
								(preValues[field2.Name] != null) ? preValues[field2.Name] : "null",
								(preValues[field2.Name] != null) ? preValues[field2.Name].GetType().FullName : Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
								second2.Name,
								second2.GetParameter().Name,
								typeReflector2.GetDotNetType(second2).FullName,
								second2.Name,
								second2.GetParameter().Name,
								second2.GetParameter().GetMethod().Name,
								second2.GetParameter().GetMethod().GetDataClass()
									.Name,
								second2.GetParameter().GetMethod().GetDataClass()
									.Namespace
							}));
						}
						if (first2.Id == second2.Id)
						{
							args[(int)first2.GetParameter().OrdinalNumber] = RuleInterpretingTypeReflector.SetParameterRootValue(first2, preValues[field2.Name]);
						}
						else
						{
							typeReflector2.Set(second2, first2, ref args[(int)first2.GetParameter().OrdinalNumber], preValues[field2.Name]);
						}
					}
					else if (field2.TypeDescriptor.ContainsIdentifier)
					{
						bool flag = true;
						ITypeDescriptorCollection typeDescriptorsWithIdentifiers = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(field2.TypeDescriptor);
						foreach (ITypeDescriptor typeDescriptor3 in typeDescriptorsWithIdentifiers)
						{
							if (!typeDescriptor3.IsAssociationSet && !typeDescriptor3.IsReadOnly)
							{
								flag = false;
								break;
							}
						}
						if (!flag)
						{
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs28"), new object[]
							{
								field2.Name,
								parameters[0].GetMethod().Name,
								parameters[0].GetMethod().GetDataClass().Name,
								parameters[0].GetMethod().GetDataClass().Namespace
							}));
						}
					}
				}
			}
		}

		// Token: 0x06020816 RID: 133142 RVA: 0x00B42380 File Offset: 0x00B40580
		public override IStreamableField GetStreamableField(string streamAccessorName)
		{
			this.VerifyDisposition();
			if (streamAccessorName == null)
			{
				throw new ArgumentNullException("streamAccessorName");
			}
			IMethodInstance methodInstance = base.DataClass.GetMethodInstance(streamAccessorName, MethodInstanceType.StreamAccessor);
			return new StreamableField(methodInstance, this);
		}

		// Token: 0x06020817 RID: 133143 RVA: 0x00B423B8 File Offset: 0x00B405B8
		protected virtual DataRow EntityAsDataRow(DataTable tableToAddRowTo, bool formattedFields)
		{
			this.VerifyDisposition();
			if (tableToAddRowTo == null)
			{
				throw new ArgumentNullException("tableToAddRowTo");
			}
			DataTable dataTableForm = this.sharedEntityState.DataTableForm;
			DataColumnCollection columns = tableToAddRowTo.Columns;
			DataColumnCollection columns2 = dataTableForm.Columns;
			if (columns != null && columns2 != null && Math.Abs(columns.Count - columns2.Count) > 1)
			{
				throw new ArgumentException(Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractEntityInstance_cs10"), "tableToAddRowTo");
			}
			DataRow dataRow = tableToAddRowTo.NewRow();
			foreach (ITypeDescriptor typeDescriptor in this.sharedEntityState.ChildTypeDescriptors)
			{
				object obj = (formattedFields ? this.GetFormatted(Microsoft.BusinessData.Infrastructure.Util.EscapeDotNotationPath(typeDescriptor.Name)) : this[Microsoft.BusinessData.Infrastructure.Util.EscapeDotNotationPath(typeDescriptor.Name)]);
				try
				{
					dataRow[typeDescriptor.Name] = ((obj != null) ? obj : DBNull.Value);
				}
				catch (Exception ex)
				{
					if (!columns.Contains(typeDescriptor.Name) || !columns2.Contains(typeDescriptor.Name) || !columns2[typeDescriptor.Name].DataType.Equals(columns[typeDescriptor.Name].DataType))
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs29"), new object[] { typeDescriptor.Name }), "tableToAddRowTo", ex);
					}
					throw;
				}
			}
			if (columns != null && columns2 != null && columns.Count - columns2.Count == 1)
			{
				object[] array = this.GetIdentity().GetIdentifierValues();
				try
				{
					dataRow["BdcIdentity"] = Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.EncodeEntityInstanceId(array);
				}
				catch (Exception ex2)
				{
					if (!columns.Contains("BdcIdentity"))
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs29"), new object[] { "BdcIdentity" }), "tableToAddRowTo", ex2);
					}
					throw;
				}
			}
			tableToAddRowTo.Rows.Add(dataRow);
			return dataRow;
		}

		// Token: 0x1700A5E0 RID: 42464
		// (get) Token: 0x06020818 RID: 133144 RVA: 0x00B425F4 File Offset: 0x00B407F4
		protected virtual SharedEntityState SharedEntityState
		{
			get
			{
				this.VerifyDisposition();
				return this.sharedEntityState;
			}
		}

		// Token: 0x06020819 RID: 133145 RVA: 0x00B42604 File Offset: 0x00B40804
		private DataTable GetEntityAsDataTable(bool format)
		{
			DataTable dataTableForm = this.sharedEntityState.DataTableForm;
			DataTable dataTable = dataTableForm.Clone();
			dataTable.Columns.Add(new DataColumn("BdcIdentity", typeof(string)));
			this.EntityAsDataRow(dataTable, format);
			return dataTable;
		}

		// Token: 0x0602081A RID: 133146 RVA: 0x00B4264D File Offset: 0x00B4084D
		internal void ClearIdentifierValuesCache()
		{
			this.identifierValues = null;
		}

		// Token: 0x0602081B RID: 133147 RVA: 0x00B42656 File Offset: 0x00B40856
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Input xml is null or empty")]
		public override void FromXml(string xml)
		{
			this.GetIdentity();
			base.FromXml(xml);
		}

		// Token: 0x0401A949 RID: 108873
		private object[] identifierValues;

		// Token: 0x0401A94A RID: 108874
		private SharedEntityState sharedEntityState;

		// Token: 0x0401A94B RID: 108875
		private OperationMode instanceOperationMode;
	}
}
