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

namespace Microsoft.SharePoint.WebPartPages;

internal class AspCrossPageSource : System.Web.UI.WebControls.WebParts.WebPart
{
	private SPWebPartConnection m_spConnection;

	private SPWebPartManager m_spWebPartManager;

	private Page m_page;

	private string m_targetConnectionID = string.Empty;

	private IWebPartParameters m_provider;

	private IDictionary m_parameters;

	public AspCrossPageSource(SPWebPartConnection spConnection)
	{
		m_spConnection = spConnection;
		m_spWebPartManager = spConnection.SPWebPartManager;
		m_page = m_spWebPartManager.Page;
		m_targetConnectionID = spConnection.CrossPageConnectionID;
	}

	[ConnectionConsumer("Parameters", "Parameters")]
	public void SetConnectionInterface(IWebPartParameters provider)
	{
		m_provider = provider;
		if (!SPWebPartConnection.DeserializeSchemaXml(m_spConnection.CrossPageSchema, out var schema))
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("SPWebPartConnection_CannotSerializeSchemaXml"));
		}
		if (provider != null)
		{
			provider.SetConsumerSchema(schema);
			provider.GetParametersData(GetParametersDataAndGoCrossPage);
		}
	}

	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	private void GetParametersDataAndGoCrossPage(IDictionary parameters)
	{
		if (m_provider == null || parameters == null)
		{
			return;
		}
		m_parameters = parameters;
		PropertyDescriptorCollection schema = m_provider.Schema;
		if (schema == null || schema.Count <= 0 || !AreValuesReceived() || !m_spConnection.IsEnabled)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 1;
		foreach (PropertyDescriptor item in schema)
		{
			if (num > 1)
			{
				stringBuilder.Append("&");
			}
			object obj = m_parameters[item.Name];
			string text = string.Empty;
			if (obj != null)
			{
				text = ObjectToString(obj);
				if (text == null)
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("SPWebPartConnection_CrossPageValueCannotSerializeToString"));
				}
			}
			stringBuilder.AppendFormat("{0}={1}", SPHttpUtility.UrlKeyValueEncode(item.Name), SPHttpUtility.UrlKeyValueEncode(text));
			num++;
		}
		string keyOrValueToEncode = stringBuilder.ToString();
		string queryString = "AspXPage=" + SPHttpUtility.UrlKeyValueEncode(m_targetConnectionID) + ":" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode);
		if (!base.DesignMode)
		{
			Uri uri = new Uri(SPAlternateUrl.ContextUri, m_spConnection.TargetPageUrl);
			SPUtility.Redirect(uri.AbsoluteUri, SPRedirectFlags.DoNotEncodeUrl, HttpContext.Current, queryString);
		}
	}

	private bool AreValuesReceived()
	{
		if (m_parameters != null && m_parameters.Values.Count > 0)
		{
			bool flag = true;
			IDictionaryEnumerator enumerator = m_parameters.GetEnumerator();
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

	internal string ObjectToString(object o)
	{
		string result = null;
		if (o != null)
		{
			Type type = o.GetType();
			TypeConverter converter = TypeDescriptor.GetConverter(type);
			if (converter != null)
			{
				result = converter.ConvertToString(o);
			}
		}
		return result;
	}
}
