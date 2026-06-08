using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001C9B RID: 7323
	internal class SPStorefrontData : IJsonSerializable
	{
		// Token: 0x1700580D RID: 22541
		// (get) Token: 0x0601219B RID: 74139 RVA: 0x006F6570 File Offset: 0x006F4770
		// (set) Token: 0x0601219C RID: 74140 RVA: 0x006F658B File Offset: 0x006F478B
		protected Dictionary<string, object> properties
		{
			get
			{
				if (this.propertyDictionary == null)
				{
					this.propertyDictionary = new Dictionary<string, object>();
				}
				return this.propertyDictionary;
			}
			set
			{
				this.propertyDictionary = value;
			}
		}

		// Token: 0x0601219D RID: 74141 RVA: 0x006F6594 File Offset: 0x006F4794
		public SPStorefrontData(Dictionary<string, object> elementProperties)
		{
			this.properties = elementProperties;
		}

		// Token: 0x0601219E RID: 74142 RVA: 0x006F65A3 File Offset: 0x006F47A3
		public SPStorefrontData()
		{
		}

		// Token: 0x0601219F RID: 74143 RVA: 0x006F65AB File Offset: 0x006F47AB
		public Dictionary<string, object> GetPropertyDictionary()
		{
			return this.properties;
		}

		// Token: 0x060121A0 RID: 74144 RVA: 0x006F65B3 File Offset: 0x006F47B3
		public bool HasData()
		{
			return this.properties != null && this.properties.Count > 0;
		}

		// Token: 0x060121A1 RID: 74145 RVA: 0x006F65CD File Offset: 0x006F47CD
		public static int ToIntIfNotNull(object numObject)
		{
			return SPStorefrontData.ToIntIfNotNullWithDefault(numObject, 0);
		}

		// Token: 0x060121A2 RID: 74146 RVA: 0x006F65D6 File Offset: 0x006F47D6
		public static int ToIntIfNotNullWithDefault(object numObject, int defaultValue)
		{
			if (numObject != null && numObject is int)
			{
				return (int)numObject;
			}
			return defaultValue;
		}

		// Token: 0x060121A3 RID: 74147 RVA: 0x006F65EB File Offset: 0x006F47EB
		public static string ToStringIfNotNull(object strObject)
		{
			if (strObject == null)
			{
				return string.Empty;
			}
			return strObject.ToString();
		}

		// Token: 0x060121A4 RID: 74148 RVA: 0x006F65FC File Offset: 0x006F47FC
		public static bool ToBool(object strObject)
		{
			return SPStorefrontData.ToBoolWithDefault(strObject, false);
		}

		// Token: 0x060121A5 RID: 74149 RVA: 0x006F6608 File Offset: 0x006F4808
		public static bool ToBoolWithDefault(object strObject, bool defaultValue)
		{
			bool flag = defaultValue;
			string text = SPStorefrontData.ToStringIfNotNull(strObject);
			flag = (bool.TryParse(text, out flag) ? flag : defaultValue);
			return flag;
		}

		// Token: 0x060121A6 RID: 74150 RVA: 0x006F6630 File Offset: 0x006F4830
		public static TEnum ToEnum<TEnum>(object strObject) where TEnum : struct
		{
			string text = SPStorefrontData.ToStringIfNotNull(strObject);
			TEnum tenum = (Enum.TryParse<TEnum>(text, true, out tenum) ? tenum : default(TEnum));
			return tenum;
		}

		// Token: 0x060121A7 RID: 74151 RVA: 0x006F6660 File Offset: 0x006F4860
		public static int ToInt(object strObject)
		{
			string text = SPStorefrontData.ToStringIfNotNull(strObject);
			int num = 0;
			if (!string.IsNullOrEmpty(text))
			{
				num = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num) ? num : 0);
			}
			return num;
		}

		// Token: 0x060121A8 RID: 74152 RVA: 0x006F6694 File Offset: 0x006F4894
		public static Guid ToGuid(object strObject)
		{
			Guid guid = Guid.Empty;
			string text = SPStorefrontData.ToStringIfNotNull(strObject);
			guid = (Guid.TryParse(text, out guid) ? guid : Guid.Empty);
			return guid;
		}

		// Token: 0x060121A9 RID: 74153 RVA: 0x006F66C2 File Offset: 0x006F48C2
		public static TSDATA ToSPStorefrontData<TSDATA>(object dataObject) where TSDATA : SPStorefrontData, new()
		{
			return dataObject as TSDATA;
		}

		// Token: 0x060121AA RID: 74154 RVA: 0x006F66CF File Offset: 0x006F48CF
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public string ToJson(Serializer serializer)
		{
			if (serializer != null)
			{
				return serializer.SerializeToJson(this.properties);
			}
			return Serializer.Shared.SerializeToJson(this.properties);
		}

		// Token: 0x060121AB RID: 74155 RVA: 0x006F66F1 File Offset: 0x006F48F1
		public static bool ObjectIsNull(object obj)
		{
			return null == obj;
		}

		// Token: 0x060121AC RID: 74156 RVA: 0x006F66F8 File Offset: 0x006F48F8
		protected object GetPropertyValue(string name)
		{
			object obj = null;
			this.properties.TryGetValue(name, out obj);
			return obj;
		}

		// Token: 0x060121AD RID: 74157 RVA: 0x006F6717 File Offset: 0x006F4917
		protected void SetBoolPropertyValue(string name, bool value)
		{
			this.SetPropertyValue(name, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x060121AE RID: 74158 RVA: 0x006F672C File Offset: 0x006F492C
		protected void SetGuidPropertyValue(string name, Guid value)
		{
			this.SetPropertyValue(name, value.ToString("B", CultureInfo.InvariantCulture));
		}

		// Token: 0x060121AF RID: 74159 RVA: 0x006F6746 File Offset: 0x006F4946
		protected void SetPropertyValue(string name, object value)
		{
			if (!this.properties.ContainsKey(name))
			{
				this.properties.Add(name, value);
				return;
			}
			this.properties[name] = value;
		}

		// Token: 0x0400BCE2 RID: 48354
		private Dictionary<string, object> propertyDictionary;
	}
}
