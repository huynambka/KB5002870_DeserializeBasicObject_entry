using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class ReadOnAccessEntityInstance : MarshalByRefObject, IEntityInstance, IInstance, IFieldValueDictionary, IDataRowProvider
{
	private IEntityInstance internalInstance;

	private IEntity entity;

	private ILobSystemInstance lobSystemInstance;

	private Identity identity;

	private string specificFinderName;

	private OperationMode operationMode;

	private IView view;

	private object sync = new object();

	protected IEntityInstance InternalInstance => internalInstance;

	public IEntity Entity
	{
		get
		{
			if (internalInstance != null)
			{
				return internalInstance.Entity;
			}
			return entity;
		}
	}

	public OperationMode InstanceOperationMode
	{
		get
		{
			if (internalInstance != null)
			{
				return internalInstance.InstanceOperationMode;
			}
			return operationMode;
		}
	}

	public ILobSystemInstance LobSystemInstance
	{
		get
		{
			if (internalInstance != null)
			{
				return internalInstance.LobSystemInstance;
			}
			return lobSystemInstance;
		}
	}

	public DataTable EntityAsDataTable
	{
		get
		{
			EnsureData();
			return internalInstance.EntityAsDataTable;
		}
	}

	public DataTable EntityAsFormattedDataTable
	{
		get
		{
			EnsureData();
			return internalInstance.EntityAsFormattedDataTable;
		}
	}

	public string RelatedSpecificFinderName
	{
		get
		{
			if (internalInstance != null)
			{
				return internalInstance.RelatedSpecificFinderName;
			}
			return specificFinderName;
		}
	}

	public IDataClass DataClass => (IDataClass)(object)Entity;

	public ITypeDescriptor TypeDescriptor
	{
		get
		{
			if (internalInstance != null)
			{
				return ((IInstance)internalInstance).TypeDescriptor;
			}
			return ((IReadOnlyCollection<IField>)(object)ViewDefinition.Fields)[0].TypeDescriptor.GetParentTypeDescriptor();
		}
	}

	public object AdapterObject
	{
		get
		{
			EnsureData();
			return ((IInstance)internalInstance).AdapterObject;
		}
	}

	public IView ViewDefinition
	{
		get
		{
			if (internalInstance != null)
			{
				return ((IFieldValueDictionary)internalInstance).ViewDefinition;
			}
			if (view == null)
			{
				view = entity.GetSpecificFinderView(specificFinderName);
			}
			return view;
		}
	}

	public object this[string fieldDotNotation]
	{
		get
		{
			EnsureData();
			return ((IFieldValueDictionary)internalInstance)[fieldDotNotation];
		}
		set
		{
			EnsureData();
			((IFieldValueDictionary)internalInstance)[fieldDotNotation] = value;
		}
	}

	public object this[IField field]
	{
		get
		{
			EnsureData();
			return ((IFieldValueDictionary)internalInstance)[field];
		}
		set
		{
			EnsureData();
			((IFieldValueDictionary)internalInstance)[field] = value;
		}
	}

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
		((IDataClass)entity).GetMethodInstance(specificFinderName, (MethodInstanceType)2);
		if (((IMetadataStruct)lsi.GetLobSystem()).Id != ((IMetadataStruct)((IDataClass)entity).GetLobSystem()).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs5"), "lobSystemInstance");
		}
		if (!identity.IsTemporary && identity.IdentifierCount != entity.GetIdentifierCount())
		{
			throw new ArgumentOutOfRangeException("subIdentifierValues", string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_IdentifierCountMismatch"), ((IDataClass)entity).Namespace, ((IMetadataStruct)entity).Name, entity.GetIdentifierCount(), identity.IdentifierCount));
		}
		this.entity = entity;
		this.identity = identity;
		this.specificFinderName = specificFinderName;
		lobSystemInstance = lsi;
		operationMode = mode;
	}

	protected virtual void EnsureData()
	{
		if (internalInstance != null)
		{
			return;
		}
		lock (sync)
		{
			if (internalInstance == null)
			{
				internalInstance = entity.FindSpecific(identity, specificFinderName, lobSystemInstance, operationMode, true);
			}
		}
	}

	public void Delete()
	{
		if (internalInstance == null)
		{
			EntityRuntime.Instance.Delete((IEntityInstance)(object)this);
		}
		else
		{
			internalInstance.Delete();
		}
	}

	public void Update()
	{
		if (internalInstance != null)
		{
			internalInstance.Update();
		}
	}

	public Identity GetIdentity()
	{
		if (internalInstance != null)
		{
			return internalInstance.GetIdentity();
		}
		return identity;
	}

	public object GetFormatted(IField field)
	{
		EnsureData();
		return internalInstance.GetFormatted(field);
	}

	public object GetFormatted(string fieldName)
	{
		EnsureData();
		return internalInstance.GetFormatted(fieldName);
	}

	public void Associate(IEntityInstance instance, IAssociation association)
	{
		EnsureData();
		internalInstance.Associate(instance, association);
	}

	public void Disassociate(IEntityInstance instance, IAssociation association)
	{
		EnsureData();
		internalInstance.Disassociate(instance, association);
	}

	public void Associate(EntityInstanceCollection instances, IAssociation association)
	{
		EnsureData();
		internalInstance.Associate(instances, association);
	}

	public void Disassociate(EntityInstanceCollection instances, IAssociation association)
	{
		EnsureData();
		internalInstance.Disassociate(instances, association);
	}

	public DataRow EntityAsDataRow(DataTable tableToAddRowTo)
	{
		EnsureData();
		IDataRowProvider dataRowProvider = internalInstance as IDataRowProvider;
		return dataRowProvider.EntityAsDataRow(tableToAddRowTo);
	}

	public DataRow EntityAsFormattedDataRow(DataTable tableToAddRowTo)
	{
		EnsureData();
		IDataRowProvider dataRowProvider = internalInstance as IDataRowProvider;
		return dataRowProvider.EntityAsFormattedDataRow(tableToAddRowTo);
	}

	public IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association)
	{
		return GetAssociatedInstances(association, InstanceOperationMode);
	}

	public IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, OperationMode mode)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		if (internalInstance == null)
		{
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			IEntity destination = association.GetDestination();
			EntityInstanceCollection val = new EntityInstanceCollection();
			((List<IEntityInstance>)(object)val).Add((IEntityInstance)(object)this);
			return destination.FindAssociated(val, association, LobSystemInstance, mode);
		}
		return internalInstance.GetAssociatedInstances(association, mode);
	}

	public IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, IFilterCollection filters)
	{
		return GetAssociatedInstances(association, filters, InstanceOperationMode);
	}

	public IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, IFilterCollection filters, OperationMode mode)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if (internalInstance == null)
		{
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			if (filters == null)
			{
				throw new ArgumentNullException("filters");
			}
			IEntity destination = association.GetDestination();
			EntityInstanceCollection val = new EntityInstanceCollection();
			((List<IEntityInstance>)(object)val).Add((IEntityInstance)(object)this);
			return destination.FindAssociated(val, association, filters, LobSystemInstance, mode);
		}
		return internalInstance.GetAssociatedInstances(association, filters, mode);
	}

	public string GetActionUrl(IAction action)
	{
		if (internalInstance == null)
		{
			return EntityRuntime.Instance.GetActionUrl((IInstance)(object)this, action);
		}
		return ((IInstance)internalInstance).GetActionUrl(action);
	}

	public byte[] GetSecurityDescriptor()
	{
		if (internalInstance == null)
		{
			return EntityRuntime.Instance.GetSecurityDescriptor(Entity, GetIdentity(), LobSystemInstance);
		}
		return internalInstance.GetSecurityDescriptor();
	}

	public IEntityInstance SwitchView(string targetSpecificFinderName)
	{
		return SwitchView(targetSpecificFinderName, readNow: false);
	}

	public IEntityInstance SwitchView(string targetSpecificFinderName, bool readNow)
	{
		if (readNow)
		{
			return Entity.FindSpecific(GetIdentity(), targetSpecificFinderName, LobSystemInstance, InstanceOperationMode);
		}
		return (IEntityInstance)(object)new ReadOnAccessEntityInstance(entity, identity, targetSpecificFinderName, lobSystemInstance, operationMode);
	}

	public Identity GetAssociatedInstanceIdentity(IAssociation association, IEntity associatedEntity)
	{
		EnsureData();
		return internalInstance.GetAssociatedInstanceIdentity(association, associatedEntity);
	}

	public object Execute(IMethodInstance methodInstanceToExecute)
	{
		if (internalInstance == null)
		{
			if (methodInstanceToExecute == null)
			{
				throw new ArgumentNullException("methodInstanceToExecute");
			}
			IMethod method = methodInstanceToExecute.GetMethod();
			IMethodInternal methodInternal = method as IMethodInternal;
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			object[] overrideArgs = methodInternal.CreateDefaultParameterInstancesInternal(methodInstanceToExecute, nonReturnParameters);
			return EntityRuntime.Instance.ExecuteWithInstance((IEntityInstance)(object)this, methodInstanceToExecute, ref overrideArgs);
		}
		return ((IInstance)internalInstance).Execute(methodInstanceToExecute);
	}

	public object Execute(IMethodInstance methodInstanceToExecute, ref object[] overrideArgs)
	{
		if (internalInstance == null)
		{
			return EntityRuntime.Instance.ExecuteWithInstance((IEntityInstance)(object)this, methodInstanceToExecute, ref overrideArgs);
		}
		return ((IInstance)internalInstance).Execute(methodInstanceToExecute, ref overrideArgs);
	}

	public IStreamableField GetStreamableField(string streamAccessorName)
	{
		if (streamAccessorName == null)
		{
			throw new ArgumentNullException("streamAccessorName");
		}
		IMethodInstance methodInstance = DataClass.GetMethodInstance(streamAccessorName, (MethodInstanceType)16);
		return (IStreamableField)(object)new StreamableField(methodInstance, (IEntityInstance)(object)this);
	}

	public IStreamableFieldDescriptorCollection GetStreamableFields()
	{
		if (internalInstance != null)
		{
			return ((IInstance)internalInstance).GetStreamableFields();
		}
		return EntityCommon.Instance.GetStreamableFields((IDataClass)(object)entity);
	}

	public string ToXml()
	{
		EnsureData();
		return ((IFieldValueDictionary)internalInstance).ToXml();
	}

	public void FromXml(string xml)
	{
		EnsureData();
		((IFieldValueDictionary)internalInstance).FromXml(xml);
	}

	public HashCode CalculateHashCode()
	{
		EnsureData();
		return ((IFieldValueDictionary)internalInstance).CalculateHashCode();
	}

	public object CreateInstance(string fieldDotNotation)
	{
		EnsureData();
		return ((IFieldValueDictionary)internalInstance).CreateInstance(fieldDotNotation);
	}

	public object CreateCollectionInstance(string fieldDotNotation, int size)
	{
		EnsureData();
		return ((IFieldValueDictionary)internalInstance).CreateCollectionInstance(fieldDotNotation, size);
	}

	public int GetCollectionSize(string fieldDotNotation)
	{
		EnsureData();
		return ((IFieldValueDictionary)internalInstance).GetCollectionSize(fieldDotNotation);
	}
}
