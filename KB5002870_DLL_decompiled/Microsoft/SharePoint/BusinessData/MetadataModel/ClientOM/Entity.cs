using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;

[ClientCallableType(ServerTypeId = "493FB354-E4A4-4577-B7F4-64BB868C128E", FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class Entity
{
	private IEntity m_entity;

	internal string CanonicalId => BCSObjectFactory.GetEntityCanonicalId(m_entity);

	[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallable]
	internal string Name => ((IMetadataStruct)m_entity).Name;

	[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallable]
	internal string Namespace => ((IDataClass)m_entity).Namespace;

	[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.MinValue, Value = 0)]
	[ClientCallable]
	internal long EstimatedInstanceCount => m_entity.EstimatedInstanceCount;

	internal Entity(IEntity entity)
	{
		m_entity = entity;
	}

	private AbstractEntityInstanceCollection BuildEntityInstanceCollection(IEntityInstanceEnumerator entityInstances)
	{
		AbstractEntityInstanceCollection abstractEntityInstanceCollection = new AbstractEntityInstanceCollection();
		while (((IEnumerator)entityInstances).MoveNext())
		{
			if (((IEnumerator<IEntityInstance>)entityInstances).Current is AbstractEntityInstance t)
			{
				abstractEntityInstanceCollection.Add((IEntityInstance)(object)t);
			}
		}
		return abstractEntityInstanceCollection;
	}

	[ClientCallable]
	internal IdentifierCollection GetIdentifiers()
	{
		IIdentifierCollection identifiers = m_entity.GetIdentifiers();
		IdentifierCollection identifierCollection = new IdentifierCollection(((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count);
		foreach (IIdentifier item in (IEnumerable<IIdentifier>)identifiers)
		{
			identifierCollection.Add((IIdentifier)(object)new Identifier(item));
		}
		return identifierCollection;
	}

	[ClientCallable]
	internal int GetIdentifierCount()
	{
		return m_entity.GetIdentifierCount();
	}

	[ClientCallable]
	internal LobSystem GetLobSystem()
	{
		return new LobSystem(((IDataClass)m_entity).GetLobSystem());
	}

	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "View with the given method instance name cannot be found.")]
	[ClientCallable]
	internal View GetCreatorView([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string methodInstanceName)
	{
		return m_entity.GetCreatorView(methodInstanceName) as View;
	}

	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "View with the given method name cannot be found.")]
	[ClientCallable]
	internal View GetUpdaterView([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string updaterName)
	{
		return m_entity.GetUpdaterView(updaterName) as View;
	}

	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "View with the given method name cannot be found.")]
	[ClientCallable]
	internal View GetFinderView([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string methodInstanceName)
	{
		return m_entity.GetFinderView(methodInstanceName) as View;
	}

	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "View with the given method name cannot be found.")]
	[ClientCallable]
	internal View GetSpecificFinderView([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string specificFinderName)
	{
		return m_entity.GetSpecificFinderView(specificFinderName) as View;
	}

	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "Default specific finder cannot be found.")]
	[ClientCallable]
	internal View GetDefaultSpecificFinderView()
	{
		return m_entity.GetDefaultSpecificFinderView() as View;
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to read an external item.")]
	[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "An external item with the given identity does not exist.")]
	[ClientCallableMethod]
	internal AbstractEntityInstance FindSpecificDefault([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] Identity identity, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if ((int)((ILobSystemStruct)((ILobSystemInstance)lobSystemInstance).GetLobSystem()).SystemType == 9)
		{
			throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
		}
		try
		{
			return m_entity.FindSpecific(identity, (ILobSystemInstance)(object)lobSystemInstance) as AbstractEntityInstance;
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(((IDataClass)m_entity).Catalog, ex.Message);
			throw;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to read an external item.")]
	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "There is no specific finder available with the given name.")]
	[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "An external item with the given identity does not exist.")]
	[ClientCallableMethod]
	internal AbstractEntityInstance FindSpecific([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] Identity identity, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotEmpty)] string specificFinderName, [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if ((int)((ILobSystemStruct)((ILobSystemInstance)lobSystemInstance).GetLobSystem()).SystemType == 9)
		{
			throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
		}
		try
		{
			return m_entity.FindSpecific(identity, specificFinderName, (ILobSystemInstance)(object)lobSystemInstance) as AbstractEntityInstance;
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(((IDataClass)m_entity).Catalog, ex.Message);
			throw;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to read an external item.")]
	[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "An external item with the given id does not exist.")]
	[ClientCallableMethod]
	internal AbstractEntityInstance FindSpecificDefaultByBdcId([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string bdcIdentity, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		if (string.IsNullOrEmpty(bdcIdentity))
		{
			throw new ArgumentNullException("bdcIdentity");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if ((int)((ILobSystemStruct)((ILobSystemInstance)lobSystemInstance).GetLobSystem()).SystemType == 9)
		{
			throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
		}
		object[] array = EntityInstanceIdEncoder.DecodeEntityInstanceId(bdcIdentity);
		Identity identity = new Identity(array);
		return FindSpecificDefault(identity, lobSystemInstance);
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to read an external item.")]
	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "There is no specific finder available with the given name.")]
	[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "An external item with the given id does not exist.")]
	[ClientCallableMethod]
	internal AbstractEntityInstance FindSpecificByBdcId([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string bdcIdentity, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.NotEmpty)] string specificFinderName, [ClientCallableConstraint(FixedId = "5", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if ((int)((ILobSystemStruct)((ILobSystemInstance)lobSystemInstance).GetLobSystem()).SystemType == 9)
		{
			throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
		}
		if (string.IsNullOrEmpty(bdcIdentity))
		{
			throw new ArgumentNullException("bdcIdentity");
		}
		object[] array = EntityInstanceIdEncoder.DecodeEntityInstanceId(bdcIdentity);
		Identity identity = new Identity(array);
		return FindSpecific(identity, specificFinderName, lobSystemInstance);
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to read an external item.")]
	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "There is no finder available with the given name.")]
	[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "External item with the given finder does not exist.")]
	[ClientCallableMethod]
	internal AbstractEntityInstanceCollection FindFiltered([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FilterCollection filterList, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotEmpty)] string nameOfFinder, [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		if (filterList == null)
		{
			throw new ArgumentNullException("filterList");
		}
		if (string.IsNullOrEmpty(nameOfFinder))
		{
			throw new ArgumentNullException("nameOfFinder");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if ((int)((ILobSystemStruct)((ILobSystemInstance)lobSystemInstance).GetLobSystem()).SystemType == 9)
		{
			throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
		}
		AbstractEntityInstanceCollection abstractEntityInstanceCollection = null;
		try
		{
			IEntityInstanceEnumerator val = m_entity.FindFiltered(filterList.BaseFilterCollection, nameOfFinder, (ILobSystemInstance)(object)lobSystemInstance);
			try
			{
				return BuildEntityInstanceCollection(val);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(((IDataClass)m_entity).Catalog, ex.Message);
			throw;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to read an external item.")]
	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "There is no association available with the given name.")]
	[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "External item with the given inputs does not exist.")]
	[ClientCallableMethod]
	internal AbstractEntityInstanceCollection FindAssociated([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] AbstractEntityInstance entityInstance, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotEmpty)] string associationName, [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.NotNull)] Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FilterCollection filterList, [ClientCallableConstraint(FixedId = "5", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		if (string.IsNullOrEmpty(associationName))
		{
			throw new ArgumentNullException("associationName");
		}
		if (filterList == null)
		{
			throw new ArgumentNullException("filterList");
		}
		if (entityInstance == null)
		{
			throw new ArgumentNullException("entityInstance");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if ((int)((ILobSystemStruct)((ILobSystemInstance)lobSystemInstance).GetLobSystem()).SystemType == 9)
		{
			throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
		}
		AbstractEntityInstanceCollection abstractEntityInstanceCollection = null;
		try
		{
			IAssociation val = (IAssociation)((IDataClass)m_entity).GetMethodInstance(associationName, (MethodInstanceType)13);
			EntityInstanceCollection val2 = new EntityInstanceCollection();
			((List<IEntityInstance>)(object)val2).Add((IEntityInstance)(object)entityInstance);
			IEntityInstanceEnumerator val3 = m_entity.FindAssociated(val2, val, filterList.BaseFilterCollection, (ILobSystemInstance)(object)lobSystemInstance);
			try
			{
				return BuildEntityInstanceCollection(val3);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(((IDataClass)m_entity).Catalog, ex.Message);
			throw;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "Method Instance with the given method instance name cannot be found.")]
	[ClientCallableMethod]
	internal Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FilterCollection GetFilters([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string methodInstanceName)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(methodInstanceName))
		{
			throw new ArgumentNullException("methodInstanceName");
		}
		INamedMethodInstanceDictionary methodInstances = ((IDataClass)m_entity).GetMethodInstances();
		if (!((IReadOnlyDictionary<string, IMethodInstance>)(object)methodInstances).ContainsKey(methodInstanceName))
		{
			throw new MetadataObjectNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "MethodInstanceNameNotFound"));
		}
		IMethodInstance val = ((IReadOnlyDictionary<string, IMethodInstance>)(object)methodInstances)[methodInstanceName];
		IFilterCollection filters = val.GetFilters();
		return new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FilterCollection(filters);
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to read an external item.")]
	[ClientCallableExceptionConstraint(FixedId = "argexception", ErrorType = typeof(ArgumentException), Condition = "Set of parameters provided do not exactly match what is defined by the metadata or execution result produces a collection as per BDC model but not enumerable")]
	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "There is no method instance available with the given name.")]
	[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "An external item with the given input does not exist.")]
	[ClientCallableMethod]
	internal MethodExecutionResult Execute([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string methodInstanceName, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance, object[] inputParams)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected O, but got Unknown
		if (string.IsNullOrEmpty(methodInstanceName))
		{
			throw new ArgumentNullException("methodInstanceName");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if ((int)((ILobSystemStruct)((ILobSystemInstance)lobSystemInstance).GetLobSystem()).SystemType == 9)
		{
			throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
		}
		ReturnParameterCollection returnParameterCollection = new ReturnParameterCollection();
		try
		{
			IMethodInstance methodInstance = ((IDataClass)m_entity).GetMethodInstance(methodInstanceName, (MethodInstanceType)4);
			ITypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
			IParameter val = null;
			if (returnTypeDescriptor != null)
			{
				val = returnTypeDescriptor.GetParameter();
			}
			object[] array = null;
			int num = (methodInstance.HasReturnTypeDescriptor ? 1 : 0);
			if (inputParams != null)
			{
				array = new object[inputParams.Length + num];
				Array.Copy(inputParams, array, inputParams.Length);
			}
			else if (num > 0)
			{
				array = new object[1];
			}
			((IDataClass)m_entity).Execute(methodInstance, (ILobSystemInstance)(object)lobSystemInstance, ref array);
			object obj = null;
			if (val != null)
			{
				obj = array[val.OrdinalNumber];
			}
			if (obj != null && returnTypeDescriptor != null)
			{
				View view = new View(methodInstance);
				if (returnTypeDescriptor.IsCollection)
				{
					IEnumerator enumerator = ((!(obj is IEnumerable enumerable)) ? (obj as IEnumerator) : enumerable.GetEnumerator());
					if (enumerator == null)
					{
						throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "MethodExecuteError"));
					}
					try
					{
						while (enumerator.MoveNext())
						{
							FieldValueDictionary t = new FieldValueDictionary(view, enumerator.Current, null);
							returnParameterCollection.Add(t);
						}
					}
					finally
					{
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
					}
				}
				else
				{
					FieldValueDictionary fieldValueDictionary = null;
					if (returnTypeDescriptor.IsLeaf())
					{
						DynamicType val2 = new DynamicType();
						string text = ((!string.IsNullOrEmpty(returnTypeDescriptor.LobName)) ? returnTypeDescriptor.LobName : ((IMetadataStruct)returnTypeDescriptor).Name);
						val2.Add(text, obj);
						List<string> list = new List<string>(1);
						list.Add(text);
						fieldValueDictionary = new FieldValueDictionary(view, list, val2);
					}
					else
					{
						fieldValueDictionary = new FieldValueDictionary(view, obj, null);
					}
					returnParameterCollection.Add(fieldValueDictionary);
				}
			}
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(((IDataClass)m_entity).Catalog, ex.Message);
			throw;
		}
		return new MethodExecutionResult(returnParameterCollection);
	}

	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "There is no association available with the given name.")]
	[ClientCallableMethod]
	internal View GetAssociationView([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string associationName)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if (string.IsNullOrEmpty(associationName))
		{
			throw new ArgumentNullException("associationName");
		}
		IAssociation val = (IAssociation)((IDataClass)m_entity).GetMethodInstance(associationName, (MethodInstanceType)13);
		return m_entity.GetAssociationView(val) as View;
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to create an external item.")]
	[ClientCallableExceptionConstraint(FixedId = "invalidmetadata", ErrorType = typeof(InvalidMetadataObjectException), Condition = "The create method does not have a return value. A proper Identity object must be supplied for create function.")]
	[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Creator MethodInstances may not return collections.")]
	[ClientCallableMethod(ReturnObjectIdentity = true)]
	internal Identity Create([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] FieldValueDictionary fieldValues, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if ((int)((ILobSystemStruct)((ILobSystemInstance)lobSystemInstance).GetLobSystem()).SystemType == 9)
		{
			throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
		}
		try
		{
			return m_entity.Create((IFieldValueDictionary)(object)fieldValues, (ILobSystemInstance)(object)lobSystemInstance);
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(((IDataClass)m_entity).Catalog, ex.Message);
			throw;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to create a subscription.")]
	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null")]
	[ClientCallableExceptionConstraint(FixedId = "unauthorizedaccess", ErrorType = typeof(UnauthorizedAccessException), Condition = "User does not have permissions to create a subscription.")]
	[ClientCallableMethod]
	internal Subscription Subscribe(EntityEventType_Client eventType, [ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] NotificationCallback notificationCallback, string onBehalfOfUser, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotEmpty)] string subscriberName, [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if ((int)((ILobSystemStruct)((ILobSystemInstance)lobSystemInstance).GetLobSystem()).SystemType == 9)
		{
			throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
		}
		EntityExtension val = new EntityExtension(m_entity);
		try
		{
			EntityEventType val2 = (EntityEventType)eventType;
			return val.Subscribe(val2, notificationCallback, onBehalfOfUser, subscriberName, (ILobSystemInstance)(object)lobSystemInstance);
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(((IDataClass)m_entity).Catalog, ex.Message);
			throw;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to unsubscribe.")]
	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null")]
	[ClientCallableExceptionConstraint(FixedId = "unauthorizedaccess", ErrorType = typeof(UnauthorizedAccessException), Condition = "User does not have permissions to unsubscribe.")]
	[ClientCallableMethod]
	internal void Unsubscribe([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] Subscription subscription, string onBehalfOfUser, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotEmpty)] string unsubscriberName, [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if ((int)((ILobSystemStruct)((ILobSystemInstance)lobSystemInstance).GetLobSystem()).SystemType == 9)
		{
			throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
		}
		EntityExtension val = new EntityExtension(m_entity);
		try
		{
			val.Unsubscribe(subscription, onBehalfOfUser, unsubscriberName, (ILobSystemInstance)(object)lobSystemInstance);
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(((IDataClass)m_entity).Catalog, ex.Message);
			throw;
		}
	}
}
