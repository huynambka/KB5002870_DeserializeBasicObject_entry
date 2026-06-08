using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Entity : DataClass
{
	public const string DefaultActionPropertyName = "DefaultAction";

	public const string CanonicalNamePropertyName = "Title";

	public const string AuditSuppressPropertyName = "Audit";

	public const string DisplaySearchResultRightsMaskPropertyName = "DisplaySearchResultRightsMask";

	internal const string EstimatedInstanceCountFieldName = "estimatedInstanceCount";

	private static IEntityMaterializer entityMaterializer = MaterializerFactory.CreateEntityMaterializer();

	private static IMethodInstanceMaterializer methodInstanceMaterializer = MaterializerFactory.CreateMethodInstanceMaterializer();

	private static IIdentifierMaterializer identifierMaterializer = MaterializerFactory.CreateIdentifierMaterializer();

	private static IActionMaterializer actionMaterializer = MaterializerFactory.CreateActionMaterializer();

	private static IAssociationMaterializer associationMaterializer = MaterializerFactory.CreateAssociationMaterializer();

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint estimatedInstanceCount;

	private uint[] identifierIds;

	private uint identifierCacheInvalidationStamp;

	private uint finderMethodInstanceId;

	private uint finderMethodInstanceCacheInvalidationStamp;

	private uint findSpecificMethodInstanceId;

	private uint findSpecificMethodInstanceCacheInvalidationStamp;

	private uint checkAccessMethodInstanceId;

	private uint checkAccessMethodInstanceCacheInvalidationStamp;

	private uint[] viewAccessorMethodInstanceIds;

	private uint viewAccessorMethodInstanceCacheInvalidationStamp;

	private uint[] actionIds;

	private uint actionCacheInvalidationStamp;

	private uint[] sourceAssociationIds;

	private uint[] destinationAssociationIds;

	private uint associationCacheInvalidationStamp;

	public uint EstimatedInstanceCount => estimatedInstanceCount;

	internal Entity()
	{
		Initialize();
	}

	public new static Entity GetById(uint metadataObjectId)
	{
		return (Entity)entityMaterializer.GetById(metadataObjectId);
	}

	public View GetFinderView()
	{
		MethodInstance methodInstance = null;
		foreach (MethodInstance value in GetMethodInstances().Values)
		{
			if (value.MethodInstanceType == MethodInstanceType.Finder)
			{
				methodInstance = value;
			}
		}
		if (methodInstance == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8664), new object[2] { base.Name, base.Id }));
		}
		TypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
		return new View(returnTypeDescriptor);
	}

	public View GetSpecificFinderView()
	{
		MethodInstance methodInstance = null;
		foreach (MethodInstance value in GetMethodInstances().Values)
		{
			if (value.MethodInstanceType == MethodInstanceType.SpecificFinder)
			{
				methodInstance = value;
			}
		}
		if (methodInstance == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8665), new object[2] { base.Name, base.Id }));
		}
		TypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
		return new View(returnTypeDescriptor);
	}

	public View GetAssociationView(Association association)
	{
		if (association == null)
		{
			throw new ArgumentNullException("association");
		}
		if (association.GetDestination().Id != base.Id)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8666), base.Name, base.Id, association.Name, association.Id), "association");
		}
		if (association.GetReturnTypeDescriptor().IsCollection)
		{
			TypeDescriptor returnTypeDescriptor = association.GetReturnTypeDescriptor();
			return new View(returnTypeDescriptor);
		}
		return association.GetDestination().GetSpecificFinderView();
	}

	public View GetViewDefinition(string viewAccessorName)
	{
		if (string.IsNullOrEmpty(viewAccessorName))
		{
			if (viewAccessorName == null)
			{
				throw new ArgumentNullException("viewAccessorName");
			}
			throw new ArgumentOutOfRangeException("viewAccessorName", "View Accessor Name must be the name of a valid view accessor for this Entity");
		}
		MethodInstance methodInstance = null;
		NamedMethodInstanceDictionary viewAccessorMethodInstances = GetViewAccessorMethodInstances();
		if (viewAccessorMethodInstances.ContainsKey(viewAccessorName))
		{
			methodInstance = viewAccessorMethodInstances[viewAccessorName];
			TypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
			return new View(returnTypeDescriptor);
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8917), new object[2] { viewAccessorName, base.Name }), "viewAccessorName");
	}

	public long[] CheckAccess(object[] subIdentifierArrayArray, LobSystemInstance lobSystemInstance)
	{
		if (subIdentifierArrayArray == null)
		{
			throw new ArgumentNullException("subIdentifierArrayArray");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (lobSystemInstance.GetLobSystem().Id != GetLobSystem().Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8919), "lobSystemInstance");
		}
		MethodInstance accessCheckerMethodInstance = GetAccessCheckerMethodInstance();
		Method method = accessCheckerMethodInstance.GetMethod();
		ParameterCollection inputParameters = method.GetInputParameters();
		IdentifierCollection identifiers = GetIdentifiers();
		CheckAccessMethodInputParameter[] array = new CheckAccessMethodInputParameter[inputParameters.Count];
		CheckAccessMethodInputParameter checkAccessMethodInputParameter = null;
		int num = 0;
		checked
		{
			foreach (Parameter item in inputParameters)
			{
				array[num] = new CheckAccessMethodInputParameter(item, accessCheckerMethodInstance, identifiers);
				array[num].Initialize();
				if (array[num].ExpectsIdentifierValues)
				{
					checkAccessMethodInputParameter = array[num];
				}
				num++;
			}
			if (checkAccessMethodInputParameter == null)
			{
				throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8657), new object[2] { base.Name, base.Id }), typeof(MethodInstance));
			}
			TypeDescriptor returnTypeDescriptor = accessCheckerMethodInstance.GetReturnTypeDescriptor();
			if (returnTypeDescriptor.IsCollection)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8656), new object[2] { returnTypeDescriptor.Name, returnTypeDescriptor.Id }), returnTypeDescriptor, "IsCollection");
			}
			TypeDescriptor typeDescriptor = (returnTypeDescriptor.IsRoot() ? null : returnTypeDescriptor.GetParentTypeDescriptor());
			Parameter parameter = returnTypeDescriptor.GetParameter();
			while (typeDescriptor != null && !typeDescriptor.IsCollection)
			{
				typeDescriptor = (typeDescriptor.IsRoot() ? null : typeDescriptor.GetParentTypeDescriptor());
			}
			IDataSystemUtility dataSystemUtility = null;
			try
			{
				dataSystemUtility = (IDataSystemUtility)Activator.CreateInstance(GetLobSystem().SystemUtilityType);
			}
			catch (TargetInvocationException ex)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925986865u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating SystemUtility Type: " + GetLobSystem().SystemUtilityType.AssemblyQualifiedName);
					Exception ex2 = ex;
					int num2 = 1;
					while (ex2 != null)
					{
						PortalLog.LogStringTag(925986866u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num2 + ": ");
						PortalLog.LogStringTag(925986867u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
						ex2 = ex2.InnerException;
						num2++;
					}
				}
				throw ex.InnerException;
			}
			if (checkAccessMethodInputParameter.ExpectsMultipleIdentifierValues)
			{
				return ExecuteCheckAccessBatch(subIdentifierArrayArray, returnTypeDescriptor, typeDescriptor, parameter, array, accessCheckerMethodInstance, method, inputParameters, dataSystemUtility, lobSystemInstance, identifiers.Count);
			}
			return ExecuteCheckAccessMultithreaded(subIdentifierArrayArray, returnTypeDescriptor, typeDescriptor, parameter, array, accessCheckerMethodInstance, method, inputParameters, dataSystemUtility, lobSystemInstance, identifiers.Count);
		}
	}

	public IEntityInstance FindSpecific(object identifierValue, LobSystemInstance lobSystemInstance)
	{
		if (identifierValue == null)
		{
			throw new ArgumentNullException("identifierValue");
		}
		IdentifierCollection identifiers = GetIdentifiers();
		if (identifiers.Count != 1)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8918));
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		return FindSpecific(new object[1] { identifierValue }, lobSystemInstance);
	}

	public IEntityInstance FindSpecific(object[] subIdentifierValues, LobSystemInstance lobSystemInstance)
	{
		if (subIdentifierValues == null)
		{
			throw new ArgumentNullException("subIdentifierValues");
		}
		IdentifierCollection identifiers = GetIdentifiers();
		if (subIdentifierValues.Length != identifiers.Count)
		{
			throw new ArgumentOutOfRangeException("subIdentifierValues", "must provide as many subIdentifiers as there are Identifiers defined for this Entity");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (lobSystemInstance.GetLobSystem().Id != GetLobSystem().Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8919), "lobSystemInstance");
		}
		if (subIdentifierValues.Length == 0 && GetIdentifierCount() == 0)
		{
			throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8920), this, "Identifiers");
		}
		MethodInstance specificFinderMethodInstance = GetSpecificFinderMethodInstance();
		Method method = specificFinderMethodInstance.GetMethod();
		ParameterCollection inputParameters = method.GetInputParameters();
		object[] overrideArgs = method.CreateDefaultParameterInstancesInternal(specificFinderMethodInstance, inputParameters);
		int num = 0;
		int num2 = 0;
		checked
		{
			foreach (Parameter item in inputParameters)
			{
				if (item.Direction == DirectionType.In || item.Direction == DirectionType.InOut)
				{
					TypeDescriptor rootTypeDescriptor = item.GetRootTypeDescriptor();
					if (rootTypeDescriptor.ContainsIdentifier)
					{
						TypeDescriptorCollection typeDescriptorsWithIdentifiers = rootTypeDescriptor.GetTypeDescriptorsWithIdentifiers();
						foreach (TypeDescriptor item2 in typeDescriptorsWithIdentifiers)
						{
							Identifier identifier = item2.GetIdentifier();
							if (identifier.GetEntity().Id == base.Id)
							{
								object obj = subIdentifierValues[identifier.OrdinalNumber];
								Type dotNetType = item.TypeReflector.GetDotNetType(item2);
								if (obj == null || !dotNetType.IsAssignableFrom(obj.GetType()) || (obj == null && typeof(ValueType).IsAssignableFrom(dotNetType)) || (obj == null && dotNetType.IsGenericType && dotNetType.GetGenericTypeDefinition().FullName.Equals("System.Nullable`1")))
								{
									throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8663), new object[3]
									{
										obj,
										(obj != null) ? obj.GetType().FullName : "",
										dotNetType.FullName
									}));
								}
								item.TypeReflector.Set(item2, rootTypeDescriptor, ref overrideArgs[num], obj);
								num2++;
							}
						}
					}
				}
				num++;
			}
		}
		if (num2 % subIdentifierValues.Length != 0 || num2 == 0)
		{
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8921), new object[1] { specificFinderMethodInstance.Name }), typeof(Identifier));
		}
		object obj2 = null;
		IEntityInstance result = null;
		try
		{
			obj2 = ExecuteInternal(lobSystemInstance, lobSystemInstance.GetLobSystem(), specificFinderMethodInstance, method, inputParameters, ref overrideArgs);
			if (obj2 is IEntityInstanceEnumerator)
			{
				IEntityInstanceEnumerator entityInstanceEnumerator = (IEntityInstanceEnumerator)obj2;
				if (!entityInstanceEnumerator.MoveNext())
				{
					throw new ObjectNotFoundException(StringResourceManager.GetString((LocStringId)8923));
				}
				result = entityInstanceEnumerator.Current;
				if (entityInstanceEnumerator.MoveNext())
				{
					throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8922));
				}
			}
			else
			{
				if (!(obj2 is IEntityInstance))
				{
					throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8924), specificFinderMethodInstance, "ReturnParameter");
				}
				result = (IEntityInstance)obj2;
			}
		}
		catch (BackendNullReturnException inner)
		{
			throw new ObjectNotFoundException(StringResourceManager.GetString((LocStringId)8914), inner);
		}
		finally
		{
			if (obj2 is IEntityInstanceEnumerator && obj2 != null)
			{
				((IEntityInstanceEnumerator)obj2).Close();
			}
		}
		return result;
	}

	public FilterCollection GetFinderFilters()
	{
		MethodInstance finderMethodInstance = GetFinderMethodInstance();
		Method method = finderMethodInstance.GetMethod();
		return method.GetFilters(finderMethodInstance);
	}

	public IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, LobSystemInstance lobSystemInstance)
	{
		NamedAssociationDictionary destinationAssociations = GetDestinationAssociations();
		if (destinationAssociations.Count != 1)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8925));
		}
		IEnumerator<Association> enumerator = destinationAssociations.Values.GetEnumerator();
		enumerator.MoveNext();
		Association current = enumerator.Current;
		return FindAssociated(sourceEntityInstances, current, current.GetMethod().GetFilters(current), lobSystemInstance);
	}

	public IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, FilterCollection filters, LobSystemInstance lobSystemInstance)
	{
		NamedAssociationDictionary destinationAssociations = GetDestinationAssociations();
		if (destinationAssociations.Count != 1)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8925));
		}
		IEnumerator<Association> enumerator = destinationAssociations.Values.GetEnumerator();
		enumerator.MoveNext();
		Association current = enumerator.Current;
		return FindAssociated(sourceEntityInstances, current, filters, lobSystemInstance);
	}

	public IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, Association association, LobSystemInstance lobSystemInstance)
	{
		return FindAssociated(sourceEntityInstances, association, association.GetMethod().GetFilters(association), lobSystemInstance);
	}

	public IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, Association association, FilterCollection filterCollection, LobSystemInstance lobSystemInstance)
	{
		if (filterCollection == null)
		{
			throw new ArgumentNullException("filterCollection");
		}
		if (sourceEntityInstances == null)
		{
			throw new ArgumentNullException("sourceEntityInstances");
		}
		if (association == null)
		{
			throw new ArgumentNullException("association");
		}
		NamedEntityDictionary sources = association.GetSources();
		if (sources.Count != sourceEntityInstances.Count)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8926), new object[3] { association.Id, sources.Count, sourceEntityInstances.Count }));
		}
		LobSystem lobSystem = GetLobSystem();
		foreach (IEntityInstance sourceEntityInstance in sourceEntityInstances)
		{
			if (sourceEntityInstance != null && sourceEntityInstance.Entity.GetLobSystem().Id != lobSystem.Id)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8927), new object[1] { sourceEntityInstance.Entity.Id }), "sourceEntityInstances");
			}
		}
		Method method = association.GetMethod();
		ParameterCollection inputParameters = method.GetInputParameters();
		object[] overrideArgs = method.CreateDefaultParameterInstancesInternal(association, inputParameters);
		HybridDictionary hybridDictionary = new HybridDictionary();
		checked
		{
			foreach (IEntityInstance sourceEntityInstance2 in sourceEntityInstances)
			{
				Entity entity = sourceEntityInstance2.Entity;
				if (!sources.ContainsKey(entity.Name))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8928), new object[2] { entity.Id, association.Id }));
				}
				IdentifierCollection identifiers = entity.GetIdentifiers();
				IList<object> identifierValues = sourceEntityInstance2.GetIdentifierValues();
				if (identifiers.Count != identifierValues.Count)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8929), new object[3]
					{
						sourceEntityInstance2.Entity.Id,
						identifierValues.Count,
						identifiers.Count
					}));
				}
				for (int i = 0; i < identifiers.Count; i++)
				{
					hybridDictionary[identifiers[i].Id] = identifierValues[i];
				}
			}
			int num = 0;
			int num2 = 0;
			foreach (Parameter item in inputParameters)
			{
				if (item.Direction == DirectionType.In || item.Direction == DirectionType.InOut)
				{
					TypeDescriptor rootTypeDescriptor = item.GetRootTypeDescriptor();
					if (rootTypeDescriptor.ContainsIdentifier)
					{
						TypeDescriptorCollection typeDescriptorsWithIdentifiers = rootTypeDescriptor.GetTypeDescriptorsWithIdentifiers();
						foreach (TypeDescriptor item2 in typeDescriptorsWithIdentifiers)
						{
							Identifier identifier = item2.GetIdentifier();
							if (hybridDictionary.Contains(identifier.Id))
							{
								object obj = hybridDictionary[identifier.Id];
								Type dotNetType = item.TypeReflector.GetDotNetType(item2);
								if (obj == null || !dotNetType.IsAssignableFrom(obj.GetType()) || (obj == null && typeof(ValueType).IsAssignableFrom(dotNetType)) || (obj == null && dotNetType.IsGenericType && dotNetType.GetGenericTypeDefinition().FullName.Equals("System.Nullable`1")))
								{
									throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8662), new object[3]
									{
										obj,
										(obj != null) ? obj.GetType().FullName : "",
										dotNetType.FullName
									}));
								}
								item.TypeReflector.Set(item2, rootTypeDescriptor, ref overrideArgs[num2], obj);
								num++;
							}
						}
					}
				}
				num2++;
			}
			if (num != hybridDictionary.Count)
			{
				throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8930), new object[1] { association.Name }), typeof(Identifier));
			}
			foreach (FilterBase item3 in filterCollection)
			{
				FilterDescriptor filterDescriptor = item3.FilterDescriptor;
				if (filterDescriptor.GetMethod().Id != method.Id)
				{
					throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8931));
				}
				TypeDescriptorCollection typeDescriptors = filterDescriptor.GetTypeDescriptors();
				foreach (TypeDescriptor item4 in typeDescriptors)
				{
					Parameter parameter = item4.GetParameter();
					for (int j = 0; j < inputParameters.Count; j++)
					{
						if (inputParameters[j].Id == parameter.Id)
						{
							inputParameters[j].TypeReflector.Set(item4, inputParameters[j].GetRootTypeDescriptor(), ref overrideArgs[j], item3[item4.Id]);
						}
					}
				}
			}
			object obj2 = ExecuteInternal(lobSystemInstance, lobSystemInstance.GetLobSystem(), association, method, inputParameters, ref overrideArgs);
			if (!(obj2 is IEntityInstanceEnumerator))
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8932));
			}
			return (IEntityInstanceEnumerator)obj2;
		}
	}

	public IEntityInstanceEnumerator FindFiltered(FilterCollection filterCollection, LobSystemInstance lobSystemInstance)
	{
		if (filterCollection == null)
		{
			throw new ArgumentNullException("filterCollection");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (lobSystemInstance.GetLobSystem().Id != GetLobSystem().Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8919), "lobSystemInstance");
		}
		MethodInstance finderMethodInstance = GetFinderMethodInstance();
		Method method = finderMethodInstance.GetMethod();
		ParameterCollection inputParameters = method.GetInputParameters();
		object[] overrideArgs = method.CreateDefaultParameterInstancesInternal(finderMethodInstance, inputParameters);
		foreach (FilterBase item in filterCollection)
		{
			FilterDescriptor filterDescriptor = item.FilterDescriptor;
			if (filterDescriptor.GetMethod().Id != method.Id)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8933));
			}
			TypeDescriptorCollection typeDescriptors = filterDescriptor.GetTypeDescriptors();
			foreach (TypeDescriptor item2 in typeDescriptors)
			{
				Parameter parameter = item2.GetParameter();
				for (int i = 0; i < inputParameters.Count; i = checked(i + 1))
				{
					if (inputParameters[i].Id == parameter.Id)
					{
						inputParameters[i].TypeReflector.Set(item2, inputParameters[i].GetRootTypeDescriptor(), ref overrideArgs[i], item[item2.Id]);
					}
				}
			}
		}
		object obj = ExecuteInternal(lobSystemInstance, lobSystemInstance.GetLobSystem(), finderMethodInstance, method, inputParameters, ref overrideArgs);
		if (!(obj is IEntityInstanceEnumerator))
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8932));
		}
		return (IEntityInstanceEnumerator)obj;
	}

	public override object Execute(MethodInstance methodInstanceToExecute, LobSystemInstance lobSystemInstance, ref object[] overrideArgs)
	{
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (methodInstanceToExecute == null)
		{
			throw new ArgumentNullException("methodInstanceToExecute");
		}
		if (overrideArgs == null)
		{
			throw new ArgumentNullException("overrideArgs");
		}
		LobSystem lobSystem = lobSystemInstance.GetLobSystem();
		if (lobSystem.Id != GetLobSystem().Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8919), "lobSystemInstance");
		}
		Method method = methodInstanceToExecute.GetMethod();
		if (method.GetDataClass().Id != base.Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8934), "methodInstanceToExecute");
		}
		ParameterCollection inputParameters = method.GetInputParameters();
		if (overrideArgs.Length != inputParameters.Count)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8935), "overrideArgs");
		}
		return ExecuteInternal(lobSystemInstance, lobSystem, methodInstanceToExecute, method, inputParameters, ref overrideArgs);
	}

	internal override object ExecuteInternal(LobSystemInstance lobSystemInstance, LobSystem lobSystem, MethodInstance methodInstanceToExecute, Method methodToExecute, ParameterCollection inputParameters, ref object[] overrideArgs)
	{
		base.ExecuteInternal(lobSystemInstance, lobSystem, methodInstanceToExecute, methodToExecute, inputParameters, ref overrideArgs);
		TypeDescriptor returnTypeDescriptor = methodInstanceToExecute.GetReturnTypeDescriptor();
		Parameter parameter = returnTypeDescriptor.GetParameter();
		Association association = methodInstanceToExecute as Association;
		Entity entity = null;
		if (association == null)
		{
			entity = (Entity)methodToExecute.GetDataClass();
		}
		else
		{
			entity = association.GetDestination();
			if (!association.GetReturnTypeDescriptor().IsCollection)
			{
				return WrapAsForeignKeyAssociation(parameter, returnTypeDescriptor, overrideArgs[parameter.OrdinalNumber], entity, lobSystemInstance);
			}
		}
		IDataSystemUtility dataSystemUtility = null;
		try
		{
			dataSystemUtility = (IDataSystemUtility)Activator.CreateInstance(entity.GetLobSystem().SystemUtilityType);
		}
		catch (TargetInvocationException ex)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(959983727u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating SystemUtility Type: " + entity.GetLobSystem().SystemUtilityType.AssemblyQualifiedName);
				Exception ex2 = ex;
				int num = 1;
				while (ex2 != null)
				{
					PortalLog.LogStringTag(959983728u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
					PortalLog.LogStringTag(959983729u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
					ex2 = ex2.InnerException;
					num = checked(num + 1);
				}
			}
			throw ex.InnerException;
		}
		if (overrideArgs[parameter.OrdinalNumber] == null)
		{
			throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8661)));
		}
		if (methodInstanceToExecute.MethodInstanceType != MethodInstanceType.Scalar)
		{
			overrideArgs[parameter.OrdinalNumber] = WrapAsEntities(parameter, returnTypeDescriptor, overrideArgs[parameter.OrdinalNumber], entity, dataSystemUtility, lobSystemInstance);
		}
		return overrideArgs[parameter.OrdinalNumber];
	}

	protected object WrapAsEntities(Parameter parameter, TypeDescriptor entityInstanceRootTypeDescriptor, object correspondingAdapterObject, Entity targetEntity, IDataSystemUtility dataSystemUtility, LobSystemInstance lobSystemInstance)
	{
		if (parameter == null)
		{
			throw new ArgumentNullException("parameter");
		}
		if (dataSystemUtility == null)
		{
			throw new ArgumentNullException("dataSystemUtility");
		}
		if (entityInstanceRootTypeDescriptor == null)
		{
			throw new ArgumentNullException("entityInstanceRootTypeDescriptor");
		}
		if (targetEntity == null)
		{
			throw new ArgumentNullException("targetEntity");
		}
		TypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
		object obj = ExtractTargetAndTouchOuterStreams(parameter, rootTypeDescriptor, correspondingAdapterObject, entityInstanceRootTypeDescriptor, rootTypeDescriptor, 0u);
		if (obj == null)
		{
			throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8661)));
		}
		if (entityInstanceRootTypeDescriptor.IsCollection)
		{
			TypeDescriptorCollection childTypeDescriptors = entityInstanceRootTypeDescriptor.GetChildTypeDescriptors();
			if (childTypeDescriptors.Count != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8810), entityInstanceRootTypeDescriptor.Name, entityInstanceRootTypeDescriptor.Id, parameter.Name, parameter.Id), entityInstanceRootTypeDescriptor, "IsCollection");
			}
			TypeDescriptor rootTypeDescriptor2 = childTypeDescriptors[0];
			SharedEntityState sharedEntityState = new SharedEntityState(targetEntity, rootTypeDescriptor2, lobSystemInstance);
			return dataSystemUtility.CreateEntityInstanceDataReader(obj, sharedEntityState);
		}
		LobSystem lobSystem = targetEntity.GetLobSystem();
		IEntityInstance entityInstance = null;
		try
		{
			return (IEntityInstance)lobSystem.SystemEntityConstructorIndividual.Invoke(new object[4] { targetEntity, entityInstanceRootTypeDescriptor, obj, lobSystemInstance });
		}
		catch (TargetInvocationException ex)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925986868u, ULSCat.msoulscat_SPS_BusinessData, "Error while invoking the Individual constructor for the EntityInstance: ");
				Exception ex2 = ex;
				int num = 1;
				while (ex2 != null)
				{
					PortalLog.LogStringTag(925986869u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
					PortalLog.LogStringTag(925986870u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
					ex2 = ex2.InnerException;
					num = checked(num + 1);
				}
			}
			throw ex.InnerException;
		}
	}

	protected virtual object WrapAsForeignKeyAssociation(Parameter parameter, TypeDescriptor entityInstanceRootTypeDescriptor, object correspondingAdapterObject, Entity targetEntity, LobSystemInstance lobSystemInstance)
	{
		TypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
		object obj = ExtractTargetAndTouchOuterStreams(parameter, rootTypeDescriptor, correspondingAdapterObject, entityInstanceRootTypeDescriptor, rootTypeDescriptor, 0u);
		if (obj == null)
		{
			throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8661)));
		}
		TypeDescriptorCollection typeDescriptorsWithIdentifiers = entityInstanceRootTypeDescriptor.GetTypeDescriptorsWithIdentifiers();
		IdentifierCollection identifiers = targetEntity.GetIdentifiers();
		object[] array = new object[identifiers.Count];
		int num = 0;
		foreach (TypeDescriptor item in typeDescriptorsWithIdentifiers)
		{
			foreach (Identifier item2 in identifiers)
			{
				if (item.GetIdentifier().Id == item2.Id)
				{
					if (num > array.Length)
					{
						throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8658), entityInstanceRootTypeDescriptor.Name, entityInstanceRootTypeDescriptor.Id, array.Length, targetEntity.Name, num));
					}
					array[checked(num++)] = parameter.TypeReflector.Get(item, entityInstanceRootTypeDescriptor, obj);
				}
			}
		}
		if (num != array.Length)
		{
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8658), entityInstanceRootTypeDescriptor.Name, entityInstanceRootTypeDescriptor.Id, array.Length, targetEntity.Name, num));
		}
		if (targetEntity.HasSpecificFinder())
		{
			IEntityInstance entityInstance = targetEntity.FindSpecific(array, lobSystemInstance);
			ArrayList arrayList = new ArrayList(1);
			arrayList.Add(entityInstance.AdapterObject);
			TypeDescriptor typeDescriptor = null;
			foreach (MethodInstance value in targetEntity.GetMethodInstances().Values)
			{
				if (value.MethodInstanceType == MethodInstanceType.SpecificFinder)
				{
					typeDescriptor = value.GetReturnTypeDescriptor();
					if (typeDescriptor.IsCollection)
					{
						typeDescriptor = typeDescriptor.GetChildTypeDescriptors()[0];
					}
					break;
				}
			}
			return new EntityInstanceEnumeratorBase(arrayList.GetEnumerator(), new SharedEntityState(targetEntity, typeDescriptor, lobSystemInstance));
		}
		throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8659), new object[2] { targetEntity.Name, targetEntity.Id }));
	}

	public MethodInstance GetFinderMethodInstance()
	{
		if (finderMethodInstanceId == 0 || finderMethodInstanceCacheInvalidationStamp != methodInstanceMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (finderMethodInstanceId == 0 || finderMethodInstanceCacheInvalidationStamp != methodInstanceMaterializer.CacheInvalidationStamp)
				{
					finderMethodInstanceId = methodInstanceMaterializer.GetFinderMethodInstanceIdForEntity(base.Id);
					finderMethodInstanceCacheInvalidationStamp = methodInstanceMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return (MethodInstance)methodInstanceMaterializer.GetById(finderMethodInstanceId);
	}

	public MethodInstance GetSpecificFinderMethodInstance()
	{
		if (findSpecificMethodInstanceId == 0 || findSpecificMethodInstanceCacheInvalidationStamp != methodInstanceMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (findSpecificMethodInstanceId == 0 || findSpecificMethodInstanceCacheInvalidationStamp != methodInstanceMaterializer.CacheInvalidationStamp)
				{
					findSpecificMethodInstanceId = methodInstanceMaterializer.GetSpecificFinderMethodInstanceIdForEntity(base.Id);
					findSpecificMethodInstanceCacheInvalidationStamp = methodInstanceMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return (MethodInstance)methodInstanceMaterializer.GetById(findSpecificMethodInstanceId);
	}

	public NamedMethodInstanceDictionary GetViewAccessorMethodInstances()
	{
		if (viewAccessorMethodInstanceIds == null || viewAccessorMethodInstanceCacheInvalidationStamp != methodInstanceMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (viewAccessorMethodInstanceIds == null || viewAccessorMethodInstanceCacheInvalidationStamp != methodInstanceMaterializer.CacheInvalidationStamp)
				{
					viewAccessorMethodInstanceIds = methodInstanceMaterializer.GetViewAccessorMethodInstanceIdsForEntity(base.Id);
					viewAccessorMethodInstanceCacheInvalidationStamp = methodInstanceMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return methodInstanceMaterializer.GetNamedMethodInstanceDictionary(viewAccessorMethodInstanceIds);
	}

	public MethodInstance GetAccessCheckerMethodInstance()
	{
		if (checkAccessMethodInstanceId == 0 || checkAccessMethodInstanceCacheInvalidationStamp != methodInstanceMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (checkAccessMethodInstanceId == 0 || checkAccessMethodInstanceCacheInvalidationStamp != methodInstanceMaterializer.CacheInvalidationStamp)
				{
					checkAccessMethodInstanceId = methodInstanceMaterializer.GetCheckAccessMethodInstanceIdForEntity(base.Id);
					checkAccessMethodInstanceCacheInvalidationStamp = methodInstanceMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return (MethodInstance)methodInstanceMaterializer.GetById(checkAccessMethodInstanceId);
	}

	public NamedAssociationDictionary GetDestinationAssociations()
	{
		if (destinationAssociationIds == null || associationCacheInvalidationStamp != associationMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (destinationAssociationIds == null || associationCacheInvalidationStamp != associationMaterializer.CacheInvalidationStamp)
				{
					destinationAssociationIds = associationMaterializer.GetAssociationIdsForDestinationEntityId(base.Id);
					sourceAssociationIds = null;
					associationCacheInvalidationStamp = associationMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return associationMaterializer.GetNamedAssociationDictionary(destinationAssociationIds);
	}

	public NamedAssociationDictionary GetSourceAssociations()
	{
		if (sourceAssociationIds == null || associationCacheInvalidationStamp != associationMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (sourceAssociationIds == null || associationCacheInvalidationStamp != associationMaterializer.CacheInvalidationStamp)
				{
					sourceAssociationIds = associationMaterializer.GetAssociationIdsForSourceEntityId(base.Id);
					destinationAssociationIds = null;
					associationCacheInvalidationStamp = associationMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return associationMaterializer.GetNamedAssociationDictionary(sourceAssociationIds);
	}

	public IdentifierCollection GetIdentifiers()
	{
		if (identifierIds == null || identifierCacheInvalidationStamp != identifierMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (identifierIds == null || identifierCacheInvalidationStamp != identifierMaterializer.CacheInvalidationStamp)
				{
					identifierIds = identifierMaterializer.GetIdentifierIdsForEntity(base.Id);
					identifierCacheInvalidationStamp = identifierMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return identifierMaterializer.GetIdentifierCollection(identifierIds);
	}

	public int GetIdentifierCount()
	{
		if (identifierIds == null || identifierCacheInvalidationStamp != identifierMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (identifierIds == null || identifierCacheInvalidationStamp != identifierMaterializer.CacheInvalidationStamp)
				{
					identifierIds = identifierMaterializer.GetIdentifierIdsForEntity(base.Id);
					identifierCacheInvalidationStamp = identifierMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return identifierIds.Length;
	}

	public NamedActionDictionary GetActions()
	{
		PortalLog.EnterFunctionTag(925986871u, ULSCat.msoulscat_SPS_BusinessData, "Entity.NamedActionDictionary");
		if (actionIds == null || actionCacheInvalidationStamp != actionMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (actionIds == null || actionCacheInvalidationStamp != actionMaterializer.CacheInvalidationStamp)
				{
					actionIds = actionMaterializer.GetActionIdsForEntity(base.Id);
					actionCacheInvalidationStamp = actionMaterializer.CacheInvalidationStamp;
				}
			}
		}
		NamedActionDictionary namedActionDictionary = actionMaterializer.GetNamedActionDictionary(actionIds);
		PortalLog.LeaveFunctionTag(925986872u, ULSCat.msoulscat_SPS_BusinessData, "Entity.NamedActionDictionary");
		return namedActionDictionary;
	}

	public bool ContainsDefaultAction()
	{
		NamedPropertyDictionary namedPropertyDictionary = GetProperties();
		if (namedPropertyDictionary.ContainsKey("DefaultAction"))
		{
			return namedPropertyDictionary["DefaultAction"] != null;
		}
		return false;
	}

	public Action GetDefaultAction()
	{
		NamedPropertyDictionary namedPropertyDictionary = GetProperties();
		if (!namedPropertyDictionary.ContainsKey("DefaultAction"))
		{
			throw new MissingMetadataPropertyException(StringResourceManager.GetString((LocStringId)8915));
		}
		string text;
		try
		{
			text = Convert.ToString(namedPropertyDictionary["DefaultAction"], CultureInfo.InvariantCulture);
		}
		catch (InvalidCastException inner)
		{
			throw new InvalidMetadataPropertyException(StringResourceManager.GetString((LocStringId)8916), inner);
		}
		foreach (Action value in GetActions().Values)
		{
			if (value.Name == text)
			{
				return value;
			}
		}
		throw new MetadataObjectNotFoundException(typeof(Action), "GetDefaultAction");
	}

	public bool HasFinder()
	{
		foreach (MethodInstance value in GetMethodInstances().Values)
		{
			if (value.MethodInstanceType == MethodInstanceType.Finder)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasSpecificFinder()
	{
		foreach (MethodInstance value in GetMethodInstances().Values)
		{
			if (value.MethodInstanceType == MethodInstanceType.SpecificFinder)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAccessChecker()
	{
		foreach (MethodInstance value in GetMethodInstances().Values)
		{
			if (value.MethodInstanceType == MethodInstanceType.AccessChecker)
			{
				return true;
			}
		}
		return false;
	}

	protected object ExtractTargetAndTouchOuterStreams(Parameter parameter, TypeDescriptor nodeParentTypeDescriptor, object nodeAdapterObject, TypeDescriptor targetTypeDescriptor, TypeDescriptor node, uint recursionLevel)
	{
		if (recursionLevel > 10)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8936), new object[2] { node.Id, 10u }), node, "ParentTypeDescriptorId");
		}
		if (nodeAdapterObject == null)
		{
			return null;
		}
		nodeAdapterObject = parameter.TypeReflector.Get(node, nodeParentTypeDescriptor, nodeAdapterObject);
		if (node.Id == targetTypeDescriptor.Id)
		{
			return nodeAdapterObject;
		}
		object result = null;
		if (!node.IsLeaf())
		{
			foreach (TypeDescriptor childTypeDescriptor in node.GetChildTypeDescriptors())
			{
				object obj = ExtractTargetAndTouchOuterStreams(parameter, node, nodeAdapterObject, targetTypeDescriptor, childTypeDescriptor, checked(recursionLevel + 1));
				if (obj != null)
				{
					result = obj;
				}
			}
		}
		return result;
	}

	internal long[] ExecuteCheckAccessBatch(object[] subIdentifierArrayArray, TypeDescriptor returnTypeDescriptor, TypeDescriptor returnCollectionTypeDescriptor, Parameter returnParameter, CheckAccessMethodInputParameter[] inputParameterDefinitions, MethodInstance checkAccessMethodInstance, Method checkAccessMethod, ParameterCollection inputParameters, IDataSystemUtility dataSystemUtility, LobSystemInstance lobSystemInstance, int entityIdentifierCount)
	{
		if (returnCollectionTypeDescriptor == null)
		{
			throw new InvalidOperationException("must have a collection in the return param");
		}
		object[] overrideArgs = new object[inputParameterDefinitions.Length];
		int num = 0;
		int num2 = 0;
		checked
		{
			foreach (CheckAccessMethodInputParameter checkAccessMethodInputParameter in inputParameterDefinitions)
			{
				if (checkAccessMethodInputParameter.ExpectsIdentifierValues)
				{
					num2 += checkAccessMethodInputParameter.SetIdentifierValues(subIdentifierArrayArray);
				}
				overrideArgs[num++] = checkAccessMethodInputParameter.ParameterInstance;
			}
			if (unchecked(num2 % entityIdentifierCount) != 0 || num2 == 0)
			{
				throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8654), new object[1] { checkAccessMethodInstance.Name }), typeof(Identifier));
			}
			base.ExecuteInternal(lobSystemInstance, lobSystemInstance.GetLobSystem(), checkAccessMethodInstance, checkAccessMethod, inputParameters, ref overrideArgs);
			if (overrideArgs[returnParameter.OrdinalNumber] == null)
			{
				throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8661)));
			}
			object obj = ExtractTargetAndTouchOuterStreams(returnParameter, returnParameter.GetRootTypeDescriptor(), overrideArgs[returnParameter.OrdinalNumber], returnCollectionTypeDescriptor, returnParameter.GetRootTypeDescriptor(), 0u);
			if (obj == null)
			{
				throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8661)));
			}
			TypeDescriptorCollection childTypeDescriptors = returnCollectionTypeDescriptor.GetChildTypeDescriptors();
			if (childTypeDescriptors.Count != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8810), returnCollectionTypeDescriptor.Name, returnCollectionTypeDescriptor.Id, returnParameter.Name, returnParameter.Id), returnCollectionTypeDescriptor, "IsCollection");
			}
			TypeDescriptor typeDescriptor = childTypeDescriptors[0];
			SharedEntityState sharedEntityState = new SharedEntityState(this, typeDescriptor, lobSystemInstance);
			IEntityInstanceEnumerator entityInstanceEnumerator = dataSystemUtility.CreateEntityInstanceDataReader(obj, sharedEntityState);
			if (entityInstanceEnumerator == null)
			{
				throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8661)));
			}
			try
			{
				int num3 = 0;
				long[] array = new long[subIdentifierArrayArray.Length];
				while (entityInstanceEnumerator.MoveNext())
				{
					object adapterObject = entityInstanceEnumerator.Current.AdapterObject;
					object value = returnParameter.TypeReflector.Get(returnTypeDescriptor, typeDescriptor, adapterObject);
					array[num3++] = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				}
				if (num3 == subIdentifierArrayArray.Length)
				{
					return array;
				}
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8655), num3, subIdentifierArrayArray.Length, checkAccessMethod.GetDataClass().Name, checkAccessMethod.GetDataClass().Id));
			}
			finally
			{
				entityInstanceEnumerator.Close();
			}
		}
	}

	internal long[] ExecuteCheckAccessMultithreaded(object[] subIdentifierArrayArray, TypeDescriptor returnTypeDescriptor, TypeDescriptor returnCollectionTypeDescriptor, Parameter returnParameter, CheckAccessMethodInputParameter[] inputParameterDefinitions, MethodInstance checkAccessMethodInstance, Method checkAccessMethod, ParameterCollection inputParameters, IDataSystemUtility dataSystemUtility, LobSystemInstance lobSystemInstance, int entityIdentifierCount)
	{
		int num = 15;
		long[] array = new long[subIdentifierArrayArray.Length];
		checked
		{
			for (int i = 0; i < subIdentifierArrayArray.Length; i += num)
			{
				IList<CheckAccessExecutionContext> list = new List<CheckAccessExecutionContext>(num);
				for (int j = i; j < i + num && j < subIdentifierArrayArray.Length; j++)
				{
					object[] array2 = new object[inputParameterDefinitions.Length];
					int num2 = 0;
					int num3 = 0;
					foreach (CheckAccessMethodInputParameter checkAccessMethodInputParameter in inputParameterDefinitions)
					{
						if (checkAccessMethodInputParameter.ExpectsIdentifierValues)
						{
							num3 += checkAccessMethodInputParameter.SetIdentifierValues(new object[1] { subIdentifierArrayArray[j] });
						}
						array2[num2++] = checkAccessMethodInputParameter.ParameterInstance;
					}
					if (unchecked(num3 % entityIdentifierCount) != 0 || num3 == 0)
					{
						throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8654), new object[1] { checkAccessMethodInstance.Name }), typeof(Identifier));
					}
					CheckAccessExecutionContext checkAccessExecutionContext = new CheckAccessExecutionContext();
					list.Add(checkAccessExecutionContext);
					checkAccessExecutionContext.index = j;
					checkAccessExecutionContext.defaultParameterInstances = array2;
					checkAccessExecutionContext.lobSystemInstance = lobSystemInstance;
					checkAccessExecutionContext.checkAccessMethodInstance = checkAccessMethodInstance;
					checkAccessExecutionContext.checkAccessMethod = checkAccessMethod;
					checkAccessExecutionContext.inputParameters = inputParameters;
					checkAccessExecutionContext.returnTypeDescriptor = returnTypeDescriptor;
					checkAccessExecutionContext.returnCollectionTypeDescriptor = returnCollectionTypeDescriptor;
					checkAccessExecutionContext.returnParameter = returnParameter;
					checkAccessExecutionContext.dataSystemUtility = dataSystemUtility;
					checkAccessExecutionContext.signal = new AutoResetEvent(initialState: false);
					checkAccessExecutionContext.proxy = SqlSessionProvider.Instance().GetCurrentProxy();
					if (SPSecurity.AuthenticationMode == AuthenticationMode.Windows)
					{
						SPThreadPool.QueueUserWorkItemWithImpersonation((WaitCallback)ExecuteCheckAccessWorker, (object)checkAccessExecutionContext);
					}
					else
					{
						SPThreadPool.QueueUserWorkItemWithUserToken((WaitCallback)ExecuteCheckAccessWorker, (object)checkAccessExecutionContext, SPControl.GetContextSite(HttpContext.Current).UserToken);
					}
				}
				for (int l = i; l < i + num && l < subIdentifierArrayArray.Length; l++)
				{
					try
					{
						list[l - i].signal.WaitOne();
					}
					finally
					{
						list[l - i].signal.Close();
					}
					array[list[l - i].index] = list[l - i].effectiveRights;
				}
			}
			return array;
		}
	}

	internal void ExecuteCheckAccessWorker(object executionContext)
	{
		CheckAccessExecutionContext checkAccessExecutionContext = executionContext as CheckAccessExecutionContext;
		object[] overrideArgs = checkAccessExecutionContext.defaultParameterInstances;
		LobSystemInstance lobSystemInstance = checkAccessExecutionContext.lobSystemInstance;
		MethodInstance checkAccessMethodInstance = checkAccessExecutionContext.checkAccessMethodInstance;
		Method checkAccessMethod = checkAccessExecutionContext.checkAccessMethod;
		ParameterCollection inputParameters = checkAccessExecutionContext.inputParameters;
		TypeDescriptor returnTypeDescriptor = checkAccessExecutionContext.returnTypeDescriptor;
		TypeDescriptor returnCollectionTypeDescriptor = checkAccessExecutionContext.returnCollectionTypeDescriptor;
		Parameter returnParameter = checkAccessExecutionContext.returnParameter;
		IDataSystemUtility dataSystemUtility = checkAccessExecutionContext.dataSystemUtility;
		SqlSessionProvider.Instance().SetThreadLocalApplicationProxyToUse(checkAccessExecutionContext.proxy);
		try
		{
			base.ExecuteInternal(lobSystemInstance, lobSystemInstance.GetLobSystem(), checkAccessMethodInstance, checkAccessMethod, inputParameters, ref overrideArgs);
			if (overrideArgs[returnParameter.OrdinalNumber] == null)
			{
				throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8661)));
			}
			if (returnCollectionTypeDescriptor != null)
			{
				object obj = ExtractTargetAndTouchOuterStreams(returnParameter, returnParameter.GetRootTypeDescriptor(), overrideArgs[returnParameter.OrdinalNumber], returnCollectionTypeDescriptor, returnParameter.GetRootTypeDescriptor(), 0u);
				if (obj == null)
				{
					throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8661)));
				}
				TypeDescriptorCollection childTypeDescriptors = returnCollectionTypeDescriptor.GetChildTypeDescriptors();
				if (childTypeDescriptors.Count != 1)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8810), returnCollectionTypeDescriptor.Name, returnCollectionTypeDescriptor.Id, returnParameter.Name, returnParameter.Id), returnCollectionTypeDescriptor, "IsCollection");
				}
				TypeDescriptor typeDescriptor = childTypeDescriptors[0];
				SharedEntityState sharedEntityState = new SharedEntityState(this, typeDescriptor, lobSystemInstance);
				IEntityInstanceEnumerator entityInstanceEnumerator = dataSystemUtility.CreateEntityInstanceDataReader(obj, sharedEntityState);
				if (entityInstanceEnumerator == null)
				{
					throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8661)));
				}
				try
				{
					if (!entityInstanceEnumerator.MoveNext())
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8655), 0, 1, checkAccessMethod.GetDataClass().Name, checkAccessMethod.GetDataClass().Id));
					}
					object adapterObject = entityInstanceEnumerator.Current.AdapterObject;
					if (entityInstanceEnumerator.MoveNext())
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8655), 1, ">1", checkAccessMethod.GetDataClass().Name, checkAccessMethod.GetDataClass().Id));
					}
					object value = returnParameter.TypeReflector.Get(returnTypeDescriptor, typeDescriptor, adapterObject);
					checkAccessExecutionContext.effectiveRights = Convert.ToInt64(value, CultureInfo.InvariantCulture);
					return;
				}
				finally
				{
					entityInstanceEnumerator.Close();
				}
			}
			object obj2 = ExtractTargetAndTouchOuterStreams(returnParameter, returnParameter.GetRootTypeDescriptor(), overrideArgs[returnParameter.OrdinalNumber], returnTypeDescriptor, returnParameter.GetRootTypeDescriptor(), 0u);
			if (obj2 == null)
			{
				throw new BackendNullReturnException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8661)));
			}
			checkAccessExecutionContext.effectiveRights = Convert.ToInt64(obj2, CultureInfo.InvariantCulture);
		}
		catch (Exception ex)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Critical))
			{
				PortalLog.LogStringTag(959983730u, ULSCat.msoulscat_SPS_BusinessData, "An error occurred in an Access Check Worker thread: " + ex.ToString());
			}
			checkAccessExecutionContext.effectiveRights = 0L;
		}
		finally
		{
			SqlSessionProvider.Instance().ResetThreadLocalSharedResourceProviderToUse();
			checkAccessExecutionContext.signal.Set();
		}
	}

	protected new void Initialize()
	{
		estimatedInstanceCount = 10000u;
		identifierIds = null;
		identifierCacheInvalidationStamp = uint.MaxValue;
		finderMethodInstanceId = 0u;
		finderMethodInstanceCacheInvalidationStamp = uint.MaxValue;
		findSpecificMethodInstanceId = 0u;
		findSpecificMethodInstanceCacheInvalidationStamp = uint.MaxValue;
		viewAccessorMethodInstanceIds = null;
		viewAccessorMethodInstanceCacheInvalidationStamp = uint.MaxValue;
		actionIds = null;
		actionCacheInvalidationStamp = uint.MaxValue;
		destinationAssociationIds = null;
		sourceAssociationIds = null;
		associationCacheInvalidationStamp = uint.MaxValue;
	}
}
