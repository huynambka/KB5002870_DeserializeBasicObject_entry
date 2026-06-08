using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x02001B65 RID: 7013
	internal sealed class SPRequestSecurityTokenProperties
	{
		// Token: 0x17005536 RID: 21814
		// (get) Token: 0x060116FA RID: 71418 RVA: 0x006C8548 File Offset: 0x006C6748
		// (set) Token: 0x060116FB RID: 71419 RVA: 0x006C8550 File Offset: 0x006C6750
		private Dictionary<string, object> Properties { get; set; }

		// Token: 0x17005537 RID: 21815
		// (get) Token: 0x060116FC RID: 71420 RVA: 0x006C8559 File Offset: 0x006C6759
		// (set) Token: 0x060116FD RID: 71421 RVA: 0x006C8572 File Offset: 0x006C6772
		public bool? CanStoreTokenReference
		{
			get
			{
				return this.GetValueOrDefault<bool?>(SPRequestSecurityTokenPropertiesConstants.CanStoreTokenReference, new Func<object, bool?>(SPRequestSecurityTokenProperties.SPConverters.ObjectToBool));
			}
			set
			{
				this.Properties[SPRequestSecurityTokenPropertiesConstants.CanStoreTokenReference] = value;
			}
		}

		// Token: 0x17005538 RID: 21816
		// (get) Token: 0x060116FE RID: 71422 RVA: 0x006C858A File Offset: 0x006C678A
		// (set) Token: 0x060116FF RID: 71423 RVA: 0x006C85A3 File Offset: 0x006C67A3
		public bool? IsOAuthRequest
		{
			get
			{
				return this.GetValueOrDefault<bool?>(SPRequestSecurityTokenPropertiesConstants.IsOAuthRequest, new Func<object, bool?>(SPRequestSecurityTokenProperties.SPConverters.ObjectToBool));
			}
			set
			{
				this.Properties[SPRequestSecurityTokenPropertiesConstants.IsOAuthRequest] = value;
			}
		}

		// Token: 0x17005539 RID: 21817
		// (get) Token: 0x06011700 RID: 71424 RVA: 0x006C85BB File Offset: 0x006C67BB
		// (set) Token: 0x06011701 RID: 71425 RVA: 0x006C85D4 File Offset: 0x006C67D4
		public int? FormsAuthenticationOptions
		{
			get
			{
				return this.GetValueOrDefault<int?>(SPRequestSecurityTokenPropertiesConstants.FormsAuthenticationOptions, new Func<object, int?>(SPRequestSecurityTokenProperties.SPConverters.ObjectToInt));
			}
			set
			{
				this.Properties[SPRequestSecurityTokenPropertiesConstants.FormsAuthenticationOptions] = value;
			}
		}

		// Token: 0x1700553A RID: 21818
		// (get) Token: 0x06011702 RID: 71426 RVA: 0x006C85EC File Offset: 0x006C67EC
		// (set) Token: 0x06011703 RID: 71427 RVA: 0x006C8605 File Offset: 0x006C6805
		public bool? ShouldGenerateCookie
		{
			get
			{
				return this.GetValueOrDefault<bool?>(SPRequestSecurityTokenPropertiesConstants.ShouldGenerateCookie, new Func<object, bool?>(SPRequestSecurityTokenProperties.SPConverters.ObjectToBool));
			}
			set
			{
				this.Properties[SPRequestSecurityTokenPropertiesConstants.ShouldGenerateCookie] = value;
			}
		}

		// Token: 0x1700553B RID: 21819
		// (get) Token: 0x06011704 RID: 71428 RVA: 0x006C861D File Offset: 0x006C681D
		// (set) Token: 0x06011705 RID: 71429 RVA: 0x006C8636 File Offset: 0x006C6836
		public long? SessionAttributes
		{
			get
			{
				return this.GetValueOrDefault<long?>(SPRequestSecurityTokenPropertiesConstants.SessionAttributes, new Func<object, long?>(SPRequestSecurityTokenProperties.SPConverters.ObjectToLong));
			}
			set
			{
				this.Properties[SPRequestSecurityTokenPropertiesConstants.SessionAttributes] = value;
			}
		}

		// Token: 0x1700553C RID: 21820
		// (get) Token: 0x06011706 RID: 71430 RVA: 0x006C864E File Offset: 0x006C684E
		// (set) Token: 0x06011707 RID: 71431 RVA: 0x006C8667 File Offset: 0x006C6867
		public long? SessionAttributesToUpdate
		{
			get
			{
				return this.GetValueOrDefault<long?>(SPRequestSecurityTokenPropertiesConstants.SessionAttributesToUpdate, new Func<object, long?>(SPRequestSecurityTokenProperties.SPConverters.ObjectToLong));
			}
			set
			{
				this.Properties[SPRequestSecurityTokenPropertiesConstants.SessionAttributesToUpdate] = value;
			}
		}

		// Token: 0x1700553D RID: 21821
		// (get) Token: 0x06011708 RID: 71432 RVA: 0x006C867F File Offset: 0x006C687F
		// (set) Token: 0x06011709 RID: 71433 RVA: 0x006C86AA File Offset: 0x006C68AA
		public string SharingSessionId
		{
			get
			{
				if (this.Properties.ContainsKey(SPRequestSecurityTokenPropertiesConstants.SharingSessionId))
				{
					return this.Properties[SPRequestSecurityTokenPropertiesConstants.SharingSessionId].ToString();
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					this.Properties[SPRequestSecurityTokenPropertiesConstants.SharingSessionId] = value;
					return;
				}
				if (this.Properties.ContainsKey(SPRequestSecurityTokenPropertiesConstants.SharingSessionId))
				{
					this.Properties.Remove(SPRequestSecurityTokenPropertiesConstants.SharingSessionId);
				}
			}
		}

		// Token: 0x1700553E RID: 21822
		// (get) Token: 0x0601170A RID: 71434 RVA: 0x006C86E4 File Offset: 0x006C68E4
		// (set) Token: 0x0601170B RID: 71435 RVA: 0x006C86FD File Offset: 0x006C68FD
		public long? LastAttestationTime
		{
			get
			{
				return this.GetValueOrDefault<long?>(SPRequestSecurityTokenPropertiesConstants.LastAttestationTime, new Func<object, long?>(SPRequestSecurityTokenProperties.SPConverters.ObjectToLong));
			}
			set
			{
				this.Properties[SPRequestSecurityTokenPropertiesConstants.LastAttestationTime] = value;
			}
		}

		// Token: 0x1700553F RID: 21823
		// (get) Token: 0x0601170C RID: 71436 RVA: 0x006C8715 File Offset: 0x006C6915
		// (set) Token: 0x0601170D RID: 71437 RVA: 0x006C8723 File Offset: 0x006C6923
		public string TokenBindingId
		{
			get
			{
				return this.GetValueOrDefault<string>(SPRequestSecurityTokenPropertiesConstants.TokenBindingId, null);
			}
			set
			{
				this.Properties[SPRequestSecurityTokenPropertiesConstants.TokenBindingId] = value;
			}
		}

		// Token: 0x17005540 RID: 21824
		// (get) Token: 0x0601170E RID: 71438 RVA: 0x006C8736 File Offset: 0x006C6936
		// (set) Token: 0x0601170F RID: 71439 RVA: 0x006C874F File Offset: 0x006C694F
		public long? NextCAPolicyCheckTime
		{
			get
			{
				return this.GetValueOrDefault<long?>(SPRequestSecurityTokenPropertiesConstants.NextCAPolicyCheckTime, new Func<object, long?>(SPRequestSecurityTokenProperties.SPConverters.ObjectToLong));
			}
			set
			{
				this.Properties[SPRequestSecurityTokenPropertiesConstants.NextCAPolicyCheckTime] = value;
			}
		}

		// Token: 0x17005541 RID: 21825
		// (get) Token: 0x06011710 RID: 71440 RVA: 0x006C8767 File Offset: 0x006C6967
		// (set) Token: 0x06011711 RID: 71441 RVA: 0x006C8780 File Offset: 0x006C6980
		public long? ExtendedCAPolicyCheckTime
		{
			get
			{
				return this.GetValueOrDefault<long?>(SPRequestSecurityTokenPropertiesConstants.ExtendedCAPolicyCheckTime, new Func<object, long?>(SPRequestSecurityTokenProperties.SPConverters.ObjectToLong));
			}
			set
			{
				this.Properties[SPRequestSecurityTokenPropertiesConstants.ExtendedCAPolicyCheckTime] = value;
			}
		}

		// Token: 0x06011712 RID: 71442 RVA: 0x006C8798 File Offset: 0x006C6998
		public SPRequestSecurityTokenProperties()
		{
			this.Properties = new Dictionary<string, object>();
		}

		// Token: 0x06011713 RID: 71443 RVA: 0x006C87AB File Offset: 0x006C69AB
		public SPRequestSecurityTokenProperties(Dictionary<string, object> properties)
		{
			this.Properties = properties;
		}

		// Token: 0x06011714 RID: 71444 RVA: 0x006C87BC File Offset: 0x006C69BC
		public SPRequestSecurityTokenProperties(Dictionary<string, string> properties)
		{
			this.Properties = new Dictionary<string, object>();
			if (properties != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in properties)
				{
					this.Properties.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
		}

		// Token: 0x06011715 RID: 71445 RVA: 0x006C8830 File Offset: 0x006C6A30
		public SPRequestSecurityTokenProperties(string key, int value)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			this.Properties = new Dictionary<string, object>();
			this.Properties.Add(key, value);
		}

		// Token: 0x06011716 RID: 71446 RVA: 0x006C8868 File Offset: 0x006C6A68
		public void CopyTo(Dictionary<string, object> target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			foreach (KeyValuePair<string, object> keyValuePair in this.Properties)
			{
				target[keyValuePair.Key] = keyValuePair.Value;
			}
		}

		// Token: 0x06011717 RID: 71447 RVA: 0x006C88D8 File Offset: 0x006C6AD8
		private T GetValueOrDefault<T>(string key, Func<object, T> converter = null)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (string.IsNullOrWhiteSpace(key))
			{
				throw new ArgumentException(null, "key");
			}
			object obj;
			if (!this.Properties.TryGetValue(key, out obj))
			{
				return default(T);
			}
			if (converter == null || obj is T)
			{
				return (T)((object)obj);
			}
			return converter(obj);
		}

		// Token: 0x02001B66 RID: 7014
		private static class SPConverters
		{
			// Token: 0x06011718 RID: 71448 RVA: 0x006C893C File Offset: 0x006C6B3C
			public static bool? ObjectToBool(object obj)
			{
				bool flag;
				if (obj != null && bool.TryParse(obj.ToString(), out flag))
				{
					return new bool?(flag);
				}
				return null;
			}

			// Token: 0x06011719 RID: 71449 RVA: 0x006C896C File Offset: 0x006C6B6C
			public static int? ObjectToInt(object obj)
			{
				int num;
				if (obj != null && int.TryParse(obj.ToString(), out num))
				{
					return new int?(num);
				}
				return null;
			}

			// Token: 0x0601171A RID: 71450 RVA: 0x006C899C File Offset: 0x006C6B9C
			public static long? ObjectToLong(object obj)
			{
				long num;
				if (obj != null && long.TryParse(obj.ToString(), out num))
				{
					return new long?(num);
				}
				return null;
			}
		}
	}
}
