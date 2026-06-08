using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x02003842 RID: 14402
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class ActionParameter : MetadataObject, IActionParameter, IMetadataObject, IMetadataStruct
	{
		// Token: 0x1700A812 RID: 43026
		// (get) Token: 0x0602133E RID: 135998 RVA: 0x00B849B6 File Offset: 0x00B82BB6
		public byte Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x0602133F RID: 135999 RVA: 0x00B849BE File Offset: 0x00B82BBE
		internal ActionParameter(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
			this.Initialize();
		}

		// Token: 0x06021340 RID: 136000 RVA: 0x00B849D8 File Offset: 0x00B82BD8
		public IAction GetAction()
		{
			IActionMaterializer actionMaterializer = base.MaterializerFactory.CreateActionMaterializer();
			if (this.actionObjectCacheInvalidationStamp != actionMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.actionObjectCacheInvalidationStamp != actionMaterializer.ObjectCacheInvalidationStamp)
					{
						this.action = (Action)actionMaterializer.GetById(Convert.ToUInt32(this.action.Id, CultureInfo.InvariantCulture));
						this.actionObjectCacheInvalidationStamp = actionMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.action;
		}

		// Token: 0x06021341 RID: 136001 RVA: 0x00B84A78 File Offset: 0x00B82C78
		internal static ActionParameter GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
		{
			return (ActionParameter)materializerFactory.CreateActionParameterMaterializer().GetById(metadataObjectId);
		}

		// Token: 0x06021342 RID: 136002 RVA: 0x00B84A98 File Offset: 0x00B82C98
		protected new void Initialize()
		{
			this.index = 0;
			this.action = null;
			this.actionObjectCacheInvalidationStamp = uint.MaxValue;
		}

		// Token: 0x0401AEB0 RID: 110256
		internal const string IndexFieldName = "index";

		// Token: 0x0401AEB1 RID: 110257
		internal const string ActionFieldName = "action";

		// Token: 0x0401AEB2 RID: 110258
		private object syncRoot1 = new object();

		// Token: 0x0401AEB3 RID: 110259
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private byte index;

		// Token: 0x0401AEB4 RID: 110260
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private Action action;

		// Token: 0x0401AEB5 RID: 110261
		private uint actionObjectCacheInvalidationStamp;
	}
}
