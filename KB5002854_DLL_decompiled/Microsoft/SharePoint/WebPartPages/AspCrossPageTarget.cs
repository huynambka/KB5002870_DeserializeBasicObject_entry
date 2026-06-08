using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Web;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class AspCrossPageTarget : System.Web.UI.WebControls.WebParts.WebPart, IWebPartParameters
{
	private SPWebPartConnection m_spConnection;

	private SPWebPartManager m_spWebPartManager;

	private PropertyDescriptorCollection m_providerSchema;

	private PropertyDescriptorCollection m_consumerSchema;

	private IDictionary m_data;

	private ArrayList m_callbacks;

	PropertyDescriptorCollection IWebPartParameters.Schema => m_providerSchema;

	public AspCrossPageTarget(SPWebPartConnection spConnection)
	{
		m_spConnection = spConnection;
		m_spWebPartManager = spConnection.SPWebPartManager;
		m_providerSchema = new PropertyDescriptorCollection(null);
		m_data = new ListDictionary();
		m_callbacks = new ArrayList();
		string aspCrossPageQueryString = m_spWebPartManager.AspCrossPageQueryString;
		if (string.IsNullOrEmpty(aspCrossPageQueryString))
		{
			return;
		}
		string[] array = aspCrossPageQueryString.Split(new char[1] { ':' }, 2);
		if (array.Length != 2)
		{
			return;
		}
		string text = array[1];
		string[] array2 = text.Split('&');
		if (array2.Length <= 0)
		{
			return;
		}
		ArrayList arrayList = new ArrayList();
		string[] array3 = array2;
		foreach (string text2 in array3)
		{
			string[] array4 = text2.Split(new char[1] { '=' }, 2);
			if (array4.Length == 2)
			{
				string text3 = HttpUtility.UrlDecode(array4[0]);
				string value = HttpUtility.UrlDecode(array4[1]);
				arrayList.Add(text3);
				m_data[text3] = value;
			}
		}
		m_providerSchema = SPWebPartConnection.CreateSchemaFromStringArrays(arrayList, arrayList, null);
	}

	[ConnectionProvider("Parameters", "Parameters")]
	public IWebPartParameters GetConnectionInterface()
	{
		return this;
	}

	void IWebPartParameters.GetParametersData(ParametersCallback callback)
	{
		callback(m_data);
	}

	void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
	{
		m_consumerSchema = schema;
	}
}
