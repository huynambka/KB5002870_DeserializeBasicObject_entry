using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class AbstractEntityInstance : AbstractInstance, IEntityInstance, IInstance
{
	private object[] identifierValues;

	private SharedEntityState sharedEntityState;

	public Entity Entity => (Entity)base.DataClass;

	public virtual DataTable EntityAsDataTable => GetEntityAsDataTable(format: false);

	public virtual DataTable EntityAsFormattedDataTable => GetEntityAsDataTable(format: true);

	protected virtual SharedEntityState SharedEntityState => sharedEntityState;

	public AbstractEntityInstance(Entity entity, TypeDescriptor rootTypeDescriptor, object adapterObject, LobSystemInstance lobSystemInstance)
		: base(entity, rootTypeDescriptor, adapterObject)
	{
		identifierValues = null;
		sharedEntityState = new SharedEntityState(entity, rootTypeDescriptor, lobSystemInstance);
	}

	internal AbstractEntityInstance(SharedEntityState sharedEntityState, object adapterObject)
		: base(sharedEntityState, adapterObject)
	{
		identifierValues = null;
		this.sharedEntityState = sharedEntityState;
	}

	public AbstractEntityInstance(MethodInstance methodInstance, object[] identifierValues, LobSystemInstance lobSystemInstance)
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
		Entity entity = methodInstance.GetMethod().GetDataClass() as Entity;
		if (methodInstance is Association association)
		{
			entity = association.GetDestination();
		}
		if (entity == null)
		{
			throw new ArgumentException("methodInstance");
		}
		sharedEntityState = new SharedEntityState(entity, base.TypeDescriptor, lobSystemInstance);
		object instance = base.AdapterObject;
		ITypeReflector typeReflector = base.TypeDescriptor.GetParameter().TypeReflector;
		foreach (TypeDescriptor typeDescriptorsWithIdentifier in base.TypeDescriptor.GetTypeDescriptorsWithIdentifiers())
		{
			Identifier identifier = typeDescriptorsWithIdentifier.GetIdentifier();
			if (identifier.GetEntity().Id == entity.Id)
			{
				typeReflector.Set(typeDescriptorsWithIdentifier, base.TypeDescriptor, ref instance, identifierValues[identifier.OrdinalNumber]);
			}
		}
	}

	public object GetFormatted(Field field)
	{
		if (field == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8565), new object[1] { "field" }));
		}
		if (field.Name == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8566), new object[1] { "field" }));
		}
		return GetFormatted(field.Name);
	}

	public object GetFormatted(string fieldName)
	{
		if (fieldName == null)
		{
			throw new ArgumentNullException("fieldName");
		}
		IDictionary<string, TypeDescriptorCollection> memberTypeDescriptorDictionary = SharedEntityState.MemberTypeDescriptorDictionary;
		IDictionary<string, object> memberRendererDictionary = SharedEntityState.MemberRendererDictionary;
		TypeDescriptorCollection value = null;
		object value2 = null;
		if (memberTypeDescriptorDictionary != null && memberRendererDictionary != null)
		{
			memberRendererDictionary.TryGetValue(fieldName, out value2);
			memberTypeDescriptorDictionary.TryGetValue(fieldName, out value);
		}
		checked
		{
			if (value2 != null && value != null && value.Count > 1)
			{
				try
				{
					object instance = SharedEntityState.RootTypeDescriptorParameter.TypeReflector.Get(value[0], SharedEntityState.RootTypeDescriptor, base.AdapterObject);
					object[] array = new object[value.Count - 1];
					for (int i = 1; i < value.Count; i++)
					{
						array[i - 1] = SharedEntityState.RootTypeDescriptorParameter.TypeReflector.Get(value[i], value[0], instance);
						if (array[i - 1] == null)
						{
							array[i - 1] = string.Empty;
						}
					}
					string text = value2 as string;
					MethodInfo methodInfo = value2 as MethodInfo;
					if (text != null)
					{
						return string.Format(CultureInfo.CurrentCulture, text, array);
					}
					if (methodInfo != null)
					{
						return methodInfo.Invoke(null, new object[1] { array });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(930114682u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Exception during complex format rendering: " + ex.ToString());
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8660), new object[2] { fieldName, ex.Message }), ex);
				}
			}
			return base[fieldName];
		}
	}

	public virtual IList<object> GetIdentifierValues()
	{
		if (identifierValues == null)
		{
			identifierValues = new object[Entity.GetIdentifierCount()];
			IEnumerator<TypeDescriptor> targetEntityIdentifierTypeDescriptors = sharedEntityState.TargetEntityIdentifierTypeDescriptors;
			int num = 0;
			num = 0;
			while (targetEntityIdentifierTypeDescriptors.MoveNext())
			{
				object obj = base.TypeDescriptor.GetParameter().TypeReflector.Get(targetEntityIdentifierTypeDescriptors.Current, base.TypeDescriptor, base.AdapterObject);
				identifierValues[targetEntityIdentifierTypeDescriptors.Current.GetIdentifier().OrdinalNumber] = obj;
				num = checked(num + 1);
			}
			if (num != identifierValues.Length)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8857), new object[1] { Entity.Name }), SharedEntityState.RootTypeDescriptor, "IdentifierId");
			}
		}
		IList<object> list = new List<object>(identifierValues.Length);
		object[] array = identifierValues;
		foreach (object item in array)
		{
			list.Add(item);
		}
		return list;
	}

	public virtual DataRow EntityAsDataRow(DataTable tableToAddRowTo)
	{
		return EntityAsDataRow(tableToAddRowTo, formattedFields: false);
	}

	public virtual DataRow EntityAsFormattedDataRow(DataTable tableToAddRowTo)
	{
		return EntityAsDataRow(tableToAddRowTo, formattedFields: true);
	}

	public virtual IEntityInstance GetView(string viewName)
	{
		NamedMethodInstanceDictionary viewAccessorMethodInstances = Entity.GetViewAccessorMethodInstances();
		if (viewAccessorMethodInstances.ContainsKey(viewName))
		{
			object obj = null;
			IEntityInstance result = null;
			try
			{
				obj = Execute(viewAccessorMethodInstances[viewName], sharedEntityState.LobSystemInstance);
				if (obj is IEntityInstanceEnumerator)
				{
					IEntityInstanceEnumerator entityInstanceEnumerator = (IEntityInstanceEnumerator)obj;
					if (!entityInstanceEnumerator.MoveNext())
					{
						throw new ObjectNotFoundException(StringResourceManager.GetString((LocStringId)8859));
					}
					result = entityInstanceEnumerator.Current;
					if (entityInstanceEnumerator.MoveNext())
					{
						throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8858));
					}
				}
				else
				{
					if (!(obj is IEntityInstance))
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8860), new object[1] { viewAccessorMethodInstances[viewName].Id }), viewAccessorMethodInstances[viewName], "MethodInstanceType");
					}
					result = (IEntityInstance)obj;
				}
			}
			finally
			{
				if (obj != null && obj is IEntityInstanceEnumerator)
				{
					((IEntityInstanceEnumerator)obj).Close();
				}
			}
			return result;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8861), new object[2] { viewName, Entity.Name }), "viewName");
	}

	public virtual IEntityInstanceEnumerator GetAssociatedInstances(string associationName)
	{
		Association byName = Association.GetByName(associationName, Entity.GetLobSystem());
		return GetAssociatedInstances(byName);
	}

	public virtual IEntityInstanceEnumerator GetAssociatedInstances(Association association)
	{
		if (association == null)
		{
			throw new ArgumentNullException("association");
		}
		Entity entity = (Entity)association.GetMethod().GetDataClass();
		EntityInstanceCollection entityInstanceCollection = new EntityInstanceCollection();
		entityInstanceCollection.Add(this);
		return entity.FindAssociated(entityInstanceCollection, association, sharedEntityState.LobSystemInstance);
	}

	public virtual IEntityInstanceEnumerator GetAssociatedInstances(Association association, FilterCollection filters)
	{
		if (association == null)
		{
			throw new ArgumentNullException("association");
		}
		if (filters == null)
		{
			throw new ArgumentNullException("filters");
		}
		Entity entity = (Entity)association.GetMethod().GetDataClass();
		EntityInstanceCollection entityInstanceCollection = new EntityInstanceCollection();
		entityInstanceCollection.Add(this);
		return entity.FindAssociated(entityInstanceCollection, association, filters, sharedEntityState.LobSystemInstance);
	}

	public string GetActionUrl(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Action action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		NamedActionParameterDictionary actionParameters = action.GetActionParameters();
		if (actionParameters.Count > 0)
		{
			Entity entity = action.GetEntity();
			object[] array = new object[actionParameters.Count];
			Microsoft.Office.Server.ApplicationRegistry.MetadataModel.View specificFinderView = entity.GetSpecificFinderView();
			IList<object> list = GetIdentifierValues();
			foreach (Field field in specificFinderView.Fields)
			{
				TypeDescriptor typeDescriptor = field.TypeDescriptor;
				if (actionParameters.ContainsKey(typeDescriptor.Name) && typeDescriptor.IsIdentifierSet)
				{
					object obj = list[typeDescriptor.GetIdentifier().OrdinalNumber];
					if (obj != null)
					{
						array[actionParameters[typeDescriptor.Name].Index] = HttpUtility.UrlEncode(obj.ToString());
					}
					actionParameters.Remove(typeDescriptor.Name);
				}
				else
				{
					if (!typeDescriptor.ContainsIdentifier)
					{
						continue;
					}
					TypeDescriptorCollection typeDescriptorsWithIdentifiers = typeDescriptor.GetTypeDescriptorsWithIdentifiers();
					foreach (TypeDescriptor item in typeDescriptorsWithIdentifiers)
					{
						if (item.GetIdentifier().GetEntity().Id == entity.Id && actionParameters.ContainsKey(item.Name))
						{
							object obj2 = list[item.GetIdentifier().OrdinalNumber];
							if (obj2 != null)
							{
								array[actionParameters[item.Name].Index] = HttpUtility.UrlEncode(obj2.ToString());
							}
							actionParameters.Remove(item.Name);
						}
					}
				}
			}
			IList<object> list2 = GetIdentifierValues();
			foreach (ActionParameter value in actionParameters.Values)
			{
				object obj3 = null;
				NamedPropertyDictionary properties = value.GetProperties();
				if (properties.ContainsKey("IdOrdinal"))
				{
					obj3 = properties["IdOrdinal"];
				}
				if (obj3 != null && obj3 is byte)
				{
					object obj4 = list2[(byte)obj3];
					if (obj4 != null)
					{
						array[value.Index] = HttpUtility.UrlEncode(obj4.ToString());
					}
				}
				else
				{
					object obj5 = this[value.Name];
					if (obj5 != null)
					{
						array[value.Index] = HttpUtility.UrlEncode(obj5.ToString());
					}
				}
			}
			return string.Format(CultureInfo.CurrentCulture, action.Url, array);
		}
		return action.Url;
	}

	public override object Execute(MethodInstance methodInstanceToExecute, LobSystemInstance lobSystemInstance)
	{
		PortalLog.EnterFunctionTag(925987690u, ULSCat.msoulscat_abstractentityinstance_cs, "AbstractEntityInstance.Execute");
		if (methodInstanceToExecute == null)
		{
			throw new ArgumentNullException("methodInstanceToExecute");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		LobSystem lobSystem = lobSystemInstance.GetLobSystem();
		if (lobSystem.Id != base.DataClass.GetLobSystem().Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8862), "lobSystemInstance");
		}
		Method method = methodInstanceToExecute.GetMethod();
		if (method.GetDataClass().Id != base.DataClass.Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8863), "methodInstanceToExecute");
		}
		ParameterCollection inputParameters = method.GetInputParameters();
		object[] overrideArgs = method.CreateDefaultParameterInstancesInternal(methodInstanceToExecute, inputParameters);
		object result = ExecuteInternal(lobSystemInstance, lobSystem, methodInstanceToExecute, method, inputParameters, ref overrideArgs);
		PortalLog.LeaveFunctionTag(925987691u, ULSCat.msoulscat_abstractentityinstance_cs, "AbstractEntityInstance.Execute");
		return result;
	}

	public override object Execute(MethodInstance methodInstanceToExecute, LobSystemInstance lobSystemInstance, ref object[] overrideArgs)
	{
		PortalLog.EnterFunctionTag(925987692u, ULSCat.msoulscat_abstractentityinstance_cs, "AbstractEntityInstance.Execute");
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (methodInstanceToExecute == null)
		{
			throw new ArgumentNullException("methodInstanceToExecute");
		}
		LobSystem lobSystem = lobSystemInstance.GetLobSystem();
		if (lobSystem.Id != base.DataClass.GetLobSystem().Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8862), "lobSystemInstance");
		}
		Method method = methodInstanceToExecute.GetMethod();
		if (method.GetDataClass().Id != base.DataClass.Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8863), "methodInstanceToExecute");
		}
		ParameterCollection inputParameters = method.GetInputParameters();
		if (overrideArgs.Length != inputParameters.Count)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8864), "overrideArgs");
		}
		object result = ExecuteInternal(lobSystemInstance, lobSystem, methodInstanceToExecute, method, inputParameters, ref overrideArgs);
		PortalLog.LeaveFunctionTag(925987693u, ULSCat.msoulscat_abstractentityinstance_cs, "AbstractEntityInstance.Execute");
		return result;
	}

	internal virtual object ExecuteInternal(LobSystemInstance lobSystemInstance, LobSystem lobSystem, MethodInstance methodInstanceToExecute, Method methodToExecute, ParameterCollection parameters, ref object[] overrideArgs)
	{
		int num = 0;
		IList<object> list = GetIdentifierValues();
		if (list.Count == 0 && methodToExecute.GetDataClass() is Entity entity && entity.GetIdentifierCount() == 0)
		{
			throw new MetadataException(StringResourceManager.GetString((LocStringId)8865), typeof(Entity));
		}
		num = 0;
		int num2 = 0;
		checked
		{
			foreach (Parameter parameter in parameters)
			{
				if (parameter.Direction == DirectionType.In || parameter.Direction == DirectionType.InOut)
				{
					TypeDescriptor typeDescriptor = parameter.GetRootTypeDescriptor();
					if (parameter.GetRootTypeDescriptor().ContainsIdentifier)
					{
						TypeDescriptorCollection typeDescriptorsWithIdentifiers = typeDescriptor.GetTypeDescriptorsWithIdentifiers();
						foreach (TypeDescriptor item in typeDescriptorsWithIdentifiers)
						{
							Identifier identifier = item.GetIdentifier();
							if (identifier.GetEntity().Id == Entity.Id)
							{
								object obj = list[identifier.OrdinalNumber];
								Type dotNetType = parameter.TypeReflector.GetDotNetType(item);
								if (obj == null || !dotNetType.IsAssignableFrom(obj.GetType()) || (obj == null && typeof(ValueType).IsAssignableFrom(dotNetType)) || (obj == null && dotNetType.IsGenericType && dotNetType.GetGenericTypeDefinition().FullName.Equals("System.Nullable`1")))
								{
									throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8623), new object[3]
									{
										obj,
										(obj != null) ? obj.GetType().FullName : "",
										dotNetType.FullName
									}));
								}
								parameter.TypeReflector.Set(item, typeDescriptor, ref overrideArgs[num], obj);
								num2++;
							}
						}
					}
				}
				num++;
			}
		}
		if (num2 % list.Count != 0 || num2 == 0)
		{
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8866), new object[1] { methodInstanceToExecute.Name }), typeof(Identifier));
		}
		return Entity.ExecuteInternal(lobSystemInstance, lobSystem, methodInstanceToExecute, methodToExecute, parameters, ref overrideArgs);
	}

	protected virtual DataRow EntityAsDataRow(DataTable tableToAddRowTo, bool formattedFields)
	{
		if (tableToAddRowTo == null)
		{
			throw new ArgumentNullException("tableToAddRowTo");
		}
		DataTable dataTableForm = sharedEntityState.DataTableForm;
		DataColumnCollection columns = tableToAddRowTo.Columns;
		DataColumnCollection columns2 = dataTableForm.Columns;
		checked
		{
			if (columns != null && columns2 != null && Math.Abs(columns.Count - columns2.Count) > 1)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8867), "tableToAddRowTo");
			}
			DataRow dataRow = tableToAddRowTo.NewRow();
			foreach (TypeDescriptor childTypeDescriptor in sharedEntityState.ChildTypeDescriptors)
			{
				object obj = (formattedFields ? GetFormatted(childTypeDescriptor.Name) : this[childTypeDescriptor.Name]);
				try
				{
					dataRow[childTypeDescriptor.Name] = ((obj != null) ? obj : DBNull.Value);
				}
				catch (Exception innerException)
				{
					if (!columns.Contains(childTypeDescriptor.Name) || !columns2.Contains(childTypeDescriptor.Name) || !columns2[childTypeDescriptor.Name].DataType.Equals(columns[childTypeDescriptor.Name].DataType))
					{
						throw new ArgumentException("The supplied table is incompatible with the schema of this Entity: column '" + childTypeDescriptor.Name + "' differs by type", "tableToAddRowTo", innerException);
					}
					throw;
				}
			}
			if (columns != null && columns2 != null && columns.Count - columns2.Count == 1)
			{
				IList<object> list = GetIdentifierValues();
				object[] array = new object[list.Count];
				list.CopyTo(array, 0);
				try
				{
					dataRow["__serializedId"] = EntityInstanceIdEncoder.EncodeEntityInstanceId(array);
				}
				catch (Exception innerException2)
				{
					if (!columns.Contains("__serializedId"))
					{
						throw new ArgumentException("The supplied table is incompatible with the schema of this Entity", "tableToAddRowTo", innerException2);
					}
					throw;
				}
			}
			tableToAddRowTo.Rows.Add(dataRow);
			return dataRow;
		}
	}

	private DataTable GetEntityAsDataTable(bool format)
	{
		DataTable dataTableForm = sharedEntityState.DataTableForm;
		DataTable dataTable = dataTableForm.Clone();
		EntityAsDataRow(dataTable, format);
		return dataTable;
	}
}
