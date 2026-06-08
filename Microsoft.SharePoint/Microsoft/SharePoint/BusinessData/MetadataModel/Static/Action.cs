using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x02003841 RID: 14401
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class Action : MetadataObject, IAction, IMetadataObject, IMetadataStruct
	{
		// Token: 0x1700A80E RID: 43022
		// (get) Token: 0x06021332 RID: 135986 RVA: 0x00B84685 File Offset: 0x00B82885
		public byte Position
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x1700A80F RID: 43023
		// (get) Token: 0x06021333 RID: 135987 RVA: 0x00B8468D File Offset: 0x00B8288D
		public bool IsOpenedInNewWindow
		{
			get
			{
				return this.isOpenedInNewWindow;
			}
		}

		// Token: 0x1700A810 RID: 43024
		// (get) Token: 0x06021334 RID: 135988 RVA: 0x00B84695 File Offset: 0x00B82895
		public string Url
		{
			get
			{
				return this.url;
			}
		}

		// Token: 0x1700A811 RID: 43025
		// (get) Token: 0x06021335 RID: 135989 RVA: 0x00B8469D File Offset: 0x00B8289D
		public string ImageUrl
		{
			get
			{
				return this.imageUrl;
			}
		}

		// Token: 0x06021336 RID: 135990 RVA: 0x00B846A5 File Offset: 0x00B828A5
		internal Action(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
			this.Initialize();
		}

		// Token: 0x06021337 RID: 135991 RVA: 0x00B846C0 File Offset: 0x00B828C0
		public IDataClass GetDataClass()
		{
			IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
			if (this.entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
					{
						this.entity = (Entity)entityMaterializer.GetById(Convert.ToUInt32(this.entity.Id, CultureInfo.InvariantCulture));
						this.entityObjectCacheInvalidationStamp = entityMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.entity;
		}

		// Token: 0x06021338 RID: 135992 RVA: 0x00B84760 File Offset: 0x00B82960
		internal static Action GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
		{
			return (Action)materializerFactory.CreateActionMaterializer().GetById(metadataObjectId);
		}

		// Token: 0x06021339 RID: 135993 RVA: 0x00B84780 File Offset: 0x00B82980
		public INamedActionParameterDictionary GetActionParameters()
		{
			uint[] array = null;
			IActionParameterMaterializer actionParameterMaterializer = base.MaterializerFactory.CreateActionParameterMaterializer();
			if (this.actionParameters == null || this.actionParameterRelationshipCacheInvalidationStamp != actionParameterMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.actionParameters == null || this.actionParameterRelationshipCacheInvalidationStamp != actionParameterMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = actionParameterMaterializer.GetActionParameterIdsForAction((uint)base.Id);
						this.actionParameterRelationshipCacheInvalidationStamp = actionParameterMaterializer.RelationshipCacheInvalidationStamp;
						this.actionParameters = null;
					}
				}
			}
			if (this.actionParameters == null || this.actionParameterObjectCacheInvalidationStamp != actionParameterMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.actionParameters == null || this.actionParameterObjectCacheInvalidationStamp != actionParameterMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = actionParameterMaterializer.GetActionParameterIdsForAction((uint)base.Id);
						}
						this.actionParameters = actionParameterMaterializer.GetNamedActionParameterDictionary(array);
						this.actionParameterObjectCacheInvalidationStamp = actionParameterMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.actionParameters;
		}

		// Token: 0x0602133A RID: 135994 RVA: 0x00B848A0 File Offset: 0x00B82AA0
		public string GetParameterizedUrl(IInstance instance)
		{
			INamedActionParameterDictionary namedActionParameterDictionary = this.GetActionParameters();
			if (namedActionParameterDictionary.Count <= 0)
			{
				return this.Url;
			}
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			return instance.GetActionUrl(this);
		}

		// Token: 0x0602133B RID: 135995 RVA: 0x00B848DC File Offset: 0x00B82ADC
		protected new void Initialize()
		{
			this.entity = null;
			this.position = 0;
			this.isOpenedInNewWindow = false;
			this.url = "";
			this.imageUrl = "";
			this.actionParameters = null;
			this.actionParameterRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.actionParameterObjectCacheInvalidationStamp = uint.MaxValue;
			this.entityObjectCacheInvalidationStamp = uint.MaxValue;
		}

		// Token: 0x0602133C RID: 135996 RVA: 0x00B84930 File Offset: 0x00B82B30
		private static void RemoveFromReadOnlyDictionary(ref INamedActionParameterDictionary actionParameters, string name)
		{
			NamedActionParameterDictionary namedActionParameterDictionary = new NamedActionParameterDictionary(actionParameters.Count);
			foreach (KeyValuePair<string, IActionParameter> keyValuePair in actionParameters)
			{
				if (!keyValuePair.Key.Equals(name))
				{
					namedActionParameterDictionary.Set(keyValuePair.Key, keyValuePair.Value);
				}
			}
			actionParameters = namedActionParameterDictionary;
		}

		// Token: 0x0602133D RID: 135997 RVA: 0x00B849A8 File Offset: 0x00B82BA8
		public bool DoesWorkWith(IView view)
		{
			return DataClassRuntime.Instance.DoesActionWorkWithView(this, view);
		}

		// Token: 0x0401AEA1 RID: 110241
		internal const string EntityFieldName = "entity";

		// Token: 0x0401AEA2 RID: 110242
		internal const string PositionFieldName = "position";

		// Token: 0x0401AEA3 RID: 110243
		internal const string IsOpenedInNewWindowFieldName = "isOpenedInNewWindow";

		// Token: 0x0401AEA4 RID: 110244
		internal const string UrlFieldName = "url";

		// Token: 0x0401AEA5 RID: 110245
		internal const string ImageUrlFieldName = "imageUrl";

		// Token: 0x0401AEA6 RID: 110246
		private object syncRoot1 = new object();

		// Token: 0x0401AEA7 RID: 110247
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private Entity entity;

		// Token: 0x0401AEA8 RID: 110248
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private byte position;

		// Token: 0x0401AEA9 RID: 110249
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private bool isOpenedInNewWindow;

		// Token: 0x0401AEAA RID: 110250
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private string url;

		// Token: 0x0401AEAB RID: 110251
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private string imageUrl;

		// Token: 0x0401AEAC RID: 110252
		private NamedActionParameterDictionary actionParameters;

		// Token: 0x0401AEAD RID: 110253
		private uint actionParameterRelationshipCacheInvalidationStamp;

		// Token: 0x0401AEAE RID: 110254
		private uint actionParameterObjectCacheInvalidationStamp;

		// Token: 0x0401AEAF RID: 110255
		private uint entityObjectCacheInvalidationStamp;
	}
}
