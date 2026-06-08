using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C73 RID: 3187
	internal sealed class SPIisSiteSettings
	{
		// Token: 0x060088C9 RID: 35017 RVA: 0x003C55EE File Offset: 0x003C37EE
		public SPIisSiteSettings()
			: this(null)
		{
		}

		// Token: 0x060088CA RID: 35018 RVA: 0x003C55F7 File Offset: 0x003C37F7
		public SPIisSiteSettings(IEnumerable<SPIisBinding> bindings)
		{
			if (bindings == null)
			{
				this.m_Bindings = new List<SPIisBinding>();
			}
			else
			{
				this.m_Bindings = new List<SPIisBinding>(bindings);
			}
			this.m_Handlers = new List<SPIisHandler>();
			this.m_Modules = new List<SPIisModule>();
		}

		// Token: 0x170028EB RID: 10475
		// (get) Token: 0x060088CB RID: 35019 RVA: 0x003C5631 File Offset: 0x003C3831
		public List<SPIisBinding> Bindings
		{
			get
			{
				return this.m_Bindings;
			}
		}

		// Token: 0x170028EC RID: 10476
		// (get) Token: 0x060088CC RID: 35020 RVA: 0x003C5639 File Offset: 0x003C3839
		public List<SPIisHandler> Handlers
		{
			get
			{
				return this.m_Handlers;
			}
		}

		// Token: 0x170028ED RID: 10477
		// (get) Token: 0x060088CD RID: 35021 RVA: 0x003C5641 File Offset: 0x003C3841
		public List<SPIisModule> Modules
		{
			get
			{
				return this.m_Modules;
			}
		}

		// Token: 0x170028EE RID: 10478
		// (get) Token: 0x060088CE RID: 35022 RVA: 0x003C5649 File Offset: 0x003C3849
		// (set) Token: 0x060088CF RID: 35023 RVA: 0x003C5651 File Offset: 0x003C3851
		internal bool UpdateOnly
		{
			get
			{
				return this.m_UpdateOnly;
			}
			set
			{
				this.m_UpdateOnly = value;
			}
		}

		// Token: 0x060088D0 RID: 35024 RVA: 0x003C565C File Offset: 0x003C385C
		internal SPIisSiteSettings(object marshaledForAdminService)
		{
			if (marshaledForAdminService == null)
			{
				throw new ArgumentNullException("marshaledForAdminService");
			}
			object[] array = (object[])marshaledForAdminService;
			if (array == null || array.Length != 4)
			{
				throw new ArgumentOutOfRangeException("marshaledForAdminService");
			}
			List<SPIisBinding> list = new List<SPIisBinding>();
			List<object> list2 = (List<object>)array[0];
			if (list2 != null)
			{
				for (int i = 0; i < list2.Count; i++)
				{
					list.Add(new SPIisBinding(list2[i]));
				}
			}
			this.m_Bindings = list;
			List<SPIisHandler> list3 = new List<SPIisHandler>();
			List<object> list4 = (List<object>)array[1];
			if (list4 != null)
			{
				for (int j = 0; j < list4.Count; j++)
				{
					list3.Add(new SPIisHandler(list4[j]));
				}
			}
			this.m_Handlers = list3;
			List<SPIisModule> list5 = new List<SPIisModule>();
			List<object> list6 = (List<object>)array[2];
			if (list6 != null)
			{
				for (int k = 0; k < list6.Count; k++)
				{
					list5.Add(new SPIisModule(list6[k]));
				}
			}
			this.m_Modules = list5;
			this.m_UpdateOnly = (bool)array[3];
		}

		// Token: 0x060088D1 RID: 35025 RVA: 0x003C5774 File Offset: 0x003C3974
		internal static object MarshalForAdminService(SPIisSiteSettings toMarshal)
		{
			if (toMarshal == null)
			{
				return null;
			}
			object[] array = new object[4];
			List<object> list = null;
			if (toMarshal.m_Bindings != null)
			{
				list = new List<object>(toMarshal.m_Bindings.Count);
				foreach (SPIisBinding spiisBinding in toMarshal.m_Bindings)
				{
					if (spiisBinding != null)
					{
						list.Add(SPIisBinding.MarshalForAdminService(spiisBinding));
					}
				}
			}
			array[0] = list;
			List<object> list2 = null;
			if (toMarshal.m_Handlers != null)
			{
				list2 = new List<object>(toMarshal.m_Handlers.Count);
				foreach (SPIisHandler spiisHandler in toMarshal.m_Handlers)
				{
					if (spiisHandler != null)
					{
						list2.Add(SPIisHandler.MarshalForAdminService(spiisHandler));
					}
				}
			}
			array[1] = list2;
			List<object> list3 = null;
			if (toMarshal.m_Modules != null)
			{
				list3 = new List<object>(toMarshal.m_Modules.Count);
				foreach (SPIisModule spiisModule in toMarshal.m_Modules)
				{
					if (spiisModule != null)
					{
						list3.Add(SPIisModule.MarshalForAdminService(spiisModule));
					}
				}
			}
			array[2] = list3;
			array[3] = toMarshal.UpdateOnly;
			return array;
		}

		// Token: 0x04004CB8 RID: 19640
		private List<SPIisBinding> m_Bindings;

		// Token: 0x04004CB9 RID: 19641
		private List<SPIisHandler> m_Handlers;

		// Token: 0x04004CBA RID: 19642
		private List<SPIisModule> m_Modules;

		// Token: 0x04004CBB RID: 19643
		private bool m_UpdateOnly;

		// Token: 0x02000C74 RID: 3188
		private enum MarshalIndex
		{
			// Token: 0x04004CBD RID: 19645
			Bindings,
			// Token: 0x04004CBE RID: 19646
			Handlers,
			// Token: 0x04004CBF RID: 19647
			Modules,
			// Token: 0x04004CC0 RID: 19648
			UpdateOnly,
			// Token: 0x04004CC1 RID: 19649
			Length
		}
	}
}
