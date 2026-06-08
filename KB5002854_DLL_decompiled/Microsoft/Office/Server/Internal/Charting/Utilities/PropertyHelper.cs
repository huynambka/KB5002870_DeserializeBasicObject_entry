using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Web.UI.DataVisualization.Charting;

namespace Microsoft.Office.Server.Internal.Charting.Utilities;

internal class PropertyHelper
{
	private BindingFlags MemberAccess = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	public bool SetPropertyByReflection(object theObject, string propertyName, string propertyValue)
	{
		bool result = false;
		string[] array = propertyName.Split('.');
		Type type = theObject.GetType();
		string name = propertyName;
		if (array.Length > 1)
		{
			name = array[0];
		}
		PropertyInfo property = type.GetProperty(name);
		checked
		{
			if (property != null)
			{
				if (array.Length == 1)
				{
					if (property.CanWrite)
					{
						try
						{
							object obj = ObjectConverter.Convert(property, propertyValue);
							if (obj != null)
							{
								property.SetValue(theObject, obj, null);
							}
							result = true;
						}
						catch (Exception)
						{
						}
					}
				}
				else
				{
					object obj2 = null;
					MemberInfo memberInfo = type.GetMember(array[0], MemberAccess)[0];
					obj2 = ((memberInfo.MemberType != MemberTypes.Property) ? ((FieldInfo)memberInfo).GetValue(theObject) : ((PropertyInfo)memberInfo).GetValue(theObject, null));
					string text = propertyName.Remove(0, array[0].Length + 1);
					int result2 = -1;
					if (int.TryParse(array[1], out result2))
					{
						text = text.Remove(0, array[1].Length + 1);
						try
						{
							if (array.Length > 2)
							{
								text = text.Remove(0, array[2].Length + 1);
								switch (array[2].ToLower(CultureInfo.InvariantCulture))
								{
								case "chartarea":
									obj2 = ((ChartAreaCollection)obj2)[result2];
									break;
								case "title":
									obj2 = ((TitleCollection)obj2)[result2];
									break;
								case "annotation":
									obj2 = ((AnnotationCollection)obj2)[result2];
									break;
								case "legend":
									obj2 = ((LegendCollection)obj2)[result2];
									break;
								case "series":
									obj2 = ((SeriesCollection)obj2)[result2];
									break;
								}
							}
						}
						catch
						{
						}
					}
					result = SetPropertyByReflection(obj2, text, propertyValue);
				}
			}
			return result;
		}
	}

	public object GetPropertyByReflection(object theObject, string propertyName)
	{
		object result = null;
		string[] array = propertyName.Split('.');
		Type type = theObject.GetType();
		string name = propertyName;
		if (array.Length > 1)
		{
			name = array[0];
		}
		PropertyInfo property = type.GetProperty(name);
		checked
		{
			if (property != null)
			{
				if (array.Length == 1)
				{
					result = property.GetValue(theObject, null);
				}
				else
				{
					object obj = null;
					MemberInfo memberInfo = type.GetMember(array[0], MemberAccess)[0];
					obj = ((memberInfo.MemberType != MemberTypes.Property) ? ((FieldInfo)memberInfo).GetValue(theObject) : ((PropertyInfo)memberInfo).GetValue(theObject, null));
					string text = propertyName.Remove(0, array[0].Length + 1);
					if (obj is ICollection)
					{
						try
						{
							if (array.Length > 0)
							{
								switch (array[0].ToLower(CultureInfo.InvariantCulture))
								{
								case "chartareas":
									obj = ((ChartAreaCollection)obj)[array[1]];
									break;
								case "titles":
									obj = ((TitleCollection)obj)[array[1]];
									break;
								case "annotations":
									obj = ((AnnotationCollection)obj)[array[1]];
									break;
								case "legends":
									obj = ((LegendCollection)obj)[array[1]];
									break;
								case "series":
									obj = ((SeriesCollection)obj)[array[1]];
									break;
								case "axes":
								{
									int result2 = -1;
									if (int.TryParse(array[1], out result2))
									{
										obj = ((Axis[])obj)[result2];
									}
									break;
								}
								}
							}
						}
						catch
						{
						}
						if (array.Length == 2)
						{
							return obj;
						}
						if (array.Length > 2)
						{
							text = text.Remove(0, array[1].Length + 1);
						}
					}
					result = GetPropertyByReflection(obj, text);
				}
			}
			return result;
		}
	}
}
