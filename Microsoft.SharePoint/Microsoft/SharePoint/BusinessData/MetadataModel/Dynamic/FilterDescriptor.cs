using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x0200368C RID: 13964
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class FilterDescriptor : MetadataObject, IFilterDescriptor, IMetadataObject, IMetadataStruct, IFilterDescriptorInternal
	{
		// Token: 0x060205FC RID: 132604 RVA: 0x00B34E36 File Offset: 0x00B33036
		internal FilterDescriptor(string name, IDynamicMetadataProvider provider, FilterType filterType, string filterField, Method method)
			: base(name, provider)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			this.filterType = filterType;
			this.method = method;
			this.filterField = filterField;
		}

		// Token: 0x1700A59D RID: 42397
		// (get) Token: 0x060205FD RID: 132605 RVA: 0x00B34E66 File Offset: 0x00B33066
		public FilterType Type
		{
			get
			{
				return this.filterType;
			}
		}

		// Token: 0x1700A59E RID: 42398
		// (get) Token: 0x060205FE RID: 132606 RVA: 0x00B34E70 File Offset: 0x00B33070
		public Type FilterType
		{
			get
			{
				if (this.filterImplType == null)
				{
					switch (this.Type)
					{
					case Microsoft.BusinessData.MetadataModel.FilterType.Comparison:
						this.filterImplType = typeof(ComparisonFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.LastId:
						this.filterImplType = typeof(LastIdFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.Limit:
						this.filterImplType = typeof(LimitFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.PageNumber:
						this.filterImplType = typeof(PageNumberFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.Password:
						this.filterImplType = typeof(PasswordCredentialFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.SsoTicket:
						this.filterImplType = typeof(SsoTicketFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.Timestamp:
						this.filterImplType = typeof(TimestampFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.UserContext:
						this.filterImplType = typeof(UserContextFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.Username:
						this.filterImplType = typeof(UsernameCredentialFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.UserProfile:
						this.filterImplType = typeof(UserProfileFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.Wildcard:
						this.filterImplType = typeof(WildcardFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.Input:
						this.filterImplType = typeof(InputFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.Output:
						this.filterImplType = typeof(OutputFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.InputOutput:
						this.filterImplType = typeof(InputOutputFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.Batching:
						this.filterImplType = typeof(BatchingFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.BatchingTermination:
						this.filterImplType = typeof(BatchingTerminationFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.UserCulture:
						this.filterImplType = typeof(UserCultureFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.ActivityId:
						this.filterImplType = typeof(ActivityIdFilter);
						break;
					case Microsoft.BusinessData.MetadataModel.FilterType.Sorting:
						this.filterImplType = typeof(SortingFilter);
						break;
					}
				}
				return this.filterImplType;
			}
		}

		// Token: 0x1700A59F RID: 42399
		// (get) Token: 0x060205FF RID: 132607 RVA: 0x00B35071 File Offset: 0x00B33271
		public string FilterField
		{
			get
			{
				return this.filterField;
			}
		}

		// Token: 0x06020600 RID: 132608 RVA: 0x00B35079 File Offset: 0x00B33279
		public IMethod GetMethod()
		{
			return this.method;
		}

		// Token: 0x06020601 RID: 132609 RVA: 0x00B35081 File Offset: 0x00B33281
		public ITypeDescriptorCollection GetTypeDescriptors()
		{
			if (this.typeDescriptors == null)
			{
				if (base.DynamicMetadataProvider != null)
				{
					this.typeDescriptors = base.DynamicMetadataProvider.GetFilterDescriptorTypeDescriptors(this);
				}
				else
				{
					this.typeDescriptors = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection();
				}
			}
			return this.typeDescriptors;
		}

		// Token: 0x06020602 RID: 132610 RVA: 0x00B350B8 File Offset: 0x00B332B8
		internal void AddTypeDescriptor(ITypeDescriptor typeDescriptor)
		{
			Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection typeDescriptorCollection = this.GetTypeDescriptors() as Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection;
			if (typeDescriptorCollection == null)
			{
				typeDescriptorCollection = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection();
				if (this.typeDescriptors != null)
				{
					foreach (ITypeDescriptor typeDescriptor2 in this.typeDescriptors)
					{
						typeDescriptorCollection.Add(typeDescriptor2);
					}
				}
				this.typeDescriptors = typeDescriptorCollection;
			}
			typeDescriptorCollection.Add(typeDescriptor);
		}

		// Token: 0x06020603 RID: 132611 RVA: 0x00B35130 File Offset: 0x00B33330
		string IFilterDescriptorInternal.GetSystemWildcardCharacter()
		{
			string text = "*";
			INamedPropertyDictionary properties = this.GetMethod().GetDataClass().GetLobSystem()
				.GetProperties();
			if (properties.ContainsKey("WildcardCharacter"))
			{
				text = properties["WildcardCharacter"] as string;
				text = text.Trim();
			}
			return text;
		}

		// Token: 0x06020604 RID: 132612 RVA: 0x00B35180 File Offset: 0x00B33380
		string IFilterDescriptorInternal.GetSystemWildcardCharacterEscapeFormat()
		{
			string text = "\\{0}";
			INamedPropertyDictionary properties = this.GetMethod().GetDataClass().GetLobSystem()
				.GetProperties();
			if (properties.ContainsKey("WildcardCharacterEscapeFormat"))
			{
				text = properties["WildcardCharacterEscapeFormat"] as string;
				text = text.Trim();
			}
			return text;
		}

		// Token: 0x06020605 RID: 132613 RVA: 0x00B35220 File Offset: 0x00B33420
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
			return FilterDescriptorParser.ReadXml<FilterDescriptor>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, FilterType type, string filterField)
			{
				FilterDescriptor filterDescriptor2 = new FilterDescriptor(name, null, type, filterField, method);
				filterDescriptor2.SetDefaultDisplayName((displayName != null) ? displayName : name);
				return filterDescriptor2;
			}, delegate(FilterDescriptor filterDescriptor)
			{
				filterDescriptor.ReadResources(xmlReader, parseContext, packageContents);
			});
		}

		// Token: 0x06020606 RID: 132614 RVA: 0x00B35378 File Offset: 0x00B33578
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
			return FilterDescriptorParser.MergeXml<FilterDescriptor>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				foreach (IFilterDescriptor filterDescriptor2 in method.GetFilterDescriptors())
				{
					if (filterDescriptor2.Name.Equals(name))
					{
						return (FilterDescriptor)filterDescriptor2;
					}
				}
				return null;
			}, delegate(FilterDescriptor filterDescriptor)
			{
				filterDescriptor.ReadResources(xmlReader, parseContext, packageContents);
			});
		}

		// Token: 0x0401A88C RID: 108684
		private FilterType filterType;

		// Token: 0x0401A88D RID: 108685
		private Type filterImplType;

		// Token: 0x0401A88E RID: 108686
		private Method method;

		// Token: 0x0401A88F RID: 108687
		private Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection typeDescriptors;

		// Token: 0x0401A890 RID: 108688
		private string filterField;
	}
}
