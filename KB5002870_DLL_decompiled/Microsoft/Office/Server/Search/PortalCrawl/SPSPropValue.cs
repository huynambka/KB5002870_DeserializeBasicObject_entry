using System.Collections;

namespace Microsoft.Office.Server.Search.PortalCrawl;

internal class SPSPropValue
{
	private string PropertyURI;

	private SPSPropertyType PropertyType;

	private object PropertySingleValue;

	private ArrayList PropertyMultiValue;

	private bool PropertyUseLCID;

	private uint PropertyLCID;

	public SPSPropValue(string strPropertyURI, SPSPropertyType spsPropertyType)
	{
		PropertyURI = strPropertyURI;
		PropertyType = spsPropertyType;
		PropertySingleValue = null;
		PropertyMultiValue = null;
		PropertyUseLCID = false;
		PropertyLCID = 0u;
		if (spsPropertyType == SPSPropertyType.TypeMultiValue)
		{
			PropertyMultiValue = new ArrayList();
		}
	}

	public string GetPropertyURI()
	{
		return PropertyURI;
	}

	public SPSPropertyType GetPropertyType()
	{
		return PropertyType;
	}

	public object GetPropertySingleValue()
	{
		return PropertySingleValue;
	}

	public ArrayList GetPropertyMultiValue()
	{
		return PropertyMultiValue;
	}

	public bool GetPropertyUseLCID()
	{
		return PropertyUseLCID;
	}

	public uint GetPropertyLCID()
	{
		return PropertyLCID;
	}

	public void SetSingleValue(object strValue)
	{
		PropertySingleValue = strValue;
	}

	public void AddMultiValue(string strValue)
	{
		PropertyMultiValue.Add(strValue);
	}

	public void SetPropertyLCID(uint uPropertyLCID)
	{
		PropertyUseLCID = true;
		PropertyLCID = uPropertyLCID;
	}
}
