using System;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.SoapServer;

internal class XmlTimeZoneUtil
{
	private string[] Array_dayOfWeek = new string[5] { "first", "second", "third", "fourth", "last" };

	private string[] Array_weekDayNames = new string[7] { "su", "mo", "tu", "we", "th", "fr", "sa" };

	private static XmlTimeZoneUtil m_utilSingleton;

	internal static XmlTimeZoneUtil GetXmlTimeZoneUtil()
	{
		if (m_utilSingleton == null)
		{
			m_utilSingleton = new XmlTimeZoneUtil();
		}
		return m_utilSingleton;
	}

	private XmlTimeZoneUtil()
	{
	}

	private ParseState MoveToNextState(ParseState currState)
	{
		return currState switch
		{
			ParseState.None => ParseState.ZoneRule, 
			ParseState.ZoneRule => ParseState.DateInfo, 
			_ => throw new ArgumentException(), 
		};
	}

	private ParseState MoveToPreviousState(ParseState currState, string closeTagName)
	{
		return currState switch
		{
			ParseState.DateInfo => ParseState.ZoneRule, 
			ParseState.ZoneRule => ParseState.Done, 
			_ => throw new ArgumentException(), 
		};
	}

	private void ParseTimeZoneComponent(XmlTextReader xmlReader, out SPSystemTime date, ParseState state)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		date = new SPSystemTime((ushort)0, (ushort)0, (ushort)0, (ushort)0, (ushort)0, (ushort)0, (ushort)0, (ushort)0);
		if (state != ParseState.DateInfo)
		{
			throw new ArgumentException();
		}
		ushort num = 0;
		ushort num2 = 0;
		ushort num3 = 0;
		ushort num4 = 0;
		ushort num5 = 0;
		ushort num6 = 0;
		while (xmlReader.Read())
		{
			if (XmlNodeType.Element == xmlReader.NodeType && "transitionRule" == xmlReader.Name)
			{
				num = Convert.ToUInt16(xmlReader.GetAttribute("month"));
				int num7 = Array.IndexOf(Array_weekDayNames, xmlReader.GetAttribute("day"));
				if (num7 < 0)
				{
					throw new ArgumentException();
				}
				num2 = Convert.ToUInt16(num7);
				int num8 = Array.IndexOf(Array_dayOfWeek, xmlReader.GetAttribute("weekdayOfMonth"));
				if (num8 < 0)
				{
					throw new ArgumentException();
				}
				num3 = Convert.ToUInt16(++num8);
				continue;
			}
			if (XmlNodeType.Element != xmlReader.NodeType || !("transitionTime" == xmlReader.Name))
			{
				break;
			}
			if (!xmlReader.Read())
			{
				throw new ArgumentException();
			}
			string value = xmlReader.Value;
			if (!string.IsNullOrEmpty(xmlReader.Value))
			{
				string[] array = value.Split(':');
				if (array.Length > 0)
				{
					num4 = Convert.ToUInt16(array[0]);
				}
				if (array.Length > 1)
				{
					num5 = Convert.ToUInt16(array[1]);
				}
				if (array.Length > 2)
				{
					num6 = Convert.ToUInt16(array[2]);
				}
			}
		}
		date = new SPSystemTime((ushort)0, num, num2, num3, num4, num5, num6, (ushort)0);
	}

	public bool GetTimeZoneIDFromXML(string strXml, SPRegionalSettings regionalSettings, out ushort Id)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		Id = 0;
		if (regionalSettings == null)
		{
			return false;
		}
		SPSystemTime date = new SPSystemTime((ushort)0, (ushort)0, (ushort)0, (ushort)0, (ushort)0, (ushort)0, (ushort)0, (ushort)0);
		SPSystemTime date2 = new SPSystemTime((ushort)0, (ushort)0, (ushort)0, (ushort)0, (ushort)0, (ushort)0, (ushort)0, (ushort)0);
		int num = 0;
		int num2 = 0;
		StringReader input = new StringReader(strXml);
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		ParseState parseState = ParseState.None;
		try
		{
			while (xmlTextReader.Read())
			{
				if (((XmlNodeType.Element == xmlTextReader.NodeType && parseState == ParseState.None) || (XmlNodeType.EndElement == xmlTextReader.NodeType && parseState == ParseState.Done)) && "timeZoneRule" == xmlTextReader.Name)
				{
					parseState = MoveToNextState(parseState);
					continue;
				}
				if (XmlNodeType.EndElement == xmlTextReader.NodeType && parseState == ParseState.Done && "timeZoneRule" == xmlTextReader.Name)
				{
					break;
				}
				if (XmlNodeType.Element == xmlTextReader.NodeType && parseState == ParseState.ZoneRule && "standardBias" == xmlTextReader.Name)
				{
					if (!xmlTextReader.Read())
					{
						throw new ArgumentException();
					}
					num = int.Parse(xmlTextReader.Value, CultureInfo.InvariantCulture);
					if (!xmlTextReader.Read())
					{
						throw new ArgumentException();
					}
					if (XmlNodeType.EndElement != xmlTextReader.NodeType)
					{
						throw new ArgumentException();
					}
				}
				else if (XmlNodeType.Element == xmlTextReader.NodeType && parseState == ParseState.ZoneRule && "additionalDaylightBias" == xmlTextReader.Name)
				{
					if (!xmlTextReader.Read())
					{
						throw new ArgumentException();
					}
					num2 = int.Parse(xmlTextReader.Value, CultureInfo.InvariantCulture);
					if (!xmlTextReader.Read())
					{
						throw new ArgumentException();
					}
					if (XmlNodeType.EndElement != xmlTextReader.NodeType)
					{
						throw new ArgumentException();
					}
				}
				else if (XmlNodeType.Element == xmlTextReader.NodeType && parseState == ParseState.ZoneRule && "standardDate" == xmlTextReader.Name)
				{
					parseState = MoveToNextState(parseState);
					ParseTimeZoneComponent(xmlTextReader, out date, parseState);
				}
				else if (XmlNodeType.Element == xmlTextReader.NodeType && parseState == ParseState.ZoneRule && "daylightDate" == xmlTextReader.Name)
				{
					parseState = MoveToNextState(parseState);
					ParseTimeZoneComponent(xmlTextReader, out date2, parseState);
				}
				else
				{
					if (XmlNodeType.EndElement != xmlTextReader.NodeType)
					{
						throw new ArgumentException();
					}
					parseState = MoveToPreviousState(parseState, xmlTextReader.Name);
				}
			}
		}
		catch
		{
			return false;
		}
		Id = regionalSettings.GetTimeZoneID(new SPTimeZoneInformation(num, date, 0, date2, num2));
		return true;
	}
}
