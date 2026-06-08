using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal abstract class ConnectionAgent : Control
{
	private bool m_isAspProvider;

	private WebPart m_spWebPart;

	private InterfaceProperties m_spWebPartInterfaceProperties;

	private IDictionary m_aspWebParts;

	private IDictionary m_aspConnectionPointIDs;

	public bool IsAspProvider
	{
		get
		{
			return m_isAspProvider;
		}
		set
		{
			m_isAspProvider = value;
		}
	}

	public WebPart SPWebPart
	{
		get
		{
			return m_spWebPart;
		}
		set
		{
			m_spWebPart = value;
		}
	}

	public InterfaceProperties SPWebPartInterfaceProperties => m_spWebPartInterfaceProperties;

	public IDictionary AspWebParts => m_aspWebParts;

	public IDictionary AspConnectionPointIDs => m_aspConnectionPointIDs;

	public ConnectionAgent(WebPart spWebPart, InterfaceProperties interfaceProperties)
	{
		m_spWebPart = spWebPart;
		m_spWebPartInterfaceProperties = interfaceProperties;
		m_aspWebParts = new HybridDictionary();
		m_aspConnectionPointIDs = new HybridDictionary();
	}

	private static string Encode(string input)
	{
		string text = input;
		text = text.Replace("%", Uri.HexEscape('%'));
		return text.Replace(";", Uri.HexEscape(';'));
	}

	private static string Decode(string input)
	{
		string text = input;
		text = text.Replace(Uri.HexEscape(';'), ";");
		return text.Replace(Uri.HexEscape('%'), "%");
	}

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
				stringBuilder.Append(Encode(values[i]));
			}
		}
		return stringBuilder.ToString();
	}

	protected static string[] CreateStringArrayFromString(string valuesString)
	{
		string[] array = null;
		if (valuesString != null && valuesString.Length > 0)
		{
			array = valuesString.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Decode(array[i]);
			}
		}
		return array;
	}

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
}
