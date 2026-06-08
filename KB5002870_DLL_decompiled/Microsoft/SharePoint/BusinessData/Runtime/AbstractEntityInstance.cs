using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[ClientCallableType(ServerTypeId = "C75B5D2D-1E0C-41E2-89D1-A3B6016AC9CE", Name = "EntityInstance", ExpandoFieldsPropertyName = "fieldNames_Client", GetExpandoFieldValueMethodName = "GetFieldValue_Client", FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
internal class AbstractEntityInstance : AbstractInstance, IEntityInstance, IInstance, IFieldValueDictionary, IDataRowProvider
{
	private object[] identifierValues;

	private SharedEntityState sharedEntityState;

	private OperationMode instanceOperationMode;

	internal string[] fieldNames_Client => base.InternalFieldValueDictionary.fieldNames_Client;

	internal string CanonicalId => BCSObjectFactory.GetEntityInstanceCanonicalId((IEntityInstance)(object)this);

	public virtual OperationMode InstanceOperationMode
	{
		get
		{
			VerifyDisposition();
			return instanceOperationMode;
		}
	}

	public virtual bool IsPublished
	{
		get
		{
			VerifyDisposition();
			return true;
		}
	}

	public ILobSystemInstance LobSystemInstance
	{
		get
		{
			VerifyDisposition();
			return sharedEntityState.LobSystemInstance;
		}
	}

	public string RelatedSpecificFinderName
	{
		get
		{
			VerifyDisposition();
			return ViewDefinition.RelatedSpecificFinderName;
		}
	}

	public IEntity Entity
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			VerifyDisposition();
			return (IEntity)base.DataClass;
		}
	}

	public virtual DataTable EntityAsDataTable
	{
		get
		{
			VerifyDisposition();
			return GetEntityAsDataTable(format: false);
		}
	}

	public virtual DataTable EntityAsFormattedDataTable
	{
		get
		{
			VerifyDisposition();
			return GetEntityAsDataTable(format: true);
		}
	}

	protected virtual SharedEntityState SharedEntityState
	{
		get
		{
			VerifyDisposition();
			return sharedEntityState;
		}
	}

	public AbstractEntityInstance(IMethodInstance methodInstance, object adapterObject, ILobSystemInstance lobSystemInstance)
		: base(methodInstance, adapterObject)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		IAssociation val = (IAssociation)(object)((methodInstance is IAssociation) ? methodInstance : null);
		IEntity val2 = (IEntity)((val != null) ? ((object)val.GetDestination()) : ((object)/*isinst with value type is only supported in some contexts*/));
		sharedEntityState = new SharedEntityState(val2, methodInstance, lobSystemInstance);
		OperationMode defaultOperationMode = val2.GetDefaultOperationMode();
		instanceOperationMode = new OperationMode((CacheUsage)1, TimeSpan.Zero, false, defaultOperationMode.DoNotDetectConflicts);
	}

	internal AbstractEntityInstance(SharedEntityState sharedEntityState, object adapterObject)
		: base(sharedEntityState, adapterObject)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		this.sharedEntityState = sharedEntityState;
		OperationMode defaultOperationMode = sharedEntityState.TargetEntity.GetDefaultOperationMode();
		instanceOperationMode = new OperationMode((CacheUsage)1, TimeSpan.Zero, false, defaultOperationMode.DoNotDetectConflicts);
	}

	public AbstractEntityInstance(IMethodInstance methodInstance, object[] identifierValues, ILobSystemInstance lobSystemInstance)
		: base(methodInstance, lobSystemInstance)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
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
		IAssociation val = (IAssociation)(object)((methodInstance is IAssociation) ? methodInstance : null);
		IEntity val2 = (IEntity)((val != null) ? ((object)val.GetDestination()) : ((object)/*isinst with value type is only supported in some contexts*/));
		if (val2 == null)
		{
			throw new ArgumentException("methodInstance");
		}
		sharedEntityState = new SharedEntityState(val2, methodInstance, lobSystemInstance);
		object obj = base.AdapterObject;
		ITypeReflector typeReflector = base.TypeDescriptor.GetParameter().TypeReflector;
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)((ITypeDescriptorInternal)base.TypeDescriptor).GetTypeDescriptorsWithIdentifiers())
		{
			IIdentifier identifier = item.GetIdentifier();
			if (((IMetadataStruct)identifier.GetEntity()).Id == ((IMetadataStruct)val2).Id)
			{
				typeReflector.Set(item, base.TypeDescriptor, ref obj, identifierValues[identifier.OrdinalNumber]);
			}
		}
		OperationMode defaultOperationMode = val2.GetDefaultOperationMode();
		instanceOperationMode = new OperationMode((CacheUsage)1, TimeSpan.Zero, false, defaultOperationMode.DoNotDetectConflicts);
	}

	public object GetFormatted(IField field)
	{
		VerifyDisposition();
		if (field == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_AbstractInstance_FieldIsNull"), new object[1] { "field" }));
		}
		if (field.Name == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_AbstractInstance_FieldNameIsNull"), new object[1] { "field" }));
		}
		return GetFormatted(field.Name);
	}

	public object GetFormatted(string fieldName)
	{
		VerifyDisposition();
		if (fieldName == null)
		{
			throw new ArgumentNullException("fieldName");
		}
		ITypeDescriptorCollection fieldSubPartDescriptors = null;
		object renderer = null;
		if (SharedEntityState.IsComplexFormattingEnabled)
		{
			ITypeDescriptor typeDescriptor = ViewDefinition.GetTypeDescriptor(fieldName);
			SharedEntityState.GetFormatter(typeDescriptor, fieldName, out renderer, out fieldSubPartDescriptors);
		}
		if (renderer != null && fieldSubPartDescriptors != null && ((IReadOnlyCollection<ITypeDescriptor>)(object)fieldSubPartDescriptors).Count > 1)
		{
			try
			{
				object obj = SharedEntityState.RootTypeDescriptorParameter.TypeReflector.Get(((IReadOnlyCollection<ITypeDescriptor>)(object)fieldSubPartDescriptors)[0], SharedEntityState.RootTypeDescriptor, base.AdapterObject);
				object[] array = new object[((IReadOnlyCollection<ITypeDescriptor>)(object)fieldSubPartDescriptors).Count - 1];
				for (int i = 1; i < ((IReadOnlyCollection<ITypeDescriptor>)(object)fieldSubPartDescriptors).Count; i++)
				{
					array[i - 1] = SharedEntityState.RootTypeDescriptorParameter.TypeReflector.Get(((IReadOnlyCollection<ITypeDescriptor>)(object)fieldSubPartDescriptors)[i], ((IReadOnlyCollection<ITypeDescriptor>)(object)fieldSubPartDescriptors)[0], obj);
					if (array[i - 1] == null)
					{
						array[i - 1] = string.Empty;
					}
				}
				string text = renderer as string;
				MethodInfo methodInfo = renderer as MethodInfo;
				if (text != null)
				{
					return string.Format(CultureInfo.CurrentCulture, text.Trim(), array);
				}
				if (methodInfo != null)
				{
					return methodInfo.Invoke(null, new object[1] { array });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1920363620u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Exception during complex format rendering: " + ex.ToString());
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Entity_FieldRenderingError"), new object[2] { fieldName, ex.Message }), ex);
			}
		}
		return base[fieldName];
	}

	internal object GetFieldValue_Client(string fieldDotNotation)
	{
		return base.InternalFieldValueDictionary.GetFieldValue_Client(fieldDotNotation);
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Field dot notation is null or empty")]
	[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation does not exist")]
	[ClientCallableMethod(Name = "SetFieldValue", SetExpandoFieldValueIndexer = true)]
	internal void SetFieldValue_Client(string fieldDotNotation, object value)
	{
		base.InternalFieldValueDictionary.SetFieldValue_Client(fieldDotNotation, value);
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the given field dot notations is null or empty")]
	[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation does not exist")]
	[ClientCallableMethod(Name = "CreateInstance")]
	internal void CreateInstance_Client(string fieldInstanceDotNotation, string fieldDotNotation)
	{
		base.InternalFieldValueDictionary.CreateInstance_Client(fieldInstanceDotNotation, fieldDotNotation);
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Field dot notation is null or empty")]
	[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation does not exist")]
	[ClientCallableMethod(Name = "CreateCollectionInstance")]
	internal void CreateCollectionInstance_Client(string fieldDotNotation, int size)
	{
		base.InternalFieldValueDictionary.CreateCollectionInstance_Client(fieldDotNotation, size);
	}

	[ClientCallable]
	public virtual Identity GetIdentity()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		VerifyDisposition();
		if (identifierValues == null)
		{
			IParameter parameter = SharedEntityState.MethodInstance.GetReturnTypeDescriptor().GetParameter();
			object[] array = new object[parameter.OrdinalNumber + 1];
			array[parameter.OrdinalNumber] = base.AdapterObject;
			IdentifierProvider identifierProvider = new IdentifierProvider(array, parameter, Entity);
			identifierValues = identifierProvider.GetPrimaryIdentifierForMethodInstanceReturnTypeDescriptor(SharedEntityState.MethodInstance).GetIdentity().GetIdentifierValues();
		}
		return new Identity(identifierValues);
	}

	public virtual DataRow EntityAsDataRow(DataTable tableToAddRowTo)
	{
		VerifyDisposition();
		return EntityAsDataRow(tableToAddRowTo, formattedFields: false);
	}

	public virtual DataRow EntityAsFormattedDataRow(DataTable tableToAddRowTo)
	{
		VerifyDisposition();
		return EntityAsDataRow(tableToAddRowTo, formattedFields: true);
	}

	public virtual IEntityInstance SwitchView(string specificFinderName)
	{
		return SwitchView(specificFinderName, readNow: true);
	}

	public virtual IEntityInstance SwitchView(string specificFinderName, bool readNow)
	{
		VerifyDisposition();
		if (readNow)
		{
			return Entity.FindSpecific(GetIdentity(), specificFinderName, LobSystemInstance, InstanceOperationMode);
		}
		return (IEntityInstance)(object)new ReadOnAccessEntityInstance(Entity, GetIdentity(), specificFinderName, LobSystemInstance, InstanceOperationMode);
	}

	public override object Execute(IMethodInstance methodInstanceToExecute)
	{
		VerifyDisposition();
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

	public override object Execute(IMethodInstance methodInstanceToExecute, ref object[] overrideArgs)
	{
		VerifyDisposition();
		return EntityRuntime.Instance.ExecuteWithInstance((IEntityInstance)(object)this, methodInstanceToExecute, ref overrideArgs);
	}

	public virtual void Associate(EntityInstanceCollection instances, IAssociation association)
	{
		VerifyDisposition();
		AssociateInternal(instances, association, throwOnTemporary: true);
	}

	internal void AssociateInternal(EntityInstanceCollection instances, IAssociation association, bool throwOnTemporary)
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
			foreach (IEntityInstance item in (List<IEntityInstance>)(object)instances)
			{
				if (item.GetIdentity().IsTemporary)
				{
					ULS.SendTraceTag(2471680u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Online instances cannot be associated to instances with temporary identities.");
					throw new InvalidOperationException(Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_OnlineInstanceAssociationError"));
				}
			}
		}
		IParameter parameter = SharedEntityState.MethodInstance.GetReturnTypeDescriptor().GetParameter();
		object[] array = new object[parameter.OrdinalNumber + 1];
		array[parameter.OrdinalNumber] = base.AdapterObject;
		IdentifierProvider identifierProvider = new IdentifierProvider(array, parameter, Entity);
		IDictionary<IEntity, CompositeIdentifier> foreignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor = identifierProvider.GetForeignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor(((View)(object)ViewDefinition).MethodInstance, (IList<IEntityInstance>)instances, association);
		IDictionary<IEntity, object> dictionary = new Dictionary<IEntity, object>();
		foreach (IEntityInstance item2 in (List<IEntityInstance>)(object)instances)
		{
			IEntity entity = item2.Entity;
			if (!foreignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor.ContainsKey(entity))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs23"), new object[3]
				{
					((IMetadataStruct)entity).Name,
					((IDataClass)entity).Namespace,
					((IMetadataStruct)association).Name
				}), "instances");
			}
			if (dictionary.ContainsKey(entity))
			{
				throw new InvalidOperationException(Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Association_DuplicateSourceEntity"));
			}
			dictionary.Add(entity, null);
		}
		if (dictionary.Count != foreignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor.Count)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs12"), new object[3]
			{
				((IMetadataStruct)association).Name,
				foreignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor,
				dictionary.Count
			}));
		}
		base.InternalFieldValueDictionary.SetDirty();
		foreach (IEntityInstance item3 in (List<IEntityInstance>)(object)instances)
		{
			CompositeIdentifier compositeIdentifier = foreignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor[item3.Entity];
			Identity identity = item3.GetIdentity();
			if (!identity.IsTemporary)
			{
				compositeIdentifier.SetIdentity(identity);
			}
		}
	}

	public void Associate(IEntityInstance instance, IAssociation association)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		VerifyDisposition();
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		EntityInstanceCollection val = new EntityInstanceCollection(1);
		((List<IEntityInstance>)(object)val).Add(instance);
		Associate(val, association);
	}

	public virtual void Disassociate(EntityInstanceCollection instances, IAssociation association)
	{
		VerifyDisposition();
		if (instances == null)
		{
			throw new ArgumentNullException("instances");
		}
		if (association == null)
		{
			throw new ArgumentNullException("association");
		}
		IParameter parameter = SharedEntityState.MethodInstance.GetReturnTypeDescriptor().GetParameter();
		object[] array = new object[parameter.OrdinalNumber + 1];
		array[parameter.OrdinalNumber] = base.AdapterObject;
		IdentifierProvider identifierProvider = new IdentifierProvider(array, parameter, Entity);
		IDictionary<IEntity, CompositeIdentifier> foreignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor = identifierProvider.GetForeignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor(((View)(object)ViewDefinition).MethodInstance, (IList<IEntityInstance>)instances, association);
		base.InternalFieldValueDictionary.SetDirty();
		foreach (IEntityInstance item in (List<IEntityInstance>)(object)instances)
		{
			CompositeIdentifier compositeIdentifier = foreignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor[item.Entity];
			compositeIdentifier.ClearIdentity();
		}
	}

	public void Disassociate(IEntityInstance instance, IAssociation association)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		VerifyDisposition();
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		EntityInstanceCollection val = new EntityInstanceCollection(1);
		((List<IEntityInstance>)(object)val).Add(instance);
		Disassociate(val, association);
	}

	public virtual Identity GetAssociatedInstanceIdentity(IAssociation association, IEntity entity)
	{
		VerifyDisposition();
		if (association == null)
		{
			throw new ArgumentNullException("association");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		return RuntimeHelper.Instance.ExtractIdentity((IFieldValueDictionary)(object)this, association, entity);
	}

	public IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, OperationMode mode)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		VerifyDisposition();
		if (association == null)
		{
			throw new ArgumentNullException("association");
		}
		IEntity destination = association.GetDestination();
		EntityInstanceCollection val = new EntityInstanceCollection();
		((List<IEntityInstance>)(object)val).Add((IEntityInstance)(object)this);
		return destination.FindAssociated(val, association, sharedEntityState.LobSystemInstance, mode);
	}

	public IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, IFilterCollection filters, OperationMode mode)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		VerifyDisposition();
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
		return destination.FindAssociated(val, association, filters, sharedEntityState.LobSystemInstance, mode);
	}

	public virtual IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association)
	{
		VerifyDisposition();
		return GetAssociatedInstances(association, InstanceOperationMode);
	}

	public virtual IEntityInstanceEnumerator GetAssociatedInstances(IAssociation association, IFilterCollection filters)
	{
		VerifyDisposition();
		return GetAssociatedInstances(association, filters, InstanceOperationMode);
	}

	public byte[] GetSecurityDescriptor()
	{
		VerifyDisposition();
		return EntityRuntime.Instance.GetSecurityDescriptor(Entity, GetIdentity(), LobSystemInstance);
	}

	public virtual void Publish()
	{
		VerifyDisposition();
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permission to delete the external item.")]
	[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "The item to delete does not exist anymore.")]
	[ClientCallableMethod(Name = "DeleteObject")]
	public virtual void Delete()
	{
		DeleteInternal();
	}

	internal void DeleteInternal()
	{
		VerifyDisposition();
		EntityRuntime.Instance.Delete((IEntityInstance)(object)this);
		disposed = true;
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permission to update the external item.")]
	[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "The item to update does not exist anymore.")]
	[ClientCallableMethod(ReturnThisObjectState = true)]
	public virtual void Update()
	{
		VerifyDisposition();
		HashCode previousHash = base.InternalFieldValueDictionary.PreviousHash;
		HashCode obj = base.InternalFieldValueDictionary.CalculateHashCode();
		if (!((object)previousHash).Equals((object)obj))
		{
			Update(!InstanceOperationMode.DoNotDetectConflicts);
		}
	}

	internal void ReadlessUpdate(IFieldValueDictionary previousValues)
	{
		VerifyDisposition();
		UpdateReadlessInternal(previousValues);
	}

	internal void UpdateFromPreviousState(IFieldValueDictionary previousValues)
	{
		VerifyDisposition();
		UpdateReadlessInternal(previousValues);
	}

	private void UpdateReadlessInternal(IFieldValueDictionary previousValues)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		IMethodInstance first = EntityRuntime.Instance.FindUpdaterMethodInstances((IEntityInstance)(object)this, Entity).First;
		IDictionary<string, IField> fieldDictionary = ((View)(object)ViewDefinition).FieldDictionary;
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		if (previousValues != null)
		{
			foreach (IField value in fieldDictionary.Values)
			{
				dictionary[value.Name] = previousValues[Util.EscapeDotNotationPath(value.Name)];
			}
		}
		UpdateInternal(first, (IEntityInstance)(object)this, dictionary);
	}

	private void Update(bool compareHash)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		Pair<IMethodInstance, IMethodInstance> val = EntityRuntime.Instance.FindUpdaterMethodInstances((IEntityInstance)(object)this, Entity);
		IMethodInstance first = val.First;
		IMethodInstance second = val.Second;
		IEntityInstance instanceToUpdate = (IEntityInstance)(object)this;
		IDictionary<string, IField> fieldDictionary = ((View)(object)ViewDefinition).FieldDictionary;
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		if (compareHash)
		{
			IEntityInstance val2 = Entity.FindSpecific(GetIdentity(), ((IMetadataStruct)second).Name, LobSystemInstance, InstanceOperationMode);
			IFieldCollection fields = ((IFieldValueDictionary)val2).ViewDefinition.Fields;
			TypeDescriptorCollection typeDescriptorCollection = new TypeDescriptorCollection(fieldDictionary.Count);
			object[] array = new object[fieldDictionary.Count];
			int num = 0;
			foreach (IField item in (IEnumerable<IField>)fields)
			{
				if (fieldDictionary.ContainsKey(item.Name))
				{
					typeDescriptorCollection.Add(item.TypeDescriptor);
					array[num++] = ((IFieldValueDictionary)val2)[item];
				}
			}
			HashCode obj = new HashCode(FieldValueHelpers.CalculateHashCode(typeDescriptorCollection, array, ViewDefinition));
			if (!((object)base.InternalFieldValueDictionary.PreviousHash).Equals((object)obj))
			{
				throw new InvalidOperationException(Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractEntityInstance_UpdateConflictDetected"));
			}
			IFieldValueDictionaryInternal fieldValueDictionaryInternal = val2 as IFieldValueDictionaryInternal;
			IDictionary<string, IField> dictionary2 = new Dictionary<string, IField>();
			foreach (IField item2 in (IEnumerable<IField>)((IFieldValueDictionary)val2).ViewDefinition.Fields)
			{
				dictionary2.Add(item2.Name, item2);
			}
			foreach (IField value in fieldDictionary.Values)
			{
				string text = FieldValueHelpers.Escape(value.Name);
				dictionary[text] = ((IFieldValueDictionary)fieldValueDictionaryInternal)[text];
				if (value.TypeDescriptor.ContainsReadOnly)
				{
					if (!value.TypeDescriptor.IsReadOnly)
					{
						fieldValueDictionaryInternal.SetIgnoringReadOnly(dictionary2[text], this[value]);
					}
				}
				else
				{
					((IFieldValueDictionary)fieldValueDictionaryInternal)[text] = this[value];
				}
			}
			instanceToUpdate = val2;
		}
		UpdateInternal(first, instanceToUpdate, dictionary);
		base.InternalFieldValueDictionary.AcceptChangesAsOriginal();
	}

	private void UpdateInternal(IMethodInstance updater, IEntityInstance instanceToUpdate, IDictionary<string, object> preValues)
	{
		IParameterCollection nonReturnParameters = ((IMethodInternal)updater.GetMethod()).GetNonReturnParameters();
		object[] args = ((IMethodInternal)updater.GetMethod()).CreateDefaultParameterInstancesInternal(updater, nonReturnParameters);
		FillInFields(ref args, nonReturnParameters, (IFieldValueDictionary)(object)instanceToUpdate, preValues);
		EntityRuntime.Instance.ExecuteInternal((IDataClass)(object)Entity, LobSystemInstance, LobSystemInstance.GetLobSystem(), updater, updater.GetMethod(), nonReturnParameters, ref args, updater.GetFilters());
	}

	private static void FillInFields(ref object[] args, IParameterCollection parameters, IFieldValueDictionary fieldValues, IDictionary<string, object> preValues)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_098f: Unknown result type (might be due to invalid IL or missing references)
		IDictionary<string, Pair<ITypeDescriptor, ITypeDescriptor>> dictionary = new Dictionary<string, Pair<ITypeDescriptor, ITypeDescriptor>>();
		IDictionary<string, Pair<ITypeDescriptor, ITypeDescriptor>> dictionary2 = new Dictionary<string, Pair<ITypeDescriptor, ITypeDescriptor>>();
		foreach (IField item in (IEnumerable<IField>)fieldValues.ViewDefinition.Fields)
		{
			if (dictionary.ContainsKey(item.Name))
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs24"), item.Name, ((IMetadataStruct)((View)(object)fieldValues.ViewDefinition).MethodInstance).Name, ((IMetadataStruct)((View)(object)fieldValues.ViewDefinition).MethodInstance.GetMethod().GetDataClass()).Name, ((View)(object)fieldValues.ViewDefinition).MethodInstance.GetMethod().GetDataClass().Namespace), (IMetadataObject)(object)item.TypeDescriptor, "Name", ExceptionHelper.Instance);
			}
			dictionary[item.Name] = default(Pair<ITypeDescriptor, ITypeDescriptor>);
			dictionary2[item.Name] = default(Pair<ITypeDescriptor, ITypeDescriptor>);
		}
		foreach (IParameter item2 in (IEnumerable<IParameter>)parameters)
		{
			ITypeDescriptorCollection typeDescriptorsRecursive = ((ITypeDescriptorInternal)item2.GetRootTypeDescriptor()).GetTypeDescriptorsRecursive((ITypeDescriptor candidate) => (short)(candidate.Flags & 2) == 2);
			foreach (ITypeDescriptor item3 in (IEnumerable<ITypeDescriptor>)typeDescriptorsRecursive)
			{
				if (!dictionary.ContainsKey(((IMetadataStruct)item3).Name))
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_CreatorUpdaterMismatch"), ((IMetadataStruct)item3).Name, item3.GetParameter().GetMethod(), item3.GetParameter().GetMethod().GetDataClass()
						.Namespace, ((IMetadataStruct)item3.GetParameter().GetMethod().GetDataClass()).Name, "UpdaterField"), (IMetadataObject)(object)item3, "UpdaterField", ExceptionHelper.Instance);
					}
					Pair<ITypeDescriptor, ITypeDescriptor> val = dictionary[((IMetadataStruct)item3).Name];
					if (val.First == null && val.Second == null)
					{
						dictionary[((IMetadataStruct)item3).Name] = new Pair<ITypeDescriptor, ITypeDescriptor>(item2.GetRootTypeDescriptor(), item3);
						continue;
					}
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs25"), ((IMetadataStruct)item3).Name, item3.GetParameter().GetMethod(), item3.GetParameter().GetMethod().GetDataClass()
						.Namespace, ((IMetadataStruct)item3.GetParameter().GetMethod().GetDataClass()).Name, "UpdaterField"), (IMetadataObject)(object)item3, "UpdaterField", ExceptionHelper.Instance);
					}
					typeDescriptorsRecursive = ((ITypeDescriptorInternal)item2.GetRootTypeDescriptor()).GetTypeDescriptorsRecursive((ITypeDescriptor candidate) => (short)(candidate.Flags & 4) == 4);
					foreach (ITypeDescriptor item4 in (IEnumerable<ITypeDescriptor>)typeDescriptorsRecursive)
					{
						if (!dictionary.ContainsKey(((IMetadataStruct)item4).Name))
						{
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_CreatorUpdaterMismatch"), ((IMetadataStruct)item4).Name, item4.GetParameter().GetMethod(), item4.GetParameter().GetMethod().GetDataClass()
								.Namespace, ((IMetadataStruct)item4.GetParameter().GetMethod().GetDataClass()).Name, "PreUpdaterField"), (IMetadataObject)(object)item4, "PreUpdaterField", ExceptionHelper.Instance);
							}
							_ = dictionary2[((IMetadataStruct)item4).Name];
							dictionary2[((IMetadataStruct)item4).Name] = new Pair<ITypeDescriptor, ITypeDescriptor>(item2.GetRootTypeDescriptor(), item4);
						}
					}
					foreach (IField item5 in (IEnumerable<IField>)fieldValues.ViewDefinition.Fields)
					{
						if (dictionary.ContainsKey(item5.Name))
						{
							Pair<ITypeDescriptor, ITypeDescriptor> val2 = dictionary[item5.Name];
							if (val2.First != null && val2.Second != null)
							{
								ITypeDescriptor first = val2.First;
								ITypeDescriptor second = val2.Second;
								ITypeReflector typeReflector = second.GetParameter().TypeReflector;
								if (Util.AreTypesIncompatible(second, fieldValues[item5], typeReflector))
								{
									throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs27"), (fieldValues[item5] != null) ? fieldValues[item5] : "null", (fieldValues[item5] != null) ? fieldValues[item5].GetType().FullName : Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), typeReflector.GetDotNetType(second).FullName, ((IMetadataStruct)second).Name, ((IMetadataStruct)second.GetParameter()).Name, ((IMetadataStruct)second.GetParameter().GetMethod()).Name, ((IMetadataStruct)second.GetParameter().GetMethod().GetDataClass()).Name, second.GetParameter().GetMethod().GetDataClass()
										.Namespace));
									}
									if (((IMetadataStruct)first).Id == ((IMetadataStruct)second).Id)
									{
										args[first.GetParameter().OrdinalNumber] = RuleInterpretingTypeReflector.SetParameterRootValue(first, fieldValues[item5]);
									}
									else
									{
										typeReflector.Set(second, first, ref args[first.GetParameter().OrdinalNumber], fieldValues[item5]);
									}
								}
								else if (!item5.TypeDescriptor.IsReadOnly)
								{
									throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs26"), item5.Name, ((IMetadataStruct)((IReadOnlyCollection<IParameter>)(object)parameters)[0].GetMethod()).Name, ((IMetadataStruct)((IReadOnlyCollection<IParameter>)(object)parameters)[0].GetMethod().GetDataClass()).Name, ((IReadOnlyCollection<IParameter>)(object)parameters)[0].GetMethod().GetDataClass().Namespace, "Updater"));
								}
							}
							if (!dictionary2.ContainsKey(item5.Name))
							{
								continue;
							}
							Pair<ITypeDescriptor, ITypeDescriptor> val3 = dictionary2[item5.Name];
							if (val3.First != null && val3.Second != null)
							{
								ITypeDescriptor first2 = val3.First;
								ITypeDescriptor second2 = val3.Second;
								ITypeReflector typeReflector2 = second2.GetParameter().TypeReflector;
								if (Util.AreTypesIncompatible(second2, preValues[item5.Name], typeReflector2))
								{
									throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs27"), (preValues[item5.Name] != null) ? preValues[item5.Name] : "null", (preValues[item5.Name] != null) ? preValues[item5.Name].GetType().FullName : Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), ((IMetadataStruct)second2).Name, ((IMetadataStruct)second2.GetParameter()).Name, typeReflector2.GetDotNetType(second2).FullName, ((IMetadataStruct)second2).Name, ((IMetadataStruct)second2.GetParameter()).Name, ((IMetadataStruct)second2.GetParameter().GetMethod()).Name, ((IMetadataStruct)second2.GetParameter().GetMethod().GetDataClass()).Name, second2.GetParameter().GetMethod().GetDataClass()
										.Namespace));
									}
									if (((IMetadataStruct)first2).Id == ((IMetadataStruct)second2).Id)
									{
										args[first2.GetParameter().OrdinalNumber] = RuleInterpretingTypeReflector.SetParameterRootValue(first2, preValues[item5.Name]);
									}
									else
									{
										typeReflector2.Set(second2, first2, ref args[first2.GetParameter().OrdinalNumber], preValues[item5.Name]);
									}
								}
								else
								{
									if (!item5.TypeDescriptor.ContainsIdentifier)
									{
										continue;
									}
									bool flag = true;
									ITypeDescriptorCollection typeDescriptorsWithIdentifiers = (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(item5.TypeDescriptor);
									foreach (ITypeDescriptor item6 in (IEnumerable<ITypeDescriptor>)typeDescriptorsWithIdentifiers)
									{
										if (!item6.IsAssociationSet && !item6.IsReadOnly)
										{
											flag = false;
											break;
										}
									}
									if (!flag)
									{
										throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs28"), item5.Name, ((IMetadataStruct)((IReadOnlyCollection<IParameter>)(object)parameters)[0].GetMethod()).Name, ((IMetadataStruct)((IReadOnlyCollection<IParameter>)(object)parameters)[0].GetMethod().GetDataClass()).Name, ((IReadOnlyCollection<IParameter>)(object)parameters)[0].GetMethod().GetDataClass().Namespace));
									}
								}
							}
						}

						public override IStreamableField GetStreamableField(string streamAccessorName)
						{
							VerifyDisposition();
							if (streamAccessorName == null)
							{
								throw new ArgumentNullException("streamAccessorName");
							}
							IMethodInstance methodInstance = base.DataClass.GetMethodInstance(streamAccessorName, (MethodInstanceType)16);
							return (IStreamableField)(object)new StreamableField(methodInstance, (IEntityInstance)(object)this);
						}

						protected virtual DataRow EntityAsDataRow(DataTable tableToAddRowTo, bool formattedFields)
						{
							VerifyDisposition();
							if (tableToAddRowTo == null)
							{
								throw new ArgumentNullException("tableToAddRowTo");
							}
							DataTable dataTableForm = sharedEntityState.DataTableForm;
							DataColumnCollection columns = tableToAddRowTo.Columns;
							DataColumnCollection columns2 = dataTableForm.Columns;
							if (columns != null && columns2 != null && Math.Abs(columns.Count - columns2.Count) > 1)
							{
								throw new ArgumentException(Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractEntityInstance_cs10"), "tableToAddRowTo");
							}
							DataRow dataRow = tableToAddRowTo.NewRow();
							foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)sharedEntityState.ChildTypeDescriptors)
							{
								object obj = (formattedFields ? GetFormatted(Util.EscapeDotNotationPath(((IMetadataStruct)item).Name)) : this[Util.EscapeDotNotationPath(((IMetadataStruct)item).Name)]);
								try
								{
									dataRow[((IMetadataStruct)item).Name] = ((obj != null) ? obj : DBNull.Value);
								}
								catch (Exception innerException)
								{
									if (!columns.Contains(((IMetadataStruct)item).Name) || !columns2.Contains(((IMetadataStruct)item).Name) || !columns2[((IMetadataStruct)item).Name].DataType.Equals(columns[((IMetadataStruct)item).Name].DataType))
									{
										throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs29"), new object[1] { ((IMetadataStruct)item).Name }), "tableToAddRowTo", innerException);
									}
									throw;
								}
							}
							if (columns != null && columns2 != null && columns.Count - columns2.Count == 1)
							{
								object[] subIdentifiers = GetIdentity().GetIdentifierValues();
								try
								{
									dataRow["BdcIdentity"] = EntityInstanceIdEncoder.EncodeEntityInstanceId(subIdentifiers);
								}
								catch (Exception innerException2)
								{
									if (!columns.Contains("BdcIdentity"))
									{
										throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs29"), new object[1] { "BdcIdentity" }), "tableToAddRowTo", innerException2);
									}
									throw;
								}
							}
							tableToAddRowTo.Rows.Add(dataRow);
							return dataRow;
						}

						private DataTable GetEntityAsDataTable(bool format)
						{
							DataTable dataTableForm = sharedEntityState.DataTableForm;
							DataTable dataTable = dataTableForm.Clone();
							dataTable.Columns.Add(new DataColumn("BdcIdentity", typeof(string)));
							EntityAsDataRow(dataTable, format);
							return dataTable;
						}

						internal void ClearIdentifierValuesCache()
						{
							identifierValues = null;
						}

						[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Input xml is null or empty")]
						[ClientCallable]
						public override void FromXml(string xml)
						{
							GetIdentity();
							base.FromXml(xml);
						}
					}
