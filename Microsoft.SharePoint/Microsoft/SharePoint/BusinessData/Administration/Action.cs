using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035A3 RID: 13731
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class Action : AccessControlledMetadataObject
	{
		// Token: 0x0601FEFF RID: 130815 RVA: 0x00B122E8 File Offset: 0x00B104E8
		internal Action(string name, bool isCached, int version, byte position, bool isOpenedInNewWindow, string url, string imageUrl, uint entityId, uint id, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
			try
			{
				this.Position = position;
			}
			catch (ArgumentException)
			{
				throw new InvalidMetadataObjectException(id, name, "Position", base.GetType());
			}
			this.IsOpenedInNewWindow = isOpenedInNewWindow;
			try
			{
				this.Url = url;
			}
			catch (ArgumentException)
			{
				throw new InvalidMetadataObjectException(id, name, "Url", base.GetType());
			}
			try
			{
				this.ImageUrl = imageUrl;
			}
			catch (ArgumentException)
			{
				throw new InvalidMetadataObjectException(id, name, "ImageUrl", base.GetType());
			}
			this.entityId = entityId;
			this.actionParameterCollection = new ActionParameterCollection(this, metadataCatalog);
		}

		// Token: 0x1700A402 RID: 41986
		// (get) Token: 0x0601FF00 RID: 130816 RVA: 0x00B123A8 File Offset: 0x00B105A8
		public ActionParameterCollection ActionParameters
		{
			get
			{
				return this.actionParameterCollection;
			}
		}

		// Token: 0x1700A403 RID: 41987
		// (get) Token: 0x0601FF01 RID: 130817 RVA: 0x00B123B0 File Offset: 0x00B105B0
		// (set) Token: 0x0601FF02 RID: 130818 RVA: 0x00B123B8 File Offset: 0x00B105B8
		public new string Name
		{
			get
			{
				return base.Name;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadName"), new object[0]), "value");
				}
				if (value.Length > 255)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadNameLength"), new object[0]), "value");
				}
				base.Name = value;
			}
		}

		// Token: 0x1700A404 RID: 41988
		// (get) Token: 0x0601FF03 RID: 130819 RVA: 0x00B12435 File Offset: 0x00B10635
		// (set) Token: 0x0601FF04 RID: 130820 RVA: 0x00B1243D File Offset: 0x00B1063D
		public byte Position
		{
			get
			{
				return this.position;
			}
			set
			{
				if (value == 0)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadPosition"), new object[0]), "value");
				}
				this.position = value;
			}
		}

		// Token: 0x1700A405 RID: 41989
		// (get) Token: 0x0601FF05 RID: 130821 RVA: 0x00B12473 File Offset: 0x00B10673
		// (set) Token: 0x0601FF06 RID: 130822 RVA: 0x00B1247B File Offset: 0x00B1067B
		public bool IsOpenedInNewWindow
		{
			get
			{
				return this.isOpenedInNewWindow;
			}
			set
			{
				this.isOpenedInNewWindow = value;
			}
		}

		// Token: 0x1700A406 RID: 41990
		// (get) Token: 0x0601FF07 RID: 130823 RVA: 0x00B12484 File Offset: 0x00B10684
		// (set) Token: 0x0601FF08 RID: 130824 RVA: 0x00B1248C File Offset: 0x00B1068C
		public string Url
		{
			get
			{
				return this.url;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadUrl"), new object[0]), "value");
				}
				if (value.Length > 2080)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadUrlLength"), new object[0]), "value");
				}
				this.url = value;
			}
		}

		// Token: 0x1700A407 RID: 41991
		// (get) Token: 0x0601FF09 RID: 130825 RVA: 0x00B12509 File Offset: 0x00B10709
		// (set) Token: 0x0601FF0A RID: 130826 RVA: 0x00B12514 File Offset: 0x00B10714
		public string ImageUrl
		{
			get
			{
				return this.imageUrl;
			}
			set
			{
				if (value != null && value.Length > 2080)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadImageUrlLength"), new object[0]), "value");
				}
				this.imageUrl = value;
			}
		}

		// Token: 0x1700A408 RID: 41992
		// (get) Token: 0x0601FF0B RID: 130827 RVA: 0x00B12562 File Offset: 0x00B10762
		public Entity Entity
		{
			get
			{
				return Entity.GetById(this.entityId, this.MetadataCatalog);
			}
		}

		// Token: 0x0601FF0C RID: 130828 RVA: 0x00B12578 File Offset: 0x00B10778
		public static Action GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			ActionStruct actionById = metadataCatalog.ServiceApplicationProxy.GetActionById(id, true, metadataCatalog.PartitionId);
			return Action.CreateFrom(actionById, metadataCatalog);
		}

		// Token: 0x0601FF0D RID: 130829 RVA: 0x00B125B0 File Offset: 0x00B107B0
		internal static Action Create(string name, bool isCached, byte position, bool isOpenedInNewWindow, string url, string imageUrl, Entity entity, AdministrationMetadataCatalog metadataCatalog)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadName"), "name");
			}
			if (name.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadNameLength"), "name");
			}
			if (string.IsNullOrEmpty(url))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadUrl"), "url");
			}
			if (url.Length > 2080)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadUrlLength"), "url");
			}
			if (imageUrl != null && imageUrl.Length > 2080)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadImageUrlLength"), "imageUrl");
			}
			if (position == 0)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadPosition"), "position");
			}
			ActionStruct actionStruct = new ActionStruct(0U, name, isCached, 0, metadataCatalog.PartitionId, position, isOpenedInNewWindow, imageUrl, url, entity.Id);
			ActionStruct actionStruct2 = (ActionStruct)metadataCatalog.ServiceApplicationProxy.Create(actionStruct, entity.CreateStruct());
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Action.CreateFrom(actionStruct2, metadataCatalog);
		}

		// Token: 0x0601FF0E RID: 130830 RVA: 0x00B126E8 File Offset: 0x00B108E8
		public override void Read()
		{
			ActionStruct actionById = this.MetadataCatalog.ServiceApplicationProxy.GetActionById(base.Id, true, this.MetadataCatalog.PartitionId);
			this.ReadCommon(actionById);
			this.Position = actionById.Position;
			this.IsOpenedInNewWindow = actionById.IsOpenedInNewWindow;
			this.Url = actionById.Url;
			this.ImageUrl = actionById.ImageUrl;
			if (this.entityId != actionById.EntityId)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[] { "Entity", "Action" }));
			}
		}

		// Token: 0x0601FF0F RID: 130831 RVA: 0x00B12794 File Offset: 0x00B10994
		public static Action MergeXml(string xml, out string[] errors, PackageContents packageContents, Entity entity, string settingId)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = new ActionStruct();
			entity.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, entity.CreateStruct(), ref metadataObjectStruct, settingId);
			entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Action.CreateFrom((ActionStruct)metadataObjectStruct, entity.MetadataCatalog);
		}

		// Token: 0x0601FF10 RID: 130832 RVA: 0x00B12824 File Offset: 0x00B10A24
		public static Action ReadXml(string xml, out string[] errors, PackageContents packageContents, Entity entity)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = new ActionStruct();
			entity.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, entity.CreateStruct(), ref metadataObjectStruct);
			entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Action.CreateFrom((ActionStruct)metadataObjectStruct, entity.MetadataCatalog);
		}

		// Token: 0x0601FF11 RID: 130833 RVA: 0x00B128B0 File Offset: 0x00B10AB0
		internal static Action CreateFrom(ActionStruct actionStruct, AdministrationMetadataCatalog metadataCatalog)
		{
			return new Action(actionStruct.Name, actionStruct.IsCached, actionStruct.ObjectVersion, actionStruct.Position, actionStruct.IsOpenedInNewWindow, actionStruct.Url, actionStruct.ImageUrl, actionStruct.EntityId, actionStruct.Id, metadataCatalog);
		}

		// Token: 0x0601FF12 RID: 130834 RVA: 0x00B128F9 File Offset: 0x00B10AF9
		internal override MetadataObjectStruct CreateStruct()
		{
			return new ActionStruct(this);
		}

		// Token: 0x0401A38B RID: 107403
		private ActionParameterCollection actionParameterCollection;

		// Token: 0x0401A38C RID: 107404
		private byte position;

		// Token: 0x0401A38D RID: 107405
		private bool isOpenedInNewWindow;

		// Token: 0x0401A38E RID: 107406
		private string url;

		// Token: 0x0401A38F RID: 107407
		private string imageUrl;

		// Token: 0x0401A390 RID: 107408
		private uint entityId;
	}
}
