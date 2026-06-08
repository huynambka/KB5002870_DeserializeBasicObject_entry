using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Router
{
	internal const string strRecordSeriesColumnInternalNameRouter = "_dlc_RecordSeries_Router";

	private const string s_strPropertyKey = "_OfficialFileRouterInformation";

	private const char s_chPropertyValueDelimiter = '|';

	private const int s_iPropertyValueParamName = 0;

	private const int s_iPropertyValueParamAssembly = 1;

	private const int s_iPropertyValueParamClass = 2;

	private const int s_cPropertyValueParams = 3;

	private const char s_chChoiceValueDelimiter = '|';

	internal const string s_strDefaultRouter = "None";

	private string m_strName;

	private string m_strAssembly;

	private string m_strClass;

	private ICustomRouter m_router2;

	internal static Guid s_guidRecordSeriesColumnRouter = new Guid("{393EEB12-7ABF-49c7-AE7A-6566B6DD678C}");

	public string Name => m_strName;

	public string Assembly => m_strAssembly;

	public string Class => m_strClass;

	public ICustomRouter ICustomRouter => m_router2;

	internal string ChoiceValue => StrChoiceValue(Name, Assembly, Class);

	internal Router(string strChoiceString)
	{
		if (string.IsNullOrEmpty(strChoiceString))
		{
			throw new ArgumentNullException();
		}
		string[] array = strChoiceString.Split('|');
		if (array.Length != 3)
		{
			throw new ArgumentException();
		}
		Init(array[0], array[1], array[2]);
	}

	internal Router(string strName, string strAssembly, string strClass)
	{
		Init(strName, strAssembly, strClass);
	}

	private void Init(string strName, string strAssembly, string strClass)
	{
		if (string.IsNullOrEmpty(strName) || string.IsNullOrEmpty(strAssembly) || string.IsNullOrEmpty(strClass))
		{
			throw new ArgumentNullException();
		}
		if (strName.IndexOf('|') >= 0 || strAssembly.IndexOf('|') >= 0 || strClass.IndexOf('|') >= 0)
		{
			throw new ArgumentException(Utility.GetResourceString(PolicyResourceManager.Ids.RecordSeriesErrorSpecialCharacterUser));
		}
		try
		{
			m_router2 = Utility.CreateInstanceOfType<ICustomRouter>(strAssembly, strClass, fThrowOnError: true, fCacheInstances: true);
		}
		catch
		{
			throw new ArgumentException(Utility.GetResourceString(PolicyResourceManager.Ids.RecordSeriesErrorInvalidRouter));
		}
		m_strName = strName;
		m_strAssembly = strAssembly;
		m_strClass = strClass;
	}

	internal static void UpdateRouterFieldOnList(SPList list)
	{
		UpdateRouterFieldOnList(list, null);
	}

	internal static void UpdateRouterFieldOnList(SPList list, string strRemovedRouter)
	{
		SPFieldCollection fields = list.Fields;
		bool flag = false;
		try
		{
			flag = fields[s_guidRecordSeriesColumnRouter] != null;
		}
		catch (ArgumentException)
		{
			flag = false;
		}
		if (flag)
		{
			if (CountOfRouters(list) > 0)
			{
				SPListItemCollection items = list.Items;
				string[] array = new string[((SPBaseCollection)items).Count];
				for (int i = 0; i < ((SPBaseCollection)items).Count; i++)
				{
					array[i] = items[i][s_guidRecordSeriesColumnRouter] as string;
					if (array[i] == strRemovedRouter)
					{
						array[i] = "None";
					}
				}
				SPField val = fields[s_guidRecordSeriesColumnRouter];
				val.AllowDeletion = true;
				val.Update();
				val.Delete();
				fields.AddFieldAsXml(RouterFieldXml(PropertiesFromList(list)), true, (SPAddFieldOptions)0);
				for (int j = 0; j < ((SPBaseCollection)items).Count; j++)
				{
					SPListItem val2 = items[j];
					val2[s_guidRecordSeriesColumnRouter] = (string.IsNullOrEmpty(array[j]) ? "None" : array[j]);
					((SPItem)val2).Update();
				}
			}
			else
			{
				fields[s_guidRecordSeriesColumnRouter].Delete();
			}
		}
		else if (CountOfRouters(list) > 0)
		{
			fields.AddFieldAsXml(RouterFieldXml(PropertiesFromList(list)), true, (SPAddFieldOptions)0);
			SPListItemCollection items2 = list.Items;
			for (int k = 0; k < ((SPBaseCollection)items2).Count; k++)
			{
				SPListItem val3 = items2[k];
				val3[s_guidRecordSeriesColumnRouter] = "None";
				((SPItem)val3).Update();
			}
		}
	}

	internal static int CountOfRouters(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException();
		}
		return GetRouterAttributesFromProperties(PropertiesFromList(list)).Length / 3;
	}

	private static Hashtable PropertiesFromList(SPList list)
	{
		list.Lists.IncludeRootFolder = true;
		return list.RootFolder.Properties;
	}

	private static SPFolder PropertiesFolderFromList(SPList list)
	{
		list.Lists.IncludeRootFolder = true;
		return list.RootFolder;
	}

	internal static string RouterFieldXml(Hashtable htProps)
	{
		string[] routerAttributesFromProperties = GetRouterAttributesFromProperties(htProps);
		StringBuilder stringBuilder = new StringBuilder("<Field Hidden=\"TRUE\" Type=\"Choice\" BaseType=\"Text\" Format=\"Dropdown\" FillInChoice=\"FALSE\" ");
		stringBuilder.AppendFormat(CultureInfo.CurrentCulture, "ID =\"{0}\" Name=\"{1}\" DisplayName=\"{2}\" Description=\"{3}\" >", s_guidRecordSeriesColumnRouter.ToString(), "_dlc_RecordSeries_Router", SPEncode.HtmlEncode(Utility.GetResourceString(PolicyResourceManager.Ids.RecordSeriesColumnRouterName)), SPEncode.HtmlEncode(Utility.GetResourceString(PolicyResourceManager.Ids.RecordSeriesColumnRouterDescription)));
		stringBuilder.AppendFormat(CultureInfo.CurrentCulture, "<Default>{0}</Default>", new object[1] { "None" });
		stringBuilder.Append("<CHOICES>");
		stringBuilder.AppendFormat(CultureInfo.CurrentCulture, "<CHOICE Value=\"{0}\">{1}</CHOICE>", new object[2]
		{
			"None",
			Utility.GetResourceString(PolicyResourceManager.Ids.RecordSeriesDefaultRouterName)
		});
		for (int i = 0; i < routerAttributesFromProperties.Length; i += 3)
		{
			stringBuilder.AppendFormat(CultureInfo.CurrentCulture, "<CHOICE Value=\"{0}\">{1}</CHOICE>", new object[2]
			{
				StrChoiceValue(routerAttributesFromProperties[i], routerAttributesFromProperties[i + 1], routerAttributesFromProperties[i + 2]),
				routerAttributesFromProperties[i]
			});
		}
		stringBuilder.Append("</CHOICES></Field>");
		return stringBuilder.ToString();
	}

	private static string StrChoiceValue(string strName, string strAssembly, string strClass)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.CurrentCulture, "{0}{1}{2}{1}{3}", strName, '|', strAssembly, strClass);
		return stringBuilder.ToString();
	}

	internal static void AddRouterToList(Router r, SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException();
		}
		if (GetRouterFromList(r.Name, list) != null)
		{
			throw new ArgumentException(Utility.GetResourceString(PolicyResourceManager.Ids.RecordSeriesErrorDuplicateRouter));
		}
		SPFolder val = PropertiesFolderFromList(list);
		Hashtable properties = val.Properties;
		StringBuilder stringBuilder = new StringBuilder(properties["_OfficialFileRouterInformation"] as string);
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Append('|');
		}
		stringBuilder.Append(r.Name);
		stringBuilder.Append('|');
		stringBuilder.Append(r.Assembly);
		stringBuilder.Append('|');
		stringBuilder.Append(r.Class);
		properties["_OfficialFileRouterInformation"] = stringBuilder.ToString();
		val.Update();
		UpdateRouterFieldOnList(list);
	}

	internal static Router GetRouterFromList(string strName, SPList list)
	{
		if (list == null || string.IsNullOrEmpty(strName))
		{
			throw new ArgumentNullException();
		}
		Router result = null;
		if (strName.Split('|').Length > 1)
		{
			result = new Router(strName);
		}
		else
		{
			Hashtable hashtable = PropertiesFromList(list);
			string text = hashtable["_OfficialFileRouterInformation"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split('|');
				if (array.Length % 3 != 0)
				{
					SPFolder val = PropertiesFolderFromList(list);
					hashtable = val.Properties;
					hashtable.Remove("_OfficialFileRouterInformation");
					val.Update();
				}
				else
				{
					for (int i = 0; i < array.Length; i += 3)
					{
						if (array[i] == strName)
						{
							result = new Router(array[i], array[i + 1], array[i + 2]);
							break;
						}
					}
				}
			}
		}
		return result;
	}

	private static string[] GetRouterAttributesFromProperties(Hashtable htProps)
	{
		string[] result = new string[0];
		if (htProps == null)
		{
			throw new ArgumentNullException();
		}
		string text = htProps["_OfficialFileRouterInformation"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			result = text.Split('|');
		}
		return result;
	}

	internal static Router[] GetRouterCollection(SPList list)
	{
		string[] routerAttributesFromProperties = GetRouterAttributesFromProperties(PropertiesFromList(list));
		Router[] array = new Router[routerAttributesFromProperties.Length / 3];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new Router(routerAttributesFromProperties[3 * i], routerAttributesFromProperties[3 * i + 1], routerAttributesFromProperties[3 * i + 2]);
		}
		return array;
	}

	internal static void RemoveRouterFromList(string strName, SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException();
		}
		SPFolder val = PropertiesFolderFromList(list);
		Hashtable properties = val.Properties;
		string text = properties["_OfficialFileRouterInformation"] as string;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split('|');
		if (array.Length % 3 != 0)
		{
			properties.Remove("_OfficialFileRouterInformation");
			return;
		}
		for (int i = 0; i < array.Length; i += 3)
		{
			if (array[i] == strName)
			{
				string[] array2 = new string[array.Length - 3];
				Array.Copy(array, array2, i);
				Array.Copy(array, i + 3, array2, i, array.Length - i - 3);
				properties["_OfficialFileRouterInformation"] = string.Join('|'.ToString(), array2);
				val.Update();
				UpdateRouterFieldOnList(list, strName);
				break;
			}
		}
	}
}
