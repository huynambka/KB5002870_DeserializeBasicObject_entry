using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D1A RID: 11546
	internal class AspCrossPageSource : WebPart
	{
		// Token: 0x0601BF03 RID: 114435 RVA: 0x0097D2F8 File Offset: 0x0097B4F8
		public AspCrossPageSource(SPWebPartConnection spConnection)
		{
			this.m_spConnection = spConnection;
			this.m_spWebPartManager = spConnection.SPWebPartManager;
			this.m_page = this.m_spWebPartManager.Page;
			this.m_targetConnectionID = spConnection.CrossPageConnectionID;
		}

		// Token: 0x0601BF04 RID: 114436 RVA: 0x0097D348 File Offset: 0x0097B548
		[ConnectionConsumer("Parameters", "Parameters")]
		public void SetConnectionInterface(IWebPartParameters provider)
		{
			this.m_provider = provider;
			PropertyDescriptorCollection propertyDescriptorCollection;
			if (!SPWebPartConnection.DeserializeSchemaXml(this.m_spConnection.CrossPageSchema, out propertyDescriptorCollection))
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("SPWebPartConnection_CannotSerializeSchemaXml"));
			}
			if (provider != null)
			{
				provider.SetConsumerSchema(propertyDescriptorCollection);
				provider.GetParametersData(new ParametersCallback(this.GetParametersDataAndGoCrossPage));
			}
		}

		// Token: 0x0601BF05 RID: 114437 RVA: 0x0097D3A0 File Offset: 0x0097B5A0
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		private void GetParametersDataAndGoCrossPage(IDictionary parameters)
		{
			if (this.m_provider != null && parameters != null)
			{
				this.m_parameters = parameters;
				PropertyDescriptorCollection schema = this.m_provider.Schema;
				if (schema != null && schema.Count > 0 && this.AreValuesReceived() && this.m_spConnection.IsEnabled)
				{
					StringBuilder stringBuilder = new StringBuilder();
					int num = 1;
					foreach (object obj in schema)
					{
						PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
						if (num > 1)
						{
							stringBuilder.Append("&");
						}
						object obj2 = this.m_parameters[propertyDescriptor.Name];
						string text = string.Empty;
						if (obj2 != null)
						{
							text = this.ObjectToString(obj2);
							if (text == null)
							{
								throw new ConnectionFailedException(WebPartPageResource.GetString("SPWebPartConnection_CrossPageValueCannotSerializeToString"));
							}
						}
						stringBuilder.AppendFormat("{0}={1}", SPHttpUtility.UrlKeyValueEncode(propertyDescriptor.Name), SPHttpUtility.UrlKeyValueEncode(text));
						num++;
					}
					string text2 = stringBuilder.ToString();
					string text3 = "AspXPage=" + SPHttpUtility.UrlKeyValueEncode(this.m_targetConnectionID) + ":" + SPHttpUtility.UrlKeyValueEncode(text2);
					if (!base.DesignMode)
					{
						Uri uri = new Uri(SPAlternateUrl.ContextUri, this.m_spConnection.TargetPageUrl);
						SPUtility.Redirect(uri.AbsoluteUri, SPRedirectFlags.DoNotEncodeUrl, HttpContext.Current, text3);
					}
				}
			}
		}

		// Token: 0x0601BF06 RID: 114438 RVA: 0x0097D520 File Offset: 0x0097B720
		private bool AreValuesReceived()
		{
			if (this.m_parameters != null && this.m_parameters.Values.Count > 0)
			{
				bool flag = true;
				IDictionaryEnumerator enumerator = this.m_parameters.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (!(enumerator.Value is DBNull))
					{
						flag = false;
					}
				}
				return !flag;
			}
			return false;
		}

		// Token: 0x0601BF07 RID: 114439 RVA: 0x0097D578 File Offset: 0x0097B778
		internal string ObjectToString(object o)
		{
			string text = null;
			if (o != null)
			{
				Type type = o.GetType();
				TypeConverter converter = TypeDescriptor.GetConverter(type);
				if (converter != null)
				{
					text = converter.ConvertToString(o);
				}
			}
			return text;
		}

		// Token: 0x040175A7 RID: 95655
		private SPWebPartConnection m_spConnection;

		// Token: 0x040175A8 RID: 95656
		private SPWebPartManager m_spWebPartManager;

		// Token: 0x040175A9 RID: 95657
		private Page m_page;

		// Token: 0x040175AA RID: 95658
		private string m_targetConnectionID = string.Empty;

		// Token: 0x040175AB RID: 95659
		private IWebPartParameters m_provider;

		// Token: 0x040175AC RID: 95660
		private IDictionary m_parameters;
	}
}
