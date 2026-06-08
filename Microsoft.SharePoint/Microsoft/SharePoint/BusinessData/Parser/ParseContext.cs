using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036C8 RID: 14024
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class ParseContext : MarshalByRefObject
	{
		// Token: 0x1700A5CA RID: 42442
		// (get) Token: 0x06020786 RID: 132998 RVA: 0x00B3F180 File Offset: 0x00B3D380
		public string[] Errors
		{
			get
			{
				string[] array = new string[this.errors.Count];
				this.errors.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x06020787 RID: 132999 RVA: 0x00B3F1AC File Offset: 0x00B3D3AC
		public void AddError(string error)
		{
			this.errors.Add(error);
		}

		// Token: 0x06020788 RID: 133000 RVA: 0x00B3F1BA File Offset: 0x00B3D3BA
		internal void AddEntityStruct(EntityStruct entityStruct)
		{
			this.inactiveEntitiesCreated.Add(entityStruct);
		}

		// Token: 0x06020789 RID: 133001 RVA: 0x00B3F1C8 File Offset: 0x00B3D3C8
		internal IList<EntityStruct> GetParsedEntityStructs()
		{
			return this.inactiveEntitiesCreated;
		}

		// Token: 0x1700A5CB RID: 42443
		// (get) Token: 0x0602078A RID: 133002 RVA: 0x00B3F1D0 File Offset: 0x00B3D3D0
		// (set) Token: 0x0602078B RID: 133003 RVA: 0x00B3F1D8 File Offset: 0x00B3D3D8
		internal bool IsDirty
		{
			get
			{
				return this.isDirty;
			}
			set
			{
				this.isDirty = value;
			}
		}

		// Token: 0x1700A5CC RID: 42444
		// (get) Token: 0x0602078C RID: 133004 RVA: 0x00B3F1E1 File Offset: 0x00B3D3E1
		// (set) Token: 0x0602078D RID: 133005 RVA: 0x00B3F1E9 File Offset: 0x00B3D3E9
		internal Guid JobId
		{
			get
			{
				return this.jobId;
			}
			set
			{
				this.jobId = value;
			}
		}

		// Token: 0x1700A5CD RID: 42445
		// (get) Token: 0x0602078E RID: 133006 RVA: 0x00B3F1F2 File Offset: 0x00B3D3F2
		// (set) Token: 0x0602078F RID: 133007 RVA: 0x00B3F1FA File Offset: 0x00B3D3FA
		internal int JobSize
		{
			get
			{
				return this.jobSize;
			}
			set
			{
				this.jobSize = value;
			}
		}

		// Token: 0x1700A5CE RID: 42446
		// (get) Token: 0x06020790 RID: 133008 RVA: 0x00B3F203 File Offset: 0x00B3D403
		internal IDictionary<string, string> ClaimsMap
		{
			get
			{
				return this.claimsMap;
			}
		}

		// Token: 0x1700A5CF RID: 42447
		// (get) Token: 0x06020791 RID: 133009 RVA: 0x00B3F20B File Offset: 0x00B3D40B
		// (set) Token: 0x06020792 RID: 133010 RVA: 0x00B3F213 File Offset: 0x00B3D413
		internal object ImportedModel
		{
			get
			{
				return this.importedModel;
			}
			set
			{
				this.importedModel = value;
			}
		}

		// Token: 0x06020793 RID: 133011 RVA: 0x00B3F21C File Offset: 0x00B3D41C
		internal void ReadMethod(string methodName)
		{
			this.methodCount += 1U;
			this.defaultValuesByMethodInstanceName = new Dictionary<string, IList<KeyValuePair<IParseContextTypeDescriptor, object>>>();
		}

		// Token: 0x06020794 RID: 133012 RVA: 0x00B3F238 File Offset: 0x00B3D438
		internal void AddDefaultValue(string methodInstanceName, IParseContextTypeDescriptor td, object defaultValue)
		{
			if (!this.defaultValuesByMethodInstanceName.ContainsKey(methodInstanceName))
			{
				this.defaultValuesByMethodInstanceName[methodInstanceName] = new List<KeyValuePair<IParseContextTypeDescriptor, object>>();
			}
			IList<KeyValuePair<IParseContextTypeDescriptor, object>> list = this.defaultValuesByMethodInstanceName[methodInstanceName];
			foreach (KeyValuePair<IParseContextTypeDescriptor, object> keyValuePair in list)
			{
				if (keyValuePair.Key.InternalId == td.InternalId)
				{
					throw new PackageFormatException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ParseContext_cs0"), new object[] { td.Name, methodInstanceName }));
				}
			}
			list.Add(new KeyValuePair<IParseContextTypeDescriptor, object>(td, defaultValue));
		}

		// Token: 0x06020795 RID: 133013 RVA: 0x00B3F2FC File Offset: 0x00B3D4FC
		internal IList<KeyValuePair<IParseContextTypeDescriptor, object>> GetDefaultValueList(IParseContextMethodInstance methodInstance)
		{
			if (this.defaultValuesByMethodInstanceName.ContainsKey(methodInstance.Name))
			{
				return this.defaultValuesByMethodInstanceName[methodInstance.Name];
			}
			return new List<KeyValuePair<IParseContextTypeDescriptor, object>>(0);
		}

		// Token: 0x06020796 RID: 133014 RVA: 0x00B3F329 File Offset: 0x00B3D529
		internal void CompletedWritingDefaultValuesForMethodInstance(IParseContextMethodInstance methodInstance)
		{
			this.defaultValuesByMethodInstanceName.Remove(methodInstance.Name);
		}

		// Token: 0x06020797 RID: 133015 RVA: 0x00B3F340 File Offset: 0x00B3D540
		internal void EnsureAllDefaultValuesWritten()
		{
			if (this.defaultValuesByMethodInstanceName.Count > 0)
			{
				string text = Resources.ResourceManager.GetString("ApplicationRegistry_ParseContext_DefaultValuesNotWritten");
				foreach (string text2 in this.defaultValuesByMethodInstanceName.Keys)
				{
					foreach (KeyValuePair<IParseContextTypeDescriptor, object> keyValuePair in this.defaultValuesByMethodInstanceName[text2])
					{
						text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Concatenator"), new object[]
						{
							text,
							string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ParseContext_DefaultValuesNotWritten2"), new object[]
							{
								keyValuePair.Key.Name,
								text2
							})
						});
					}
				}
				throw new PackageFormatException(text);
			}
		}

		// Token: 0x0401A8CF RID: 108751
		private IList<EntityStruct> inactiveEntitiesCreated = new List<EntityStruct>(5);

		// Token: 0x0401A8D0 RID: 108752
		private bool isDirty;

		// Token: 0x0401A8D1 RID: 108753
		private uint methodCount;

		// Token: 0x0401A8D2 RID: 108754
		private object importedModel;

		// Token: 0x0401A8D3 RID: 108755
		private IList<string> errors = new List<string>(5);

		// Token: 0x0401A8D4 RID: 108756
		private IDictionary<string, IList<KeyValuePair<IParseContextTypeDescriptor, object>>> defaultValuesByMethodInstanceName = new Dictionary<string, IList<KeyValuePair<IParseContextTypeDescriptor, object>>>();

		// Token: 0x0401A8D5 RID: 108757
		private Guid jobId;

		// Token: 0x0401A8D6 RID: 108758
		private int jobSize;

		// Token: 0x0401A8D7 RID: 108759
		private IDictionary<string, string> claimsMap = new Dictionary<string, string>();

		// Token: 0x0401A8D8 RID: 108760
		internal IList<LobSystemStruct> CreatedLobSystems = new List<LobSystemStruct>();
	}
}
