using System;
using System.Data;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200371A RID: 14106
	internal class ReadOnAccessEntityInstance : MarshalByRefObject, IEntityInstance, IInstance, IFieldValueDictionary, IDataRowProvider
	{
		// Token: 0x06020A01 RID: 133633 RVA: 0x00B54A0C File Offset: 0x00B52C0C
		public ReadOnAccessEntityInstance(IEntity entity, Identity identity, string specificFinderName, ILobSystemInstance lsi, OperationMode mode)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			if (specificFinderName == null)
			{
				throw new ArgumentNullException("specificFinderName");
			}
			if (lsi == null)
			{
				throw new ArgumentNullException("lsi");
			}
			if (mode == null)
			{
				throw new ArgumentNullException("mode");
			}
			entity.GetMethodInstance(specificFinderName, MethodInstanceType.SpecificFinder);
			if (lsi.GetLobSystem().Id != entity.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
			}
			if (!identity.IsTemporary && identity.IdentifierCount != entity.GetIdentifierCount())
			{
				throw new ArgumentOutOfRangeException("subIdentifierValues", string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_IdentifierCountMismatch"), new object[]
				{
					entity.Namespace,
					entity.Name,
					entity.GetIdentifierCount(),
					identity.IdentifierCount
				}));
			}
			this.entity = entity;
			this.identity = identity;
			this.specificFinderName = specificFinderName;
			this.lobSystemInstance = lsi;
			this.operationMode = mode;
		}

		// Token: 0x06020A02 RID: 133634 RVA: 0x00B54B44 File Offset: 0x00B52D44
		protected virtual void EnsureData()
		{
			if (this.internalInstance == null)
			{
				lock (this.sync)
				{
					if (this.internalInstance == null)
					{
						this.internalInstance = this.entity.FindSpecific(this.identity, this.specificFinderName, this.lobSystemInstance, this.operationMode, true);
					}
				}
			}
		}

		// Token: 0x1700A639 RID: 42553
		// (get) Token: 0x06020A03 RID: 133635 RVA: 0x00B54BB8 File Offset: 0x00B52DB8
		protected IEntityInstance InternalInstance
		{
			get
			{
				return this.internalInstance;
			}
		}

		// Token: 0x1700A63A RID: 42554
		// (get) Token: 0x06020A04 RID: 133636 RVA: 0x00B54BC0 File Offset: 0x00B52DC0
		public IEntity Entity
		{
			get
			{
				if (this.internalInstance != null)
				{
					return this.internalInstance.Entity;
				}
				return this.entity;
			}
		}

		// Token: 0x1700A63B RID: 42555
		// (get) Token: 0x06020A05 RID: 133637 RVA: 0x00B54BDC File Offset: 0x00B52DDC
		public OperationMode InstanceOperationMode
		{
			get
			{
				if (this.internalInstance != null)
				{
					return this.internalInstance.InstanceOperationMode;
				}
				return this.operationMode;
			}
		}

		// Token: 0x1700A63C RID: 42556
		// (get) Token: 0x06020A06 RID: 133638 RVA: 0x00B54BF8 File Offset: 0x00B52DF8
		public ILobSystemInstance LobSystemInstance
		{
			get
			{
				if (this.internalInstance != null)
				{
					return this.internalInstance.LobSystemInstance;
				}
				return this.lobSystemInstance;
			}
		}

		// Token: 0x1700A63D RID: 42557
		// (get) Token: 0x06020A07 RID: 133639 RVA: 0x00B54C14 File Offset: 0x00B52E14
		public DataTable EntityAsDataTable
		{
			get
			{
				this.EnsureData();
				return this.internalInstance.EntityAsDataTable;
			}
		}

		// Token: 0x1700A63E RID: 42558
		// (get) Token: 0x06020A08 RID: 133640 RVA: 0x00B54C27 File Offset: 0x00B52E27
		public DataTable EntityAsFormattedDataTable
		{
			get
			{
				this.EnsureData();
				return this.internalInstance.EntityAsFormattedDataTable;
			}
		}

		// Token: 0x1700A63F RID: 42559
		// (get) Token: 0x06020A09 RID: 133641 RVA: 0x00B54C3A File Offset: 0x00B52E3A
		public string RelatedSpecificFinderName
		{
			get
			{
				if (this.internalInstance != null)
				{
					return this.internalInstance.RelatedSpecificFinderName;
				}
				return this.specificFinderName;
			}
		}

		// Token: 0x06020A0A RID: 133642 RVA: 0x00B54C56 File Offset: 0x00B52E56
		public void Delete()
		{
			if (this.internalInstance == null)
			{
				EntityRuntime.Instance.Delete(this);
				return;
			}
			this.internalInstance.Delete();
		}

		// Token: 0x06020A0B RID: 133643 RVA: 0x00B54C77 File Offset: 0x00B52E77
		public void Update()
		{
			if (this.internalInstance != null)
			{
				this.internalInstance.Update();
			}
		}

		// Token: 0x06020A0C RID: 133644 RVA: 0x00B54C8C File Offset: 0x00B52E8C
		public Identity GetIdentity()
		{
			if (this.internalInstance != null)
			{
				return this.internalInstance.GetIdentity();
			}
			return this.identity;
		}

		// Token: 0x06020A0D RID: 133645 RVA: 0x00B54CA8 File Offset: 0x00B52EA8
		public object GetFormatted(IField field)
		{
			this.EnsureData();
			return this.internalInstance.GetFormatted(field);
		}

		// Token: 0x06020A0E RID: 133646 RVA: 0x00B54CBC File Offset: 0x00B52EBC
		public object GetFormatted(string fieldName)
		{
			this.EnsureData();
			return this.internalInstance.GetFormatted(fieldName);
		}

		// Token: 0x06020A0F RID: 133647 RVA: 0x00B54CD0 File Offset: 0x00B52ED0
		public void Associate(IEntityInstance instance, IAssociation association)
		{
			this.EnsureData();
			this.internalInstance.Associate(instance, association);
		}

		// Token: 0x06020A10 RID: 133648 RVA: 0x00B54CE5 File Offset: 0x00B52EE5
		public void Disassociate(IEntityInstance instance, IAssociation association)
		{
			this.EnsureData();
			this.internalInstance.Disassociate(instance, association);
		}

		// Token: 0x06020A11 RID: 133649 RVA: 0x00B54CFA File Offset: 0x00B52EFA
		public void Associate(Microsoft.BusinessData.Runtime.EntityInstanceCollection instances, IAssociation association)
		{
			this.EnsureData();
			this.internalInstance.Associate(instances, association);
		}

		// Token: 0x06020A12 RID: 133650 RVA: 0x00B54D0F File Offset: 0x00B52F0F
		public void Disassociate(Microsoft.BusinessData.Runtime.EntityInstanceCollection instances, IAssociation association)
		{
			this.EnsureData();
			this.internalInstance.Disassociate(instances, association);
		}

		// Token: 0x06020A13 RID: 133651 RVA: 0x00B54D24 File Offset: 0x00B52F24
		public DataRow EntityAsDataRow(DataTable tableToAddRowTo)
		{
			this.EnsureData();
			IDataRowProvider dataRowProvider = this.internalInstance as IDataRowProvider;
			return dataRowProvider.EntityAsDataRow(tableToAddRowTo);
		}

		// Token: 0x06020A14 RID: 133652 RVA: 0x00B54D4C File Offset: 0x00B52F4C
		public DataRow EntityAsFormattedDataRow(DataTable tableToAddRowTo)
		{
			this.EnsureData();
			IDataRowProvider dataRowProvider = this.internalInstance as IDataRowProvider;
			return dataRowProvider.EntityAsFormattedDataRow(tableToAddRowTo);
		}

		// Token: 0x06020A15 RID: 133653 RVA: 0x00B54D72 File Offset: 0x00B52F72
		public IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association)
		{
			return this.GetAssociatedInstances(association, this.InstanceOperationMode);
		}

		// Token: 0x06020A16 RID: 133654 RVA: 0x00B54D84 File Offset: 0x00B52F84
		public IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, OperationMode mode)
		{
			if (this.internalInstance != null)
			{
				return this.internalInstance.GetAssociatedInstances(association, mode);
			}
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			IEntity destination = association.GetDestination();
			return destination.FindAssociated(new Microsoft.BusinessData.Runtime.EntityInstanceCollection { this }, association, this.LobSystemInstance, mode);
		}

		// Token: 0x06020A17 RID: 133655 RVA: 0x00B54DDA File Offset: 0x00B52FDA
		public IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, IFilterCollection filters)
		{
			return this.GetAssociatedInstances(association, filters, this.InstanceOperationMode);
		}

		// Token: 0x06020A18 RID: 133656 RVA: 0x00B54DEC File Offset: 0x00B52FEC
		public IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, IFilterCollection filters, OperationMode mode)
		{
			if (this.internalInstance != null)
			{
				return this.internalInstance.GetAssociatedInstances(association, filters, mode);
			}
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			if (filters == null)
			{
				throw new ArgumentNullException("filters");
			}
			IEntity destination = association.GetDestination();
			return destination.FindAssociated(new Microsoft.BusinessData.Runtime.EntityInstanceCollection { this }, association, filters, this.LobSystemInstance, mode);
		}

		// Token: 0x06020A19 RID: 133657 RVA: 0x00B54E52 File Offset: 0x00B53052
		public string GetActionUrl(IAction action)
		{
			if (this.internalInstance == null)
			{
				return EntityRuntime.Instance.GetActionUrl(this, action);
			}
			return this.internalInstance.GetActionUrl(action);
		}

		// Token: 0x06020A1A RID: 133658 RVA: 0x00B54E75 File Offset: 0x00B53075
		public byte[] GetSecurityDescriptor()
		{
			if (this.internalInstance == null)
			{
				return EntityRuntime.Instance.GetSecurityDescriptor(this.Entity, this.GetIdentity(), this.LobSystemInstance);
			}
			return this.internalInstance.GetSecurityDescriptor();
		}

		// Token: 0x06020A1B RID: 133659 RVA: 0x00B54EA7 File Offset: 0x00B530A7
		public IEntityInstance SwitchView(string targetSpecificFinderName)
		{
			return this.SwitchView(targetSpecificFinderName, false);
		}

		// Token: 0x06020A1C RID: 133660 RVA: 0x00B54EB4 File Offset: 0x00B530B4
		public IEntityInstance SwitchView(string targetSpecificFinderName, bool readNow)
		{
			if (readNow)
			{
				return this.Entity.FindSpecific(this.GetIdentity(), targetSpecificFinderName, this.LobSystemInstance, this.InstanceOperationMode);
			}
			return new ReadOnAccessEntityInstance(this.entity, this.identity, targetSpecificFinderName, this.lobSystemInstance, this.operationMode);
		}

		// Token: 0x06020A1D RID: 133661 RVA: 0x00B54F01 File Offset: 0x00B53101
		public Identity GetAssociatedInstanceIdentity(IAssociation association, IEntity associatedEntity)
		{
			this.EnsureData();
			return this.internalInstance.GetAssociatedInstanceIdentity(association, associatedEntity);
		}

		// Token: 0x1700A640 RID: 42560
		// (get) Token: 0x06020A1E RID: 133662 RVA: 0x00B54F16 File Offset: 0x00B53116
		public IDataClass DataClass
		{
			get
			{
				return this.Entity;
			}
		}

		// Token: 0x1700A641 RID: 42561
		// (get) Token: 0x06020A1F RID: 133663 RVA: 0x00B54F1E File Offset: 0x00B5311E
		public ITypeDescriptor TypeDescriptor
		{
			get
			{
				if (this.internalInstance != null)
				{
					return this.internalInstance.TypeDescriptor;
				}
				return this.ViewDefinition.Fields[0].TypeDescriptor.GetParentTypeDescriptor();
			}
		}

		// Token: 0x1700A642 RID: 42562
		// (get) Token: 0x06020A20 RID: 133664 RVA: 0x00B54F4F File Offset: 0x00B5314F
		public object AdapterObject
		{
			get
			{
				this.EnsureData();
				return this.internalInstance.AdapterObject;
			}
		}

		// Token: 0x06020A21 RID: 133665 RVA: 0x00B54F64 File Offset: 0x00B53164
		public object Execute(IMethodInstance methodInstanceToExecute)
		{
			if (this.internalInstance != null)
			{
				return this.internalInstance.Execute(methodInstanceToExecute);
			}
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

		// Token: 0x06020A22 RID: 133666 RVA: 0x00B54FC0 File Offset: 0x00B531C0
		public object Execute(IMethodInstance methodInstanceToExecute, ref object[] overrideArgs)
		{
			if (this.internalInstance == null)
			{
				return EntityRuntime.Instance.ExecuteWithInstance(this, methodInstanceToExecute, ref overrideArgs);
			}
			return this.internalInstance.Execute(methodInstanceToExecute, ref overrideArgs);
		}

		// Token: 0x06020A23 RID: 133667 RVA: 0x00B54FE8 File Offset: 0x00B531E8
		public IStreamableField GetStreamableField(string streamAccessorName)
		{
			if (streamAccessorName == null)
			{
				throw new ArgumentNullException("streamAccessorName");
			}
			IMethodInstance methodInstance = this.DataClass.GetMethodInstance(streamAccessorName, MethodInstanceType.StreamAccessor);
			return new StreamableField(methodInstance, this);
		}

		// Token: 0x06020A24 RID: 133668 RVA: 0x00B55019 File Offset: 0x00B53219
		public IStreamableFieldDescriptorCollection GetStreamableFields()
		{
			if (this.internalInstance != null)
			{
				return this.internalInstance.GetStreamableFields();
			}
			return EntityCommon.Instance.GetStreamableFields(this.entity);
		}

		// Token: 0x1700A643 RID: 42563
		// (get) Token: 0x06020A25 RID: 133669 RVA: 0x00B5503F File Offset: 0x00B5323F
		public IView ViewDefinition
		{
			get
			{
				if (this.internalInstance != null)
				{
					return this.internalInstance.ViewDefinition;
				}
				if (this.view == null)
				{
					this.view = this.entity.GetSpecificFinderView(this.specificFinderName);
				}
				return this.view;
			}
		}

		// Token: 0x1700A644 RID: 42564
		public object this[string fieldDotNotation]
		{
			get
			{
				this.EnsureData();
				return this.internalInstance[fieldDotNotation];
			}
			set
			{
				this.EnsureData();
				this.internalInstance[fieldDotNotation] = value;
			}
		}

		// Token: 0x1700A645 RID: 42565
		public object this[IField field]
		{
			get
			{
				this.EnsureData();
				return this.internalInstance[field];
			}
			set
			{
				this.EnsureData();
				this.internalInstance[field] = value;
			}
		}

		// Token: 0x06020A2A RID: 133674 RVA: 0x00B550CC File Offset: 0x00B532CC
		public string ToXml()
		{
			this.EnsureData();
			return this.internalInstance.ToXml();
		}

		// Token: 0x06020A2B RID: 133675 RVA: 0x00B550DF File Offset: 0x00B532DF
		public void FromXml(string xml)
		{
			this.EnsureData();
			this.internalInstance.FromXml(xml);
		}

		// Token: 0x06020A2C RID: 133676 RVA: 0x00B550F3 File Offset: 0x00B532F3
		public HashCode CalculateHashCode()
		{
			this.EnsureData();
			return this.internalInstance.CalculateHashCode();
		}

		// Token: 0x06020A2D RID: 133677 RVA: 0x00B55106 File Offset: 0x00B53306
		public object CreateInstance(string fieldDotNotation)
		{
			this.EnsureData();
			return this.internalInstance.CreateInstance(fieldDotNotation);
		}

		// Token: 0x06020A2E RID: 133678 RVA: 0x00B5511A File Offset: 0x00B5331A
		public object CreateCollectionInstance(string fieldDotNotation, int size)
		{
			this.EnsureData();
			return this.internalInstance.CreateCollectionInstance(fieldDotNotation, size);
		}

		// Token: 0x06020A2F RID: 133679 RVA: 0x00B5512F File Offset: 0x00B5332F
		public int GetCollectionSize(string fieldDotNotation)
		{
			this.EnsureData();
			return this.internalInstance.GetCollectionSize(fieldDotNotation);
		}

		// Token: 0x0401A9E9 RID: 109033
		private IEntityInstance internalInstance;

		// Token: 0x0401A9EA RID: 109034
		private IEntity entity;

		// Token: 0x0401A9EB RID: 109035
		private ILobSystemInstance lobSystemInstance;

		// Token: 0x0401A9EC RID: 109036
		private Identity identity;

		// Token: 0x0401A9ED RID: 109037
		private string specificFinderName;

		// Token: 0x0401A9EE RID: 109038
		private OperationMode operationMode;

		// Token: 0x0401A9EF RID: 109039
		private IView view;

		// Token: 0x0401A9F0 RID: 109040
		private object sync = new object();
	}
}
