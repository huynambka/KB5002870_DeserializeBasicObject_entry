using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class CrawledProperty : IField
{
	private string name;

	private object value;

	private int? lcid;

	private Guid? propertySet;

	public string Name => name;

	public object Value => value;

	public int? LCID => lcid;

	public Guid? PropertySet => propertySet;

	internal CrawledProperty(ITypeDescriptor parentTypeDescriptor, object parentValue)
	{
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)parentTypeDescriptor.GetChildTypeDescriptors())
		{
			ProcessChildTypeDescriptor(item, parentTypeDescriptor, parentValue);
		}
	}

	internal CrawledProperty(string name, object value, int? lcid, Guid? propertySet)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (name == string.Empty)
		{
			throw new ArgumentException("name is empty.");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		this.name = name;
		this.value = value;
		this.lcid = lcid;
		this.propertySet = propertySet;
		if (this.propertySet.HasValue && this.propertySet.Value == Guid.Empty)
		{
			this.propertySet = null;
		}
	}

	private void ProcessChildTypeDescriptor(ITypeDescriptor childTd, ITypeDescriptor parentTd, object parentValue)
	{
		if ((!string.IsNullOrEmpty(name) && value != null && lcid.HasValue && propertySet.HasValue) || childTd.IsCollection)
		{
			return;
		}
		IParameter parameter = childTd.GetParameter();
		object obj = parameter.TypeReflector.Get(childTd, parentTd, parentValue);
		if (obj == null)
		{
			return;
		}
		if (Util.IsPrimitive(childTd))
		{
			INamedPropertyDictionary properties = ((IMetadataObject)childTd).GetProperties();
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("PropertyValue"))
			{
				value = obj;
			}
			else if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("PropertyName"))
			{
				name = obj as string;
			}
			else if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("PropertyCulture"))
			{
				lcid = new CultureInfo(obj as string).LCID;
			}
			else if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("PropertyPropsetGuid"))
			{
				propertySet = obj as Guid?;
				if (propertySet == Guid.Empty)
				{
					propertySet = null;
				}
			}
			return;
		}
		ITypeDescriptorCollection childTypeDescriptors = childTd.GetChildTypeDescriptors();
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)childTypeDescriptors)
		{
			ProcessChildTypeDescriptor(item, childTd, obj);
		}
	}
}
