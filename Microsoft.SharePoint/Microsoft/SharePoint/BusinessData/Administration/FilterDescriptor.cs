using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035D0 RID: 13776
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class FilterDescriptor : AccessControlledMetadataObject
	{
		// Token: 0x0602007E RID: 131198 RVA: 0x00B1889D File Offset: 0x00B16A9D
		internal FilterDescriptor(uint id, string name, bool isCached, int version, uint methodId, FilterType filterType, string filterField, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
			this.Type = filterType;
			this.FilterField = filterField;
			this.methodId = methodId;
			if (this.methodId == 0U)
			{
				throw new ArgumentOutOfRangeException("methodId");
			}
		}

		// Token: 0x1700A467 RID: 42087
		// (get) Token: 0x0602007F RID: 131199 RVA: 0x00B188D7 File Offset: 0x00B16AD7
		// (set) Token: 0x06020080 RID: 131200 RVA: 0x00B188DF File Offset: 0x00B16ADF
		public FilterType Type
		{
			get
			{
				return this.filterType;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FilterType), value))
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_BadType"), "value");
				}
				this.filterType = value;
			}
		}

		// Token: 0x1700A468 RID: 42088
		// (get) Token: 0x06020081 RID: 131201 RVA: 0x00B18919 File Offset: 0x00B16B19
		// (set) Token: 0x06020082 RID: 131202 RVA: 0x00B18921 File Offset: 0x00B16B21
		public string FilterField
		{
			get
			{
				return this.filterField;
			}
			set
			{
				this.filterField = value;
			}
		}

		// Token: 0x1700A469 RID: 42089
		// (get) Token: 0x06020083 RID: 131203 RVA: 0x00B1892A File Offset: 0x00B16B2A
		public Method Method
		{
			get
			{
				return Method.GetById(this.methodId, this.MetadataCatalog);
			}
		}

		// Token: 0x06020084 RID: 131204 RVA: 0x00B18940 File Offset: 0x00B16B40
		public static FilterDescriptor GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			FilterDescriptorStruct filterDescriptorById = metadataCatalog.ServiceApplicationProxy.GetFilterDescriptorById(id, true, metadataCatalog.PartitionId);
			return FilterDescriptor.CreateFrom(filterDescriptorById, metadataCatalog);
		}

		// Token: 0x06020085 RID: 131205 RVA: 0x00B18978 File Offset: 0x00B16B78
		internal static FilterDescriptor Create(string name, bool isCached, FilterType filterType, string filterField, Method method, AdministrationMetadataCatalog metadataCatalog)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "FilterDescriptor" }), "name");
			}
			if (name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "FilterDescriptor" }), "name");
			}
			if (!Enum.IsDefined(typeof(FilterType), filterType))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_BadType"), "filterType");
			}
			if (!string.IsNullOrEmpty(filterField) && filterField.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_FilterFieldTooLong"), "filterField");
			}
			FilterDescriptorStruct filterDescriptorStruct = new FilterDescriptorStruct(0U, name, isCached, 0, filterField, filterType, method.Id, metadataCatalog.PartitionId);
			FilterDescriptorStruct filterDescriptorStruct2 = (FilterDescriptorStruct)metadataCatalog.ServiceApplicationProxy.Create(filterDescriptorStruct, method.CreateStruct());
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return FilterDescriptor.CreateFrom(filterDescriptorStruct2, metadataCatalog);
		}

		// Token: 0x06020086 RID: 131206 RVA: 0x00B18ABC File Offset: 0x00B16CBC
		public override void Read()
		{
			FilterDescriptorStruct filterDescriptorById = this.MetadataCatalog.ServiceApplicationProxy.GetFilterDescriptorById(base.Id, true, this.MetadataCatalog.PartitionId);
			this.ReadCommon(filterDescriptorById);
			this.filterType = filterDescriptorById.FilterType;
			this.filterField = filterDescriptorById.FilterField;
			if (filterDescriptorById.MethodId != this.methodId)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[] { "Method", "FilterDescriptor" }));
			}
		}

		// Token: 0x06020087 RID: 131207 RVA: 0x00B18B50 File Offset: 0x00B16D50
		public static FilterDescriptor MergeXml(string xml, out string[] errors, PackageContents packageContents, Method method, string settingId)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			FilterDescriptorStruct filterDescriptorStruct = new FilterDescriptorStruct();
			MetadataObjectStruct metadataObjectStruct = filterDescriptorStruct;
			method.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, method.CreateStruct(), ref metadataObjectStruct, settingId);
			filterDescriptorStruct = (FilterDescriptorStruct)metadataObjectStruct;
			method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return FilterDescriptor.CreateFrom(filterDescriptorStruct, method.MetadataCatalog);
		}

		// Token: 0x06020088 RID: 131208 RVA: 0x00B18BE4 File Offset: 0x00B16DE4
		public static FilterDescriptor ReadXml(string xml, out string[] errors, PackageContents packageContents, Method method)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = new FilterDescriptorStruct();
			method.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, method.CreateStruct(), ref metadataObjectStruct);
			method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return FilterDescriptor.CreateFrom((FilterDescriptorStruct)metadataObjectStruct, method.MetadataCatalog);
		}

		// Token: 0x06020089 RID: 131209 RVA: 0x00B18C6F File Offset: 0x00B16E6F
		internal static FilterDescriptor CreateFrom(FilterDescriptorStruct filterDescriptorStruct, AdministrationMetadataCatalog metadataCatalog)
		{
			return new FilterDescriptor(filterDescriptorStruct.Id, filterDescriptorStruct.Name, filterDescriptorStruct.IsCached, filterDescriptorStruct.ObjectVersion, filterDescriptorStruct.MethodId, filterDescriptorStruct.FilterType, filterDescriptorStruct.FilterField, metadataCatalog);
		}

		// Token: 0x0602008A RID: 131210 RVA: 0x00B18CA1 File Offset: 0x00B16EA1
		internal override MetadataObjectStruct CreateStruct()
		{
			return new FilterDescriptorStruct(this);
		}

		// Token: 0x0401A406 RID: 107526
		private FilterType filterType;

		// Token: 0x0401A407 RID: 107527
		private string filterField;

		// Token: 0x0401A408 RID: 107528
		private uint methodId;
	}
}
