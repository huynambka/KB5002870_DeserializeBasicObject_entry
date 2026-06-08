using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

internal class SwitchableDataSourceBehavior : IMonitoredCollectionOwner<SwitchableProperty>
{
	private readonly Control owner;

	private string switchablePropertiesXml;

	private List<SwitchableProperty> switchablePropertiesList = new List<SwitchableProperty>();

	private MonitoredCollection<SwitchableProperty> switchableProperties;

	private static SPVolatileCache<string, MemberInfo> m_memberInfoCacheTable = new SPVolatileCache<string, MemberInfo>();

	public Collection<SwitchableProperty> SwitchableProperties => new Collection<SwitchableProperty>(switchableProperties);

	public string SwitchablePropertiesXml
	{
		get
		{
			return switchablePropertiesXml;
		}
		set
		{
			string s = "<root>" + value + "</root>";
			XDocument xDocument = XDocument.Load(new StringReader(s), LoadOptions.SetLineInfo);
			List<SwitchableProperty> list = new List<SwitchableProperty>();
			foreach (XElement item in xDocument.Root.Elements())
			{
				if (item.Name != "SwitchableProperty")
				{
					throw new FormatException("Expecting SwitchableProperty " + NavigationHelpers.FormatLineInfo(item));
				}
				SwitchableProperty switchableProperty = new SwitchableProperty();
				switchableProperty.SiteMapProvider = item.RequiredAttribute("SiteMapProvider").Value;
				switchableProperty.Name = item.RequiredAttribute("Name").Value;
				switchableProperty.Value = item.Value;
				list.Add(switchableProperty);
			}
			switchablePropertiesList.Clear();
			switchablePropertiesList.AddRange(list);
			switchablePropertiesXml = value;
		}
	}

	IList<SwitchableProperty> IMonitoredCollectionOwner<SwitchableProperty>.InternalList => switchablePropertiesList;

	public SwitchableDataSourceBehavior(Control owner)
	{
		this.owner = owner;
		switchableProperties = new MonitoredCollection<SwitchableProperty>(this);
	}

	public void AssignProperties(SiteMapProvider targetProvider)
	{
		string name = owner.GetType().Name;
		if (targetProvider == null)
		{
			ULS.SendTraceTag(824909u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, name + ": Target provider is null; switchable properties will not be assigned.");
		}
		SiteMapNode rootNode = targetProvider.RootNode;
		if (rootNode == null)
		{
			ULS.SendTraceTag(824910u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, name + ": Target provider's root node is null; switchable properties will not be assigned.");
			return;
		}
		string x = (rootNode.Provider.Name ?? string.Empty).Trim();
		HashSet<string> hashSet = new HashSet<string>((from SiteMapProvider p in SiteMap.Providers
			select (p.Name ?? string.Empty).Trim()).Distinct(), StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (SwitchableProperty switchableProperty in SwitchableProperties)
		{
			string text = switchableProperty.SiteMapProvider.Trim();
			if (!hashSet.Contains(text))
			{
				hashSet2.Add(text);
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(x, text))
			{
				SetPropertyOnControl(owner, switchableProperty.Name.Trim(), switchableProperty.Value);
			}
		}
		if (hashSet2.Count > 0)
		{
			ULS.SendTraceTag(824911u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, name + ": The master page references SiteMapProvider names that are not defined: " + string.Join(", ", hashSet2.OrderBy((string result) => result)));
		}
	}

	private static MemberInfo GetControlPropertyOrField(Type typeControl, string sFullPropertyName)
	{
		Type type = typeControl;
		PropertyInfo propertyInfo = null;
		FieldInfo fieldInfo = null;
		string text = MapNameToPropertyName(sFullPropertyName);
		int num = 0;
		checked
		{
			while (num < text.Length)
			{
				string text2 = null;
				int num2 = text.IndexOf('.', num);
				if (num2 < 0)
				{
					text2 = text.Substring(num);
					num = text.Length;
				}
				else
				{
					text2 = text.Substring(num, num2 - num);
					num = num2 + 1;
				}
				BindingFlags bindingFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;
				try
				{
					propertyInfo = type.GetProperty(text2, bindingFlags);
				}
				catch (AmbiguousMatchException)
				{
					bindingFlags |= BindingFlags.DeclaredOnly;
					propertyInfo = type.GetProperty(text2, bindingFlags);
				}
				if (propertyInfo == null)
				{
					fieldInfo = type.GetField(text2, bindingFlags);
					if (fieldInfo == null)
					{
						break;
					}
				}
				text2 = null;
				type = ((!(propertyInfo != null)) ? fieldInfo.FieldType : propertyInfo.PropertyType);
			}
			if (propertyInfo != null)
			{
				return propertyInfo;
			}
			return fieldInfo;
		}
	}

	private static string MapNameToPropertyName(string attrName)
	{
		return attrName.Replace('-', '.');
	}

	private static void SetPropertyOnControl(object ctl, string sPropName, string sPropValue)
	{
		if (ctl != null && !string.IsNullOrEmpty(sPropName))
		{
			Type type = ctl.GetType();
			string key = type.AssemblyQualifiedName + ";" + sPropName;
			MemberInfo memberInfo = m_memberInfoCacheTable[key];
			if (memberInfo == null)
			{
				memberInfo = GetControlPropertyOrField(type, sPropName);
				m_memberInfoCacheTable[key] = memberInfo;
			}
			PropertyInfo propertyInfo = memberInfo as PropertyInfo;
			FieldInfo fieldInfo = memberInfo as FieldInfo;
			if (propertyInfo == null && fieldInfo == null)
			{
				string text = SPResource.GetString("NoPropertyOrFieldForType", new object[2]
				{
					sPropName,
					ctl.GetType().Name
				});
				ULS.SendTraceTag(824912u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "{0}", text);
				throw new MissingMethodException(text);
			}
			Type type2 = null;
			type2 = ((!(propertyInfo != null)) ? fieldInfo.FieldType : propertyInfo.PropertyType);
			object value = ((!type2.IsEnum) ? Convert.ChangeType(sPropValue, type2, CultureInfo.InvariantCulture) : Enum.Parse(type2, sPropValue, ignoreCase: true));
			if (propertyInfo != null)
			{
				propertyInfo.SetValue(ctl, value, null);
			}
			else
			{
				fieldInfo.SetValue(ctl, value);
			}
		}
	}

	void IMonitoredCollectionOwner<SwitchableProperty>.OnMonitoredCollectionChanged(IList<SwitchableProperty> list)
	{
	}

	void IMonitoredCollectionOwner<SwitchableProperty>.OnMonitoredCollectionValidateItem(IList<SwitchableProperty> list, SwitchableProperty item)
	{
	}
}
