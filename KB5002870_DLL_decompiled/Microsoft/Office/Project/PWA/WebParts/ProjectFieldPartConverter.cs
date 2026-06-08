using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.Project.PWA.WebParts;

public sealed class ProjectFieldPartConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if (!(sourceType == typeof(string)))
		{
			return sourceType == typeof(Guid[]);
		}
		return true;
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value == null)
		{
			return null;
		}
		if (value is string text)
		{
			string[] array = text.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			List<Guid> list = new List<Guid>(array.Length);
			string[] array2 = array;
			foreach (string g in array2)
			{
				list.Add(new Guid(g));
			}
			return list.ToArray();
		}
		if (value is Guid[] result)
		{
			return result;
		}
		throw new InvalidCastException(PJUtility.FormatString("Cannot convert from {0} to {1}.", value.GetType().ToString(), typeof(Guid[]).ToString()));
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (destinationType == typeof(string) && value != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Guid item in (IEnumerable<Guid>)value)
			{
				stringBuilder.Append(item.ToString());
				stringBuilder.Append(",");
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
