using System;
using System.Collections.Generic;
using System.Data.Services;
using System.Data.Services.Providers;
using System.Globalization;
using Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class ODataMetadataProvider : ODataMetadataProviderBase, IDataServiceMetadataProvider
{
	private Dictionary<string, ResourceSet> entitySetCache = new Dictionary<string, ResourceSet>();

	private bool langTestDone;

	private IOdataResourceManager resourceManager = OdataResourceManager.Instance;

	public string ContainerName => "ReportingData";

	public string ContainerNamespace => "Microsoft.Office.Project.Server";

	public IEnumerable<ResourceSet> ResourceSets
	{
		get
		{
			context.Error.SendTraceTag(1832481379u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Entity Sets Requested");
			ThrowIfLanguageNotInstalled();
			foreach (string entityCollection in ODataMetadataProviderBase.entitySetEntityTypeMapping.Domain)
			{
				string ResourceSetName = resourceManager.GetStringValue(entityCollection, context.LanguageCulture);
				TryResolveResourceSet(ResourceSetName, out var result);
				yield return result;
			}
			context.Error.SendTraceTag(1832481380u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Entity Sets Resolved");
		}
	}

	public IEnumerable<ResourceType> Types
	{
		get
		{
			context.Error.SendTraceTag(1832481381u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Entity Types Requested");
			ThrowIfLanguageNotInstalled();
			foreach (string entityType in ODataMetadataProviderBase.entitySetEntityTypeMapping.Range)
			{
				string ResourceTypeName = resourceManager.GetStringValue(entityType, context.LanguageCulture);
				TryResolveResourceType(ResourceTypeName, out var result);
				yield return result;
			}
			context.Error.SendTraceTag(1832481382u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Entity Types Resolved");
		}
	}

	public IEnumerable<ServiceOperation> ServiceOperations => (IEnumerable<ServiceOperation>)(object)new ServiceOperation[0];

	protected ODataMetadataProvider(IODataContext context)
		: base(context)
	{
	}

	public static IDataServiceMetadataProvider GetInstance(IODataContext context)
	{
		return (IDataServiceMetadataProvider)(object)new ODataMetadataProvider(context);
	}

	public IEnumerable<ResourceType> GetDerivedTypes(ResourceType entityType)
	{
		return (IEnumerable<ResourceType>)(object)new ResourceType[0];
	}

	public bool HasDerivedTypes(ResourceType entityType)
	{
		return false;
	}

	public bool TryResolveServiceOperation(string name, out ServiceOperation serviceOperation)
	{
		serviceOperation = null;
		return false;
	}

	public bool TryResolveResourceSet(string entitySetName, out ResourceSet entitySet)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		ThrowIfLanguageNotInstalled();
		if (string.IsNullOrEmpty(entitySetName))
		{
			throw new ArgumentNullException("entitySetName");
		}
		context.Error.SendTraceTag(1832481383u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Resolving EntitySet: {0}.", entitySetName);
		entitySet = null;
		string resourceIdForString = resourceManager.GetResourceIdForString(entitySetName, context.LanguageCulture);
		if (!ODataMetadataProviderBase.entitySetEntityTypeMapping.TryGetDomain(resourceIdForString, out var value))
		{
			context.Error.SendTraceTag(1832481384u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Failed to resolve EntitySet: Unrecognized name ({0}).", entitySetName);
			return false;
		}
		if (!entitySetCache.TryGetValue(entitySetName, out entitySet))
		{
			string stringValue = resourceManager.GetStringValue(value, context.LanguageCulture);
			ResourceType val = CreateEntityType(stringValue);
			if (val == null)
			{
				context.Error.SendTraceTag(1832481385u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "Failed to resolve EntitySet. EntityType '{0}' could not be resolved.", entitySetName);
				entitySet = null;
				return false;
			}
			entitySet = new ResourceSet(entitySetName, val);
			entitySet.UseMetadataKeyOrder = true;
			val.SetCorrespondingEntitySet(entitySet);
			entitySet.SetReadOnly();
			entitySetCache.Add(entitySetName, entitySet);
		}
		context.Error.SendTraceTag(1832481386u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Successfully resolved EntitySet '{0}'.", entitySetName);
		return true;
	}

	public bool TryResolveResourceType(string entityTypeName, out ResourceType entityType)
	{
		ThrowIfLanguageNotInstalled();
		if (string.IsNullOrEmpty(entityTypeName))
		{
			throw new ArgumentNullException("entityTypeName");
		}
		context.Error.SendTraceTag(1832481387u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Resolving EntityType: {0}", entityTypeName);
		entityType = null;
		string resourceIdForString = resourceManager.GetResourceIdForString(entityTypeName, context.LanguageCulture);
		if (!ODataMetadataProviderBase.entitySetEntityTypeMapping.TryGetRange(resourceIdForString, out var value))
		{
			context.Error.SendTraceTag(1832481388u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Failed to resolve EntityType: Unrecognized name ({0}).", entityTypeName);
			return false;
		}
		string stringValue = resourceManager.GetStringValue(value, context.LanguageCulture);
		if (!entitySetCache.TryGetValue(stringValue, out var value2) && !TryResolveResourceSet(stringValue, out value2))
		{
			context.Error.SendTraceTag(1832481389u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "Failed to resolve EntityType: Unrecognized name ({0})", entityTypeName);
			return false;
		}
		entityType = value2.ResourceType;
		context.Error.SendTraceTag(1832481390u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Successfully resolved EntityType '{0}'", entityTypeName);
		return true;
	}

	public IEnumerable<ServiceOperation> GetServiceOperationsByResourceType(ResourceType resourceType)
	{
		yield break;
	}

	public ResourceAssociationSet GetResourceAssociationSet(ResourceSet sourceEntitySet, ResourceType sourceEntityType, ResourceProperty sourceEntityProperty)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		if (sourceEntitySet == null)
		{
			throw new ArgumentNullException("sourceEntitySet");
		}
		if (sourceEntityType == null)
		{
			throw new ArgumentNullException("sourceEntityType");
		}
		if (sourceEntityProperty == null)
		{
			throw new ArgumentNullException("sourceEntityProperty");
		}
		if (sourceEntitySet.ResourceType != sourceEntityType)
		{
			throw new ArgumentException("sourceEntitySet contains items of different type than sourceEntityType");
		}
		ThrowIfLanguageNotInstalled();
		context.Error.SendTraceTag(1832481391u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Resolving AssociationSet for EntitySet={0} EntityType={1} PropertyName={2}", sourceEntitySet.Name, sourceEntityType.Name, sourceEntityProperty.Name);
		try
		{
			if (CachedPropertyInformation.TryGetCorrespondingAssociationSet(sourceEntityProperty, out var associationSet))
			{
				return associationSet;
			}
			ResourceProperty correspondingTargetNavigationalProperty = CachedPropertyInformation.GetCorrespondingTargetNavigationalProperty(sourceEntityProperty);
			ResourceSet correspondingEntitySet = sourceEntityProperty.ResourceType.GetCorrespondingEntitySet();
			ResourceAssociationSetEnd val = new ResourceAssociationSetEnd(sourceEntitySet, sourceEntityType, sourceEntityProperty);
			ResourceAssociationSetEnd val2 = new ResourceAssociationSetEnd(correspondingEntitySet, sourceEntityProperty.ResourceType, correspondingTargetNavigationalProperty);
			associationSet = new ResourceAssociationSet(sourceEntityProperty.GetAssociationName(sourceEntitySet, correspondingTargetNavigationalProperty, correspondingEntitySet), val, val2);
			CachedPropertyInformation.CacheCorrespondingAssociationSet(sourceEntityProperty, associationSet);
			if (correspondingTargetNavigationalProperty != null)
			{
				CachedPropertyInformation.CacheCorrespondingAssociationSet(correspondingTargetNavigationalProperty, associationSet);
			}
			context.Error.SendTraceTag(1832481392u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Successfully resolved AssociationSet {0} for EntitySet={1} EntityType={2} Property={3}", associationSet.Name, sourceEntitySet.Name, sourceEntityType.Name, sourceEntityProperty.Name);
			return associationSet;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1832481393u, ULSCat.msoulscat_PS_OData, ex, "Failed to resolve AssociationSet for EntitySet={0} EntityType={1} PropertyName={2}", sourceEntitySet.Name, sourceEntityType.Name, sourceEntityProperty.Name);
			throw;
		}
	}

	private ResourceType CreateEntityType(string entityTypeName)
	{
		if (!TryResolveResourceTypeGenerated(entityTypeName, (IDataServiceMetadataProvider)(object)this, out var entityType))
		{
			context.Error.SendTraceTag(1832481394u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "Failed to resolve EntityType: Unrecognized name ({0}). ", entityTypeName);
			throw new ArgumentException("Failed to resolve entityTypeName: " + entityTypeName);
		}
		return entityType;
	}

	private void ThrowIfLanguageNotInstalled()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (!langTestDone)
		{
			if (!IsLanguageInstalled(context.LanguageCulture))
			{
				context.Error.SendTraceTag(856713u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "The requested language {0} is not supported or currently installed", context.LanguageCulture.Name);
				throw new DataServiceException(404, string.Format(context.LanguageCulture, "The requested langauage {0} is not supported or currently installed.", new object[1] { context.LanguageCulture.Name }));
			}
			langTestDone = true;
		}
	}

	private bool IsLanguageInstalled(CultureInfo culture)
	{
		if (context.PSLanguages == null)
		{
			context.Error.SendTraceTag(856714u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "Failed to load Project Server Languages.");
			throw new ArgumentException("Failed to load Project Server Languages.");
		}
		return context.PSLanguages.Contains(culture.LCID);
	}
}
