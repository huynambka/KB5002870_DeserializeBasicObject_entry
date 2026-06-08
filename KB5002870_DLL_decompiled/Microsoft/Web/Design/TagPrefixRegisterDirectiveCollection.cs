using System;
using System.Collections;
using System.Globalization;
using System.Web.UI;

namespace Microsoft.Web.Design;

public class TagPrefixRegisterDirectiveCollection : RegisterDirectiveCollection
{
	private string _tagPrefix;

	private RegisterDirectiveManager _manager;

	public TagPrefixRegisterDirectiveCollection(string tagPrefix, RegisterDirectiveManager manager)
	{
		_tagPrefix = tagPrefix;
		_manager = manager;
	}

	public Type GetCustomControlType(string tagName)
	{
		bool resolveUserControlType = false;
		bool resolveCustomControlType = true;
		bool isUserControl;
		bool isCustomControl;
		bool isAmbiguous;
		bool invalidDirective;
		return GetType(tagName, resolveUserControlType, resolveCustomControlType, out isUserControl, out isCustomControl, out isAmbiguous, out invalidDirective);
	}

	private Type GetType(string tagName, bool resolveUserControlType, bool resolveCustomControlType, out bool isUserControl, out bool isCustomControl, out bool isAmbiguous, out bool invalidDirective)
	{
		Type type = null;
		isAmbiguous = false;
		invalidDirective = false;
		isUserControl = false;
		isCustomControl = false;
		ArrayList arrayList = null;
		ArrayList arrayList2 = null;
		ArrayList arrayList3 = null;
		if (tagName != null && tagName.Length > 0)
		{
			foreach (RegisterDirective directive in base.Directives)
			{
				if (directive.IsCustomControl)
				{
					if (arrayList == null)
					{
						arrayList = new ArrayList(2);
					}
					arrayList.Add(directive);
				}
				else if (directive.IsUserControl)
				{
					if (string.Compare(tagName, directive.TagName, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
					{
						if (arrayList2 == null)
						{
							arrayList2 = new ArrayList(2);
						}
						arrayList2.Add(directive);
					}
				}
				else
				{
					if (arrayList3 == null)
					{
						arrayList3 = new ArrayList(2);
					}
					arrayList3.Add(directive);
				}
			}
		}
		if (arrayList3 != null)
		{
			invalidDirective = true;
			return null;
		}
		if (arrayList2 != null)
		{
			isUserControl = true;
			if (arrayList2.Count == 1)
			{
				if (resolveUserControlType)
				{
					type = null;
				}
			}
			else
			{
				isAmbiguous = true;
				type = null;
			}
			if (type == null)
			{
				type = typeof(UserControl);
			}
			return type;
		}
		if (arrayList != null)
		{
			if (resolveCustomControlType)
			{
				foreach (RegisterDirective item in arrayList)
				{
					string text = item.ConstructCustomControlTypeName(tagName);
					if (text == null || text.Length <= 0)
					{
						continue;
					}
					Type type2 = _manager.GetType(text);
					if (type2 != null)
					{
						if (type != null)
						{
							isAmbiguous = true;
							type = null;
							break;
						}
						isCustomControl = true;
						type = type2;
					}
				}
			}
			return type;
		}
		return type;
	}
}
