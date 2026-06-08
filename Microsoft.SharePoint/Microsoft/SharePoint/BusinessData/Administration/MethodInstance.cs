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
	// Token: 0x020035BB RID: 13755
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class MethodInstance : IndividuallySecurableMetadataObject
	{
		// Token: 0x0601FF96 RID: 130966 RVA: 0x00B148D4 File Offset: 0x00B12AD4
		internal MethodInstance(uint id, string name, bool isCached, int version, uint methodId, MethodInstanceType methodInstanceType, uint returnTypeDescriptorId, bool isDefault, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
			this.methodId = methodId;
			if (this.methodId == 0U)
			{
				throw new ArgumentOutOfRangeException("methodId");
			}
			this.MethodInstanceType = methodInstanceType;
			this.returnTypeDescriptorId = returnTypeDescriptorId;
			this.isDefault = isDefault;
		}

		// Token: 0x1700A424 RID: 42020
		// (get) Token: 0x0601FF97 RID: 130967 RVA: 0x00B14921 File Offset: 0x00B12B21
		public uint MethodId
		{
			get
			{
				return this.methodId;
			}
		}

		// Token: 0x1700A425 RID: 42021
		// (get) Token: 0x0601FF98 RID: 130968 RVA: 0x00B14929 File Offset: 0x00B12B29
		public Method Method
		{
			get
			{
				return Method.GetById(this.methodId, this.MetadataCatalog);
			}
		}

		// Token: 0x1700A426 RID: 42022
		// (get) Token: 0x0601FF99 RID: 130969 RVA: 0x00B1493C File Offset: 0x00B12B3C
		// (set) Token: 0x0601FF9A RID: 130970 RVA: 0x00B14944 File Offset: 0x00B12B44
		public MethodInstanceType MethodInstanceType
		{
			get
			{
				return this.methodInstanceType;
			}
			set
			{
				this.methodInstanceType = value;
			}
		}

		// Token: 0x1700A427 RID: 42023
		// (get) Token: 0x0601FF9B RID: 130971 RVA: 0x00B1494D File Offset: 0x00B12B4D
		// (set) Token: 0x0601FF9C RID: 130972 RVA: 0x00B14955 File Offset: 0x00B12B55
		public bool IsDefault
		{
			get
			{
				return this.isDefault;
			}
			set
			{
				this.isDefault = value;
			}
		}

		// Token: 0x1700A428 RID: 42024
		// (get) Token: 0x0601FF9D RID: 130973 RVA: 0x00B1495E File Offset: 0x00B12B5E
		public bool HasReturnTypeDescriptor
		{
			get
			{
				return this.returnTypeDescriptorId != 0U;
			}
		}

		// Token: 0x1700A429 RID: 42025
		// (get) Token: 0x0601FF9E RID: 130974 RVA: 0x00B1496C File Offset: 0x00B12B6C
		// (set) Token: 0x0601FF9F RID: 130975 RVA: 0x00B1499C File Offset: 0x00B12B9C
		public virtual TypeDescriptor ReturnTypeDescriptor
		{
			get
			{
				if (this.returnTypeDescriptorId != 0U)
				{
					return TypeDescriptor.GetById(this.returnTypeDescriptorId, this.MetadataCatalog);
				}
				throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), "ReturnTypeDescriptor");
			}
			set
			{
				if (value != null)
				{
					if (value.Parameter.Method != null && value.Parameter.Method.Id != this.methodId)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadReturnTypeDescriptor"), new object[] { base.Name, base.Id }));
					}
					this.returnTypeDescriptorId = value.Id;
					return;
				}
				else
				{
					if (this.MethodInstanceType == MethodInstanceType.Associator || this.MethodInstanceType == MethodInstanceType.Creator || this.MethodInstanceType == MethodInstanceType.Deleter || this.MethodInstanceType == MethodInstanceType.Disassociator || this.MethodInstanceType == MethodInstanceType.GenericInvoker || this.MethodInstanceType == MethodInstanceType.Updater)
					{
						this.returnTypeDescriptorId = 0U;
						return;
					}
					throw new ArgumentNullException("value");
				}
			}
		}

		// Token: 0x0601FFA0 RID: 130976 RVA: 0x00B14A68 File Offset: 0x00B12C68
		public static MethodInstance GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			MethodInstanceStruct methodInstanceById = metadataCatalog.ServiceApplicationProxy.GetMethodInstanceById(id, true, metadataCatalog.PartitionId);
			return MethodInstance.CreateFrom(methodInstanceById, metadataCatalog);
		}

		// Token: 0x0601FFA1 RID: 130977 RVA: 0x00B14AA0 File Offset: 0x00B12CA0
		internal static MethodInstance Create(string name, bool isCached, TypeDescriptor returnTypeDescriptor, MethodInstanceType type, bool isDefault, Method method, AdministrationMetadataCatalog metadataCatalog)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "MethodInstance" }), "name");
			}
			if (name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "MethodInstance" }), "name");
			}
			if (returnTypeDescriptor != null && returnTypeDescriptor.Parameter.Direction == DirectionType.In)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadDirection"), "returnTypeDescriptor");
			}
			uint num = ((returnTypeDescriptor == null) ? 0U : returnTypeDescriptor.Id);
			MethodInstanceStruct methodInstanceStruct = new MethodInstanceStruct(0U, name, isCached, 0, type, isDefault, method.Id, num, metadataCatalog.PartitionId);
			MethodInstanceStruct methodInstanceStruct2 = (MethodInstanceStruct)metadataCatalog.ServiceApplicationProxy.Create(methodInstanceStruct, method.CreateStruct());
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return MethodInstance.CreateFrom(methodInstanceStruct2, metadataCatalog);
		}

		// Token: 0x0601FFA2 RID: 130978 RVA: 0x00B14BC0 File Offset: 0x00B12DC0
		public override void Read()
		{
			MethodInstanceStruct methodInstanceById = this.MetadataCatalog.ServiceApplicationProxy.GetMethodInstanceById(base.Id, true, this.MetadataCatalog.PartitionId);
			this.ReadCommon(methodInstanceById);
			this.MethodInstanceType = methodInstanceById.MethodInstanceType;
			if (methodInstanceById.ReturnTypeDescriptorId != 0U)
			{
				this.ReturnTypeDescriptor = TypeDescriptor.CreateFrom(this.MetadataCatalog.ServiceApplicationProxy.GetTypeDescriptorById(methodInstanceById.ReturnTypeDescriptorId, true, methodInstanceById.PartitionId), this.MetadataCatalog);
			}
			this.IsDefault = methodInstanceById.IsDefault;
			if (this.methodId != methodInstanceById.MethodId)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[] { "Method", "MethodInstance" }));
			}
		}

		// Token: 0x0601FFA3 RID: 130979 RVA: 0x00B14C8C File Offset: 0x00B12E8C
		public static MethodInstance MergeXml(string xml, out string[] errors, PackageContents packageContents, Method method, string settingId)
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
			MetadataObjectStruct metadataObjectStruct = new MethodInstanceStruct();
			method.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, method.CreateStruct(), ref metadataObjectStruct, settingId);
			method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return MethodInstance.CreateFrom((MethodInstanceStruct)metadataObjectStruct, method.MetadataCatalog);
		}

		// Token: 0x0601FFA4 RID: 130980 RVA: 0x00B14D1C File Offset: 0x00B12F1C
		public static MethodInstance ReadXml(string xml, out string[] errors, PackageContents packageContents, Method method)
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
			MetadataObjectStruct metadataObjectStruct = new MethodInstanceStruct();
			method.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, method.CreateStruct(), ref metadataObjectStruct);
			method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return MethodInstance.CreateFrom((MethodInstanceStruct)metadataObjectStruct, method.MetadataCatalog);
		}

		// Token: 0x0601FFA5 RID: 130981 RVA: 0x00B14DA8 File Offset: 0x00B12FA8
		internal static MethodInstance CreateFrom(MethodInstanceStruct methodInstanceStruct, AdministrationMetadataCatalog metadataCatalog)
		{
			return new MethodInstance(methodInstanceStruct.Id, methodInstanceStruct.Name, methodInstanceStruct.IsCached, methodInstanceStruct.ObjectVersion, methodInstanceStruct.MethodId, methodInstanceStruct.MethodInstanceType, methodInstanceStruct.ReturnTypeDescriptorId, methodInstanceStruct.IsDefault, metadataCatalog);
		}

		// Token: 0x0601FFA6 RID: 130982 RVA: 0x00B14DEB File Offset: 0x00B12FEB
		internal override MetadataObjectStruct CreateStruct()
		{
			return new MethodInstanceStruct(this);
		}

		// Token: 0x0401A3B4 RID: 107444
		private uint methodId;

		// Token: 0x0401A3B5 RID: 107445
		private uint returnTypeDescriptorId;

		// Token: 0x0401A3B6 RID: 107446
		private bool isDefault;

		// Token: 0x0401A3B7 RID: 107447
		private MethodInstanceType methodInstanceType;
	}
}
