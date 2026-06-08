using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D6D RID: 11629
	internal abstract class ConnectionAgent : Control
	{
		// Token: 0x0601C2F4 RID: 115444 RVA: 0x0099AAF5 File Offset: 0x00998CF5
		public ConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
		{
			this.m_spWebPart = spWebPart;
			this.m_spWebPartInterfaceProperties = interfaceProperties;
			this.m_aspWebParts = new HybridDictionary();
			this.m_aspConnectionPointIDs = new HybridDictionary();
		}

		// Token: 0x170092C0 RID: 37568
		// (get) Token: 0x0601C2F5 RID: 115445 RVA: 0x0099AB21 File Offset: 0x00998D21
		// (set) Token: 0x0601C2F6 RID: 115446 RVA: 0x0099AB29 File Offset: 0x00998D29
		public bool IsAspProvider
		{
			get
			{
				return this.m_isAspProvider;
			}
			set
			{
				this.m_isAspProvider = value;
			}
		}

		// Token: 0x170092C1 RID: 37569
		// (get) Token: 0x0601C2F7 RID: 115447 RVA: 0x0099AB32 File Offset: 0x00998D32
		// (set) Token: 0x0601C2F8 RID: 115448 RVA: 0x0099AB3A File Offset: 0x00998D3A
		public WebPart SPWebPart
		{
			get
			{
				return this.m_spWebPart;
			}
			set
			{
				this.m_spWebPart = value;
			}
		}

		// Token: 0x170092C2 RID: 37570
		// (get) Token: 0x0601C2F9 RID: 115449 RVA: 0x0099AB43 File Offset: 0x00998D43
		public InterfaceProperties SPWebPartInterfaceProperties
		{
			get
			{
				return this.m_spWebPartInterfaceProperties;
			}
		}

		// Token: 0x170092C3 RID: 37571
		// (get) Token: 0x0601C2FA RID: 115450 RVA: 0x0099AB4B File Offset: 0x00998D4B
		public IDictionary AspWebParts
		{
			get
			{
				return this.m_aspWebParts;
			}
		}

		// Token: 0x170092C4 RID: 37572
		// (get) Token: 0x0601C2FB RID: 115451 RVA: 0x0099AB53 File Offset: 0x00998D53
		public IDictionary AspConnectionPointIDs
		{
			get
			{
				return this.m_aspConnectionPointIDs;
			}
		}

		// Token: 0x0601C2FC RID: 115452 RVA: 0x0099AB5C File Offset: 0x00998D5C
		private static string Encode(string input)
		{
			string text = input.Replace("%", Uri.HexEscape('%'));
			return text.Replace(";", Uri.HexEscape(';'));
		}

		// Token: 0x0601C2FD RID: 115453 RVA: 0x0099AB94 File Offset: 0x00998D94
		private static string Decode(string input)
		{
			string text = input.Replace(Uri.HexEscape(';'), ";");
			return text.Replace(Uri.HexEscape('%'), "%");
		}

		// Token: 0x0601C2FE RID: 115454 RVA: 0x0099ABCC File Offset: 0x00998DCC
		protected static string CreateStringFromStringArray(string[] values)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (values != null && values.Length > 0)
			{
				for (int i = 0; i < values.Length; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(";");
					}
					stringBuilder.Append(ConnectionAgent.Encode(values[i]));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601C2FF RID: 115455 RVA: 0x0099AC1C File Offset: 0x00998E1C
		protected static string[] CreateStringArrayFromString(string valuesString)
		{
			string[] array = null;
			if (valuesString != null && valuesString.Length > 0)
			{
				array = valuesString.Split(new char[] { ';' });
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = ConnectionAgent.Decode(array[i]);
				}
			}
			return array;
		}

		// Token: 0x0601C300 RID: 115456 RVA: 0x0099AC68 File Offset: 0x00998E68
		protected static IDictionary CreateParametersData(PropertyDescriptorCollection schema, string[] values)
		{
			IDictionary dictionary = new ListDictionary();
			if (values != null && values.Length > 0 && schema != null && schema.Count > 0 && schema.Count >= values.Length)
			{
				for (int i = 0; i < values.Length; i++)
				{
					dictionary[schema[i].Name] = values[i];
				}
			}
			return dictionary;
		}

		// Token: 0x040177E5 RID: 96229
		private bool m_isAspProvider;

		// Token: 0x040177E6 RID: 96230
		private WebPart m_spWebPart;

		// Token: 0x040177E7 RID: 96231
		private InterfaceProperties m_spWebPartInterfaceProperties;

		// Token: 0x040177E8 RID: 96232
		private IDictionary m_aspWebParts;

		// Token: 0x040177E9 RID: 96233
		private IDictionary m_aspConnectionPointIDs;
	}
}
