using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class FilterDescriptor : MetadataObject, IFilterDescriptor, IMetadataObject, IMetadataStruct, IFilterDescriptorInternal
{
	private FilterType filterType;

	private Type filterImplType;

	private Method method;

	private TypeDescriptorCollection typeDescriptors;

	private string filterField;

	public FilterType Type => filterType;

	public Type FilterType
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Expected I4, but got Unknown
			if (filterImplType == null)
			{
				FilterType type = Type;
				switch (type - 1)
				{
				case 0:
					filterImplType = typeof(ComparisonFilter);
					break;
				case 2:
					filterImplType = typeof(LastIdFilter);
					break;
				case 3:
					filterImplType = typeof(LimitFilter);
					break;
				case 4:
					filterImplType = typeof(PageNumberFilter);
					break;
				case 5:
					filterImplType = typeof(PasswordCredentialFilter);
					break;
				case 7:
					filterImplType = typeof(SsoTicketFilter);
					break;
				case 9:
					filterImplType = typeof(UserContextFilter);
					break;
				case 10:
					filterImplType = typeof(UsernameCredentialFilter);
					break;
				case 11:
					filterImplType = typeof(UserProfileFilter);
					break;
				case 12:
					filterImplType = typeof(WildcardFilter);
					break;
				case 13:
					filterImplType = typeof(InputFilter);
					break;
				case 15:
					filterImplType = typeof(InputOutputFilter);
					break;
				case 14:
					filterImplType = typeof(OutputFilter);
					break;
				case 16:
					filterImplType = typeof(BatchingFilter);
					break;
				case 17:
					filterImplType = typeof(BatchingTerminationFilter);
					break;
				case 8:
					filterImplType = typeof(TimestampFilter);
					break;
				case 18:
					filterImplType = typeof(UserCultureFilter);
					break;
				case 19:
					filterImplType = typeof(ActivityIdFilter);
					break;
				case 20:
					filterImplType = typeof(SortingFilter);
					break;
				}
			}
			return filterImplType;
		}
	}

	public string FilterField => filterField;

	internal FilterDescriptor(string name, IDynamicMetadataProvider provider, FilterType filterType, string filterField, Method method)
		: base(name, provider)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		this.filterType = filterType;
		this.method = method;
		this.filterField = filterField;
	}

	public IMethod GetMethod()
	{
		return (IMethod)(object)method;
	}

	public ITypeDescriptorCollection GetTypeDescriptors()
	{
		if (typeDescriptors == null)
		{
			if (base.DynamicMetadataProvider != null)
			{
				typeDescriptors = base.DynamicMetadataProvider.GetFilterDescriptorTypeDescriptors(this);
			}
			else
			{
				typeDescriptors = new TypeDescriptorCollection();
			}
		}
		return (ITypeDescriptorCollection)(object)typeDescriptors;
	}

	internal void AddTypeDescriptor(ITypeDescriptor typeDescriptor)
	{
		TypeDescriptorCollection typeDescriptorCollection = GetTypeDescriptors() as TypeDescriptorCollection;
		if (typeDescriptorCollection == null)
		{
			typeDescriptorCollection = new TypeDescriptorCollection();
			if (typeDescriptors != null)
			{
				foreach (ITypeDescriptor typeDescriptor2 in typeDescriptors)
				{
					typeDescriptorCollection.Add(typeDescriptor2);
				}
			}
			typeDescriptors = typeDescriptorCollection;
		}
		typeDescriptorCollection.Add(typeDescriptor);
	}

	string IFilterDescriptorInternal.GetSystemWildcardCharacter()
	{
		string result = "*";
		INamedPropertyDictionary val = ((IMetadataObject)GetMethod().GetDataClass().GetLobSystem()).GetProperties();
		if (((IReadOnlyDictionary<string, object>)(object)val).ContainsKey("WildcardCharacter"))
		{
			result = ((IReadOnlyDictionary<string, object>)(object)val)["WildcardCharacter"] as string;
			result = result.Trim();
		}
		return result;
	}

	string IFilterDescriptorInternal.GetSystemWildcardCharacterEscapeFormat()
	{
		string result = "\\{0}";
		INamedPropertyDictionary val = ((IMetadataObject)GetMethod().GetDataClass().GetLobSystem()).GetProperties();
		if (((IReadOnlyDictionary<string, object>)(object)val).ContainsKey("WildcardCharacterEscapeFormat"))
		{
			result = ((IReadOnlyDictionary<string, object>)(object)val)["WildcardCharacterEscapeFormat"] as string;
			result = result.Trim();
		}
		return result;
	}

	internal static FilterDescriptor ReadXml(XmlReader xmlReader, ParseContext parseContext, Method method, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		return FilterDescriptorParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, FilterType type, string filterField)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			FilterDescriptor filterDescriptor = new FilterDescriptor(name, null, type, filterField, method);
			filterDescriptor.SetDefaultDisplayName((displayName != null) ? displayName : name);
			return filterDescriptor;
		}, delegate(FilterDescriptor filterDescriptor)
		{
			filterDescriptor.ReadResources(xmlReader, parseContext, packageContents);
		});
	}

	internal static FilterDescriptor MergeXml(XmlReader xmlReader, ParseContext parseContext, Method method, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		return FilterDescriptorParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			foreach (IFilterDescriptor item in (IEnumerable<IFilterDescriptor>)method.GetFilterDescriptors())
			{
				if (((IMetadataStruct)item).Name.Equals(name))
				{
					return (FilterDescriptor)(object)item;
				}
			}
			return (FilterDescriptor)null;
		}, delegate(FilterDescriptor filterDescriptor)
		{
			filterDescriptor.ReadResources(xmlReader, parseContext, packageContents);
		});
	}
}
