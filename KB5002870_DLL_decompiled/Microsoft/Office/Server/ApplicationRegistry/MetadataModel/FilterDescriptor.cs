using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FilterDescriptor : MetadataObject
{
	public const string CaseSensitivePropertyName = "CaseSensitive";

	public const string IsDefaultPropertyName = "IsDefault";

	internal const string MethodIdFieldName = "methodId";

	internal const string FilterTypeFieldName = "filterType";

	private static IFilterDescriptorMaterializer filterDescriptorMaterializer = MaterializerFactory.CreateFilterDescriptorMaterializer();

	private static IMethodMaterializer methodMaterializer = MaterializerFactory.CreateMethodMaterializer();

	private static ITypeDescriptorMaterializer typeDescriptorMaterializer = MaterializerFactory.CreateTypeDescriptorMaterializer();

	private static IPropertyMaterializer propertyMaterializer = MaterializerFactory.CreatePropertyMaterializer();

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Type filterType;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint methodId;

	private uint[] typeDescriptorIds;

	private uint typeDescriptorCacheInvalidationStamp;

	private string systemWildcardCharacter;

	private string systemWildcardCharacterEscapeFormat;

	private uint propertyCacheInvalidationStamp;

	public Type FilterType => filterType;

	internal FilterDescriptor()
	{
		Initialize();
	}

	public static FilterDescriptor GetById(uint metadataObjectId)
	{
		PortalLog.EnterFunctionTag(925986873u, ULSCat.msoulscat_SPS_BusinessData, "FilterDescriptor.GetById");
		FilterDescriptor result = (FilterDescriptor)filterDescriptorMaterializer.GetById(metadataObjectId);
		PortalLog.LeaveFunctionTag(925986913u, ULSCat.msoulscat_SPS_BusinessData, "FilterDescriptor.GetById");
		return result;
	}

	public Method GetMethod()
	{
		PortalLog.EnterFunctionTag(925986914u, ULSCat.msoulscat_SPS_BusinessData, "FilterDescriptor.GetMethod");
		Method result = (Method)methodMaterializer.GetById(methodId);
		PortalLog.LeaveFunctionTag(925986915u, ULSCat.msoulscat_SPS_BusinessData, "FilterDescriptor.GetMethod");
		return result;
	}

	public TypeDescriptorCollection GetTypeDescriptors()
	{
		PortalLog.EnterFunctionTag(925986916u, ULSCat.msoulscat_SPS_BusinessData, "FilterDescriptor.GetTypeDescriptorCollection");
		if (typeDescriptorIds == null || typeDescriptorCacheInvalidationStamp != typeDescriptorMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (typeDescriptorIds == null || typeDescriptorCacheInvalidationStamp != typeDescriptorMaterializer.CacheInvalidationStamp)
				{
					typeDescriptorIds = typeDescriptorMaterializer.GetTypeDescriptorIdsForFilterDescriptor(base.Id);
					typeDescriptorCacheInvalidationStamp = typeDescriptorMaterializer.CacheInvalidationStamp;
				}
			}
		}
		TypeDescriptorCollection typeDescriptorCollection = typeDescriptorMaterializer.GetTypeDescriptorCollection(typeDescriptorIds);
		PortalLog.LeaveFunctionTag(925986917u, ULSCat.msoulscat_SPS_BusinessData, "FilterDescriptor.GetTypeDescriptorCollection");
		return typeDescriptorCollection;
	}

	internal string GetSystemWildcardCharacter()
	{
		if (systemWildcardCharacter == null || propertyCacheInvalidationStamp != propertyMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (systemWildcardCharacter == null || propertyCacheInvalidationStamp != propertyMaterializer.CacheInvalidationStamp)
				{
					systemWildcardCharacter = "*";
					systemWildcardCharacterEscapeFormat = "\\{0}";
					NamedPropertyDictionary namedPropertyDictionary = GetMethod().GetDataClass().GetLobSystem().GetProperties();
					if (namedPropertyDictionary.ContainsKey("WildcardCharacter"))
					{
						systemWildcardCharacter = namedPropertyDictionary["WildcardCharacter"] as string;
					}
					if (namedPropertyDictionary.ContainsKey("WildcardCharacterEscapeFormat"))
					{
						systemWildcardCharacterEscapeFormat = namedPropertyDictionary["WildcardCharacterEscapeFormat"] as string;
					}
					if (string.IsNullOrEmpty(systemWildcardCharacter) || string.IsNullOrEmpty(systemWildcardCharacterEscapeFormat))
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8794)), GetMethod().GetDataClass().GetLobSystem(), "Properties");
					}
					propertyCacheInvalidationStamp = propertyMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return systemWildcardCharacter;
	}

	internal string GetSystemWildcardCharacterEscapeFormat()
	{
		if (systemWildcardCharacterEscapeFormat == null || propertyCacheInvalidationStamp != propertyMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (systemWildcardCharacterEscapeFormat == null || propertyCacheInvalidationStamp != propertyMaterializer.CacheInvalidationStamp)
				{
					systemWildcardCharacter = "*";
					systemWildcardCharacterEscapeFormat = "\\{0}";
					NamedPropertyDictionary namedPropertyDictionary = GetMethod().GetDataClass().GetLobSystem().GetProperties();
					if (namedPropertyDictionary.ContainsKey("WildcardCharacterEscapeFormat"))
					{
						systemWildcardCharacterEscapeFormat = namedPropertyDictionary["WildcardCharacterEscapeFormat"] as string;
					}
					if (namedPropertyDictionary.ContainsKey("WildcardCharacter"))
					{
						systemWildcardCharacter = namedPropertyDictionary["WildcardCharacter"] as string;
					}
					if (string.IsNullOrEmpty(systemWildcardCharacter) || string.IsNullOrEmpty(systemWildcardCharacterEscapeFormat))
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8794)), GetMethod().GetDataClass().GetLobSystem(), "Properties");
					}
					propertyCacheInvalidationStamp = propertyMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return systemWildcardCharacterEscapeFormat;
	}

	protected new void Initialize()
	{
		filterType = null;
		methodId = 0u;
		typeDescriptorIds = null;
		typeDescriptorCacheInvalidationStamp = uint.MaxValue;
	}
}
