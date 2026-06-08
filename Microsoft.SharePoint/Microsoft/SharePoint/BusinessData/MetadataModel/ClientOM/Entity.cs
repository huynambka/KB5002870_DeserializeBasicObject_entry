using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM
{
	// Token: 0x02003679 RID: 13945
	[ClientCallableType(ServerTypeId = "493FB354-E4A4-4577-B7F4-64BB868C128E", FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class Entity
	{
		// Token: 0x060204B7 RID: 132279 RVA: 0x00B2F39E File Offset: 0x00B2D59E
		internal Entity(IEntity entity)
		{
			this.m_entity = entity;
		}

		// Token: 0x1700A548 RID: 42312
		// (get) Token: 0x060204B8 RID: 132280 RVA: 0x00B2F3AD File Offset: 0x00B2D5AD
		internal string CanonicalId
		{
			get
			{
				return BCSObjectFactory.GetEntityCanonicalId(this.m_entity);
			}
		}

		// Token: 0x060204B9 RID: 132281 RVA: 0x00B2F3BC File Offset: 0x00B2D5BC
		private AbstractEntityInstanceCollection BuildEntityInstanceCollection(IEntityInstanceEnumerator entityInstances)
		{
			AbstractEntityInstanceCollection abstractEntityInstanceCollection = new AbstractEntityInstanceCollection();
			while (entityInstances.MoveNext())
			{
				IEntityInstance entityInstance = entityInstances.Current;
				AbstractEntityInstance abstractEntityInstance = entityInstance as AbstractEntityInstance;
				if (abstractEntityInstance != null)
				{
					abstractEntityInstanceCollection.Add(abstractEntityInstance);
				}
			}
			return abstractEntityInstanceCollection;
		}

		// Token: 0x1700A549 RID: 42313
		// (get) Token: 0x060204BA RID: 132282 RVA: 0x00B2F3F0 File Offset: 0x00B2D5F0
		[ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)]
		internal string Name
		{
			get
			{
				return this.m_entity.Name;
			}
		}

		// Token: 0x1700A54A RID: 42314
		// (get) Token: 0x060204BB RID: 132283 RVA: 0x00B2F3FD File Offset: 0x00B2D5FD
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)]
		internal string Namespace
		{
			get
			{
				return this.m_entity.Namespace;
			}
		}

		// Token: 0x1700A54B RID: 42315
		// (get) Token: 0x060204BC RID: 132284 RVA: 0x00B2F40A File Offset: 0x00B2D60A
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.MinValue, Value = 0)]
		[ClientCallable]
		internal long EstimatedInstanceCount
		{
			get
			{
				return this.m_entity.EstimatedInstanceCount;
			}
		}

		// Token: 0x060204BD RID: 132285 RVA: 0x00B2F418 File Offset: 0x00B2D618
		[ClientCallable]
		internal IdentifierCollection GetIdentifiers()
		{
			IIdentifierCollection identifiers = this.m_entity.GetIdentifiers();
			IdentifierCollection identifierCollection = new IdentifierCollection(identifiers.Count);
			foreach (IIdentifier identifier in identifiers)
			{
				identifierCollection.Add(new Identifier(identifier));
			}
			return identifierCollection;
		}

		// Token: 0x060204BE RID: 132286 RVA: 0x00B2F480 File Offset: 0x00B2D680
		[ClientCallable]
		internal int GetIdentifierCount()
		{
			return this.m_entity.GetIdentifierCount();
		}

		// Token: 0x060204BF RID: 132287 RVA: 0x00B2F48D File Offset: 0x00B2D68D
		[ClientCallable]
		internal LobSystem GetLobSystem()
		{
			return new LobSystem(this.m_entity.GetLobSystem());
		}

		// Token: 0x060204C0 RID: 132288 RVA: 0x00B2F49F File Offset: 0x00B2D69F
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "View with the given method instance name cannot be found.")]
		[ClientCallable]
		internal View GetCreatorView([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string methodInstanceName)
		{
			return this.m_entity.GetCreatorView(methodInstanceName) as View;
		}

		// Token: 0x060204C1 RID: 132289 RVA: 0x00B2F4B2 File Offset: 0x00B2D6B2
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "View with the given method name cannot be found.")]
		[ClientCallable]
		internal View GetUpdaterView([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string updaterName)
		{
			return this.m_entity.GetUpdaterView(updaterName) as View;
		}

		// Token: 0x060204C2 RID: 132290 RVA: 0x00B2F4C5 File Offset: 0x00B2D6C5
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "View with the given method name cannot be found.")]
		[ClientCallable]
		internal View GetFinderView([ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] string methodInstanceName)
		{
			return this.m_entity.GetFinderView(methodInstanceName) as View;
		}

		// Token: 0x060204C3 RID: 132291 RVA: 0x00B2F4D8 File Offset: 0x00B2D6D8
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "View with the given method name cannot be found.")]
		[ClientCallable]
		internal View GetSpecificFinderView([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string specificFinderName)
		{
			return this.m_entity.GetSpecificFinderView(specificFinderName) as View;
		}

		// Token: 0x060204C4 RID: 132292 RVA: 0x00B2F4EB File Offset: 0x00B2D6EB
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "Default specific finder cannot be found.")]
		internal View GetDefaultSpecificFinderView()
		{
			return this.m_entity.GetDefaultSpecificFinderView() as View;
		}

		// Token: 0x060204C5 RID: 132293 RVA: 0x00B2F500 File Offset: 0x00B2D700
		[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "An external item with the given identity does not exist.")]
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to read an external item.")]
		internal AbstractEntityInstance FindSpecificDefault([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] Identity identity, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
		{
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (((ILobSystemInstance)lobSystemInstance).GetLobSystem().SystemType == SystemType.DotNetAssembly)
			{
				throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
			}
			AbstractEntityInstance abstractEntityInstance;
			try
			{
				abstractEntityInstance = this.m_entity.FindSpecific(identity, lobSystemInstance) as AbstractEntityInstance;
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_entity.Catalog, ex.Message);
				throw;
			}
			return abstractEntityInstance;
		}

		// Token: 0x060204C6 RID: 132294 RVA: 0x00B2F574 File Offset: 0x00B2D774
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to read an external item.")]
		[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "An external item with the given identity does not exist.")]
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "There is no specific finder available with the given name.")]
		internal AbstractEntityInstance FindSpecific([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] Identity identity, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotEmpty)] string specificFinderName, [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
		{
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (((ILobSystemInstance)lobSystemInstance).GetLobSystem().SystemType == SystemType.DotNetAssembly)
			{
				throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
			}
			AbstractEntityInstance abstractEntityInstance;
			try
			{
				abstractEntityInstance = this.m_entity.FindSpecific(identity, specificFinderName, lobSystemInstance) as AbstractEntityInstance;
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_entity.Catalog, ex.Message);
				throw;
			}
			return abstractEntityInstance;
		}

		// Token: 0x060204C7 RID: 132295 RVA: 0x00B2F5EC File Offset: 0x00B2D7EC
		[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "An external item with the given id does not exist.")]
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to read an external item.")]
		[ClientCallableMethod]
		internal AbstractEntityInstance FindSpecificDefaultByBdcId([ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] string bdcIdentity, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
		{
			if (string.IsNullOrEmpty(bdcIdentity))
			{
				throw new ArgumentNullException("bdcIdentity");
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (((ILobSystemInstance)lobSystemInstance).GetLobSystem().SystemType == SystemType.DotNetAssembly)
			{
				throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
			}
			object[] array = Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.DecodeEntityInstanceId(bdcIdentity);
			Identity identity = new Identity(array);
			return this.FindSpecificDefault(identity, lobSystemInstance);
		}

		// Token: 0x060204C8 RID: 132296 RVA: 0x00B2F64C File Offset: 0x00B2D84C
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to read an external item.")]
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "There is no specific finder available with the given name.")]
		[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "An external item with the given id does not exist.")]
		[ClientCallableMethod]
		internal AbstractEntityInstance FindSpecificByBdcId([ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] string bdcIdentity, [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)] string specificFinderName, [ClientCallableConstraint(FixedId = "5", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
		{
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (((ILobSystemInstance)lobSystemInstance).GetLobSystem().SystemType == SystemType.DotNetAssembly)
			{
				throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
			}
			if (string.IsNullOrEmpty(bdcIdentity))
			{
				throw new ArgumentNullException("bdcIdentity");
			}
			object[] array = Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.DecodeEntityInstanceId(bdcIdentity);
			Identity identity = new Identity(array);
			return this.FindSpecific(identity, specificFinderName, lobSystemInstance);
		}

		// Token: 0x060204C9 RID: 132297 RVA: 0x00B2F6AC File Offset: 0x00B2D8AC
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to read an external item.")]
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "There is no finder available with the given name.")]
		[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "External item with the given finder does not exist.")]
		internal AbstractEntityInstanceCollection FindFiltered([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FilterCollection filterList, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] string nameOfFinder, [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
		{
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
			if (((ILobSystemInstance)lobSystemInstance).GetLobSystem().SystemType == SystemType.DotNetAssembly)
			{
				throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
			}
			AbstractEntityInstanceCollection abstractEntityInstanceCollection = null;
			try
			{
				using (IEntityInstanceEnumerator entityInstanceEnumerator = this.m_entity.FindFiltered(filterList.BaseFilterCollection, nameOfFinder, lobSystemInstance))
				{
					abstractEntityInstanceCollection = this.BuildEntityInstanceCollection(entityInstanceEnumerator);
				}
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_entity.Catalog, ex.Message);
				throw;
			}
			return abstractEntityInstanceCollection;
		}

		// Token: 0x060204CA RID: 132298 RVA: 0x00B2F764 File Offset: 0x00B2D964
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to read an external item.")]
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "There is no association available with the given name.")]
		[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "External item with the given inputs does not exist.")]
		internal AbstractEntityInstanceCollection FindAssociated([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] AbstractEntityInstance entityInstance, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotEmpty)] string associationName, [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.NotNull)] Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FilterCollection filterList, [ClientCallableConstraint(FixedId = "5", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
		{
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
			if (((ILobSystemInstance)lobSystemInstance).GetLobSystem().SystemType == SystemType.DotNetAssembly)
			{
				throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
			}
			AbstractEntityInstanceCollection abstractEntityInstanceCollection = null;
			try
			{
				IAssociation association = (IAssociation)this.m_entity.GetMethodInstance(associationName, MethodInstanceType.AssociationNavigator);
				Microsoft.BusinessData.Runtime.EntityInstanceCollection entityInstanceCollection = new Microsoft.BusinessData.Runtime.EntityInstanceCollection();
				entityInstanceCollection.Add(entityInstance);
				using (IEntityInstanceEnumerator entityInstanceEnumerator = this.m_entity.FindAssociated(entityInstanceCollection, association, filterList.BaseFilterCollection, lobSystemInstance))
				{
					abstractEntityInstanceCollection = this.BuildEntityInstanceCollection(entityInstanceEnumerator);
				}
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_entity.Catalog, ex.Message);
				throw;
			}
			return abstractEntityInstanceCollection;
		}

		// Token: 0x060204CB RID: 132299 RVA: 0x00B2F854 File Offset: 0x00B2DA54
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "Method Instance with the given method instance name cannot be found.")]
		[ClientCallableMethod]
		internal Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FilterCollection GetFilters([ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] string methodInstanceName)
		{
			if (string.IsNullOrEmpty(methodInstanceName))
			{
				throw new ArgumentNullException("methodInstanceName");
			}
			INamedMethodInstanceDictionary methodInstances = this.m_entity.GetMethodInstances();
			if (!methodInstances.ContainsKey(methodInstanceName))
			{
				throw new MetadataObjectNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "MethodInstanceNameNotFound", new object[0]));
			}
			IMethodInstance methodInstance = methodInstances[methodInstanceName];
			IFilterCollection filters = methodInstance.GetFilters();
			return new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FilterCollection(filters);
		}

		// Token: 0x060204CC RID: 132300 RVA: 0x00B2F8BC File Offset: 0x00B2DABC
		[ClientCallableExceptionConstraint(FixedId = "objectnotfound", ErrorType = typeof(ObjectNotFoundException), Condition = "An external item with the given input does not exist.")]
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "There is no method instance available with the given name.")]
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to read an external item.")]
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "argexception", ErrorType = typeof(ArgumentException), Condition = "Set of parameters provided do not exactly match what is defined by the metadata or execution result produces a collection as per BDC model but not enumerable")]
		internal MethodExecutionResult Execute([ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] string methodInstanceName, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance, object[] inputParams)
		{
			if (string.IsNullOrEmpty(methodInstanceName))
			{
				throw new ArgumentNullException("methodInstanceName");
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (((ILobSystemInstance)lobSystemInstance).GetLobSystem().SystemType == SystemType.DotNetAssembly)
			{
				throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
			}
			ReturnParameterCollection returnParameterCollection = new ReturnParameterCollection();
			try
			{
				IMethodInstance methodInstance = this.m_entity.GetMethodInstance(methodInstanceName, MethodInstanceType.GenericInvoker);
				ITypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
				IParameter parameter = null;
				if (returnTypeDescriptor != null)
				{
					parameter = returnTypeDescriptor.GetParameter();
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
				this.m_entity.Execute(methodInstance, lobSystemInstance, ref array);
				object obj = null;
				if (parameter != null)
				{
					obj = array[(int)parameter.OrdinalNumber];
				}
				if (obj != null && returnTypeDescriptor != null)
				{
					View view = new View(methodInstance);
					if (returnTypeDescriptor.IsCollection)
					{
						IEnumerable enumerable = obj as IEnumerable;
						IEnumerator enumerator = ((enumerable == null) ? (obj as IEnumerator) : enumerable.GetEnumerator());
						if (enumerator != null)
						{
							try
							{
								while (enumerator.MoveNext())
								{
									object obj2 = enumerator.Current;
									FieldValueDictionary fieldValueDictionary = new FieldValueDictionary(view, obj2, null);
									returnParameterCollection.Add(fieldValueDictionary);
								}
								goto IL_01C5;
							}
							finally
							{
								IDisposable disposable = enumerator as IDisposable;
								if (disposable != null)
								{
									disposable.Dispose();
								}
							}
						}
						throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "MethodExecuteError", new object[0]));
					}
					FieldValueDictionary fieldValueDictionary2;
					if (returnTypeDescriptor.IsLeaf())
					{
						DynamicType dynamicType = new DynamicType();
						string text = ((!string.IsNullOrEmpty(returnTypeDescriptor.LobName)) ? returnTypeDescriptor.LobName : returnTypeDescriptor.Name);
						dynamicType.Add(text, obj);
						fieldValueDictionary2 = new FieldValueDictionary(view, new List<string>(1) { text }, dynamicType);
					}
					else
					{
						fieldValueDictionary2 = new FieldValueDictionary(view, obj, null);
					}
					returnParameterCollection.Add(fieldValueDictionary2);
				}
				IL_01C5:;
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_entity.Catalog, ex.Message);
				throw;
			}
			return new MethodExecutionResult(returnParameterCollection);
		}

		// Token: 0x060204CD RID: 132301 RVA: 0x00B2FAE8 File Offset: 0x00B2DCE8
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "There is no association available with the given name.")]
		[ClientCallableMethod]
		internal View GetAssociationView([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string associationName)
		{
			if (string.IsNullOrEmpty(associationName))
			{
				throw new ArgumentNullException("associationName");
			}
			IAssociation association = (IAssociation)this.m_entity.GetMethodInstance(associationName, MethodInstanceType.AssociationNavigator);
			return this.m_entity.GetAssociationView(association) as View;
		}

		// Token: 0x060204CE RID: 132302 RVA: 0x00B2FB30 File Offset: 0x00B2DD30
		[ClientCallableExceptionConstraint(FixedId = "invalidmetadata", ErrorType = typeof(InvalidMetadataObjectException), Condition = "The create method does not have a return value. A proper Identity object must be supplied for create function.")]
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Creator MethodInstances may not return collections.")]
		[ClientCallableMethod(ReturnObjectIdentity = true)]
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to create an external item.")]
		internal Identity Create([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] FieldValueDictionary fieldValues, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
		{
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (((ILobSystemInstance)lobSystemInstance).GetLobSystem().SystemType == SystemType.DotNetAssembly)
			{
				throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
			}
			Identity identity;
			try
			{
				identity = this.m_entity.Create(fieldValues, lobSystemInstance);
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_entity.Catalog, ex.Message);
				throw;
			}
			return identity;
		}

		// Token: 0x060204CF RID: 132303 RVA: 0x00B2FBA0 File Offset: 0x00B2DDA0
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to create a subscription.")]
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null")]
		[ClientCallableExceptionConstraint(FixedId = "unauthorizedaccess", ErrorType = typeof(UnauthorizedAccessException), Condition = "User does not have permissions to create a subscription.")]
		internal Microsoft.BusinessData.Runtime.Subscription Subscribe(EntityEventType_Client eventType, [ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] Microsoft.BusinessData.Runtime.NotificationCallback notificationCallback, string onBehalfOfUser, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] string subscriberName, [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
		{
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (((ILobSystemInstance)lobSystemInstance).GetLobSystem().SystemType == SystemType.DotNetAssembly)
			{
				throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
			}
			EntityExtension entityExtension = new EntityExtension(this.m_entity);
			Microsoft.BusinessData.Runtime.Subscription subscription;
			try
			{
				subscription = entityExtension.Subscribe((Microsoft.BusinessData.Runtime.EntityEventType)eventType, notificationCallback, onBehalfOfUser, subscriberName, lobSystemInstance);
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_entity.Catalog, ex.Message);
				throw;
			}
			return subscription;
		}

		// Token: 0x060204D0 RID: 132304 RVA: 0x00B2FC20 File Offset: 0x00B2DE20
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorType = typeof(AccessDeniedException), Condition = "User does not have permissions to unsubscribe.")]
		[ClientCallableExceptionConstraint(FixedId = "unauthorizedaccess", ErrorType = typeof(UnauthorizedAccessException), Condition = "User does not have permissions to unsubscribe.")]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null")]
		[ClientCallableMethod]
		internal void Unsubscribe([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] Microsoft.BusinessData.Runtime.Subscription subscription, string onBehalfOfUser, [ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotEmpty)] string unsubscriberName, [ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.NotNull)] LobSystemInstance lobSystemInstance)
		{
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (((ILobSystemInstance)lobSystemInstance).GetLobSystem().SystemType == SystemType.DotNetAssembly)
			{
				throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
			}
			EntityExtension entityExtension = new EntityExtension(this.m_entity);
			try
			{
				entityExtension.Unsubscribe(subscription, onBehalfOfUser, unsubscriberName, lobSystemInstance);
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_entity.Catalog, ex.Message);
				throw;
			}
		}

		// Token: 0x0401A84F RID: 108623
		private IEntity m_entity;
	}
}
