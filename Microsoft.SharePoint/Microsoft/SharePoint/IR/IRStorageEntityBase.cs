using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BCE RID: 7118
	internal class IRStorageEntityBase : IIRStorageEntity
	{
		// Token: 0x17005631 RID: 22065
		// (get) Token: 0x06011A45 RID: 72261 RVA: 0x006D5055 File Offset: 0x006D3255
		// (set) Token: 0x06011A44 RID: 72260 RVA: 0x006D504C File Offset: 0x006D324C
		protected HashSet<string> ChangedFields { get; set; }

		// Token: 0x06011A46 RID: 72262 RVA: 0x006D505D File Offset: 0x006D325D
		public IRStorageEntityBase()
		{
			this.ResetChangedFields();
		}

		// Token: 0x06011A47 RID: 72263 RVA: 0x006D506B File Offset: 0x006D326B
		public void ResetChangedFields()
		{
			this.ChangedFields = new HashSet<string>();
		}

		// Token: 0x06011A48 RID: 72264 RVA: 0x006D508C File Offset: 0x006D328C
		private PropertyInfo[] GetPropertyInfos()
		{
			Type type = base.GetType();
			if (!IRStorageEntityBase.dict.ContainsKey(type))
			{
				lock (IRStorageEntityBase.syncRoot)
				{
					if (!IRStorageEntityBase.dict.ContainsKey(type))
					{
						IRStorageEntityBase.dict.Add(type, (from prop in type.GetProperties(IRStorageEntityBase.Flags)
							where Attribute.IsDefined(prop, typeof(DataMemberAttribute))
							select prop).ToArray<PropertyInfo>());
					}
				}
			}
			return IRStorageEntityBase.dict[type];
		}

		// Token: 0x06011A49 RID: 72265 RVA: 0x006D5130 File Offset: 0x006D3330
		public IRStorageEntityBase InitFromDictionary(Dictionary<string, object> fieldValuesDict)
		{
			if (fieldValuesDict != null && fieldValuesDict.Count != 0)
			{
				foreach (PropertyInfo propertyInfo in this.GetPropertyInfos())
				{
					string name = propertyInfo.Name;
					if (fieldValuesDict.ContainsKey(name))
					{
						object obj = fieldValuesDict[name];
						base.GetType().GetProperty(name, IRStorageEntityBase.Flags).SetValue(this, obj, null);
					}
				}
			}
			return this;
		}

		// Token: 0x06011A4A RID: 72266 RVA: 0x006D5198 File Offset: 0x006D3398
		public Dictionary<string, object> GetAsDictionary()
		{
			return this.GetAsDictionary(true);
		}

		// Token: 0x06011A4B RID: 72267 RVA: 0x006D51A4 File Offset: 0x006D33A4
		internal Dictionary<string, object> GetAsDictionary(bool onlyChangedFields)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			PropertyInfo[] propertyInfos = this.GetPropertyInfos();
			if (propertyInfos == null || propertyInfos.Length == 0)
			{
				return dictionary;
			}
			foreach (PropertyInfo propertyInfo in propertyInfos)
			{
				string name = propertyInfo.Name;
				if (!onlyChangedFields || this.ChangedFields.Contains(name))
				{
					object value = base.GetType().GetProperty(name, IRStorageEntityBase.Flags).GetValue(this, null);
					dictionary[name] = value;
				}
			}
			return dictionary;
		}

		// Token: 0x06011A4C RID: 72268 RVA: 0x006D5220 File Offset: 0x006D3420
		public virtual Guid GetUinqueId()
		{
			return Guid.Empty;
		}

		// Token: 0x0400B968 RID: 47464
		private static Dictionary<Type, PropertyInfo[]> dict = new Dictionary<Type, PropertyInfo[]>();

		// Token: 0x0400B969 RID: 47465
		private static BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;

		// Token: 0x0400B96A RID: 47466
		private static object syncRoot = new object();
	}
}
