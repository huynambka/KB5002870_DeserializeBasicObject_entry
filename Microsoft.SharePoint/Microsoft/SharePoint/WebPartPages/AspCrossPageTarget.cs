using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Web;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D1B RID: 11547
	internal class AspCrossPageTarget : WebPart, IWebPartParameters
	{
		// Token: 0x0601BF08 RID: 114440 RVA: 0x0097D5A4 File Offset: 0x0097B7A4
		public AspCrossPageTarget(SPWebPartConnection spConnection)
		{
			this.m_spConnection = spConnection;
			this.m_spWebPartManager = spConnection.SPWebPartManager;
			this.m_providerSchema = new PropertyDescriptorCollection(null);
			this.m_data = new ListDictionary();
			this.m_callbacks = new ArrayList();
			string aspCrossPageQueryString = this.m_spWebPartManager.AspCrossPageQueryString;
			if (!string.IsNullOrEmpty(aspCrossPageQueryString))
			{
				string[] array = aspCrossPageQueryString.Split(new char[] { ':' }, 2);
				if (array.Length == 2)
				{
					string text = array[1];
					string[] array2 = text.Split(new char[] { '&' });
					if (array2.Length > 0)
					{
						ArrayList arrayList = new ArrayList();
						foreach (string text2 in array2)
						{
							string[] array4 = text2.Split(new char[] { '=' }, 2);
							if (array4.Length == 2)
							{
								string text3 = HttpUtility.UrlDecode(array4[0]);
								string text4 = HttpUtility.UrlDecode(array4[1]);
								arrayList.Add(text3);
								this.m_data[text3] = text4;
							}
						}
						this.m_providerSchema = SPWebPartConnection.CreateSchemaFromStringArrays(arrayList, arrayList, null);
					}
				}
			}
		}

		// Token: 0x0601BF09 RID: 114441 RVA: 0x0097D6CC File Offset: 0x0097B8CC
		[ConnectionProvider("Parameters", "Parameters")]
		public IWebPartParameters GetConnectionInterface()
		{
			return this;
		}

		// Token: 0x170091A4 RID: 37284
		// (get) Token: 0x0601BF0A RID: 114442 RVA: 0x0097D6CF File Offset: 0x0097B8CF
		PropertyDescriptorCollection IWebPartParameters.Schema
		{
			get
			{
				return this.m_providerSchema;
			}
		}

		// Token: 0x0601BF0B RID: 114443 RVA: 0x0097D6D7 File Offset: 0x0097B8D7
		void IWebPartParameters.GetParametersData(ParametersCallback callback)
		{
			callback(this.m_data);
		}

		// Token: 0x0601BF0C RID: 114444 RVA: 0x0097D6E5 File Offset: 0x0097B8E5
		void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
		{
			this.m_consumerSchema = schema;
		}

		// Token: 0x040175AD RID: 95661
		private SPWebPartConnection m_spConnection;

		// Token: 0x040175AE RID: 95662
		private SPWebPartManager m_spWebPartManager;

		// Token: 0x040175AF RID: 95663
		private PropertyDescriptorCollection m_providerSchema;

		// Token: 0x040175B0 RID: 95664
		private PropertyDescriptorCollection m_consumerSchema;

		// Token: 0x040175B1 RID: 95665
		private IDictionary m_data;

		// Token: 0x040175B2 RID: 95666
		private ArrayList m_callbacks;
	}
}
