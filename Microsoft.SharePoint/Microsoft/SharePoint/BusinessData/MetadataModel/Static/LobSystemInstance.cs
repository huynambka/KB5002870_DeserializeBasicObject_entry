using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x0200384C RID: 14412
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class LobSystemInstance : MetadataObject, ILobSystemInstance, IMetadataObject, IMetadataStruct
	{
		// Token: 0x060213EC RID: 136172 RVA: 0x00B87B30 File Offset: 0x00B85D30
		internal static LobSystemInstance GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
		{
			return (LobSystemInstance)materializerFactory.CreateLobSystemInstanceMaterializer().GetById(metadataObjectId);
		}

		// Token: 0x060213ED RID: 136173 RVA: 0x00B87B50 File Offset: 0x00B85D50
		internal LobSystemInstance(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
			this.Initialize();
		}

		// Token: 0x060213EE RID: 136174 RVA: 0x00B87B6C File Offset: 0x00B85D6C
		public ILobSystem GetLobSystem()
		{
			ILobSystemMaterializer lobSystemMaterializer = base.MaterializerFactory.CreateLobSystemMaterializer();
			if (this.lobSystemObjectCacheInvalidationStamp != lobSystemMaterializer.ObjectCacheInvalidationStamp)
			{
				this.lobSystem = (LobSystem)lobSystemMaterializer.GetById(Convert.ToUInt32(this.lobSystem.Id, CultureInfo.InvariantCulture));
				this.lobSystemObjectCacheInvalidationStamp = lobSystemMaterializer.ObjectCacheInvalidationStamp;
			}
			return this.lobSystem;
		}

		// Token: 0x060213EF RID: 136175 RVA: 0x00B87BD0 File Offset: 0x00B85DD0
		public INamespacedDataClassDictionaryDictionary GetDataClasses()
		{
			return this.GetLobSystem().GetDataClasses();
		}

		// Token: 0x060213F0 RID: 136176 RVA: 0x00B87BEC File Offset: 0x00B85DEC
		public INamespacedEntityDictionaryDictionary GetEntities()
		{
			return this.GetLobSystem().GetEntities();
		}

		// Token: 0x060213F1 RID: 136177 RVA: 0x00B87C06 File Offset: 0x00B85E06
		public void OpenConnection()
		{
			LobSystemInstanceRuntime.Instance.OpenConnection(this, this.threadConnectionDictionary);
		}

		// Token: 0x1700A82D RID: 43053
		// (get) Token: 0x060213F2 RID: 136178 RVA: 0x00B87C19 File Offset: 0x00B85E19
		public object CurrentConnection
		{
			get
			{
				return LobSystemInstanceRuntime.Instance.GetCurrentConnection(this, this.threadConnectionDictionary);
			}
		}

		// Token: 0x060213F3 RID: 136179 RVA: 0x00B87C2C File Offset: 0x00B85E2C
		public void AssociateConnection(object connection)
		{
			LobSystemInstanceRuntime.Instance.AssociateConnection(this, this.threadConnectionDictionary, connection);
		}

		// Token: 0x060213F4 RID: 136180 RVA: 0x00B87C40 File Offset: 0x00B85E40
		public void DisassociateConnection()
		{
			LobSystemInstanceRuntime.Instance.DisassociateConnection(this, this.threadConnectionDictionary);
		}

		// Token: 0x060213F5 RID: 136181 RVA: 0x00B87C53 File Offset: 0x00B85E53
		public void CloseConnection()
		{
			LobSystemInstanceRuntime.Instance.CloseConnection(this, this.threadConnectionDictionary);
		}

		// Token: 0x060213F6 RID: 136182 RVA: 0x00B87C66 File Offset: 0x00B85E66
		public void FlushConnections()
		{
			LobSystemInstanceRuntime.Instance.FlushConnections(this, this.threadConnectionDictionary);
		}

		// Token: 0x060213F7 RID: 136183 RVA: 0x00B87C79 File Offset: 0x00B85E79
		protected new void Initialize()
		{
			this.lobSystem = null;
			this.lobSystemObjectCacheInvalidationStamp = uint.MaxValue;
		}

		// Token: 0x0401AF29 RID: 110377
		internal const string LobSystemFieldName = "lobSystem";

		// Token: 0x0401AF2A RID: 110378
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private LobSystem lobSystem;

		// Token: 0x0401AF2B RID: 110379
		private uint lobSystemObjectCacheInvalidationStamp;

		// Token: 0x0401AF2C RID: 110380
		private IDictionary<Thread, object> threadConnectionDictionary = new Dictionary<Thread, object>();
	}
}
